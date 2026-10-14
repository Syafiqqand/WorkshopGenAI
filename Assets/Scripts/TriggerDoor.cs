using UnityEngine;

public class TriggerDoor : MonoBehaviour
{
    public enum DoorType
    {
        Gerbong1,
        Gerbong2Depan,
        Gerbong2Belakang,
        Gerbong3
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

    [Header("Arrow Prefabs")]
    [Tooltip("Prefab panah petunjuk arah kanan.")]
    [SerializeField] private GameObject _prefabPanahKanan;

    [Tooltip("Prefab panah petunjuk arah kiri.")]
    [SerializeField] private GameObject _prefabPanahKiri;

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

    [Header("Interaction Settings")]
    [Tooltip("Tombol interaksi untuk berpindah gerbong.")]
    [SerializeField] private KeyCode _interactKey = KeyCode.F;

    [Tooltip("Waktu jeda (cooldown) setelah teleportasi untuk mencegah teleportasi bolak-balik beruntun.")]
    [SerializeField] private float _teleportCooldown = 0.5f;

    private DoorType? _currentActiveDoor = null;
    private GameObject _playerObject = null;
    private GameObject _spawnedArrowInstance = null;
    private float _lastTeleportTime = -100f;
    private CameraController _cameraController;

    private void Awake()
    {
        _cameraController = FindObjectOfType<CameraController>();

        // Registrasikan listener trigger ke masing-masing collider pintu
        RegisterTriggerReceiver(_triggerGerbong1, DoorType.Gerbong1);
        RegisterTriggerReceiver(_triggerGerbong2Depan, DoorType.Gerbong2Depan);
        RegisterTriggerReceiver(_triggerGerbong2Belakang, DoorType.Gerbong2Belakang);
        RegisterTriggerReceiver(_triggerGerbong3, DoorType.Gerbong3);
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
        Transform destination = GetDestinationSpawnPoint(door);
        if (destination == null || _playerObject == null) return;

        // Pindahkan posisi player
        _playerObject.transform.position = destination.position;

        // Reset velocity agar player tidak meluncur setelah teleportasi
        Rigidbody2D rb = _playerObject.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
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
    }

    /// <summary>
    /// Menentukan titik spawn tujuan berdasarkan pintu yang dimasuki.
    /// - Gerbong 1 -> Spawn di Gerbong 2 Depan
    /// - Gerbong 2 Depan -> Spawn di Gerbong 1
    /// - Gerbong 2 Belakang -> Spawn di Gerbong 3
    /// - Gerbong 3 -> Spawn di Gerbong 2 Belakang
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

            default:
                return null;
        }
    }

    public void OnPlayerEnterDoor(DoorType door, GameObject player)
    {
        if (Time.time < _lastTeleportTime + _teleportCooldown) return;

        _currentActiveDoor = door;
        _playerObject = player;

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
        _spawnedArrowInstance = Instantiate(arrowPrefab, spawnPos, Quaternion.identity);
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
            _manager?.OnPlayerEnterDoor(_doorType, collision.gameObject);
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
        return collision.CompareTag("Player") || collision.GetComponent<PlayerController>() != null;
    }
}
