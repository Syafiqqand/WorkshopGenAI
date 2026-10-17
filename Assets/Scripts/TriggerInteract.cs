using UnityEngine;

public class TriggerInteract : MonoBehaviour
{
    public enum InteractType
    {
        Duduk,
        Toilet,
        EnemyKloning1,
        EnemyKloning2,
        EnemyRealDialogue,
        EnemyRealSpawn
    }

    [Header("Skenario Duduk")]
    [Tooltip("Collider2D trigger kursi / area duduk (pastikan IsTrigger aktif).")]
    [SerializeField] private Collider2D _triggerDudukCollider;

    [Tooltip("Prefab ikon interaksi untuk kursi (misalnya prefab tombol 'E').")]
    [SerializeField] private GameObject _interactIconDudukPrefab;

    [Header("Skenario Toilet")]
    [Tooltip("Collider2D trigger toilet / area bersembunyi (pastikan IsTrigger aktif).")]
    [SerializeField] private Collider2D _triggerToiletCollider;

    [Tooltip("Prefab ikon interaksi untuk toilet (misalnya prefab tombol 'E').")]
    [SerializeField] private GameObject _interactIconToiletPrefab;

    [Header("Enemy Kloningan 1")]
    [Tooltip("Collider2D trigger Enemy Kloning 1 (pastikan IsTrigger aktif).")]
    [SerializeField] private Collider2D _triggerEnemyKloning1Collider;

    [Tooltip("Prefab ikon interaksi untuk Enemy Kloning 1 (misalnya prefab tombol 'E'). Jika kosong, otomatis fallback ke ikon Duduk/Toilet.")]
    [SerializeField] private GameObject _interactIconEnemyKloningPrefab;

    [Header("Enemy Kloningan 2")]
    [Tooltip("Collider2D trigger untuk mendeteksi player mendekati Enemy Kloning 2 di atap gerbong (pastikan IsTrigger aktif).")]
    [SerializeField] private Collider2D _triggerEnemyKloning2Collider;

    [Header("Enemy Real")]
    [Tooltip("Collider2D trigger 1: Memunculkan dialog player tanpa background saat disentuh (hanya aktif jika 1 kloningan sudah mati).")]
    [SerializeField] private Collider2D _triggerEnemyRealDialogueCollider;

    [Tooltip("Collider2D trigger 2: Memunculkan Enemy Real secara langsung di spawn pos saat disentuh (hanya aktif jika 1 kloningan sudah mati).")]
    [SerializeField] private Collider2D _triggerEnemyRealSpawnCollider;

    [Tooltip("Titik / posisi spawn untuk Enemy Real saat Trigger 2 disentuh (opsional jika sudah di-assign di EnemyManager).")]
    [SerializeField] private Transform _spawnPosEnemyReal;

    [Header("Settings")]
    [Tooltip("Jarak offset posisi ikon interaksi relatif terhadap posisi trigger.")]
    [SerializeField] private Vector3 _iconOffset = new Vector3(0f, 1.2f, 0f);

    public static TriggerInteract Instance { get; private set; }

    [Tooltip("Tombol keyboard untuk melakukan interaksi.")]
    [SerializeField] private KeyCode _interactKey = KeyCode.E;

    private GameObject _spawnedIconInstance;
    private InteractType? _activeInteractType = null;
    private bool _hasChosenScenario = false;
    private bool _hasInteractedEnemyKloning1 = false;
    private bool _hasInteractedEnemyKloning2 = false;
    private bool _hasTriggeredEnemyRealDialogue = false;
    private bool _hasTriggeredEnemyRealSpawn = false;

    public bool HasChosenScenario => _hasChosenScenario;
    public bool HasInteractedEnemyKloning1 => _hasInteractedEnemyKloning1;
    public bool HasInteractedEnemyKloning2 => _hasInteractedEnemyKloning2;
    public bool HasTriggeredEnemyRealDialogue => _hasTriggeredEnemyRealDialogue;
    public bool HasTriggeredEnemyRealSpawn => _hasTriggeredEnemyRealSpawn;
    public Collider2D TriggerEnemyKloning2Collider => _triggerEnemyKloning2Collider;
    public Collider2D TriggerEnemyRealDialogueCollider => _triggerEnemyRealDialogueCollider;
    public Collider2D TriggerEnemyRealSpawnCollider => _triggerEnemyRealSpawnCollider;
    public Transform SpawnPosEnemyReal => _spawnPosEnemyReal;

