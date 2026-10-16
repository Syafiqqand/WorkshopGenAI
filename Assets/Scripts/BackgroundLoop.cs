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

    [Header("Loop Configuration")]
    [Tooltip("Jumlah gambar kloning di belakang gambar utama (arah -X).")]
    [SerializeField] private int _segmentsBehind = 7;

    [Tooltip("Jumlah gambar kloning di depan gambar utama (arah +X).")]
    [SerializeField] private int _segmentsInFront = 5;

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

    public int SegmentsBehind
    {
        get => _segmentsBehind;
        set => _segmentsBehind = Mathf.Max(0, value);
    }

    public int SegmentsInFront
    {
        get => _segmentsInFront;
        set => _segmentsInFront = Mathf.Max(0, value);
    }

    public int TotalSegments => Mathf.Max(0, _segmentsBehind) + 1 + Mathf.Max(0, _segmentsInFront);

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

        int totalCount = TotalSegments;
        _transforms = new Transform[totalCount];
        _renderers = new SpriteRenderer[totalCount];

        _transforms[0] = _spriteRenderer.transform;
        _renderers[0] = _spriteRenderer;
        _startPositionX = _transforms[0].localPosition.x;

        CalculateWidth();

        if (_width <= 0f) return;

        // Generate 7 gambar di belakang (-X) dan 5 gambar di depan (+X)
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
        int currentIndex = 1;

        // 1. Generate klon di belakang gambar utama (arah -X)
        for (int i = 1; i <= _segmentsBehind; i++)
        {
            GameObject cloneObj = Instantiate(_spriteRenderer.gameObject, _transforms[0].parent);
            cloneObj.name = $"{_spriteRenderer.gameObject.name}_Behind_{i}";

            BackgroundLoop cloneScript = cloneObj.GetComponent<BackgroundLoop>();
            if (cloneScript != null)
            {
                Destroy(cloneScript);
            }

            Transform cloneTransform = cloneObj.transform;
            SpriteRenderer cloneRenderer = cloneObj.GetComponent<SpriteRenderer>();

            cloneTransform.SetSiblingIndex(_transforms[0].GetSiblingIndex() + currentIndex);
            cloneTransform.localScale = _transforms[0].localScale;
            cloneTransform.localRotation = _transforms[0].localRotation;

            if (cloneRenderer != null)
            {
                cloneRenderer.sortingLayerID = _spriteRenderer.sortingLayerID;
                cloneRenderer.sortingOrder = _spriteRenderer.sortingOrder;
            }

            cloneTransform.localPosition = new Vector3(_startPositionX - (_width * i), _transforms[0].localPosition.y, _transforms[0].localPosition.z);

            _transforms[currentIndex] = cloneTransform;
            _renderers[currentIndex] = cloneRenderer;
            currentIndex++;
        }

        // 2. Generate klon di depan gambar utama (arah +X)
        for (int i = 1; i <= _segmentsInFront; i++)
        {
            GameObject cloneObj = Instantiate(_spriteRenderer.gameObject, _transforms[0].parent);
            cloneObj.name = $"{_spriteRenderer.gameObject.name}_InFront_{i}";

            BackgroundLoop cloneScript = cloneObj.GetComponent<BackgroundLoop>();
            if (cloneScript != null)
            {
                Destroy(cloneScript);
            }

            Transform cloneTransform = cloneObj.transform;
            SpriteRenderer cloneRenderer = cloneObj.GetComponent<SpriteRenderer>();

            cloneTransform.SetSiblingIndex(_transforms[0].GetSiblingIndex() + currentIndex);
            cloneTransform.localScale = _transforms[0].localScale;
            cloneTransform.localRotation = _transforms[0].localRotation;

            if (cloneRenderer != null)
            {
                cloneRenderer.sortingLayerID = _spriteRenderer.sortingLayerID;
                cloneRenderer.sortingOrder = _spriteRenderer.sortingOrder;
            }

            cloneTransform.localPosition = new Vector3(_startPositionX + (_width * i), _transforms[0].localPosition.y, _transforms[0].localPosition.z);

            _transforms[currentIndex] = cloneTransform;
            _renderers[currentIndex] = cloneRenderer;
            currentIndex++;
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

        // Tentukan batas threshold perpindahan loop
        float minThreshold = _startPositionX - (_width * _segmentsBehind) - (_width * 0.5f);
        float maxThreshold = _startPositionX + (_width * _segmentsInFront) + (_width * 0.5f);

        // Jika bergerak dari kanan ke kiri (scrollSpeed positif)
        if (_scrollSpeed > 0f)
        {
            for (int i = 0; i < _transforms.Length; i++)
            {
                Transform current = _transforms[i];
                if (current == null) continue;

                // Jika segmen sudah keluar layar di sebelah kiri, pindahkan ke ujung paling kanan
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

                // Jika segmen sudah keluar layar di sebelah kanan, pindahkan ke ujung paling kiri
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
        ResetSegmentPositions();
    }

    private void ResetSegmentPositions()
    {
        if (_transforms == null || _transforms.Length == 0 || _transforms[0] == null) return;

        float startX = _startPositionX;
        _transforms[0].localPosition = new Vector3(startX, _transforms[0].localPosition.y, _transforms[0].localPosition.z);

        int currentIndex = 1;
        for (int i = 1; i <= _segmentsBehind && currentIndex < _transforms.Length; i++)
        {
            if (_transforms[currentIndex] != null)
            {
                _transforms[currentIndex].localPosition = new Vector3(startX - (_width * i), _transforms[currentIndex].localPosition.y, _transforms[currentIndex].localPosition.z);
            }
            currentIndex++;
        }

        for (int i = 1; i <= _segmentsInFront && currentIndex < _transforms.Length; i++)
        {
            if (_transforms[currentIndex] != null)
            {
                _transforms[currentIndex].localPosition = new Vector3(startX + (_width * i), _transforms[currentIndex].localPosition.y, _transforms[currentIndex].localPosition.z);
            }
            currentIndex++;
        }
    }
}
