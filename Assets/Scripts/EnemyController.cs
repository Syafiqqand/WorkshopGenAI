using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemyController : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    [Tooltip("Jumlah Health Points maksimum musuh.")]
    [SerializeField] private int _maxHealth = 100;
    private int _currentHealth;

    [Header("Movement")]
    [Tooltip("Kecepatan jalan musuh saat mendekati player.")]
    [SerializeField] private float _moveSpeed = 2.8f;

    [Tooltip("Jarak horizontal untuk mulai menyerang player.")]
    [SerializeField] private float _attackRange = 2.2f;

    [Header("Attack Settings")]
    [Tooltip("Nilai damage dari EnemyAttack (Serangan 1).")]
    [SerializeField] private int _attack1Damage = 10;

    [Tooltip("Nilai damage dari EnemyAttack 2 (Serangan 2, 2x lipat dari Serangan 1).")]
    [SerializeField] private int _attack2Damage = 20;

    [Tooltip("Durasi animasi serangan aktif.")]
    [SerializeField] private float _attackDuration = 0.5f;

    [Tooltip("Waktu jeda (cooldown) setelah serangan sebelum musuh bisa menyerang lagi.")]
    [SerializeField] private float _attackCooldown = 1.0f;

    [Tooltip("Durasi jeda animasi saat terkena damage (take damage stun).")]
    [SerializeField] private float _takeDamageDuration = 0.35f;

    [Header("Hitboxes")]
    [Tooltip("Collider trigger untuk EnemyAttack (Hitbox 1).")]
    [SerializeField] private Collider2D _hitbox1;

    [Tooltip("Collider trigger untuk EnemyAttack 2 (Hitbox 2).")]
    [SerializeField] private Collider2D _hitbox2;

    [Header("References")]
    [SerializeField] private EnemyAnimationController _animController;
    [SerializeField] private Transform _playerTransform;

    private Rigidbody2D _rb;
    private Collider2D _mainCollider;
    private HitboxDamageTrigger _hitbox1Trigger;
    private HitboxDamageTrigger _hitbox2Trigger;

    private int _attackCounter = 0;
    private bool _isAttacking = false;
    private bool _canAttack = true;
    private bool _isTakingDamage = false;
    private bool _isDead = false;
    private Coroutine _currentActionCoroutine;

    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;
    public bool IsDead => _isDead;

    private void Awake()
    {
        _currentHealth = _maxHealth;
        _rb = GetComponent<Rigidbody2D>();
        _mainCollider = GetComponent<Collider2D>();

        if (_rb != null)
        {
            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        if (_animController == null)
        {
            _animController = GetComponent<EnemyAnimationController>();
        }

        SetupHitboxes();
    }

    private void Start()
    {
        FindPlayerTarget();
    }

    private void SetupHitboxes()
    {
        // Auto-find child Hitbox jika belum di-assign di Inspector
        if (_hitbox1 == null)
        {
            Transform t1 = transform.Find("Hitbox 1");
            if (t1 != null) _hitbox1 = t1.GetComponent<Collider2D>();
        }

        if (_hitbox2 == null)
        {
            Transform t2 = transform.Find("Hitbox 2");
            if (t2 != null) _hitbox2 = t2.GetComponent<Collider2D>();
        }

        // Setup Hitbox 1
        if (_hitbox1 != null)
        {
            _hitbox1.isTrigger = true;
            _hitbox1.enabled = false;
            _hitbox1Trigger = _hitbox1.GetComponent<HitboxDamageTrigger>();
            if (_hitbox1Trigger == null)
            {
                _hitbox1Trigger = _hitbox1.gameObject.AddComponent<HitboxDamageTrigger>();
            }
        }

        // Setup Hitbox 2
        if (_hitbox2 != null)
        {
            _hitbox2.isTrigger = true;
            _hitbox2.enabled = false;
            _hitbox2Trigger = _hitbox2.GetComponent<HitboxDamageTrigger>();
            if (_hitbox2Trigger == null)
            {
                _hitbox2Trigger = _hitbox2.gameObject.AddComponent<HitboxDamageTrigger>();
            }
        }
    }

    private void FindPlayerTarget()
    {
        if (_playerTransform != null) return;

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            _playerTransform = player.transform;
            return;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            _playerTransform = playerObj.transform;
        }
    }

    private void Update()
    {
        if (_isDead) return;

        if (_playerTransform == null)
        {
            FindPlayerTarget();
            if (_playerTransform == null)
            {
                _rb.velocity = new Vector2(0f, _rb.velocity.y);
                _animController?.PlayIdle();
                return;
            }
        }

        IDamageable playerDamageable = _playerTransform.GetComponent<IDamageable>();
        if (playerDamageable != null && playerDamageable.IsDead)
        {
            _rb.velocity = new Vector2(0f, _rb.velocity.y);
            _animController?.PlayIdle();
            return;
        }

        if (_isTakingDamage || _isAttacking) return;

        HandleAI();
    }

    private void HandleAI()
    {
        float deltaX = _playerTransform.position.x - transform.position.x;
        float distance = Mathf.Abs(deltaX);
        float direction = Mathf.Sign(deltaX);

        // Selalu hadap ke arah player
        FaceDirection(direction);

        // Jika player di luar jangkauan serangan, dekati player dengan berjalan
        if (distance > _attackRange)
        {
            _rb.velocity = new Vector2(direction * _moveSpeed, _rb.velocity.y);
            _animController?.PlayWalking();
        }
        else
        {
            // Player sudah berada di dalam jangkauan serangan
            _rb.velocity = new Vector2(0f, _rb.velocity.y);

            if (_canAttack)
            {
                ExecuteAttack();
            }
            else
            {
                _animController?.PlayIdle();
            }
        }
    }

    private void FaceDirection(float direction)
    {
        Vector3 currentScale = transform.localScale;
        // Default prefab menghadap ke kanan (scale.x positif)
        if (direction > 0.01f)
        {
            currentScale.x = Mathf.Abs(currentScale.x);
        }
        else if (direction < -0.01f)
        {
            currentScale.x = -Mathf.Abs(currentScale.x);
        }
        transform.localScale = currentScale;
    }

    private void ExecuteAttack()
    {
        _attackCounter++;

        // Defaultnya menggunakan EnemyAttack (Attack 1), dan setiap 3 kali serangan akan menggunakan EnemyAttack 2 (Attack 2) sekali
        // Pola: Attack 1, Attack 1, Attack 1, Attack 2 (setiap kelipatan 4)
        bool isAttack2 = (_attackCounter % 4 == 0);

        if (_currentActionCoroutine != null)
        {
            StopCoroutine(_currentActionCoroutine);
        }
        _currentActionCoroutine = StartCoroutine(AttackRoutine(isAttack2));
    }

    private IEnumerator AttackRoutine(bool isAttack2)
    {
        _isAttacking = true;
        _canAttack = false;
        _rb.velocity = new Vector2(0f, _rb.velocity.y);

        if (isAttack2)
        {
            // Serangan 2: EnemyAttack 2 dengan Hitbox 2 dan damage 20
            _animController?.PlayAttack2(true);
            if (_hitbox2Trigger != null)
            {
                _hitbox2Trigger.EnableHitbox(_attack2Damage, gameObject);
            }
        }
        else
        {
            // Serangan 1: EnemyAttack dengan Hitbox 1 dan damage 10
            _animController?.PlayAttack1(true);
            if (_hitbox1Trigger != null)
            {
                _hitbox1Trigger.EnableHitbox(_attack1Damage, gameObject);
            }
        }

        yield return new WaitForSeconds(_attackDuration);

        // Matikan hitbox setelah durasi serangan selesai
        DisableAllHitboxes();
        _isAttacking = false;

        // Jeda cooldown sebelum musuh bisa menyerang lagi
        yield return new WaitForSeconds(_attackCooldown);
        _canAttack = true;
    }

    public void TakeDamage(int damage)
    {
        if (_isDead) return;

        _currentHealth -= damage;
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Die();
            return;
        }

        // Hentikan aksi attack jika sedang berlangsung saat terkena hit
        if (_currentActionCoroutine != null)
        {
            StopCoroutine(_currentActionCoroutine);
        }

        DisableAllHitboxes();
        _isAttacking = false;

        _currentActionCoroutine = StartCoroutine(TakeDamageRoutine());
    }

    private IEnumerator TakeDamageRoutine()
    {
        _isTakingDamage = true;
        _rb.velocity = new Vector2(0f, _rb.velocity.y);

        _animController?.PlayTakeDamage();

        yield return new WaitForSeconds(_takeDamageDuration);

        _isTakingDamage = false;
        _canAttack = true;
    }

    private void Die()
    {
        _isDead = true;

        if (_currentActionCoroutine != null)
        {
            StopCoroutine(_currentActionCoroutine);
        }

        DisableAllHitboxes();
        _rb.velocity = Vector2.zero;

        // Nonaktifkan collider agar tidak menghalangi pergerakan player setelah mati
        if (_mainCollider != null)
        {
            _mainCollider.enabled = false;
        }

        _animController?.PlayDeath();
    }

    private void DisableAllHitboxes()
    {
        if (_hitbox1Trigger != null) _hitbox1Trigger.DisableHitbox();
        if (_hitbox2Trigger != null) _hitbox2Trigger.DisableHitbox();
        if (_hitbox1 != null) _hitbox1.enabled = false;
        if (_hitbox2 != null) _hitbox2.enabled = false;
    }

    private void OnDisable()
    {
        DisableAllHitboxes();
    }
}
