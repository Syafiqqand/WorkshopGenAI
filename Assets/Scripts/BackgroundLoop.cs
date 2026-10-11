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

    private Transform _transform1;
    private Transform _transform2;
    private SpriteRenderer _cloneRenderer;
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

    private void Reset()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Awake()
    {
        // Auto-assign jika script dipasang pada GameObject SpriteRenderer yang sama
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

        _transform1 = _spriteRenderer.transform;
        _startPositionX = _transform1.localPosition.x;

        CalculateWidth();

        if (_width <= 0f) return;

        // Otomatis buat klon di sebelah kanan agar background tidak berlubang
        CreateRightClone();
    }

    private void CalculateWidth()
    {
        if (_spriteRenderer == null) return;

        if (_spriteRenderer.sprite != null)
        {
            float baseWidth = _spriteRenderer.drawMode == SpriteDrawMode.Simple
                ? _spriteRenderer.sprite.bounds.size.x
                : _spriteRenderer.size.x;

            _width = baseWidth * Mathf.Abs(_transform1.localScale.x);
        }
        else
        {
            _width = _spriteRenderer.bounds.size.x;
        }
    }

    private void CreateRightClone()
    {
        GameObject cloneObj = Instantiate(_spriteRenderer.gameObject, _transform1.parent);
        cloneObj.name = _spriteRenderer.gameObject.name + "_LoopClone";

        // Hapus script BackgroundLoop pada clone agar tidak terjadi duplikasi proses
        BackgroundLoop cloneScript = cloneObj.GetComponent<BackgroundLoop>();
        if (cloneScript != null)
        {
            Destroy(cloneScript);
        }

        _transform2 = cloneObj.transform;
        _cloneRenderer = cloneObj.GetComponent<SpriteRenderer>();

        // Samakan hierarki, skala, dan rotasi dengan objek utama
        _transform2.SetSiblingIndex(_transform1.GetSiblingIndex() + 1);
        _transform2.localScale = _transform1.localScale;
        _transform2.localRotation = _transform1.localRotation;

        if (_cloneRenderer != null)
        {
            _cloneRenderer.sortingLayerID = _spriteRenderer.sortingLayerID;
            _cloneRenderer.sortingOrder = _spriteRenderer.sortingOrder;
        }

        // Posisikan clone tepat menempel di samping kanan sprite utama
        _transform2.localPosition = new Vector3(_startPositionX + _width, _transform1.localPosition.y, _transform1.localPosition.z);
    }

    private void Update()
    {
        if (!_isScrolling || _transform1 == null || _transform2 == null) return;

        ScrollBackground();
    }

    private void ScrollBackground()
    {
        float delta = _scrollSpeed * Time.deltaTime;

        // Gerakkan kedua sprite
        _transform1.localPosition -= new Vector3(delta, 0f, 0f);
        _transform2.localPosition -= new Vector3(delta, 0f, 0f);

        // Jika bergerak dari kanan ke kiri (scrollSpeed positif)
        if (_scrollSpeed > 0f)
        {
            // Jika sprite 1 sudah keluar layar di sebelah kiri, pindahkan ke sebelah kanan sprite 2
            if (_transform1.localPosition.x <= _startPositionX - _width)
            {
                _transform1.localPosition = new Vector3(_transform2.localPosition.x + _width, _transform1.localPosition.y, _transform1.localPosition.z);
            }

            // Jika sprite 2 sudah keluar layar di sebelah kiri, pindahkan ke sebelah kanan sprite 1
            if (_transform2.localPosition.x <= _startPositionX - _width)
            {
                _transform2.localPosition = new Vector3(_transform1.localPosition.x + _width, _transform2.localPosition.y, _transform2.localPosition.z);
            }
        }
        // Jika arah scroll dibalik (ke kanan, scrollSpeed negatif)
        else if (_scrollSpeed < 0f)
        {
            if (_transform1.localPosition.x >= _startPositionX + _width)
            {
                _transform1.localPosition = new Vector3(_transform2.localPosition.x - _width, _transform1.localPosition.y, _transform1.localPosition.z);
            }

            if (_transform2.localPosition.x >= _startPositionX + _width)
            {
                _transform2.localPosition = new Vector3(_transform1.localPosition.x - _width, _transform2.localPosition.y, _transform2.localPosition.z);
            }
        }
    }

    private void OnDestroy()
    {
        if (_cloneRenderer != null)
        {
            Destroy(_cloneRenderer.gameObject);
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
    /// Mengganti sprite pemandangan pada kedua renderer secara dinamis.
    /// </summary>
    public void SetSprite(Sprite newSprite)
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.sprite = newSprite;
        }

        if (_cloneRenderer != null)
        {
            _cloneRenderer.sprite = newSprite;
        }

        CalculateWidth();

        if (_transform1 != null && _transform2 != null)
        {
            _transform2.localPosition = new Vector3(_transform1.localPosition.x + _width, _transform1.localPosition.y, _transform1.localPosition.z);
        }
    }
}
