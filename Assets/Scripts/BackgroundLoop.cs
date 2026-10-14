using UnityEngine;

public class BackgroundLoop : MonoBehaviour
{
    [Header("Renderer Reference")]
    [Tooltip("Komponen SpriteRenderer yang akan diloop.")]
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [Header("Scroll Settings")]
    [Tooltip("Kecepatan scroll dalam unit per detik. Nilai positif membuat background bergerak dari kanan ke kiri.")]
    [SerializeField] private float _scrollSpeed = 5f;

    [Tooltip("Status apakah background sedang berjalan.")]
    [SerializeField] private bool _isScrolling = true;

    public enum CloneDirection
    {
        Behind,
        InFront
    }

    [Header("Loop Configuration")]
    [Tooltip("Arah penempatan klon gambar. 'Behind' akan menempatkan klon di belakang (-X) gambar utama.")]
    [SerializeField] private CloneDirection _cloneDirection = CloneDirection.Behind;

    [Tooltip("Jumlah segmen gambar yang berjejer (default 4 agar latar belakang lebih panjang).")]
    [Range(2, 8)]
    [SerializeField] private int _totalSegments = 4;

    private Transform[] _transforms;
    private SpriteRenderer[] _renderers;
    private float _startPositionX;
    private float _width;

    public float ScrollSpeed
    {
        get => _scrollSpeed;
        set => _scrollSpeed = value;
    }

    public bool IsScrolling
    {
        get => _isScrolling;
        set => _isScrolling = value;
    }

    public int TotalSegments
    {
        get => _totalSegments;
        set => _totalSegments = Mathf.Max(2, value);
    }

    public CloneDirection Direction
    {
        get => _cloneDirection;
        set => _cloneDirection = value;
    }

