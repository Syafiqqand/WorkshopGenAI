using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealthBar : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Komponen Slider untuk Health Bar Player. Jika kosong, otomatis dicari pada GameObject ini.")]
    [SerializeField] private Slider _hpSlider;

    [Tooltip("Komponen TextMeshPro untuk menampilkan angka darah (opsional, contoh: '100 / 100').")]
    [SerializeField] private TMP_Text _hpText;

    [Header("Player Reference")]
    [Tooltip("Komponen PlayerController. Jika kosong, otomatis dicari pada scene.")]
    [SerializeField] private PlayerController _playerController;

    [Header("Settings")]
    [Tooltip("Gunakan pengurangan darah secara halus (lerp drain).")]
    [SerializeField] private bool _useSmoothDrain = true;

    [Tooltip("Kecepatan animasi pengurangan darah halus.")]
    [SerializeField] private float _smoothSpeed = 6.0f;

    [Tooltip("Format teks darah jika TMP_Text di-assign ({0} = HP saat ini, {1} = Max HP).")]
    [SerializeField] private string _hpTextFormat = "{0} / {1}";

    private float _targetFillAmount = 1f;

    private void Awake()
    {
        if (_hpSlider == null)
        {
            _hpSlider = GetComponent<Slider>();
            if (_hpSlider == null)
            {
                _hpSlider = GetComponentInChildren<Slider>(true);
            }
        }

        FindPlayerIfNeeded();
    }

    private void Start()
    {
        FindPlayerIfNeeded();
        UpdateDisplay(instant: true);
    }

    private void OnEnable()
    {
        FindPlayerIfNeeded();

        if (_playerController != null)
        {
            _playerController.OnHealthChanged += HandleHealthChanged;
        }

        UpdateDisplay(instant: true);
    }

    private void OnDisable()
    {
        if (_playerController != null)
        {
            _playerController.OnHealthChanged -= HandleHealthChanged;
        }
    }

    private void Update()
    {
        if (_playerController == null)
        {
            FindPlayerIfNeeded();
        }

        // Animasi pengurangan darah halus (smooth drain)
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

        UpdateText(currentHealth, maxHealth);
    }

    private void UpdateDisplay(bool instant)
    {
        if (_playerController == null) return;

        int cur = _playerController.CurrentHealth;
        int max = _playerController.MaxHealth;

        _targetFillAmount = max > 0 ? Mathf.Clamp01((float)cur / max) : 1f;

        if (_hpSlider != null)
        {
            _hpSlider.minValue = 0f;
            _hpSlider.maxValue = 1f;

            if (instant || !_useSmoothDrain)
            {
                _hpSlider.value = _targetFillAmount;
            }
        }

        UpdateText(cur, max);
    }

    private void UpdateText(int currentHealth, int maxHealth)
    {
        if (_hpText != null)
        {
            _hpText.text = string.Format(_hpTextFormat, currentHealth, maxHealth);
        }
    }

    private void FindPlayerIfNeeded()
    {
        if (_playerController != null) return;

        _playerController = FindObjectOfType<PlayerController>();
    }
}
