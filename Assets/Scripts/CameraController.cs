using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target Settings")]
    [Tooltip("Target yang akan diikuti kamera (biasanya Player).")]
    [SerializeField] private Transform _target;

    [Header("Follow Settings")]
    [Tooltip("Jarak offset kamera terhadap target. Pastikan nilai Z tetap negatif (misal -10) untuk kamera 2D.")]
    [SerializeField] private Vector3 _offset = new Vector3(0f, 1f, -10f);

    [Tooltip("Waktu redaman (smooth) kamera mencapai target. Makin kecil nilainya, makin responsif.")]
    [Range(0.01f, 1f)]
    [SerializeField] private float _smoothTime = 0.25f;

    [Header("Gerbong Boundaries (SpriteRenderer)")]
    [Tooltip("SpriteRenderer dari Gerbong 1.")]
    [SerializeField] private SpriteRenderer _gerbong1;

    [Tooltip("SpriteRenderer dari Gerbong 2.")]
    [SerializeField] private SpriteRenderer _gerbong2;

    [Tooltip("SpriteRenderer dari Gerbong 3.")]
    [SerializeField] private SpriteRenderer _gerbong3;

    [Header("Gerbong Atas Boundaries (SpriteRenderer)")]
    [Tooltip("SpriteRenderer dari Gerbong 1 Bagian Atas.")]
    [SerializeField] private SpriteRenderer _gerbong1Atas;

    [Tooltip("SpriteRenderer dari Gerbong 2 Bagian Atas.")]
    [SerializeField] private SpriteRenderer _gerbong2Atas;

    [Tooltip("SpriteRenderer dari Gerbong 3 Bagian Atas.")]
    [SerializeField] private SpriteRenderer _gerbong3Atas;

    [Tooltip("Jika dicentang, batas dihitung dari tepi layar kamera sehingga kamera tidak akan melihat keluar dari area gerbong.")]
    [SerializeField] private bool _clampCameraViewport = true;

    [Tooltip("Aktifkan jika batas vertikal (Y) kamera juga ingin dibatasi sesuai tinggi sprite gerbong.")]
    [SerializeField] private bool _clampVertical = false;

    [Header("Manual Boundary / Clamp (Fallback)")]
    [Tooltip("Aktifkan jika ingin membatasi gerak kamera secara manual jika field gerbong tidak diisi.")]
    [SerializeField] private bool _enableBounds = false;
    [SerializeField] private Vector2 _minBounds = new Vector2(-100f, -100f);
    [SerializeField] private Vector2 _maxBounds = new Vector2(100f, 100f);

    private Camera _cam;
    private Vector3 _currentVelocity = Vector3.zero;

    private void Awake()
    {
        _cam = GetComponent<Camera>();
        if (_cam == null)
        {
            _cam = Camera.main;
        }

        FindTargetIfNeeded();
    }

    private void Start()
    {
        FindTargetIfNeeded();
        SnapToTarget();
    }

    private void LateUpdate()
    {
        if (_target == null) return;

        FollowTarget();
    }

    private void FollowTarget()
    {
        Vector3 targetPosition = _target.position + _offset;

        // Tentukan batas kamera berdasarkan gerbong tempat player berada saat ini
        if (TryGetActiveGerbongBounds(out Vector2 minClamp, out Vector2 maxClamp))
        {
            targetPosition.x = Mathf.Clamp(targetPosition.x, minClamp.x, maxClamp.x);
            if (_clampVertical)
            {
                targetPosition.y = Mathf.Clamp(targetPosition.y, minClamp.y, maxClamp.y);
            }
        }
        else if (_enableBounds)
        {
            targetPosition.x = Mathf.Clamp(targetPosition.x, _minBounds.x, _maxBounds.x);
            targetPosition.y = Mathf.Clamp(targetPosition.y, _minBounds.y, _maxBounds.y);
        }

        // Gunakan SmoothDamp agar transisi kamera antar-gerbong dan pergerakan di dalam gerbong tetap mulus
        Vector3 smoothedPos = Vector3.SmoothDamp(transform.position, targetPosition, ref _currentVelocity, _smoothTime);

        // Hard clamp akhir untuk memastikan tepi kamera tidak tembus batas gerbong aktif
        if (TryGetActiveGerbongBounds(out Vector2 minFinal, out Vector2 maxFinal))
        {
            smoothedPos.x = Mathf.Clamp(smoothedPos.x, minFinal.x, maxFinal.x);
            if (_clampVertical)
            {
                smoothedPos.y = Mathf.Clamp(smoothedPos.y, minFinal.y, maxFinal.y);
            }
        }

        transform.position = smoothedPos;
    }

    /// <summary>
    /// Mengambil SpriteRenderer gerbong atas berdasarkan index (0 = Gerbong 1, 1 = Gerbong 2, 2 = Gerbong 3).
    /// Memiliki fallback otomatis ke TrainSpriteController jika field di CameraController belum di-assign.
    /// </summary>
    public SpriteRenderer GetGerbongAtasRenderer(int index)
    {
        switch (index)
        {
            case 0:
                if (_gerbong1Atas != null) return _gerbong1Atas;
                if (TrainSpriteController.Instance != null) return TrainSpriteController.Instance.GetGerbong1AtasRenderer();
                break;
            case 1:
                if (_gerbong2Atas != null) return _gerbong2Atas;
                if (TrainSpriteController.Instance != null) return TrainSpriteController.Instance.GetGerbong2AtasRenderer();
                break;
            case 2:
                if (_gerbong3Atas != null) return _gerbong3Atas;
                if (TrainSpriteController.Instance != null) return TrainSpriteController.Instance.GetGerbong3AtasRenderer();
                break;
        }
        return null;
    }

    /// <summary>
    /// Mengecek apakah player saat ini sedang berada di atap gerbong.
    /// </summary>
    public bool IsPlayerOnRoof()
    {
        if (TrainSpriteController.Instance != null)
        {
            return TrainSpriteController.Instance.IsOnRoof;
        }

        if (TriggerDoor.Instance != null)
        {
            return TriggerDoor.Instance.IsPlayerOnRoof;
        }

        return false;
    }

    /// <summary>
    /// Mendeteksi gerbong mana yang sedang ditempati atau paling dekat dengan player (mendukung gerbong bawah dan gerbong atas).
    /// </summary>
    public SpriteRenderer GetCurrentActiveGerbong()
    {
        bool onRoof = IsPlayerOnRoof();

        SpriteRenderer[] gerbongs;
        if (onRoof)
        {
            gerbongs = new SpriteRenderer[]
            {
                GetGerbongAtasRenderer(0),
                GetGerbongAtasRenderer(1),
                GetGerbongAtasRenderer(2)
            };
        }
        else
        {
            gerbongs = new SpriteRenderer[] { _gerbong1, _gerbong2, _gerbong3 };
        }

        SpriteRenderer closestGerbong = null;
        float closestDistance = float.MaxValue;

        Vector3 playerPos = _target != null ? _target.position : transform.position;

        for (int i = 0; i < gerbongs.Length; i++)
        {
            SpriteRenderer g = gerbongs[i];
            if (g == null || g.sprite == null) continue;

            // Jika sedang di bawah, pastikan objek aktif di hierarchy
            if (!onRoof && !g.gameObject.activeInHierarchy) continue;

            Bounds b = g.bounds;

            // Jika posisi player berada di dalam rentang X gerbong ini
            if (playerPos.x >= b.min.x && playerPos.x <= b.max.x)
            {
                return g;
            }

            // Fallback: cari gerbong yang posisinya paling dekat dengan player jika berada di antara gerbong
            float dist = Mathf.Abs(playerPos.x - b.center.x);
            if (dist < closestDistance)
            {
                closestDistance = dist;
                closestGerbong = g;
            }
        }

        // Jika player di atap tapi belum menemukan gerbong atas yang cocok, coba fallback ke gerbong bawah
        if (closestGerbong == null)
        {
            SpriteRenderer[] lowerGerbongs = { _gerbong1, _gerbong2, _gerbong3 };
            for (int i = 0; i < lowerGerbongs.Length; i++)
            {
                SpriteRenderer g = lowerGerbongs[i];
                if (g != null && g.sprite != null)
                {
                    float dist = Mathf.Abs(playerPos.x - g.bounds.center.x);
                    if (dist < closestDistance)
                    {
                        closestDistance = dist;
                        closestGerbong = g;
                    }
                }
            }
        }

        return closestGerbong;
    }

    /// <summary>
    /// Menghitung batas kamera khusus untuk satu gerbong tertentu.
    /// </summary>
    public bool TryCalculateGerbongBounds(SpriteRenderer gerbong, out Vector2 minClamp, out Vector2 maxClamp)
    {
        minClamp = Vector2.zero;
        maxClamp = Vector2.zero;

        if (gerbong == null || gerbong.sprite == null) return false;

        Bounds b = gerbong.bounds;
        float camHalfWidth = 0f;
        float camHalfHeight = 0f;

        if (_clampCameraViewport && _cam != null && _cam.orthographic)
        {
            camHalfHeight = _cam.orthographicSize;
            camHalfWidth = camHalfHeight * _cam.aspect;
        }

        // Hitung batas clamp X untuk gerbong ini
        if (b.size.x >= camHalfWidth * 2f)
        {
            minClamp.x = b.min.x + camHalfWidth;
            maxClamp.x = b.max.x - camHalfWidth;
        }
        else
        {
            minClamp.x = b.center.x;
            maxClamp.x = b.center.x;
        }

        // Hitung batas clamp Y untuk gerbong ini
        if (b.size.y >= camHalfHeight * 2f)
        {
            minClamp.y = b.min.y + camHalfHeight;
            maxClamp.y = b.max.y - camHalfHeight;
        }
        else
        {
            minClamp.y = b.center.y;
            maxClamp.y = b.center.y;
        }

        return true;
    }

    /// <summary>
    /// Menghitung batas kamera untuk gerbong yang sedang aktif ditempati player.
    /// </summary>
    private bool TryGetActiveGerbongBounds(out Vector2 minClamp, out Vector2 maxClamp)
    {
        SpriteRenderer activeGerbong = GetCurrentActiveGerbong();
        return TryCalculateGerbongBounds(activeGerbong, out minClamp, out maxClamp);
    }

    private void FindTargetIfNeeded()
    {
        if (_target != null) return;

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            _target = player.transform;
        }
        else
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                _target = playerObj.transform;
            }
        }
    }

    /// <summary>
    /// Langsung menempatkan posisi kamera ke target tanpa transisi lerp/smooth.
    /// Sangat berguna saat awal scene load atau teleportasi player.
    /// </summary>
    public void SnapToTarget()
    {
        if (_target == null) return;

        Vector3 snapPos = _target.position + _offset;

        if (TryGetActiveGerbongBounds(out Vector2 minClamp, out Vector2 maxClamp))
        {
            snapPos.x = Mathf.Clamp(snapPos.x, minClamp.x, maxClamp.x);
            if (_clampVertical)
            {
                snapPos.y = Mathf.Clamp(snapPos.y, minClamp.y, maxClamp.y);
            }
        }
        else if (_enableBounds)
        {
            snapPos.x = Mathf.Clamp(snapPos.x, _minBounds.x, _maxBounds.x);
            snapPos.y = Mathf.Clamp(snapPos.y, _minBounds.y, _maxBounds.y);
        }

        transform.position = snapPos;
        _currentVelocity = Vector3.zero;
    }

    /// <summary>
    /// Mengubah target yang diikuti kamera secara dinamis di runtime.
    /// </summary>
    public void SetTarget(Transform newTarget, bool snapImmediately = false)
    {
        _target = newTarget;

        if (snapImmediately)
        {
            SnapToTarget();
        }
    }

    private void OnDrawGizmosSelected()
    {
        bool onRoof = IsPlayerOnRoof();
        SpriteRenderer[] gerbongs = onRoof
            ? new SpriteRenderer[] { GetGerbongAtasRenderer(0), GetGerbongAtasRenderer(1), GetGerbongAtasRenderer(2) }
            : new SpriteRenderer[] { _gerbong1, _gerbong2, _gerbong3 };

        SpriteRenderer active = GetCurrentActiveGerbong();

        for (int i = 0; i < gerbongs.Length; i++)
        {
            SpriteRenderer g = gerbongs[i];
            if (g == null) continue;

            if (TryCalculateGerbongBounds(g, out Vector2 minClamp, out Vector2 maxClamp))
            {
                // Warnai hijau terang untuk gerbong yang sedang aktif, abu-abu/cyan untuk gerbong lainnya
                Gizmos.color = (g == active) ? Color.green : new Color(0.2f, 0.8f, 1f, 0.4f);
                Vector3 center = new Vector3((minClamp.x + maxClamp.x) * 0.5f, (minClamp.y + maxClamp.y) * 0.5f, 0f);
                Vector3 size = new Vector3(Mathf.Max(0.1f, maxClamp.x - minClamp.x), Mathf.Max(0.1f, maxClamp.y - minClamp.y), 0.1f);
                Gizmos.DrawWireCube(center, size);
            }
        }
    }
}
