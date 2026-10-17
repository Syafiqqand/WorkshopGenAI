using UnityEngine;

public class TriggerDoor : MonoBehaviour
{
    public static TriggerDoor Instance { get; private set; }

    public enum DoorType
    {
        Gerbong1,
        Gerbong2Depan,
        Gerbong2Belakang,
        Gerbong3,
        GerbongAtas
    }

    [Header("Door Triggers")]
    [Tooltip("Trigger pintu di Gerbong 1 (memiliki BoxCollider2D IsTrigger).")]
    [SerializeField] private Collider2D _triggerGerbong1;

    [Tooltip("Trigger pintu di Gerbong 2 bagian depan (memiliki BoxCollider2D IsTrigger).")]
    [SerializeField] private Collider2D _triggerGerbong2Depan;

    [Tooltip("Trigger pintu di Gerbong 2 bagian belakang (memiliki BoxCollider2D IsTrigger).")]
    [SerializeField] private Collider2D _triggerGerbong2Belakang;

    [Tooltip("Trigger pintu di Gerbong 3 (memiliki BoxCollider2D IsTrigger).")]
    [SerializeField] private Collider2D _triggerGerbong3;

    [Header("Gerbong Atas (Roof) Triggers")]
    [Tooltip("Trigger untuk naik ke atas gerbong atau turun kembali ke dalam gerbong (IsTrigger aktif).")]
    [SerializeField] private Collider2D _triggerGerbongAtas;

    [Header("Arrow Prefabs")]
    [Tooltip("Prefab panah petunjuk arah kanan.")]
    [SerializeField] private GameObject _prefabPanahKanan;

    [Tooltip("Prefab panah petunjuk arah kiri.")]
    [SerializeField] private GameObject _prefabPanahKiri;

    [Tooltip("Prefab panah petunjuk ke atas (saat berada di bawah untuk naik ke atap gerbong).")]
    [SerializeField] private GameObject _prefabPanahAtas;

    [Tooltip("Prefab panah petunjuk ke bawah (saat berada di atap untuk turun kembali ke dalam gerbong).")]
    [SerializeField] private GameObject _prefabPanahBawah;

    [Tooltip("Jarak offset posisi panah relatif terhadap posisi trigger pintu.")]
    [SerializeField] private Vector3 _arrowOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Spawn Positions")]
    [Tooltip("Titik spawn player saat tiba di Gerbong 1.")]
    [SerializeField] private Transform _spawnPosGerbong1;

    [Tooltip("Titik spawn player saat tiba di Gerbong 2 bagian depan.")]
    [SerializeField] private Transform _spawnPosGerbong2Depan;

    [Tooltip("Titik spawn player saat tiba di Gerbong 2 bagian belakang.")]
    [SerializeField] private Transform _spawnPosGerbong2Belakang;

    [Tooltip("Titik spawn player saat tiba di Gerbong 3.")]
    [SerializeField] private Transform _spawnPosGerbong3;

    [Tooltip("Titik spawn player saat naik ke atas gerbong.")]
    [SerializeField] private Transform _spawnPosGerbongAtas;

    [Tooltip("Titik spawn player saat kembali turun ke dalam gerbong.")]
    [SerializeField] private Transform _spawnPosGerbongBawah;

    [Header("Interaction Settings")]
    [Tooltip("Tombol interaksi untuk berpindah gerbong atau naik/turun atap.")]
    [SerializeField] private KeyCode _interactKey = KeyCode.F;

    [Tooltip("Waktu jeda (cooldown) setelah teleportasi untuk mencegah teleportasi bolak-balik beruntun.")]
    [SerializeField] private float _teleportCooldown = 0.5f;

    private DoorType? _currentActiveDoor = null;
    private GameObject _playerObject = null;
    private GameObject _spawnedArrowInstance = null;
    private float _lastTeleportTime = -100f;
    private CameraController _cameraController;

    private bool _isPlayerOnRoof = false;
    private bool _isRoofUnlocked = false;

    public bool IsPlayerOnRoof => _isPlayerOnRoof;
    public bool IsRoofUnlocked => _isRoofUnlocked;
    public bool HasActiveDoor => _currentActiveDoor.HasValue;
    public Transform SpawnPosGerbong2Depan => _spawnPosGerbong2Depan;

    public void LockRoofAccess()
    {
        _isRoofUnlocked = false;
        _isPlayerOnRoof = false;
    }

    private void Awake()
    {
        Instance = this;

        _cameraController = FindObjectOfType<CameraController>();

        // Registrasikan listener trigger ke masing-masing collider pintu & tangga atas
        RegisterTriggerReceiver(_triggerGerbong1, DoorType.Gerbong1);
        RegisterTriggerReceiver(_triggerGerbong2Depan, DoorType.Gerbong2Depan);
        RegisterTriggerReceiver(_triggerGerbong2Belakang, DoorType.Gerbong2Belakang);
        RegisterTriggerReceiver(_triggerGerbong3, DoorType.Gerbong3);
        RegisterTriggerReceiver(_triggerGerbongAtas, DoorType.GerbongAtas);
    }