    public bool HasAnyKloningDied()
    {
        if (EnemyManager.Instance != null && EnemyManager.Instance.HasAnyKloningDied)
        {
            return true;
        }
        if (GameManager.Instance != null && GameManager.Instance.HasAnyKloningDied)
        {
            return true;
        }
        return false;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        RegisterTrigger(_triggerDudukCollider, InteractType.Duduk);
        RegisterTrigger(_triggerToiletCollider, InteractType.Toilet);
        RegisterTrigger(_triggerEnemyKloning1Collider, InteractType.EnemyKloning1);
        RegisterTrigger(_triggerEnemyKloning2Collider, InteractType.EnemyKloning2);
        RegisterTrigger(_triggerEnemyRealDialogueCollider, InteractType.EnemyRealDialogue);
        RegisterTrigger(_triggerEnemyRealSpawnCollider, InteractType.EnemyRealSpawn);
    }

    /// <summary>
    /// Menonaktifkan trigger skenario duduk dan toilet agar tidak bisa dipicu lagi dalam 1 loop.
    /// </summary>
    public void DisableAllTriggers()
    {
        _hasChosenScenario = true;
        _activeInteractType = null;
        DestroyIcon();

        if (_triggerDudukCollider != null) _triggerDudukCollider.enabled = false;
        if (_triggerToiletCollider != null) _triggerToiletCollider.enabled = false;
    }

    /// <summary>
    /// Mengaktifkan kembali trigger jika game memasuki loop baru.
    /// </summary>
    public void ResetTriggers()
    {
        _hasChosenScenario = false;
        _hasInteractedEnemyKloning1 = false;
        _hasInteractedEnemyKloning2 = false;
        _hasTriggeredEnemyRealDialogue = false;
        _hasTriggeredEnemyRealSpawn = false;
        _activeInteractType = null;
        DestroyIcon();

        if (_triggerDudukCollider != null) _triggerDudukCollider.enabled = true;
        if (_triggerToiletCollider != null) _triggerToiletCollider.enabled = true;
        if (_triggerEnemyKloning1Collider != null) _triggerEnemyKloning1Collider.enabled = true;
        if (_triggerEnemyKloning2Collider != null) _triggerEnemyKloning2Collider.enabled = IsPlayerOnRoof();
        if (_triggerEnemyRealDialogueCollider != null) _triggerEnemyRealDialogueCollider.enabled = HasAnyKloningDied() && !_hasTriggeredEnemyRealDialogue && !IsPlayerOnRoof();
        if (_triggerEnemyRealSpawnCollider != null) _triggerEnemyRealSpawnCollider.enabled = HasAnyKloningDied() && !_hasTriggeredEnemyRealSpawn && !IsPlayerOnRoof();
    }

    private void RegisterTrigger(Collider2D col, InteractType type)
    {
        if (col == null) return;

        col.isTrigger = true;
        InteractTriggerReceiver receiver = col.GetComponent<InteractTriggerReceiver>();
        if (receiver == null)
        {
            receiver = col.gameObject.AddComponent<InteractTriggerReceiver>();
        }
        receiver.Initialize(this, type);
    }

    private void OnEnable()
    {
        if (GameInput.Instance != null)
        {
            GameInput.Instance.OnInteractTriggered += HandleInteract;
        }
    }

    private void OnDisable()
    {
        if (GameInput.Instance != null)
        {
            GameInput.Instance.OnInteractTriggered -= HandleInteract;
        }
        DestroyIcon();
    }

    private void Update()
    {
        bool onRoof = IsPlayerOnRoof();

        // Pastikan collider trigger enemy kloning 1 dinonaktifkan saat berada di gerbong atas
        if (_triggerEnemyKloning1Collider != null)
        {
            bool shouldTriggerBeEnabled = _hasChosenScenario && !_hasInteractedEnemyKloning1 && !onRoof;
            if (_triggerEnemyKloning1Collider.enabled != shouldTriggerBeEnabled)
            {
                _triggerEnemyKloning1Collider.enabled = shouldTriggerBeEnabled;
            }
        }

        // Trigger Enemy Kloning 2 hanya aktif saat player berada di atap gerbong dan belum pernah berdialog
        if (_triggerEnemyKloning2Collider != null)
        {
            bool shouldTrigger2BeEnabled = !_hasInteractedEnemyKloning2 && onRoof;
            if (_triggerEnemyKloning2Collider.enabled != shouldTrigger2BeEnabled)
            {
                _triggerEnemyKloning2Collider.enabled = shouldTrigger2BeEnabled;
            }
        }

        bool kloningDied = HasAnyKloningDied();

        // Trigger Enemy Real Dialogue hanya aktif jika salah satu kloningan sudah mati, belum pernah terpicu, dan player TIDAK di atap gerbong
        if (_triggerEnemyRealDialogueCollider != null)
        {
            bool shouldDialogueBeEnabled = kloningDied && !_hasTriggeredEnemyRealDialogue && !onRoof;
            if (_triggerEnemyRealDialogueCollider.enabled != shouldDialogueBeEnabled)
            {
                _triggerEnemyRealDialogueCollider.enabled = shouldDialogueBeEnabled;
            }
        }

        // Trigger Enemy Real Spawn hanya aktif jika salah satu kloningan sudah mati, belum pernah terpicu, dan player TIDAK di atap gerbong
        if (_triggerEnemyRealSpawnCollider != null)
        {
            bool shouldSpawnBeEnabled = kloningDied && !_hasTriggeredEnemyRealSpawn && !onRoof;
            if (_triggerEnemyRealSpawnCollider.enabled != shouldSpawnBeEnabled)
            {
                _triggerEnemyRealSpawnCollider.enabled = shouldSpawnBeEnabled;
            }
        }

        // Jika sedang di atap dan icon EnemyKloning1 sedang aktif, segera bersihkan
        if (onRoof && _activeInteractType == InteractType.EnemyKloning1)
        {
            _activeInteractType = null;
            DestroyIcon();
        }

        // Fallback input langsung jika player berada di dalam salah satu area trigger
        if (_activeInteractType.HasValue && Input.GetKeyDown(_interactKey))
        {
            HandleInteract();
        }
    }

