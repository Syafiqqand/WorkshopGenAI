using System.Collections;
using UnityEngine;

public enum EnemyType
{
    [InspectorName("Enemy Kloning")]
    EnemyKloning,

    [InspectorName("Enemy Real")]
    EnemyReal
}

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemyController : MonoBehaviour, IDamageable
{
    [Header("Enemy Classification")]
    [Tooltip("Tipe musuh: Enemy Kloning (darah normal) atau Enemy Real (darah 3x lipat + mekanik parry).")]
    [SerializeField] private EnemyType _enemyType = EnemyType.EnemyKloning;

    [Header("Enemy Real Parry Settings")]
    [Tooltip("Jumlah serangan berturut-turut dari player yang dibutuhkan untuk memicu StateEnemyParry.")]
    [SerializeField] private int _hitsToTriggerParry = 3;

    [Tooltip("Batas waktu jeda antar serangan berturut-turut sebelum hitungan di-reset (detik).")]
    [SerializeField] private float _consecutiveHitWindow = 3.5f;

    [Tooltip("Durasi aktif StateEnemyParry (detik).")]
    [SerializeField] private float _parryStateDuration = 5.0f;

    [Tooltip("Durasi cooldown setelah StateEnemyParry selesai, memberi player 5 detik penuh untuk menyerang (detik).")]
    [SerializeField] private float _parryCooldownDuration = 5.0f;

    [Tooltip("Durasi menahan pose parry setelah menangkis serangan (detik).")]
    [SerializeField] private float _parryHoldDuration = 0.45f;

    [Tooltip("Jumlah serangan player selama mode bertahan/parry sebelum iblis langsung membalas dengan Attack 2 (terpicu jika lebih dari nilai ini, default > 4 berarti di serangan ke-5).")]
    [SerializeField] private int _parryCounterAttackThreshold = 4;

    [Header("Stats")]
    [Tooltip("Jumlah Health Points maksimum musuh.")]
    [SerializeField] private int _maxHealth = 100;
    private int _currentHealth;
    private int _baseMaxHealth;

    [Header("Movement")]
    [Tooltip("Kecepatan jalan musuh saat mendekati player.")]
    [SerializeField] private float _moveSpeed = 2.8f;

    [Header("Raycast Attack Detection")]
    [Tooltip("Panjang garis raycast di depan musuh untuk mendeteksi player (default: 1.5f).")]
    [SerializeField] private float _raycastDistance = 1.5f;

    [Tooltip("Offset titik awal raycast jika diperlukan.")]
    [SerializeField] private Vector2 _raycastOffset = Vector2.zero;

    [Tooltip("LayerMask target yang dideteksi oleh raycast.")]
    [SerializeField] private LayerMask _targetLayer = ~0;

    [Tooltip("Tampilkan garis raycast visual di Scene view (Gizmos).")]
    [SerializeField] private bool _showRaycastGizmo = true;

    [Header("Attack Settings")]
    [Tooltip("Nilai damage dari EnemyAttack (Serangan 1).")]
    [SerializeField] private int _attack1Damage = 10;

    [Tooltip("Nilai damage dari EnemyAttack 2 (Serangan 2, 2x lipat dari Serangan 1).")]
    [SerializeField] private int _attack2Damage = 20;

    [Tooltip("Waktu jeda (cooldown) setelah serangan sebelum musuh bisa menyerang lagi.")]
    [SerializeField] private float _attackCooldown = 1.2f;

    [Tooltip("Jeda ancang-ancang animasi sebelum hitbox Serangan 1 aktif.")]
    [SerializeField] private float _attack1Windup = 0.25f;

    [Tooltip("Durasi aktif hitbox Serangan 1 pada saat ayunan berlangsung.")]
    [SerializeField] private float _attack1ActiveDuration = 0.15f;

    [Tooltip("Durasi recovery setelah ayunan Serangan 1 sebelum selesai.")]
    [SerializeField] private float _attack1Recovery = 0.15f;

    [Tooltip("Jeda ancang-ancang animasi sebelum hitbox Serangan 2 aktif.")]
    [SerializeField] private float _attack2Windup = 0.35f;

    [Tooltip("Durasi aktif hitbox Serangan 2 pada saat ayunan berlangsung.")]
    [SerializeField] private float _attack2ActiveDuration = 0.2f;

    [Tooltip("Durasi recovery setelah ayunan Serangan 2 sebelum selesai.")]
    [SerializeField] private float _attack2Recovery = 0.2f;

    [Tooltip("Durasi jeda animasi saat terkena damage (take damage stun).")]
    [SerializeField] private float _takeDamageDuration = 0.35f;

    [Tooltip("Jeda waktu diam/idle setelah musuh menyerang sebelum mulai berjalan mengejar player lagi jika player keluar dari jangkauan raycast.")]
    [SerializeField] private float _postAttackChaseDelay = 0.6f;

    [Header("Hit & Knockback Settings")]
    [Tooltip("Kekuatan dorongan mundur (knockback) saat terkena serangan player.")]
    [SerializeField] private float _knockbackForce = 3.5f;

    [Tooltip("Durasi dorongan mundur (knockback) saat musuh terkena hit.")]
    [SerializeField] private float _knockbackDuration = 0.15f;

    [Tooltip("Warna kilatan saat musuh terkena serangan.")]
    [SerializeField] private Color _hitFlashColor = Color.red;

    [Tooltip("Durasi kilatan warna merah saat musuh terkena serangan (detik).")]
    [SerializeField] private float _hitFlashDuration = 0.12f;

    [Header("Death Settings")]
    [Tooltip("Durasi animasi kematian musuh (detik).")]
    [SerializeField] private float _deathAnimationDuration = 0.7f;

    [Tooltip("Waktu tunggu setelah animasi kematian selesai sebelum musuh menghilang jika tidak ada dialog (detik).")]
    [SerializeField] private float _destroyAfterDeathDelay = 3.0f;

    [Tooltip("Waktu tunggu setelah dialog kematian selesai sebelum musuh menghilang (detik).")]
    [SerializeField] private float _destroyAfterDialogueDelay = 1.0f;

    [Tooltip("Picu dialog kematian enemy kloning saat musuh ini mati.")]
    [SerializeField] private bool _triggerDeathDialogue = true;

    [Tooltip("Waktu jeda (detik) setelah musuh mati sebelum dialog kematian muncul. Selama jeda ini input player dinonaktifkan.")]
    [SerializeField] private float _deathDialogueDelay = 2.0f;

    [Header("Hitboxes")]
    [Tooltip("Collider trigger untuk EnemyAttack (Hitbox 1).")]
    [SerializeField] private Collider2D _hitbox1;

    [Tooltip("Collider trigger untuk EnemyAttack 2 (Hitbox 2).")]
    [SerializeField] private Collider2D _hitbox2;

    [Header("Visual & Animation")]
    [Tooltip("Gunakan flipX pada SpriteRenderer saat menghadap kiri/kanan seperti pada Player.")]
    [SerializeField] private bool _useFlipX = true;

    [Tooltip("Komponen SpriteRenderer musuh. Jika kosong, akan otomatis dicari pada GameObject ini.")]
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [Header("References")]
    [SerializeField] private EnemyAnimationController _animController;
    [SerializeField] private Transform _playerTransform;

    [Header("Audio Settings")]
    [Tooltip("Jeda waktu antar langkah kaki saat musuh berjalan (detik).")]
    [SerializeField] private float _footstepInterval = 0.42f;

    private Rigidbody2D _rb;
    private Collider2D _mainCollider;
    private HitboxDamageTrigger _hitbox1Trigger;
    private HitboxDamageTrigger _hitbox2Trigger;
    private Color _originalColor = Color.white;

    private float _facingDirection = 1f; // 1 = kanan, -1 = kiri (default menghadap kanan)
    private int _attackCounter = 0;
    private bool _isAttacking = false;
    private bool _canAttack = true;
    private bool _isTakingDamage = false;
    private bool _isDead = false;
    private bool _hasRaycastHitPlayer = false;
    private float _lastAttackFinishTime = -100f;
    private float _nextAttackTime = 0f;
    private bool _hasDeathDialogueFinished = false;

    // State Enemy Real Parry
    private int _consecutiveHitsReceived = 0;
    private float _lastHitReceivedTime = -100f;
    private bool _isParryStateActive = false;
    private float _parryStateTimer = 0f;
    private bool _isParryCooldownActive = false;
    private float _parryCooldownTimer = 0f;
    private bool _isParryStance = false;
    private bool _isCounterAttacking = false;
    private int _parryModeHitCount = 0;
    private Coroutine _parryActionCoroutine;

    private Coroutine _currentActionCoroutine;
    private Coroutine _flashCoroutine;
    private System.Action _onSurpriseAttackComplete;
    private float _footstepTimer = 0f;
    private int _footstepIndex = 0;

    public EnemyType TypeOfEnemy
    {
        get => _enemyType;
        set
        {
            _enemyType = value;
            if (_enemyType == EnemyType.EnemyReal)
            {
                _triggerDeathDialogue = false;
                if (_baseMaxHealth <= 0) _baseMaxHealth = _maxHealth > 0 ? _maxHealth : 100;
                _maxHealth = _baseMaxHealth * 3;
                _currentHealth = _maxHealth;
                OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
            }
        }
    }
    public EnemyType EnemyType => _enemyType;
    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;
    public bool IsDead => _isDead;
    public float FacingDirection => _facingDirection;
    public bool IsParryStateActive => _isParryStateActive;
    public bool IsInParryStance => _isParryStance;
    public bool IsParryCooldownActive => _isParryCooldownActive;

    /// <summary>
    /// Event yang dipanggil saat HP musuh berubah (currentHealth, maxHealth).
    /// </summary>
    public event System.Action<int, int> OnHealthChanged;

    /// <summary>
    /// Event yang dipanggil saat musuh mati.
    /// </summary>
    public event System.Action OnDeath;

    private void Awake()
    {
        _baseMaxHealth = _maxHealth;
        if (_enemyType == EnemyType.EnemyReal)
        {
            _triggerDeathDialogue = false;
            _maxHealth = _baseMaxHealth * 3;
        }

        _currentHealth = _maxHealth;
        _rb = GetComponent<Rigidbody2D>();
        _mainCollider = GetComponent<Collider2D>();
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (_spriteRenderer != null)
        {
            _originalColor = _spriteRenderer.color;
        }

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
        DisableAllHitboxes();

        GameManager.OnEnemyDeathDialogueFinished += HandleDeathDialogueFinished;
    }

    private void Start()
    {
        if (!_isAttacking)
        {
            DisableAllHitboxes();
            // Beri jeda kecil saat baru pertama kali spawn sebelum bisa menyerang
            _nextAttackTime = Time.time + 0.4f;
        }
        FindPlayerTarget();
        CheckPlayerDashCollision();
    }

    private void OnEnable()
    {
        DisableAllHitboxes();
        _nextAttackTime = Time.time + 0.4f;
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan AI dan pergerakan musuh.
    /// Saat nonaktif, musuh diam di tempat (idle), berhenti bergerak, dan seluruh hitbox dinonaktifkan.
    /// </summary>
    public void SetAIActive(bool active)
    {
        enabled = active;

        if (!active)
        {
            if (_rb != null)
            {
                _rb.velocity = Vector2.zero;
            }

            DisableAllHitboxes();

            if (_animController != null)
            {
                _animController.PlayIdle();
            }

            _isParryStance = false;
            _isCounterAttacking = false;
            _isAttacking = false;
            _parryModeHitCount = 0;
            _footstepTimer = 0f;
            if (_parryActionCoroutine != null)
            {
                StopCoroutine(_parryActionCoroutine);
                _parryActionCoroutine = null;
            }
        }
        else
        {
            _nextAttackTime = Time.time + 0.4f;
        }
    }

    private void CheckPlayerDashCollision()
    {
        if (_playerTransform == null) return;
        PlayerController pc = _playerTransform.GetComponent<PlayerController>();
        if (pc != null && _mainCollider != null)
        {
            Collider2D pCol = _playerTransform.GetComponent<Collider2D>();
            if (pCol != null)
            {
                Physics2D.IgnoreCollision(pCol, _mainCollider, pc.IsDashing);
            }
        }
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
            _hitbox1Trigger.SetOwner(gameObject);
            _hitbox1Trigger.DisableHitbox();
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
            _hitbox2Trigger.SetOwner(gameObject);
            _hitbox2Trigger.DisableHitbox();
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

        UpdateParryTimers();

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

        // Tentukan arah posisi player relatif terhadap enemy
        float deltaX = _playerTransform.position.x - transform.position.x;
        float direction = deltaX >= 0f ? 1f : -1f;

        // Hadapkan musuh ke arah player (flip ketika player berada di belakang musuh),
        // kecuali saat musuh sedang dalam animasi ayunan serangan aktif atau sedang dalam pose parry
        if (!_isAttacking && !_isParryStance)
        {
            FaceDirection(direction);
        }

        if (_isTakingDamage || _isAttacking || _isParryStance) return;

        HandleAI(direction);
    }

    private void HandleAI(float direction)
    {
        // Periksa apakah garis raycast di depan musuh mengenai collider player
        bool playerHit = CheckPlayerRaycast(_facingDirection);

        if (playerHit)
        {
            _footstepTimer = 0f;
            // Player terdeteksi oleh raycast di depan musuh -> berhenti
            _rb.velocity = new Vector2(0f, _rb.velocity.y);

            // Musuh HANYA boleh menyerang jika cooldown jeda antar serangan sudah terpenuhi
            if (_canAttack && !_isAttacking && Time.time >= _nextAttackTime)
            {
                ExecuteAttack();
            }
            else if (!_isAttacking)
            {
                // Jika masih dalam masa jeda serangan, musuh diam dalam posisi Idle
                _animController?.PlayIdle();
            }
        }
        else
        {
            // Player di luar jangkauan raycast:
            // Berikan jeda (delay) setelah serangan selesai agar musuh tidak langsung berjalan mendekati player
            if (Time.time < _lastAttackFinishTime + _postAttackChaseDelay)
            {
                _footstepTimer = 0f;
                _rb.velocity = new Vector2(0f, _rb.velocity.y);
                _animController?.PlayIdle();
            }
            else
            {
                // Berjalan mendekati player setelah jeda selesai
                _rb.velocity = new Vector2(_facingDirection * _moveSpeed, _rb.velocity.y);
                _animController?.PlayWalking();

                _footstepTimer -= Time.deltaTime;
                if (_footstepTimer <= 0f)
                {
                    if (AudioManager.Instance != null)
                    {
                        AudioManager.Instance.PlayFootstepIblisSfx(_footstepIndex);
                    }
                    _footstepIndex = (_footstepIndex + 1) % 2;
                    _footstepTimer = Mathf.Max(0.05f, _footstepInterval);
                }
            }
        }
    }

    private bool CheckPlayerRaycast(float direction)
    {
        Vector2 facingDir = new Vector2(direction, 0f);
        Vector2 origin;
        float castDistance;

        if (_mainCollider != null)
        {
            Bounds b = _mainCollider.bounds;
            origin = (Vector2)b.center + _raycastOffset;
            castDistance = b.extents.x + _raycastDistance;
        }
        else
        {
            origin = (Vector2)transform.position + _raycastOffset;
            castDistance = 0.5f + _raycastDistance;
        }

        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, facingDir, castDistance, _targetLayer);
        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit2D hit = hits[i];
            if (hit.collider == null || hit.collider == _mainCollider) continue;
            if (hit.transform.root == transform.root) continue;

            if (hit.collider.CompareTag("Player") || hit.collider.GetComponentInParent<PlayerController>() != null)
            {
                _hasRaycastHitPlayer = true;
                return true;
            }
        }

        _hasRaycastHitPlayer = false;
        return false;
    }

    private void FaceDirection(float direction)
    {
        float targetDir = direction >= 0f ? 1f : -1f;

        // Membalikkan arah visual sprite dan hitbox jika arah target berubah (player berada di belakang musuh)
        if (_facingDirection != targetDir)
        {
            _facingDirection = targetDir;

            if (_useFlipX && _spriteRenderer != null)
            {
                // Default sprite menghadap kanan -> flipX true jika menghadap ke kiri
                _spriteRenderer.flipX = (_facingDirection < 0f);
            }
            else
            {
                Vector3 currentScale = transform.localScale;
                currentScale.x = Mathf.Abs(currentScale.x) * _facingDirection;
                transform.localScale = currentScale;
            }

            // Membalikkan offset hitbox agar area serangan musuh selalu tepat di depan arah hadapnya
            UpdateHitboxFacing(_facingDirection);
        }
    }

    private void UpdateHitboxFacing(float direction)
    {
        FlipSingleHitbox(_hitbox1, direction);
        FlipSingleHitbox(_hitbox2, direction);
    }

    private void FlipSingleHitbox(Collider2D col, float direction)
    {
        if (col == null) return;

        BoxCollider2D box = col as BoxCollider2D;
        if (box != null)
        {
            Vector2 offset = box.offset;
            offset.x = Mathf.Abs(offset.x) * direction;
            box.offset = offset;
        }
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

    /// <summary>
    /// Melakukan serangan kejutan (surprise attack) seketika saat musuh muncul.
    /// Menghadapkan musuh ke arah player dan langsung melancarkan animasi dan hitbox serangan tanpa menunggu raycast.
    /// Menerima callback onComplete yang dipanggil saat serangan selesai.
    /// </summary>
    public void ExecuteSurpriseAttack(bool isAttack2 = false, System.Action onComplete = null)
    {
        if (_isDead) return;

        _onSurpriseAttackComplete = onComplete;

        FindPlayerTarget();
        if (_playerTransform != null)
        {
            float deltaX = _playerTransform.position.x - transform.position.x;
            FaceDirection(deltaX >= 0f ? 1f : -1f);
        }

        if (_currentActionCoroutine != null)
        {
            StopCoroutine(_currentActionCoroutine);
            _currentActionCoroutine = null;
        }

        _attackCounter++;
        _currentActionCoroutine = StartCoroutine(AttackRoutine(isAttack2));
    }

    private IEnumerator AttackRoutine(bool isAttack2)
    {
        _isAttacking = true;
        _canAttack = false;
        _rb.velocity = new Vector2(0f, _rb.velocity.y);

        // Pastikan semua hitbox dalam kondisi mati sebelum ayunan serangan dimulai
        DisableAllHitboxes();

        float windup;
        float activeDuration;
        float recovery;

        if (isAttack2)
        {
            windup = _attack2Windup;
            activeDuration = _attack2ActiveDuration;
            recovery = _attack2Recovery;
            _animController?.PlayAttack2(true);
        }
        else
        {
            windup = _attack1Windup;
            activeDuration = _attack1ActiveDuration;
            recovery = _attack1Recovery;
            _animController?.PlayAttack1(true);
        }

        // 1. Fase Windup (ancang-ancang animasi): hitbox tetap nonaktif
        yield return new WaitForSeconds(windup);

        // Putar SFX serangan Iblis saat fase aktif ayunan dimulai
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayAttackIblisSfx(isAttack2);
        }

        // 2. Fase Aktif Ayunan: aktifkan hitbox tepat pada frame tebasan/cakar mengenai player
        if (isAttack2)
        {
            if (_hitbox2Trigger != null)
            {
                // Serangan 2 adalah Heavy Attack
                _hitbox2Trigger.EnableHitbox(_attack2Damage, gameObject, isHeavyAttack: true);
            }
        }
        else
        {
            if (_hitbox1Trigger != null)
            {
                // Serangan 1 adalah Normal Attack
                _hitbox1Trigger.EnableHitbox(_attack1Damage, gameObject, isHeavyAttack: false);
            }
        }

        yield return new WaitForSeconds(activeDuration);

        // 3. Ayunan selesai: matikan hitbox seketika agar tidak terus menerus aktif
        DisableAllHitboxes();

        // 4. Fase Recovery: biarkan animasi selesai sebelum kembali ke status berikutnya
        if (recovery > 0f)
        {
            yield return new WaitForSeconds(recovery);
        }

        _isAttacking = false;
        _lastAttackFinishTime = Time.time;

        // Berikan jeda (cooldown) yang pasti sebelum musuh bisa menyerang lagi
        _nextAttackTime = Time.time + _attackCooldown;
        _canAttack = true;

        if (_onSurpriseAttackComplete != null)
        {
            System.Action callback = _onSurpriseAttackComplete;
            _onSurpriseAttackComplete = null;
            callback.Invoke();
        }
    }

    public void TakeDamage(int damage)
    {
        // Default knockback ke arah berlawanan dari arah hadap musuh
        Vector2 defaultKnockbackDir = new Vector2(-_facingDirection, 0f);
        TakeDamage(damage, defaultKnockbackDir);
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection, bool isHeavyAttack)
    {
        TakeDamage(damage, knockbackDirection);
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection)
    {
        if (_isDead) return;

        // Selama iblis sedang melancarkan counter Attack 2 dari mode parry:
        // abaikan seluruh damage, knockback, stun, dan efek apa pun agar serangan ini pasti tereksekusi
        if (_isCounterAttacking)
        {
            return;
        }

        // 1. Jika Enemy Real sedang dalam StateEnemyParry:
        //    tangkis serangan player, dan jika diserang lebih dari 4 kali maka langsung balas dengan Attack 2
        if (_enemyType == EnemyType.EnemyReal && _isParryStateActive)
        {
            _parryModeHitCount++;
            if (_parryModeHitCount > _parryCounterAttackThreshold)
            {
                _parryModeHitCount = 0;
                ExecuteParryCounterAttack();
            }
            else
            {
                ExecuteParryBlock();
            }
            return;
        }

        // 2. Proses pengurangan darah normal jika tidak sedang menangkis
        _currentHealth -= damage;
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
            Die();
            return;
        }

        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        // 3. Catat hit beruntun untuk Enemy Real jika tidak sedang cooldown parry
        if (_enemyType == EnemyType.EnemyReal && !_isParryCooldownActive)
        {
            if (Time.time - _lastHitReceivedTime > _consecutiveHitWindow)
            {
                _consecutiveHitsReceived = 0;
            }

            _lastHitReceivedTime = Time.time;
            _consecutiveHitsReceived++;

            // Memicu StateEnemyParry setelah menerima 3x serangan berturut-turut
            if (_consecutiveHitsReceived >= _hitsToTriggerParry)
            {
                StartParryState();
            }
        }

        // Hentikan aksi attack jika sedang berlangsung saat terkena hit normal
        if (_currentActionCoroutine != null)
        {
            StopCoroutine(_currentActionCoroutine);
            _currentActionCoroutine = null;
        }

        if (_parryActionCoroutine != null)
        {
            StopCoroutine(_parryActionCoroutine);
            _parryActionCoroutine = null;
            _isParryStance = false;
        }

        DisableAllHitboxes();
        _isAttacking = false;

        if (_onSurpriseAttackComplete != null)
        {
            System.Action callback = _onSurpriseAttackComplete;
            _onSurpriseAttackComplete = null;
            callback.Invoke();
        }

        // Beri jeda tambahan setelah musuh terkena hit agar tidak langsung menyerang balik instan
        _nextAttackTime = Mathf.Max(_nextAttackTime, Time.time + _takeDamageDuration + 0.5f);

        _currentActionCoroutine = StartCoroutine(TakeDamageRoutine(knockbackDirection));
    }

    private IEnumerator TakeDamageRoutine(Vector2 knockbackDir)
    {
        _isTakingDamage = true;

        // Picu kilatan warna merah sesuai durasi hit flash yang diatur di Inspector
        TriggerHitFlash();

        _animController?.PlayTakeDamage();

        // Terapkan dorongan knockback mundur ke belakang
        float elapsed = 0f;
        while (elapsed < _knockbackDuration)
        {
            float speed = Mathf.Lerp(_knockbackForce, 0f, elapsed / _knockbackDuration);
            _rb.velocity = new Vector2(knockbackDir.x * speed, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        _rb.velocity = Vector2.zero;

        // Tunggu sisa durasi animasi jika masih ada
        float remainingTime = _takeDamageDuration - _knockbackDuration;
        if (remainingTime > 0f)
        {
            yield return new WaitForSeconds(remainingTime);
        }

        _isTakingDamage = false;
        _canAttack = true;
    }

    private void TriggerHitFlash()
    {
        if (_flashCoroutine != null)
        {
            StopCoroutine(_flashCoroutine);
        }
        _flashCoroutine = StartCoroutine(HitFlashRoutine());
    }

    private IEnumerator HitFlashRoutine()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _hitFlashColor;
        }

        yield return new WaitForSeconds(_hitFlashDuration);

        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _originalColor;
        }

        _flashCoroutine = null;
    }

    private void UpdateParryTimers()
    {
        if (_enemyType != EnemyType.EnemyReal) return;

        // 1. Reset hitungan serangan beruntun jika player tidak menyerang dalam jeda waktu tertentu
        if (_consecutiveHitsReceived > 0 && !_isParryStateActive && !_isParryCooldownActive)
        {
            if (Time.time - _lastHitReceivedTime > _consecutiveHitWindow)
            {
                _consecutiveHitsReceived = 0;
            }
        }

        // 2. Timer durasi StateEnemyParry (5 detik)
        if (_isParryStateActive)
        {
            _parryStateTimer -= Time.deltaTime;
            if (_parryStateTimer <= 0f && !_isCounterAttacking)
            {
                EndParryState();
            }
        }
        // 3. Timer cooldown parry (5 detik player bebas menyerang tanpa parry)
        else if (_isParryCooldownActive)
        {
            _parryCooldownTimer -= Time.deltaTime;
            if (_parryCooldownTimer <= 0f)
            {
                _isParryCooldownActive = false;
                _consecutiveHitsReceived = 0;
            }
        }
    }

    private void StartParryState()
    {
        _isParryStateActive = true;
        _parryStateTimer = _parryStateDuration;
        _consecutiveHitsReceived = 0;
        _parryModeHitCount = 0;
        _isCounterAttacking = false;
    }

    private void EndParryState()
    {
        _isParryStateActive = false;
        _isParryStance = false;
        _isCounterAttacking = false;
        _parryModeHitCount = 0;

        // Masuk ke fase cooldown parry selama 5 detik
        _isParryCooldownActive = true;
        _parryCooldownTimer = _parryCooldownDuration;
        _consecutiveHitsReceived = 0;

        if (_parryActionCoroutine != null)
        {
            StopCoroutine(_parryActionCoroutine);
            _parryActionCoroutine = null;
        }

        if (_animController != null && !_isAttacking && !_isTakingDamage)
        {
            _animController.PlayIdle();
        }
    }

    private void ExecuteParryCounterAttack()
    {
        _isTakingDamage = false;
        _isParryStance = false;
        _isCounterAttacking = true;

        if (_parryActionCoroutine != null)
        {
            StopCoroutine(_parryActionCoroutine);
            _parryActionCoroutine = null;
        }

        if (_currentActionCoroutine != null)
        {
            StopCoroutine(_currentActionCoroutine);
            _currentActionCoroutine = null;
        }

        DisableAllHitboxes();

        FindPlayerTarget();
        if (_playerTransform != null)
        {
            float deltaX = _playerTransform.position.x - transform.position.x;
            FaceDirection(deltaX >= 0f ? 1f : -1f);
        }

        _currentActionCoroutine = StartCoroutine(ParryCounterAttackRoutine());
    }

    private IEnumerator ParryCounterAttackRoutine()
    {
        _isAttacking = true;
        _canAttack = false;
        _rb.velocity = new Vector2(0f, _rb.velocity.y);

        DisableAllHitboxes();
        _animController?.PlayAttack2(true);

        // 1. Fase Windup Attack 2 (kebal knockback & efek apa pun karena _isCounterAttacking = true)
        yield return new WaitForSeconds(_attack2Windup);

        // Pastikan menghadap ke posisi player tepat sebelum ayunan mengenai target
        if (_playerTransform != null)
        {
            float deltaX = _playerTransform.position.x - transform.position.x;
            FaceDirection(deltaX >= 0f ? 1f : -1f);
        }

        // 2. Fase Aktif Ayunan Attack 2
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayAttackIblisSfx(isAttack2: true);
        }

        if (_hitbox2Trigger != null)
        {
            _hitbox2Trigger.EnableHitbox(_attack2Damage, gameObject, isHeavyAttack: true);
        }

        yield return new WaitForSeconds(_attack2ActiveDuration);

        // 3. Ayunan selesai (serangan hanya sekali saja)
        DisableAllHitboxes();

        // 4. Fase Recovery Attack 2
        if (_attack2Recovery > 0f)
        {
            yield return new WaitForSeconds(_attack2Recovery);
        }

        _isAttacking = false;
        _isCounterAttacking = false;
        _lastAttackFinishTime = Time.time;
        _nextAttackTime = Time.time + _attackCooldown;
        _canAttack = true;
        _currentActionCoroutine = null;

        // Jika waktu mode parry 5 detik habis saat ayunan berlangsung, akhiri mode parry sekarang
        if (_isParryStateActive && _parryStateTimer <= 0f)
        {
            EndParryState();
            yield break;
        }

        // Selama masih dalam mode bertahan/parry 5 detik: kembali ke pose parry jika player masih menyerang
        if (_isParryStateActive && _playerTransform != null)
        {
            PlayerController pc = _playerTransform.GetComponent<PlayerController>();
            if (pc != null && !pc.IsDead && pc.IsAttacking)
            {
                ExecuteParryBlock(playSfx: false);
            }
            else if (!_isTakingDamage)
            {
                _animController?.PlayIdle();
            }
        }
    }

    private void ExecuteParryBlock(bool playSfx = true)
    {
        _isTakingDamage = false;

        if (playSfx && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayParryIblisSfx();
        }

        // Hentikan attack atau take damage sebelumnya
        if (_currentActionCoroutine != null)
        {
            StopCoroutine(_currentActionCoroutine);
            _currentActionCoroutine = null;
        }

        DisableAllHitboxes();
        _isAttacking = false;

        // Hadapkan musuh ke arah player saat menangkis
        if (_playerTransform != null)
        {
            float deltaX = _playerTransform.position.x - transform.position.x;
            FaceDirection(deltaX >= 0f ? 1f : -1f);
        }

        if (_parryActionCoroutine != null)
        {
            StopCoroutine(_parryActionCoroutine);
        }
        _parryActionCoroutine = StartCoroutine(ParryHoldRoutine());
    }

    private IEnumerator ParryHoldRoutine()
    {
        _isParryStance = true;
        _rb.velocity = Vector2.zero;

        // Mainkan animasi parry dan tetap berada di frame terakhir
        _animController?.PlayParry(forceRestart: false);

        float elapsed = 0f;
        while (elapsed < _parryHoldDuration)
        {
            elapsed += Time.deltaTime;

            // Jika player masih dalam kondisi menyerang (attacking), perpanjang pose parry
            if (_playerTransform != null)
            {
                PlayerController pc = _playerTransform.GetComponent<PlayerController>();
                if (pc != null && pc.IsAttacking)
                {
                    elapsed = 0f;
                }
            }

            yield return null;
        }

        _isParryStance = false;
        _parryActionCoroutine = null;

        // Beri kesempatan musuh untuk segera menyerang balik jika player berhenti menyerang
        _nextAttackTime = Time.time + 0.2f;
        _canAttack = true;
    }

    private void Die()
    {
        _isDead = true;
        OnHealthChanged?.Invoke(0, _maxHealth);

        if (_flashCoroutine != null)
        {
            StopCoroutine(_flashCoroutine);
            _flashCoroutine = null;
        }

        if (_currentActionCoroutine != null)
        {
            StopCoroutine(_currentActionCoroutine);
            _currentActionCoroutine = null;
        }

        if (_parryActionCoroutine != null)
        {
            StopCoroutine(_parryActionCoroutine);
            _parryActionCoroutine = null;
        }
        _isParryStance = false;
        _isParryStateActive = false;
        _isCounterAttacking = false;
        _parryModeHitCount = 0;

        DisableAllHitboxes();

        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _originalColor;
        }

        _rb.velocity = Vector2.zero;

        // Nonaktifkan collider agar tidak menghalangi pergerakan player setelah mati
        if (_mainCollider != null)
        {
            _mainCollider.enabled = false;
        }

        _animController?.PlayDeath();
        StartCoroutine(DeathRoutine());

        OnDeath?.Invoke();

        if (_enemyType == EnemyType.EnemyKloning)
        {
            if (EnemyManager.Instance != null)
            {
                EnemyManager.Instance.NotifyKloningDied();
            }
            if (GameManager.Instance != null)
            {
                GameManager.Instance.NotifyKloningDied();
            }
        }

        // Hanya enemy kloning yang memicu dialog kematian Enemy Kloning Mati (Enemy Real tidak memicu dialog ini)
        if (_triggerDeathDialogue && _enemyType != EnemyType.EnemyReal)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartEnemyKloningMatiDialogue(_deathDialogueDelay);
            }
            else
            {
                StartCoroutine(FallbackDeathDialogueRoutine(_deathDialogueDelay));
            }
        }
        else if (_enemyType == EnemyType.EnemyReal)
        {
            // Player berhasil mengalahkan Enemy Real: matikan input player seketika & hentikan jalannya waktu
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnEnemyRealDefeated();
            }
            else
            {
                GameManager gm = FindObjectOfType<GameManager>();
                if (gm != null)
                {
                    gm.OnEnemyRealDefeated();
                }
            }
        }
    }

    private IEnumerator FallbackDeathDialogueRoutine(float delay)
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) player.enabled = false;

        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay);
        }

        Dialogue dialogue = FindObjectOfType<Dialogue>();
        if (dialogue != null)
        {
            dialogue.gameObject.SetActive(true);
            dialogue.StartDialogue(Dialogue.ScenarioType.EnemyKloningMati);
        }
    }

    private IEnumerator DeathRoutine()
    {
        // 1. Tunggu animasi death selesai diputar penuh
        float deathDuration = _deathAnimationDuration;
        if (_animController != null)
        {
            Animator anim = _animController.GetComponent<Animator>();
            if (anim != null && anim.runtimeAnimatorController != null)
            {
                foreach (AnimationClip clip in anim.runtimeAnimatorController.animationClips)
                {
                    if (clip.name.IndexOf("Death", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        deathDuration = Mathf.Max(deathDuration, clip.length);
                        break;
                    }
                }
            }
        }

        if (deathDuration > 0f)
        {
            yield return new WaitForSeconds(deathDuration);
        }

        // 2. Khusus Enemy Real: setelah animasi death selesai diputar, mulai urutan jeda lalu aktifkan Win Panel
        if (_enemyType == EnemyType.EnemyReal)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartWinSequence();
            }
            else
            {
                GameManager gm = FindObjectOfType<GameManager>();
                if (gm != null)
                {
                    gm.StartWinSequence();
                }
            }
            yield break;
        }

        // 3. Pastikan musuh TIDAK hilang sebelum dialog kematian selesai (hanya untuk enemy kloning yang memicu dialog)
        if (_triggerDeathDialogue && _enemyType != EnemyType.EnemyReal)
        {
            // Tunggu sampai dialog kematian benar-benar selesai dibaca
            while (!_hasDeathDialogueFinished)
            {
                yield return null;
            }

            // Tunggu 1 detik setelah dialog selesai sebelum musuh mulai menghilang
            if (_destroyAfterDialogueDelay > 0f)
            {
                yield return new WaitForSeconds(_destroyAfterDialogueDelay);
            }
        }
        else
        {
            // Jika musuh tanpa dialog kematian, gunakan jeda default
            if (_destroyAfterDeathDelay > 0f)
            {
                yield return new WaitForSeconds(_destroyAfterDeathDelay);
            }
        }

        // 3. Efek fade out halus sebelum destroy agar transisinya rapi
        if (_spriteRenderer != null)
        {
            float elapsed = 0f;
            float fadeDuration = 0.4f;
            Color startColor = _spriteRenderer.color;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(startColor.a, 0f, elapsed / fadeDuration);
                _spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                yield return null;
            }
        }

        Destroy(gameObject);
    }

    public void NotifyDeathDialogueFinished()
    {
        _hasDeathDialogueFinished = true;
    }

    private void HandleDeathDialogueFinished()
    {
        _hasDeathDialogueFinished = true;
    }

    private void OnDestroy()
    {
        GameManager.OnEnemyDeathDialogueFinished -= HandleDeathDialogueFinished;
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

        if (_flashCoroutine != null)
        {
            StopCoroutine(_flashCoroutine);
            _flashCoroutine = null;
        }

        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _originalColor;
        }
    }

    private void OnDrawGizmos()
    {
        if (!_showRaycastGizmo) return;

        float dir = _facingDirection;
        Vector2 startPos;
        if (_mainCollider != null)
        {
            Bounds b = _mainCollider.bounds;
            startPos = new Vector2(b.center.x + (dir * b.extents.x), b.center.y) + _raycastOffset;
        }
        else
        {
            startPos = (Vector2)transform.position + new Vector2(dir * 0.5f, 0f) + _raycastOffset;
        }

        Vector2 endPos = startPos + new Vector2(dir * _raycastDistance, 0f);

        Gizmos.color = _hasRaycastHitPlayer ? Color.red : Color.green;
        Gizmos.DrawLine(startPos, endPos);
        Gizmos.DrawWireSphere(endPos, 0.08f);
    }
}