    /// <summary>
    /// Membuka akses untuk naik ke atas gerbong (dipanggil saat skenario duduk atau toilet selesai).
    /// </summary>
    public void UnlockRoofAccess()
    {
        _isRoofUnlocked = true;
    }

    /// <summary>
    /// Mengecek apakah akses ke atas gerbong sudah diizinkan (hanya setelah skenario duduk/toilet).
    /// </summary>
    public bool IsRoofAccessUnlocked()
    {
        if (_isRoofUnlocked) return true;

        if (TriggerInteract.Instance != null && TriggerInteract.Instance.HasChosenScenario)
        {
            _isRoofUnlocked = true;
            return true;
        }

        return false;
    }

    private void Update()
    {
        HandleDoorInteraction();
    }

    private void HandleDoorInteraction()
    {
        if (!_currentActiveDoor.HasValue || _playerObject == null) return;
        if (Time.time < _lastTeleportTime + _teleportCooldown) return;

        if (Input.GetKeyDown(_interactKey))
        {
            TeleportPlayer(_currentActiveDoor.Value);
        }
    }

    private void TeleportPlayer(DoorType door)
    {
        if (_playerObject == null) return;

        // Pastikan kita mendapatkan root player object (PlayerController)
        GameObject rootPlayer = _playerObject.GetComponentInParent<PlayerController>()?.gameObject ?? _playerObject.transform.root.gameObject;
        Transform destination = GetDestinationSpawnPoint(door);
        if (destination == null || rootPlayer == null) return;

        // Pindahkan posisi player dan sinkronkan dengan Physics2D
        Vector3 targetPos = destination.position;
        targetPos.z = rootPlayer.transform.position.z;

        Rigidbody2D rb = rootPlayer.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = targetPos;
            rb.velocity = Vector2.zero;
        }
        rootPlayer.transform.position = targetPos;
        Physics2D.SyncTransforms();

        // Jika ini adalah trigger gerbong atas, ubah status atap dan perbarui sprite kereta
        if (door == DoorType.GerbongAtas)
        {
            _isPlayerOnRoof = !_isPlayerOnRoof;

            if (TrainSpriteController.Instance != null)
            {
                if (_isPlayerOnRoof)
                {
                    TrainSpriteController.Instance.ApplyRoofSprites();
                }
                else
                {
                    TrainSpriteController.Instance.ApplySleepingSprites();
                }
            }

            // Beritahu EnemyManager dan TriggerInteract tentang perubahan status atap
            if (EnemyManager.Instance != null)
            {
                EnemyManager.Instance.SetRoofState(_isPlayerOnRoof);
            }

            if (TriggerInteract.Instance != null)
            {
                TriggerInteract.Instance.SetRoofState(_isPlayerOnRoof);
            }
        }

        // Snap kamera langsung ke posisi baru di gerbong tujuan
        if (_cameraController != null)
        {
            _cameraController.SnapToTarget();
        }

        _lastTeleportTime = Time.time;