    /// <summary>
    /// Mengatur status trigger saat player berpindah antara atap dan dalam gerbong.
    /// </summary>
    public void SetRoofState(bool onRoof)
    {
        if (onRoof)
        {
            if (_activeInteractType == InteractType.EnemyKloning1)
            {
                _activeInteractType = null;
                DestroyIcon();
            }

            if (_triggerEnemyKloning1Collider != null)
            {
                _triggerEnemyKloning1Collider.enabled = false;
            }

            if (_triggerEnemyKloning2Collider != null && !_hasInteractedEnemyKloning2)
            {
                _triggerEnemyKloning2Collider.enabled = true;
            }

            // Nonaktifkan trigger enemy real jika player berada di gerbong atas (atap)
            if (_triggerEnemyRealDialogueCollider != null)
            {
                _triggerEnemyRealDialogueCollider.enabled = false;
            }
            if (_triggerEnemyRealSpawnCollider != null)
            {
                _triggerEnemyRealSpawnCollider.enabled = false;
            }
        }
        else
        {
            if (_hasChosenScenario && !_hasInteractedEnemyKloning1 && _triggerEnemyKloning1Collider != null)
            {
                _triggerEnemyKloning1Collider.enabled = true;
            }

            if (_triggerEnemyKloning2Collider != null)
            {
                _triggerEnemyKloning2Collider.enabled = false;
            }

            bool kloningDied = HasAnyKloningDied();
            if (_triggerEnemyRealDialogueCollider != null && kloningDied && !_hasTriggeredEnemyRealDialogue)
            {
                _triggerEnemyRealDialogueCollider.enabled = true;
            }
            if (_triggerEnemyRealSpawnCollider != null && kloningDied && !_hasTriggeredEnemyRealSpawn)
            {
                _triggerEnemyRealSpawnCollider.enabled = true;
            }
        }
    }

    private bool IsPlayerOnRoof()
    {
        return (TriggerDoor.Instance != null && TriggerDoor.Instance.IsPlayerOnRoof)
            || (TrainSpriteController.Instance != null && TrainSpriteController.Instance.IsOnRoof);
    }

    public void OnPlayerEnterTrigger(InteractType type, Collider2D col)
    {
        if (type == InteractType.Duduk || type == InteractType.Toilet)
        {
            if (_hasChosenScenario) return;
        }
        else if (type == InteractType.EnemyKloning1)
        {
            // Enemy kloning 1 hanya aktif setelah penumpang tidur, belum pernah diinteract, DAN TIDAK sedang di gerbong atas
            if (!_hasChosenScenario || _hasInteractedEnemyKloning1 || IsPlayerOnRoof()) return;
        }
        else if (type == InteractType.EnemyKloning2)
        {
            // Enemy kloning 2 langsung memicu dialog saat disentuh / didekati (tanpa perlu tekan tombol)
            if (_hasInteractedEnemyKloning2 || !IsPlayerOnRoof()) return;

            _hasInteractedEnemyKloning2 = true;
            if (_triggerEnemyKloning2Collider != null)
            {
                _triggerEnemyKloning2Collider.enabled = false;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartEnemyKloning2Dialogue();
            }
            return;
        }
        else if (type == InteractType.EnemyRealDialogue)
        {
            // Trigger 1: Memunculkan dialog player tanpa background saat disentuh (tanpa tombol E, tidak boleh di atap gerbong)
            if (!HasAnyKloningDied() || _hasTriggeredEnemyRealDialogue || IsPlayerOnRoof()) return;

            _hasTriggeredEnemyRealDialogue = true;
            if (_triggerEnemyRealDialogueCollider != null)
            {
                _triggerEnemyRealDialogueCollider.enabled = false;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartEnemyRealDialogue();
            }
            return;
        }
        else if (type == InteractType.EnemyRealSpawn)
        {
            // Trigger 2: Memunculkan Enemy Real secara langsung di spawn pos saat disentuh + surprise attack (tanpa tombol E, tidak boleh di atap gerbong)
            if (!HasAnyKloningDied() || _hasTriggeredEnemyRealSpawn || IsPlayerOnRoof()) return;

            _hasTriggeredEnemyRealSpawn = true;
            if (_triggerEnemyRealSpawnCollider != null)
            {
                _triggerEnemyRealSpawnCollider.enabled = false;
            }

            if (EnemyManager.Instance != null)
            {
                Transform targetSpawn = _spawnPosEnemyReal != null ? _spawnPosEnemyReal : EnemyManager.Instance.SpawnPosEnemyReal;
                EnemyManager.Instance.SpawnEnemyReal(surpriseAttack: true, spawnPosOverride: targetSpawn);
            }
            return;
        }

        _activeInteractType = type;
        SpawnIcon(type, col);
    }

