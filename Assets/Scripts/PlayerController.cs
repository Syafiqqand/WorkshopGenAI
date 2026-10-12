using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Dependencies")]
    [Tooltip("Referensi ke GameInput. Jika kosong, akan otomatis mencari di objek ini atau scene.")]
    [SerializeField] private GameInput _gameInput;

    [Header("Movement")]
    [Tooltip("Kecepatan gerak horizontal player.")]
    [SerializeField] private float _moveSpeed = 5f;

    [Header("Dash")]
    [Tooltip("Kecepatan melesat saat dash.")]
    [SerializeField] private float _dashSpeed = 12f;

    [Tooltip("Durasi melesat dash dalam detik.")]
    [SerializeField] private float _dashDuration = 0.2f;

    [Tooltip("Waktu jeda (cooldown) sebelum player bisa dash kembali.")]
    [SerializeField] private float _dashCooldown = 0.8f;

    [Header("Attack / Slash")]
    [Tooltip("Durasi animasi serangan slash dalam detik.")]
    [SerializeField] private float _attackDuration = 0.35f;

    [Tooltip("Waktu jeda (cooldown) sebelum serangan berikutnya.")]
    [SerializeField] private float _attackCooldown = 0.4f;

    [Header("Visual & Animation")]
    [Tooltip("Gunakan flipX pada SpriteRenderer saat menghadap kiri/kanan.")]
    [SerializeField] private bool _useFlipX = true;

    [Tooltip("Komponen pengendali animasi player. Jika kosong, akan otomatis dicari pada GameObject ini.")]
    [SerializeField] private PlayerAnimationController _animationController;

    private Rigidbody2D _rb;
    private Collider2D _collider;
    private SpriteRenderer _spriteRenderer;
    private bool _isDashing;
    private bool _canDash = true;
    private bool _isAttacking;
    private bool _canAttack = true;
    private float _facingDirection = 1f; // 1 = kanan, -1 = kiri (default menghadap kanan)

    public bool IsDashing => _isDashing;
    public bool IsAttacking => _isAttacking;

    private void Reset()
    {
        _rb = GetComponent<Rigidbody2D>();
        if (_rb != null)
        {
            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        _collider = GetComponent<Collider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _gameInput = GetComponent<GameInput>();
        _animationController = GetComponent<PlayerAnimationController>();
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (_rb != null)
        {
            _rb.freezeRotation = true;
        }

        if (_animationController == null)
        {
            _animationController = GetComponent<PlayerAnimationController>();
        }

        ResolveGameInput();
    }

    private void ResolveGameInput()
    {
        if (_gameInput == null)
        {
            _gameInput = GetComponent<GameInput>();
            if (_gameInput == null && GameInput.Instance != null)
            {
                _gameInput = GameInput.Instance;
            }
            else if (_gameInput == null)
            {
                _gameInput = FindObjectOfType<GameInput>();
            }
        }
    }

    private void OnEnable()
    {
        ResolveGameInput();
        if (_gameInput != null)
        {
            _gameInput.OnDashTriggered += OnDash;
            _gameInput.OnAttackTriggered += OnAttack;
        }
    }

    private void OnDisable()
    {
        if (_gameInput != null)
        {
            _gameInput.OnDashTriggered -= OnDash;
            _gameInput.OnAttackTriggered -= OnAttack;
        }
    }

    private void Update()
    {
        HandleVisualFlip();
        HandleAnimation();
    }

    private void FixedUpdate()
    {
        HandleHorizontalMovement();
    }

    private void OnAttack()
    {
        if (!_canAttack || _isAttacking || _isDashing) return;

        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        _canAttack = false;
        _isAttacking = true;

        if (_animationController != null)
        {
            _animationController.PlaySlash(forceRestart: true);
        }

        yield return new WaitForSeconds(_attackDuration);

        _isAttacking = false;

        float remainingCooldown = _attackCooldown - _attackDuration;
        if (remainingCooldown > 0f)
        {
            yield return new WaitForSeconds(remainingCooldown);
        }

        _canAttack = true;
    }

    private void OnDash()
    {
        if (!_canDash || _isDashing) return;

        // Jika sedang menyerang, batalkan attack agar dash diprioritaskan
        if (_isAttacking)
        {
            _isAttacking = false;
        }

        // Tentukan arah dash: jika sedang input arah, ikuti input. Jika diam, ikuti arah hadap terakhir.
        float dashDir = _facingDirection;
        if (_gameInput != null && Mathf.Abs(_gameInput.MovementX) > 0.01f)
        {
            dashDir = Mathf.Sign(_gameInput.MovementX);
        }

        StartCoroutine(DashRoutine(dashDir));
    }

    private IEnumerator DashRoutine(float direction)
    {
        _canDash = false;
        _isDashing = true;

        float originalGravity = _rb.gravityScale;
        _rb.gravityScale = 0f;
        _rb.velocity = new Vector2(direction * _dashSpeed, 0f);

        yield return new WaitForSeconds(_dashDuration);

        _rb.gravityScale = originalGravity;
        _rb.velocity = new Vector2(0f, _rb.velocity.y);
        _isDashing = false;

        yield return new WaitForSeconds(_dashCooldown);
        _canDash = true;
    }

    private void HandleHorizontalMovement()
    {
        if (_isDashing) return;

        float inputX = _gameInput != null ? _gameInput.MovementX : 0f;
        _rb.velocity = new Vector2(inputX * _moveSpeed, _rb.velocity.y);
    }

    private void HandleVisualFlip()
    {
        if (_gameInput == null || _spriteRenderer == null) return;

        float inputX = _gameInput.MovementX;

        // Bergerak ke kanan (tombol D) -> Hadap normal ke kanan
        if (inputX > 0.01f)
        {
            _facingDirection = 1f;
            if (_useFlipX)
            {
                _spriteRenderer.flipX = false;
            }
            else
            {
                Vector3 scale = transform.localScale;
                scale.x = Mathf.Abs(scale.x);
                transform.localScale = scale;
            }
        }
        // Bergerak ke kiri (tombol A) -> Mirror sprite agar menghadap ke kiri
        else if (inputX < -0.01f)
        {
            _facingDirection = -1f;
            if (_useFlipX)
            {
                _spriteRenderer.flipX = true;
            }
            else
            {
                Vector3 scale = transform.localScale;
                scale.x = -Mathf.Abs(scale.x);
                transform.localScale = scale;
            }
        }
    }

    private void HandleAnimation()
    {
        if (_animationController == null || _gameInput == null) return;

        // 1. Dash memiliki prioritas animasi tertinggi
        if (_isDashing)
        {
            _animationController.PlayDash();
        }
        // 2. Slash/Attack saat sedang menyerang
        else if (_isAttacking)
        {
            _animationController.PlaySlash();
        }
        // 3. Walking saat bergerak horizontal
        else if (Mathf.Abs(_gameInput.MovementX) > 0.01f)
        {
            _animationController.PlayWalking();
        }
        // 4. Idle saat diam
        else
        {
            _animationController.PlayIdle();
        }
    }
}