    private void Reset()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Awake()
    {
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    private void Start()
    {
        InitializeLoop();
    }

    private void InitializeLoop()
    {
        if (_spriteRenderer == null) return;

        _totalSegments = Mathf.Max(2, _totalSegments);
        _transforms = new Transform[_totalSegments];
        _renderers = new SpriteRenderer[_totalSegments];

        _transforms[0] = _spriteRenderer.transform;
        _renderers[0] = _spriteRenderer;
        _startPositionX = _transforms[0].localPosition.x;

        CalculateWidth();

        if (_width <= 0f) return;

        // Buat kloningan hingga mencapai total segmen yang diinginkan (default di belakang gambar utama)
        CreateSegmentClones();
    }

    private void CalculateWidth()
    {
        if (_spriteRenderer == null) return;

        if (_spriteRenderer.sprite != null)
        {
            float baseWidth = _spriteRenderer.drawMode == SpriteDrawMode.Simple
                ? _spriteRenderer.sprite.bounds.size.x
                : _spriteRenderer.size.x;

            _width = baseWidth * Mathf.Abs(_transforms[0].localScale.x);
        }
        else
        {
            _width = _spriteRenderer.bounds.size.x;
        }
    }

    private void CreateSegmentClones()
    {
        float dirMultiplier = (_cloneDirection == CloneDirection.Behind) ? -1f : 1f;

        for (int i = 1; i < _totalSegments; i++)
        {
            GameObject cloneObj = Instantiate(_spriteRenderer.gameObject, _transforms[0].parent);
            cloneObj.name = $"{_spriteRenderer.gameObject.name}_LoopClone_{i}";

            // Hapus script BackgroundLoop pada clone agar tidak terjadi duplikasi proses
            BackgroundLoop cloneScript = cloneObj.GetComponent<BackgroundLoop>();
            if (cloneScript != null)
            {
                Destroy(cloneScript);
            }

            Transform cloneTransform = cloneObj.transform;
            SpriteRenderer cloneRenderer = cloneObj.GetComponent<SpriteRenderer>();

            // Samakan hierarki, skala, dan rotasi dengan objek utama
            cloneTransform.SetSiblingIndex(_transforms[0].GetSiblingIndex() + i);
            cloneTransform.localScale = _transforms[0].localScale;
            cloneTransform.localRotation = _transforms[0].localRotation;

            if (cloneRenderer != null)
            {
                cloneRenderer.sortingLayerID = _spriteRenderer.sortingLayerID;
                cloneRenderer.sortingOrder = _spriteRenderer.sortingOrder;
            }

            // Posisikan klon di belakang (atau depan) gambar utama sesuai konfigurasi
            cloneTransform.localPosition = new Vector3(_startPositionX + (dirMultiplier * _width * i), _transforms[0].localPosition.y, _transforms[0].localPosition.z);

            _transforms[i] = cloneTransform;
            _renderers[i] = cloneRenderer;
        }
    }

    private void Update()
    {
        if (!_isScrolling || _transforms == null || _transforms.Length == 0) return;

        ScrollBackground();
    }

    private void ScrollBackground()
    {
        float delta = _scrollSpeed * Time.deltaTime;

        // Gerakkan seluruh segmen gambar
        for (int i = 0; i < _transforms.Length; i++)
        {
            if (_transforms[i] != null)
            {
                _transforms[i].localPosition -= new Vector3(delta, 0f, 0f);
            }
        }

        // Tentukan batas threshold perpindahan loop sesuai arah penempatan klon
        float minThreshold = (_cloneDirection == CloneDirection.Behind)
            ? _startPositionX - (_width * _totalSegments)
            : _startPositionX - _width;

        float maxThreshold = (_cloneDirection == CloneDirection.Behind)
            ? _startPositionX + _width
            : _startPositionX + (_width * _totalSegments);

        // Jika bergerak dari kanan ke kiri (scrollSpeed positif)
        if (_scrollSpeed > 0f)
        {
            for (int i = 0; i < _transforms.Length; i++)
            {
                Transform current = _transforms[i];
                if (current == null) continue;

                // Jika segmen sudah keluar layar di sebelah kiri, pindahkan ke ujung kanan
                if (current.localPosition.x <= minThreshold)
                {
                    float maxX = GetMaxX();
                    current.localPosition = new Vector3(maxX + _width, current.localPosition.y, current.localPosition.z);
                }
            }
        }
        // Jika arah scroll dibalik ke kanan (scrollSpeed negatif)
        else if (_scrollSpeed < 0f)
        {
            for (int i = 0; i < _transforms.Length; i++)
            {
                Transform current = _transforms[i];
                if (current == null) continue;

                // Jika segmen sudah keluar layar di sebelah kanan, pindahkan ke ujung kiri
                if (current.localPosition.x >= maxThreshold)
                {
                    float minX = GetMinX();
                    current.localPosition = new Vector3(minX - _width, current.localPosition.y, current.localPosition.z);
                }
            }
        }
    }

    private float GetMaxX()
    {
        float max = float.MinValue;
        for (int i = 0; i < _transforms.Length; i++)
        {
            if (_transforms[i] != null && _transforms[i].localPosition.x > max)
            {
                max = _transforms[i].localPosition.x;
            }
        }
        return max;
    }

    private float GetMinX()
    {
        float min = float.MaxValue;
        for (int i = 0; i < _transforms.Length; i++)
        {
            if (_transforms[i] != null && _transforms[i].localPosition.x < min)
            {
                min = _transforms[i].localPosition.x;
            }
        }
        return min;
    }

    private void OnDestroy()
    {
        if (_transforms != null)
        {
            for (int i = 1; i < _transforms.Length; i++)
            {
                if (_transforms[i] != null && _transforms[i].gameObject != null)
                {
                    Destroy(_transforms[i].gameObject);
                }
            }
        }
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan pergerakan background.
    /// </summary>
    public void SetScrolling(bool isScrolling)
    {
        _isScrolling = isScrolling;
    }

    /// <summary>
    /// Mengubah kecepatan scroll secara dinamis.
    /// </summary>
    public void SetSpeed(float newSpeed)
    {
        _scrollSpeed = newSpeed;
    }

    /// <summary>
    /// Mengganti sprite pemandangan pada seluruh segmen secara dinamis.
    /// </summary>
    public void SetSprite(Sprite newSprite)
    {
        if (_renderers != null)
        {
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null)
                {
                    _renderers[i].sprite = newSprite;
                }
            }
        }
        else if (_spriteRenderer != null)
        {
            _spriteRenderer.sprite = newSprite;
        }

        CalculateWidth();

        if (_transforms != null && _transforms.Length > 0 && _transforms[0] != null)
        {
            float startX = _transforms[0].localPosition.x;
            float dirMultiplier = (_cloneDirection == CloneDirection.Behind) ? -1f : 1f;

            for (int i = 1; i < _transforms.Length; i++)
            {
                if (_transforms[i] != null)
                {
                    _transforms[i].localPosition = new Vector3(startX + (dirMultiplier * _width * i), _transforms[0].localPosition.y, _transforms[0].localPosition.z);
                }
            }
        }
    }
}
