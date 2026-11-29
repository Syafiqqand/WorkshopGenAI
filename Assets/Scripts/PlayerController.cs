using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerController : MonoBehaviour, IDamageable
{
    [Header("Dependencies")]
    [Tooltip("Referensi ke GameInput. Jika kosong, akan otomatis mencari di objek ini atau scene.")]
    [SerializeField] private GameInput _gameInput;

    [Header("Health")]
    [Tooltip("Jumlah Health Points maksimum player.")]
    [SerializeField] private int _maxHealth = 100;
    private int _currentHealth;
    private bool _isDead = false;
    private bool _isTakingDamage = false;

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

    [Header("Attack / Slash Combo")]
    [Tooltip("Durasi tiap animasi tebasan slash dalam detik.")]
    [SerializeField] private float _attackDuration = 0.35f;

    [Tooltip("Batas toleransi jeda waktu (detik) setelah tebasan selesai sebelum combo di-reset kembali ke tebasan pertama.")]
    [SerializeField] private float _comboResetTime = 0.5f;

    [Tooltip("Waktu jeda cooldown setelah kombo ke-3 (finisher) selesai sebelum bisa menyerang lagi.")]
    [SerializeField] private float _finisherCooldown = 0.2f;

    [Header("Hitboxes")]
    [Tooltip("Collider trigger untuk serangan Slash 1 (Hitbox 1).")]
    [SerializeField] private Collider2D _hitbox1;

    [Tooltip("Collider trigger untuk serangan Slash 2 (Hitbox 2).")]
    [SerializeField] private Collider2D _hitbox2;

    [Tooltip("Collider trigger untuk serangan Slash 3 (Hitbox 3).")]
    [SerializeField] private Collider2D _hitbox3;

    [Header("Damage Settings")]
    [Tooltip("Nilai damage untuk serangan Slash 1.")]
    [SerializeField] private int _slash1Damage = 15;

    [Tooltip("Nilai damage untuk serangan Slash 2.")]
    [SerializeField] private int _slash2Damage = 15;

    [Tooltip("Nilai damage untuk serangan Slash 3.")]
    [SerializeField] private int _slash3Damage = 25;

    [Header("Take Damage & Knockback Settings")]
    [Tooltip("Durasi jeda / stun saat player terkena serangan musuh (detik).")]
    [SerializeField] private float _takeDamageDuration = 0.25f;

    [Tooltip("Kekuatan dorongan mundur (knockback) saat terkena serangan.")]
    [SerializeField] private float _knockbackForce = 4.0f;

    [Tooltip("Durasi dorongan mundur (knockback) saat terkena hit.")]
    [SerializeField] private float _knockbackDuration = 0.15f;

    [Tooltip("Warna kilatan saat player terkena serangan.")]
    [SerializeField] private Color _hitFlashColor = Color.red;

    [Tooltip("Durasi kilatan warna merah saat player terkena serangan (detik).")]
    [SerializeField] private float _hitFlashDuration = 0.12f;

    [Header("Parry Settings")]
    [Tooltip("Rasio damage yang diterima saat berhasil melakukan parry terhadap serangan berat (Attack 2). Default 0.25 (25%).")]
    [SerializeField] private float _parryHeavyDamageRatio = 0.25f;

    [Header("Visual & Animation")]
    [Tooltip("Gunakan flipX pada SpriteRenderer saat menghadap kiri/kanan.")]
    [SerializeField] private bool _useFlipX = true;

    [Tooltip("Komponen pengendali animasi player. Jika kosong, akan otomatis dicari pada GameObject ini.")]
    [SerializeField] private PlayerAnimationController _animationController;

    [Header("Audio Settings")]
    [Tooltip("Jeda waktu antar langkah kaki saat Ren berjalan (detik).")]
    [SerializeField] private float _footstepInterval = 0.35f;

    private Rigidbody2D _rb;
    private Collider2D _collider;
    private SpriteRenderer _spriteRenderer;
    private Color _originalColor = Color.white;
    private HitboxDamageTrigger _hitbox1Trigger;
    private HitboxDamageTrigger _hitbox2Trigger;
    private HitboxDamageTrigger _hitbox3Trigger;

    private bool _isDashing;
    private bool _canDash = true;
    private bool _isAttacking;
    private bool _canAttack = true;
    private bool _isParrying = false;
    private float _facingDirection = 1f; // 1 = kanan, -1 = kiri (default menghadap kanan)

    // Variabel state untuk kombo slash
    private int _comboIndex = 0;
    private bool _comboQueued = false;
    private float _lastAttackFinishTime = -100f;
    private Coroutine _attackCoroutine;
    private Coroutine _takeDamageCoroutine;
    private Coroutine _parryKnockbackCoroutine;
    private Coroutine _flashCoroutine;
    private float _footstepTimer = 0f;
    private int _footstepIndex = 0;

    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;
    public bool IsDead => _isDead;
    public bool IsDashing => _isDashing;
    public bool IsAttacking => _isAttacking;
    public bool IsParrying => _isParrying;

    /// <summary>
    /// Event yang dipanggil saat HP player berubah (currentHealth, maxHealth).
    /// </summary>
    public event System.Action<int, int> OnHealthChanged;

    /// <summary>
    /// Mengembalikan HP player ke kondisi maksimal dan mereset status mati.
    /// </summary>
    public void ResetHealth()
    {
        _isDead = false;
        _isTakingDamage = false;
        _isAttacking = false;
        _isDashing = false;
        _isParrying = false;
        _currentHealth = _maxHealth;

        if (_animationController != null)
        {
            _animationController.ResetDeathState();
            _animationController.PlayIdle();
        }

        if (_gameInput != null)
        {
            _gameInput.IsInputActive = true;
        }
        else if (GameInput.Instance != null)
        {
            GameInput.Instance.IsInputActive = true;
        }

        SetIgnoreEnemyCollision(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.HidePlayerDeathGameOver();
        }
        else if (GameOverPlayerMatiUI.Instance != null)
        {
            GameOverPlayerMatiUI.Instance.HideGameOver();
        }

        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }
    public int ComboIndex => _comboIndex;
    public float FacingDirection => _facingDirection;
    public float TakeDamageDuration
    {
        get => _takeDamageDuration;
        set => _takeDamageDuration = value;
    }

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
        _currentHealth = _maxHealth;
        _rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (_spriteRenderer != null)
        {
            _originalColor = _spriteRenderer.color;
        }

        if (_rb != null)
        {
            _rb.gravityScale = 0f;
            _rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        if (_animationController == null)
        {
            _animationController = GetComponent<PlayerAnimationController>();
        }

        SetupHitboxes();
        ResolveGameInput();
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

        if (_hitbox3 == null)
        {
            Transform t3 = transform.Find("Hitbox 3");
            if (t3 != null) _hitbox3 = t3.GetComponent<Collider2D>();
        }

        _hitbox1Trigger = SetupSingleHitbox(_hitbox1);
        _hitbox2Trigger = SetupSingleHitbox(_hitbox2);
        _hitbox3Trigger = SetupSingleHitbox(_hitbox3);
    }

    private HitboxDamageTrigger SetupSingleHitbox(Collider2D col)
    {
        if (col == null) return null;

        col.isTrigger = true;
        col.enabled = false;

        HitboxDamageTrigger trigger = col.GetComponent<HitboxDamageTrigger>();
        if (trigger == null)
        {
            trigger = col.gameObject.AddComponent<HitboxDamageTrigger>();
        }
        trigger.SetOwner(gameObject);
        return trigger;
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
        DisableAllHitboxes();
        SetIgnoreEnemyCollision(false);

        if (_flashCoroutine != null)
        {
            StopCoroutine(_flashCoroutine);
            _flashCoroutine = null;
        }

        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _originalColor;
        }

        if (_animationController != null)
        {
            _animationController.PlayIdle();
        }
        _footstepTimer = 0f;
    }

    private void Update()
    {
        if (_isDead) return;

        // Cek jika HP habis melalui cara apa pun
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Die();
            return;
        }

        // Baca input parry (tombol Shift)
        bool parryInput = _gameInput != null ? _gameInput.IsParryHeld : (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        if (parryInput && !_isDashing && !_isTakingDamage)
        {
            if (_isAttacking)
            {
                if (_attackCoroutine != null) StopCoroutine(_attackCoroutine);
                DisableAllHitboxes();
                _isAttacking = false;
                _comboQueued = false;
                _comboIndex = 0;
                _canAttack = true;
            }
            _isParrying = true;
        }
        else
        {
            _isParrying = false;
        }

        // Reset kombo kembali ke tebasan pertama jika pemain tidak menekan tombol lagi dalam kurun waktu jeda
        if (!_isAttacking && _comboIndex > 0 && Time.time - _lastAttackFinishTime > _comboResetTime)
        {
            _comboIndex = 0;
        }

        HandleVisualFlip();
        HandleAnimation();
        HandleFootstepAudio();
    }

    private void FixedUpdate()
    {
        if (_isDead || _isTakingDamage) return;

        if (_isParrying && _parryKnockbackCoroutine == null)
        {
            _rb.velocity = new Vector2(0f, _rb.velocity.y);
            return;
        }

        HandleHorizontalMovement();
    }

    private void OnAttack()
    {
        if (_isDead || _isTakingDamage || !_canAttack || _isDashing || _isParrying) return;

        int maxCombo = _animationController != null ? _animationController.SlashComboCount : 3;

        // Jika player sedang menebas dan mengklik lagi, buffer/queue serangan kombo berikutnya
        if (_isAttacking)
        {
            if (_comboIndex < maxCombo - 1)
            {
                _comboQueued = true;
            }
            return;
        }

        // Jika waktu jeda dari tebasan sebelumnya sudah melebihi batas waktu combo, reset ke serangan 1
        if (Time.time - _lastAttackFinishTime > _comboResetTime)
        {
            _comboIndex = 0;
        }

        if (_attackCoroutine != null)
        {
            StopCoroutine(_attackCoroutine);
        }
        _attackCoroutine = StartCoroutine(AttackComboRoutine());
    }

    private IEnumerator AttackComboRoutine()
    {
        _isAttacking = true;
        _comboQueued = false;

        int maxCombo = _animationController != null ? _animationController.SlashComboCount : 3;

        // Mainkan animasi slash sesuai urutan combo saat ini (0 = Slash 1, 1 = Slash 2, 2 = Slash 3)
        if (_animationController != null)
        {
            _animationController.PlaySlash(_comboIndex, forceRestart: true);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySlashSfx(_comboIndex);
        }

        // Aktifkan hitbox yang sesuai dengan nomor combo saat ini
        EnableHitboxForCombo(_comboIndex);

        yield return new WaitForSeconds(_attackDuration);

        // Matikan hitbox setelah tebasan selesai
        DisableAllHitboxes();

        _lastAttackFinishTime = Time.time;
        _isAttacking = false;

        // Jika baru saja menyelesaikan kombo terakhir (finisher)
        if (_comboIndex >= maxCombo - 1)
        {
            _comboIndex = 0;
            _comboQueued = false;

            if (_finisherCooldown > 0f)
            {
                _canAttack = false;
                yield return new WaitForSeconds(_finisherCooldown);
                _canAttack = true;
            }
        }
        else
        {
            _comboIndex++;

            // Jika pemain sempat mengklik lagi saat animasi sedang berjalan (input queuing)
            if (_comboQueued)
            {
                _comboQueued = false;
                _attackCoroutine = StartCoroutine(AttackComboRoutine());
            }
        }
    }

    private void EnableHitboxForCombo(int comboIndex)
    {
        DisableAllHitboxes();

        switch (comboIndex)
        {
            case 0:
                _hitbox1Trigger?.EnableHitbox(_slash1Damage, gameObject);
                break;
            case 1:
                _hitbox2Trigger?.EnableHitbox(_slash2Damage, gameObject);
                break;
            case 2:
                _hitbox3Trigger?.EnableHitbox(_slash3Damage, gameObject);
                break;
        }
    }

    private void DisableAllHitboxes()
    {
        if (_hitbox1Trigger != null) _hitbox1Trigger.DisableHitbox();
        if (_hitbox2Trigger != null) _hitbox2Trigger.DisableHitbox();
        if (_hitbox3Trigger != null) _hitbox3Trigger.DisableHitbox();

        if (_hitbox1 != null) _hitbox1.enabled = false;
        if (_hitbox2 != null) _hitbox2.enabled = false;
        if (_hitbox3 != null) _hitbox3.enabled = false;
    }

    public void TakeDamage(int damage)
    {
        // Default knockback ke belakang berlawanan arah hadap player saat ini
        Vector2 defaultKnockbackDir = new Vector2(-_facingDirection, 0f);
        TakeDamage(damage, defaultKnockbackDir, false);
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection)
    {
        TakeDamage(damage, knockbackDirection, false);
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection, bool isHeavyAttack)
    {
        if (_isDead) return;

        // 1. Logika Parry: jika player sedang menahan tombol Shift
        if (_isParrying)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayParryRenSfx();
            }

            if (isHeavyAttack)
            {
                // Serangan berat (Attack 2): Player tetap terkena 25% damage
                int reducedDamage = Mathf.RoundToInt(damage * _parryHeavyDamageRatio);
                if (reducedDamage < 1 && damage > 0) reducedDamage = 1;

                _currentHealth -= reducedDamage;
                if (_currentHealth <= 0)
                {
                    _currentHealth = 0;
                    _isDead = true;
                    OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
                    Die();
                    return;
                }
                OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
            }
            // Serangan biasa (Attack 1): 0 damage.
            // Baik Attack 1 maupun Attack 2 yang di-parry:
            // - Tetap terkena efek dorongan mundur (knockback)
            // - TANPA perubahan warna sprite merah
            // - TANPA animasi take damage (tetap stay di pose animasi parry selama menahan shift)
            if (_parryKnockbackCoroutine != null)
            {
                StopCoroutine(_parryKnockbackCoroutine);
            }
            _parryKnockbackCoroutine = StartCoroutine(ParryKnockbackRoutine(knockbackDirection));
            return;
        }

        // 2. Jika tidak sedang parry: jalankan TakeDamage standar
        _currentHealth -= damage;
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            _isDead = true;
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
            Die();
            return;
        }
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        // Hentikan serangan saat terkena hit
        if (_attackCoroutine != null)
        {
            StopCoroutine(_attackCoroutine);
        }
        DisableAllHitboxes();
        _isAttacking = false;
        _comboQueued = false;

        if (_takeDamageCoroutine != null)
        {
            StopCoroutine(_takeDamageCoroutine);
        }
        _takeDamageCoroutine = StartCoroutine(TakeDamageRoutine(knockbackDirection));
    }

    private IEnumerator ParryKnockbackRoutine(Vector2 knockbackDir)
    {
        float elapsed = 0f;
        while (elapsed < _knockbackDuration)
        {
            float speed = Mathf.Lerp(_knockbackForce, 0f, elapsed / _knockbackDuration);
            _rb.velocity = new Vector2(knockbackDir.x * speed, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        _rb.velocity = Vector2.zero;
        _parryKnockbackCoroutine = null;
    }

    private IEnumerator TakeDamageRoutine(Vector2 knockbackDir)
    {
        _isTakingDamage = true;

        // Picu kilatan warna merah sesuai durasi hit flash yang diatur di Inspector
        TriggerHitFlash();

        _animationController?.PlayTakeDamage();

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

    private void Die()
    {
        _isDead = true;
        OnHealthChanged?.Invoke(0, _maxHealth);

        // Matikan seluruh input player
        if (_gameInput != null)
        {
            _gameInput.IsInputActive = false;
        }
        if (GameInput.Instance != null)
        {
            GameInput.Instance.IsInputActive = false;
        }

        // Hentikan coroutine aksi dan hitflash
        if (_attackCoroutine != null)
        {
            StopCoroutine(_attackCoroutine);
            _attackCoroutine = null;
        }

        if (_takeDamageCoroutine != null)
        {
            StopCoroutine(_takeDamageCoroutine);
            _takeDamageCoroutine = null;
        }

        if (_flashCoroutine != null)
        {
            StopCoroutine(_flashCoroutine);
            _flashCoroutine = null;
        }

        if (_parryKnockbackCoroutine != null)
        {
            StopCoroutine(_parryKnockbackCoroutine);
            _parryKnockbackCoroutine = null;
        }

        _isParrying = false;
        _isAttacking = false;
        _isDashing = false;
        _isTakingDamage = false;

        DisableAllHitboxes();
        SetIgnoreEnemyCollision(true);

        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _originalColor;
        }

        if (_rb != null)
        {
            _rb.velocity = Vector2.zero;
        }

        // Mainkan animasi Death
        if (_animationController != null)
        {
            _animationController.PlayDeath();
        }

        // Kecilkan volume BGM battle saat player mati
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetPlayerDeathBgmVolume(true);
        }

        // Mulai urutan death sequence
        StartCoroutine(PlayerDeathSequenceRoutine());
    }

    [ContextMenu("Test Kill Player")]
    public void TestKillPlayer()
    {
        TakeDamage(_currentHealth > 0 ? _currentHealth : 100);
    }

    private IEnumerator PlayerDeathSequenceRoutine()
    {
        float deathDuration = 0.75f;
        if (_animationController != null)
        {
            deathDuration = _animationController.GetDeathAnimationDuration();
        }

        // Tunggu animasi Death selesai dimainkan
        yield return new WaitForSeconds(deathDuration);

        // Pastikan posisi dan kecepatan tetap diam di frame terakhir
        if (_rb != null)
        {
            _rb.velocity = Vector2.zero;
        }

        // 1. Munculkan panel GameOver via GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ShowPlayerDeathGameOver();
        }

        // 2. Failsafe langsung untuk memastikan panel GameOver(Player Mati) aktif di scene
        EnsurePlayerDeathGameOverActive();
    }

    private void EnsurePlayerDeathGameOverActive()
    {
        GameObject goPanel = null;

        // Cari melalui semua Canvas (termasuk objek inaktif)
        Canvas[] canvases = FindObjectsOfType<Canvas>(true);
        for (int i = 0; i < canvases.Length; i++)
        {
            Transform[] children = canvases[i].GetComponentsInChildren<Transform>(true);
            for (int j = 0; j < children.Length; j++)
            {
                if (children[j] != null)
                {
                    string cleanName = children[j].name.Replace(" ", "");
                    if (cleanName.Equals("GameOver(PlayerMati)", System.StringComparison.OrdinalIgnoreCase))
                    {
                        goPanel = children[j].gameObject;
                        break;
                    }
                }
            }
            if (goPanel != null) break;
        }

        // Fallback pencarian di seluruh scene
        if (goPanel == null)
        {
            Transform[] all = Resources.FindObjectsOfTypeAll<Transform>();
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] != null && all[i].gameObject.scene.isLoaded)
                {
                    string cleanName = all[i].name.Replace(" ", "");
                    if (cleanName.Equals("GameOver(PlayerMati)", System.StringComparison.OrdinalIgnoreCase))
                    {
                        goPanel = all[i].gameObject;
                        break;
                    }
                }
            }
        }

        if (goPanel != null)
        {
            goPanel.SetActive(true);
            goPanel.transform.SetAsLastSibling();

            GameOverPlayerMatiUI ui = goPanel.GetComponent<GameOverPlayerMatiUI>();
            if (ui == null)
            {
                ui = goPanel.AddComponent<GameOverPlayerMatiUI>();
            }
            ui.ShowGameOver();
        }
    }

    private void OnDash()
    {
        if (_isDead || _isTakingDamage || !_canDash || _isDashing) return;

        // Jika sedang menyerang, batalkan attack agar dash diprioritaskan
        if (_isAttacking)
        {
            if (_attackCoroutine != null)
            {
                StopCoroutine(_attackCoroutine);
            }
            DisableAllHitboxes();
            _isAttacking = false;
            _comboQueued = false;
            _comboIndex = 0;
            _canAttack = true;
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

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDashRenSfx();
        }

        // Abaikan tabrakan fisik dengan enemy agar player bisa tembus saat dash
        SetIgnoreEnemyCollision(true);

        float originalGravity = _rb.gravityScale;
        _rb.gravityScale = 0f;
        _rb.velocity = new Vector2(direction * _dashSpeed, 0f);

        yield return new WaitForSeconds(_dashDuration);

        _rb.gravityScale = originalGravity;
        _rb.velocity = new Vector2(0f, _rb.velocity.y);
        _isDashing = false;

        // Pulihkan tabrakan fisik kembali setelah dash selesai
        StartCoroutine(RestoreEnemyCollisionRoutine());

        yield return new WaitForSeconds(_dashCooldown);
        _canDash = true;
    }

    private IEnumerator RestoreEnemyCollisionRoutine()
    {
        // Tunggu sesaat jika player masih bertumpukan (overlapping) dengan musuh saat dash berakhir
        if (_collider != null)
        {
            EnemyController[] enemies = FindObjectsOfType<EnemyController>();
            float timeout = 0.3f;
            float elapsed = 0f;

            while (elapsed < timeout)
            {
                bool anyOverlap = false;
                for (int i = 0; i < enemies.Length; i++)
                {
                    if (enemies[i] == null) continue;
                    Collider2D enemyCol = enemies[i].GetComponent<Collider2D>();
                    if (enemyCol != null && enemyCol.enabled && _collider.IsTouching(enemyCol))
                    {
                        anyOverlap = true;
                        break;
                    }
                }

                if (!anyOverlap) break;

                elapsed += Time.deltaTime;
                yield return null;
            }
        }

        SetIgnoreEnemyCollision(false);
    }

    /// <summary>
    /// Mengatur apakah tabrakan fisik antara player dan seluruh musuh diabaikan (tembus) atau aktif (benturan).
    /// </summary>
    public void SetIgnoreEnemyCollision(bool ignore)
    {
        if (_collider == null)
        {
            _collider = GetComponent<Collider2D>();
        }
        if (_collider == null) return;

        EnemyController[] enemies = FindObjectsOfType<EnemyController>();
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] == null) continue;
            Collider2D enemyCollider = enemies[i].GetComponent<Collider2D>();
            if (enemyCollider != null && enemyCollider.enabled)
            {
                Physics2D.IgnoreCollision(_collider, enemyCollider, ignore);
            }
        }
    }

    private void HandleHorizontalMovement()
    {
        if (_isDashing || _isAttacking || _isParrying) return;

        float inputX = _gameInput != null ? _gameInput.MovementX : 0f;
        _rb.velocity = new Vector2(inputX * _moveSpeed, 0f);
    }

    private void HandleVisualFlip()
    {
        if (_gameInput == null || _spriteRenderer == null) return;

        float inputX = _gameInput.MovementX;

        // Bergerak ke kanan (tombol D) -> Hadap normal ke kanan
        if (inputX > 0.01f)
        {
            if (_facingDirection != 1f)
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
                UpdateHitboxFacing(_facingDirection);
            }
        }
        // Bergerak ke kiri (tombol A) -> Mirror sprite agar menghadap ke kiri
        else if (inputX < -0.01f)
        {
            if (_facingDirection != -1f)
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
                UpdateHitboxFacing(_facingDirection);
            }
        }
    }

    private void UpdateHitboxFacing(float direction)
    {
        FlipSingleHitbox(_hitbox1, direction);
        FlipSingleHitbox(_hitbox2, direction);
        FlipSingleHitbox(_hitbox3, direction);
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

    private void HandleAnimation()
    {
        if (_animationController == null || _gameInput == null || _isTakingDamage) return;

        // 1. Dash memiliki prioritas animasi tertinggi
        if (_isDashing)
        {
            _animationController.PlayDash();
        }
        // 2. Parry saat tombol Shift ditahan
        else if (_isParrying)
        {
            _animationController.PlayParry();
        }
        // 3. Slash/Attack saat sedang menyerang
        else if (_isAttacking)
        {
            _animationController.PlaySlash(_comboIndex);
        }
        // 4. Walking saat bergerak horizontal
        else if (Mathf.Abs(_gameInput.MovementX) > 0.01f)
        {
            _animationController.PlayWalking();
        }
        // 5. Idle saat diam
        else
        {
            _animationController.PlayIdle();
        }
    }

    private void HandleFootstepAudio()
    {
        bool isWalking = !_isDead && !_isTakingDamage && !_isDashing && !_isParrying && !_isAttacking
            && _gameInput != null && Mathf.Abs(_gameInput.MovementX) > 0.01f;

        if (!isWalking)
        {
            _footstepTimer = 0f;
            return;
        }

        _footstepTimer -= Time.deltaTime;
        if (_footstepTimer <= 0f)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayFootstepRenSfx(_footstepIndex);
            }
            _footstepIndex = (_footstepIndex + 1) % 2;
            _footstepTimer = Mathf.Max(0.05f, _footstepInterval);
        }
    }
}
