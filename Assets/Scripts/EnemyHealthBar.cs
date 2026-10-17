using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Komponen EnemyController musuh. Jika kosong, akan otomatis dicari pada GameObject ini.")]
    [SerializeField] private EnemyController _enemyController;

    [Tooltip("Slider UI untuk bar darah musuh. Jika kosong, akan dibuatkan otomatis secara runtime di World Space.")]
    [SerializeField] private Slider _hpSlider;

    [Tooltip("Transform Canvas UI World Space. Jika kosong, akan otomatis dicari pada child atau dibuat.")]
    [SerializeField] private RectTransform _canvasRect;

    [Header("Settings")]
    [Tooltip("Posisi offset bar darah relatif terhadap posisi tengah musuh (di atas kepala).")]
    [SerializeField] private Vector3 _offset = new Vector3(0f, 3.2f, 0f);

    [Tooltip("Ukuran lebar dan tinggi bar darah dalam pixel canvas.")]
    [SerializeField] private Vector2 _barSize = new Vector2(160f, 18f);

    [Tooltip("Faktor skala canvas World Space (0.01 berarti 100 pixel canvas = 1 unit dunia game).")]
    [SerializeField] private float _canvasScale = 0.01f;

    [Tooltip("Gunakan pengurangan darah halus (lerp).")]
    [SerializeField] private bool _useSmoothDrain = true;

    [Tooltip("Kecepatan transisi pengurangan darah jika smooth drain aktif.")]
    [SerializeField] private float _smoothSpeed = 6.0f;

    [Tooltip("Sembunyikan bar darah saat darah musuh penuh (hanya muncul saat terkena damage).")]
    [SerializeField] private bool _hideWhenFull = false;

    [Header("Colors")]
    [Tooltip("Warna isi darah utama (Fill).")]
    [SerializeField] private Color _fillColor = new Color(0.92f, 0.18f, 0.22f, 1f); // Merah terang

    [Tooltip("Warna latar belakang bar darah.")]
    [SerializeField] private Color _backgroundColor = new Color(0.12f, 0.12f, 0.15f, 0.85f); // Hitam abu-abu

    [Tooltip("Warna garis tepi / border.")]
    [SerializeField] private Color _borderColor = new Color(0.9f, 0.9f, 0.9f, 0.35f);

    private float _targetFillAmount = 1f;
    private Image _fillImage;
    private GameObject _canvasObject;

    private void Awake()
    {
        if (_enemyController == null)
        {
            _enemyController = GetComponent<EnemyController>();
        }

        SetupHealthBar();
    }

    private void OnEnable()
    {
        if (_enemyController != null)
        {
            _enemyController.OnHealthChanged += HandleHealthChanged;
        }

        UpdateHealthDisplay(instant: true);
    }

    private void OnDisable()
    {
        if (_enemyController != null)
        {
            _enemyController.OnHealthChanged -= HandleHealthChanged;
        }
    }

    private void LateUpdate()
    {
        // 1. Sinkronkan posisi bar darah selalu berada di atas kepala musuh
        if (_canvasRect != null)
        {
            _canvasRect.localPosition = _offset;

            // Pastikan bar darah tidak ikut terbalik jika transform musuh dibalik ke kiri/kanan
            Vector3 worldScale = transform.lossyScale;
            float signX = worldScale.x >= 0f ? 1f : -1f;
            _canvasRect.localScale = new Vector3(signX * _canvasScale, _canvasScale, 1f);
            _canvasRect.localRotation = Quaternion.identity;
        }

        // 2. Transisi darah halus (smooth lerp) jika diaktifkan
        if (_useSmoothDrain && _hpSlider != null)
        {
            if (Mathf.Abs(_hpSlider.value - _targetFillAmount) > 0.001f)
            {
                _hpSlider.value = Mathf.Lerp(_hpSlider.value, _targetFillAmount, Time.deltaTime * _smoothSpeed);
            }
            else
            {
                _hpSlider.value = _targetFillAmount;
            }
        }
    }

    private void HandleHealthChanged(int currentHealth, int maxHealth)
    {
        if (maxHealth <= 0) return;

        _targetFillAmount = Mathf.Clamp01((float)currentHealth / maxHealth);

        if (!_useSmoothDrain && _hpSlider != null)
        {
            _hpSlider.value = _targetFillAmount;
        }

        // Sembunyikan jika musuh mati
        if (currentHealth <= 0)
        {
            if (_canvasObject != null) _canvasObject.SetActive(false);
            return;
        }

        // Cek pengaturan hide when full
        if (_hideWhenFull && _canvasObject != null)
        {
            _canvasObject.SetActive(_targetFillAmount < 0.999f);
        }
        else if (_canvasObject != null)
        {
            _canvasObject.SetActive(true);
        }
    }

    private void UpdateHealthDisplay(bool instant)
    {
        if (_enemyController == null) return;

        int max = _enemyController.MaxHealth;
        int cur = _enemyController.CurrentHealth;
        _targetFillAmount = max > 0 ? Mathf.Clamp01((float)cur / max) : 1f;

        if (_hpSlider != null)
        {
            if (instant || !_useSmoothDrain)
            {
                _hpSlider.value = _targetFillAmount;
            }
        }

        if (_enemyController.IsDead)
        {
            if (_canvasObject != null) _canvasObject.SetActive(false);
        }
        else if (_hideWhenFull)
        {
            if (_canvasObject != null) _canvasObject.SetActive(_targetFillAmount < 0.999f);
        }
        else if (_canvasObject != null)
        {
            _canvasObject.SetActive(true);
        }
    }

    /// <summary>
    /// Menyiapkan Canvas World Space dan komponen Slider jika belum di-assign secara manual di Inspector.
    /// </summary>
    private void SetupHealthBar()
    {
        if (_hpSlider != null)
        {
            if (_canvasRect == null)
            {
                Canvas existingCanvas = _hpSlider.GetComponentInParent<Canvas>();
                if (existingCanvas != null) _canvasRect = existingCanvas.GetComponent<RectTransform>();
            }
            if (_canvasRect != null) _canvasObject = _canvasRect.gameObject;
            return;
        }

        // Cek apakah sudah ada child "Enemy Health Bar Canvas" sebelumnya
        Transform existingChild = transform.Find("Enemy Health Bar Canvas");
        if (existingChild != null)
        {
            _canvasObject = existingChild.gameObject;
            _canvasRect = existingChild.GetComponent<RectTransform>();
            _hpSlider = existingChild.GetComponentInChildren<Slider>();
            if (_hpSlider != null) return;
        }

        // Buat GameObject Canvas World Space secara procedural
        _canvasObject = new GameObject("Enemy Health Bar Canvas");
        _canvasObject.transform.SetParent(transform, false);

        _canvasRect = _canvasObject.AddComponent<RectTransform>();
        _canvasRect.localPosition = _offset;
        _canvasRect.localScale = new Vector3(_canvasScale, _canvasScale, 1f);
        _canvasRect.sizeDelta = _barSize + new Vector2(4f, 4f);

        Canvas canvas = _canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 20; // Lebih tinggi dari sortingOrder sprite musuh (1)

        CanvasScaler scaler = _canvasObject.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 100f;

        // 1. Background Container
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(_canvasObject.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = _backgroundColor;

        // 2. Slider Root
        GameObject sliderObj = new GameObject("HP Slider");
        sliderObj.transform.SetParent(_canvasObject.transform, false);
        RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
        sliderRect.anchorMin = Vector2.zero;
        sliderRect.anchorMax = Vector2.one;
        sliderRect.sizeDelta = new Vector2(-4f, -4f); // Padding 2px

        _hpSlider = sliderObj.AddComponent<Slider>();
        _hpSlider.transition = Selectable.Transition.None;
        _hpSlider.direction = Slider.Direction.LeftToRight;
        _hpSlider.minValue = 0f;
        _hpSlider.maxValue = 1f;
        _hpSlider.value = 1f;

        // 3. Fill Area
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.sizeDelta = Vector2.zero;

        // 4. Fill Image
        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(fillArea.transform, false);
        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        _fillImage = fillObj.AddComponent<Image>();
        _fillImage.color = _fillColor;

        _hpSlider.fillRect = fillRect;
        _hpSlider.targetGraphic = _fillImage;

        // 5. Border Outline (opsional visual)
        Outline outline = bgObj.AddComponent<Outline>();
        outline.effectColor = _borderColor;
        outline.effectDistance = new Vector2(1f, -1f);
    }
}