        // Hapus panah petunjuk pintu sebelumnya
        DestroyArrowInstance();
        _currentActiveDoor = null;
        _playerObject = null;
    }

    /// <summary>
    /// Menentukan titik spawn tujuan berdasarkan pintu yang dimasuki.
    /// - Gerbong 1 -> Spawn di Gerbong 2 Depan
    /// - Gerbong 2 Depan -> Spawn di Gerbong 1
    /// - Gerbong 2 Belakang -> Spawn di Gerbong 3
    /// - Gerbong 3 -> Spawn di Gerbong 2 Belakang
    /// - Gerbong Atas -> Naik ke SpawnPosGerbongAtas jika di dalam, atau turun ke SpawnPosGerbongBawah jika di atap
    /// </summary>
    private Transform GetDestinationSpawnPoint(DoorType door)
    {
        switch (door)
        {
            case DoorType.Gerbong1:
                return _spawnPosGerbong2Depan;

            case DoorType.Gerbong2Depan:
                return _spawnPosGerbong1;

            case DoorType.Gerbong2Belakang:
                return _spawnPosGerbong3;

            case DoorType.Gerbong3:
                return _spawnPosGerbong2Belakang;

            case DoorType.GerbongAtas:
                return _isPlayerOnRoof ? _spawnPosGerbongBawah : _spawnPosGerbongAtas;

            default:
                return null;
        }
    }

    /// <summary>
    /// Menentukan prefab panah yang sesuai untuk tiap pintu:
    /// - Gerbong 1: Panah Kiri
    /// - Gerbong 2 Depan: Panah Kanan
    /// - Gerbong 2 Belakang: Panah Kiri
    /// - Gerbong 3: Panah Kanan
    /// - Gerbong Atas: Panah Atas (jika di dalam) atau Panah Bawah (jika di atap)
    /// </summary>
    private GameObject GetArrowPrefab(DoorType door)
    {
        switch (door)
        {
            case DoorType.Gerbong1:
                return _prefabPanahKiri;

            case DoorType.Gerbong2Depan:
                return _prefabPanahKanan;

            case DoorType.Gerbong2Belakang:
                return _prefabPanahKiri;

            case DoorType.Gerbong3:
                return _prefabPanahKanan;

            case DoorType.GerbongAtas:
                return _isPlayerOnRoof ? _prefabPanahBawah : _prefabPanahAtas;

            default:
                return null;
        }
    }

    private Collider2D GetDoorCollider(DoorType door)
    {
        switch (door)
        {
            case DoorType.Gerbong1:
                return _triggerGerbong1;

            case DoorType.Gerbong2Depan:
                return _triggerGerbong2Depan;

            case DoorType.Gerbong2Belakang:
                return _triggerGerbong2Belakang;

            case DoorType.Gerbong3:
                return _triggerGerbong3;

            case DoorType.GerbongAtas:
                return _triggerGerbongAtas;

            default:
                return null;
        }
    }

    public void OnPlayerEnterDoor(DoorType door, GameObject player)
    {
        if (Time.time < _lastTeleportTime + _teleportCooldown) return;

        // Catatan: trigger gerbong atas tidak akan muncul sebelum skenario duduk/toilet dilakukan
        if (door == DoorType.GerbongAtas && !IsRoofAccessUnlocked())
        {
            return;
        }

        _currentActiveDoor = door;
        _playerObject = player != null ? (player.GetComponentInParent<PlayerController>()?.gameObject ?? player.transform.root.gameObject) : null;

        SpawnArrowForDoor(door);
    }

    public void OnPlayerExitDoor(DoorType door)
    {
        if (_currentActiveDoor.HasValue && _currentActiveDoor.Value == door)
        {
            _currentActiveDoor = null;
            _playerObject = null;
            DestroyArrowInstance();
        }
    }

    private void SpawnArrowForDoor(DoorType door)
    {
        DestroyArrowInstance();

        GameObject arrowPrefab = GetArrowPrefab(door);
        Collider2D doorCol = GetDoorCollider(door);

        if (arrowPrefab == null || doorCol == null) return;

        Vector3 spawnPos = doorCol.bounds.center + _arrowOffset;
        // Hanya atur posisi, rotasi tetap menggunakan rotasi asli dari masing-masing prefab panah
        _spawnedArrowInstance = Instantiate(arrowPrefab, spawnPos, arrowPrefab.transform.rotation);
    }

    private void DestroyArrowInstance()
    {
        if (_spawnedArrowInstance != null)
        {
            Destroy(_spawnedArrowInstance);
            _spawnedArrowInstance = null;
        }
    }

    private void RegisterTriggerReceiver(Collider2D triggerCol, DoorType type)
    {
        if (triggerCol == null) return;

        triggerCol.isTrigger = true;

        DoorTriggerReceiver receiver = triggerCol.GetComponent<DoorTriggerReceiver>();
        if (receiver == null)
        {
            receiver = triggerCol.gameObject.AddComponent<DoorTriggerReceiver>();
        }
        receiver.Initialize(this, type);
    }

    private void OnDestroy()
    {
        DestroyArrowInstance();
    }
}

/// <summary>
/// Komponen penerima event trigger pada masing-masing pintu gerbong.
/// </summary>
public class DoorTriggerReceiver : MonoBehaviour
{
    private TriggerDoor _manager;
    private TriggerDoor.DoorType _doorType;

    public void Initialize(TriggerDoor manager, TriggerDoor.DoorType type)
    {
        _manager = manager;
        _doorType = type;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsPlayer(collision))
        {
            GameObject rootPlayer = collision.GetComponentInParent<PlayerController>()?.gameObject ?? collision.transform.root.gameObject;
            _manager?.OnPlayerEnterDoor(_doorType, rootPlayer);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (IsPlayer(collision) && _manager != null && !_manager.HasActiveDoor)
        {
            GameObject rootPlayer = collision.GetComponentInParent<PlayerController>()?.gameObject ?? collision.transform.root.gameObject;
            _manager.OnPlayerEnterDoor(_doorType, rootPlayer);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (IsPlayer(collision))
        {
            _manager?.OnPlayerExitDoor(_doorType);
        }
    }

    private bool IsPlayer(Collider2D collision)
    {
        return collision.CompareTag("Player") || collision.GetComponentInParent<PlayerController>() != null;
    }
}
