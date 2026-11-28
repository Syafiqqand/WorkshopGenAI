using System;
using UnityEngine;
using UnityEngine.UI;

public class TutorialUI : MonoBehaviour
{
    public static TutorialUI Instance { get; private set; }

    [Header("Container & Images")]
    [Tooltip("Komponen Image (pada child Container) tempat menampilkan gambar tutorial.")]
    [SerializeField] private Image _displayImage;

    [Tooltip("Array 5 gambar tutorial yang akan ditampilkan satu per satu.")]
    [SerializeField] private Sprite[] _tutorialSprites;

    [Tooltip("Alternatif: Array GameObject halaman tutorial jika gambar ditaruh sebagai child objek terpisah.")]
    [SerializeField] private GameObject[] _tutorialPages;

    [Header("Settings")]
    [Tooltip("Jeda waktu minimal (detik) sebelum klik pertama dapat diterima setelah tutorial terbuka, agar tidak sengaja terlewat karena klik sebelumnya.")]
    [SerializeField] private float _initialClickDelay = 0.25f;

    /// <summary>
    /// Event yang dipanggil saat seluruh tutorial telah selesai dilihat.
    /// </summary>
    public event Action OnTutorialCompleted;

    private int _currentIndex = 0;
    private bool _isTutorialActive = false;
    private float _openedTime = 0f;

    public bool IsTutorialActive => _isTutorialActive;
    public int CurrentIndex => _currentIndex;
    public int TotalTutorialCount => (_tutorialSprites != null && _tutorialSprites.Length > 0) ? _tutorialSprites.Length : (_tutorialPages != null ? _tutorialPages.Length : 0);

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        FindDisplayImageIfNeeded();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (!_isTutorialActive) return;

        // Cegah klik terpicu langsung pada frame pertama saat panel baru saja terbuka
        if (Time.unscaledTime - _openedTime < _initialClickDelay) return;

        // Klik kiri di mana saja (atau tombol Space/Enter/E) untuk lanjut ke gambar berikutnya
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E))
        {
            NextTutorial();
        }
    }

    private void FindDisplayImageIfNeeded()
    {
        if (_displayImage == null)
        {
            Transform container = transform.Find("Container");
            if (container != null)
            {
                _displayImage = container.GetComponent<Image>();
            }

            if (_displayImage == null)
            {
                Image[] images = GetComponentsInChildren<Image>(true);
                for (int i = 0; i < images.Length; i++)
                {
                    if (images[i].gameObject != gameObject)
                    {
                        _displayImage = images[i];
                        break;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Memulai dan menampilkan UI Tutorial dari gambar pertama serta menonaktifkan input kontrol karakter.
    /// </summary>
    public void StartTutorial(Action onCompleteCallback = null)
    {
        FindDisplayImageIfNeeded();

        if (onCompleteCallback != null)
        {
            OnTutorialCompleted -= onCompleteCallback;
            OnTutorialCompleted += onCompleteCallback;
        }

        // Matikan seluruh pergerakan dan input player selama tutorial berlangsung
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPlayerActive(false);
        }
        else if (GameInput.Instance != null)
        {
            GameInput.Instance.SetInputActive(false);
        }

        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        _isTutorialActive = true;
        _currentIndex = 0;
        _openedTime = Time.unscaledTime;

        UpdateDisplay();
    }

    /// <summary>
    /// Berpindah ke tutorial berikutnya atau menutup tutorial jika sudah mencapai akhir.
    /// </summary>
    public void NextTutorial()
    {
        _currentIndex++;

        int totalCount = TotalTutorialCount;
        if (totalCount > 0 && _currentIndex < totalCount)
        {
            UpdateDisplay();
        }
        else
        {
            CompleteTutorial();
        }
    }

    private void UpdateDisplay()
    {
        // 1. Jika menggunakan Sprite array pada komponen Display Image
        if (_tutorialSprites != null && _tutorialSprites.Length > 0 && _displayImage != null)
        {
            if (_currentIndex >= 0 && _currentIndex < _tutorialSprites.Length)
            {
                _displayImage.sprite = _tutorialSprites[_currentIndex];
                _displayImage.gameObject.SetActive(true);
            }
        }

        // 2. Jika menggunakan child GameObject array
        if (_tutorialPages != null && _tutorialPages.Length > 0)
        {
            for (int i = 0; i < _tutorialPages.Length; i++)
            {
                if (_tutorialPages[i] != null)
                {
                    _tutorialPages[i].SetActive(i == _currentIndex);
                }
            }
        }
    }

    /// <summary>
    /// Menyelesaikan tutorial, menutup panel, dan mengembalikan kontrol ke player.
    /// </summary>
    public void CompleteTutorial()
    {
        _isTutorialActive = false;
        gameObject.SetActive(false);

        // Aktifkan kembali input player untuk memulai gameplay
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPlayerActive(true);
        }
        else if (GameInput.Instance != null)
        {
            GameInput.Instance.SetInputActive(true);
        }

        OnTutorialCompleted?.Invoke();
        OnTutorialCompleted = null;
    }

    [ContextMenu("Test Start Tutorial")]
    public void TestStartTutorial()
    {
        StartTutorial();
    }
}