    public void OnPlayerExitTrigger(InteractType type)
    {
        if (_activeInteractType.HasValue && _activeInteractType.Value == type)
        {
            _activeInteractType = null;
            DestroyIcon();
        }
    }

    private void HandleInteract()
    {
        if (!_activeInteractType.HasValue) return;

        InteractType currentType = _activeInteractType.Value;

        if (currentType == InteractType.Duduk || currentType == InteractType.Toilet)
        {
            if (_hasChosenScenario) return;

            // Kunci dan nonaktifkan kedua trigger duduk/toilet
            DisableAllTriggers();

            // Panggil GameManager sesuai jenis skenario yang dipicu
            if (GameManager.Instance != null)
            {
                if (currentType == InteractType.Duduk)
                {
                    GameManager.Instance.StartSittingScenario();
                }
                else if (currentType == InteractType.Toilet)
                {
                    GameManager.Instance.StartToiletScenario();
                }
            }
        }
        else if (currentType == InteractType.EnemyKloning1)
        {
            if (!_hasChosenScenario || _hasInteractedEnemyKloning1 || IsPlayerOnRoof()) return;

            _hasInteractedEnemyKloning1 = true;
            _activeInteractType = null;
            DestroyIcon();

            if (_triggerEnemyKloning1Collider != null)
            {
                _triggerEnemyKloning1Collider.enabled = false;
            }

            // Langsung munculkan dialog Enemy Kloningan 1 tanpa transisi
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartEnemyKloningDialogue();
            }
        }
    }

    private void SpawnIcon(InteractType type, Collider2D col)
    {
        DestroyIcon();

        GameObject prefab = null;
        if (type == InteractType.Duduk)
        {
            prefab = _interactIconDudukPrefab;
        }
        else if (type == InteractType.Toilet)
        {
            prefab = _interactIconToiletPrefab;
        }
        else if (type == InteractType.EnemyKloning1)
        {
            prefab = _interactIconEnemyKloningPrefab != null
                ? _interactIconEnemyKloningPrefab
                : (_interactIconDudukPrefab != null ? _interactIconDudukPrefab : _interactIconToiletPrefab);
        }

        if (prefab == null) return;

        Vector3 spawnPos = col != null
            ? col.bounds.center + _iconOffset
            : transform.position + _iconOffset;

        _spawnedIconInstance = Instantiate(prefab, spawnPos, prefab.transform.rotation);
    }

    private void DestroyIcon()
    {
        if (_spawnedIconInstance != null)
        {
            Destroy(_spawnedIconInstance);
            _spawnedIconInstance = null;
        }
    }

    private void OnDestroy()
    {
        DestroyIcon();
    }
}

/// <summary>
/// Komponen pendeteksi player masuk / keluar area trigger interaksi.
/// </summary>
public class InteractTriggerReceiver : MonoBehaviour
{
    private TriggerInteract _manager;
    private TriggerInteract.InteractType _type;
    private Collider2D _collider;

    public void Initialize(TriggerInteract manager, TriggerInteract.InteractType type)
    {
        _manager = manager;
        _type = type;
        _collider = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsPlayer(collision))
        {
            _manager?.OnPlayerEnterTrigger(_type, _collider);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if ((_type == TriggerInteract.InteractType.EnemyKloning2 ||
             _type == TriggerInteract.InteractType.EnemyRealDialogue ||
             _type == TriggerInteract.InteractType.EnemyRealSpawn) && IsPlayer(collision))
        {
            _manager?.OnPlayerEnterTrigger(_type, _collider);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (IsPlayer(collision))
        {
            _manager?.OnPlayerExitTrigger(_type);
        }
    }

    private bool IsPlayer(Collider2D collision)
    {
        return collision.CompareTag("Player") || collision.GetComponent<PlayerController>() != null;
    }
}
