using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    /// <summary>
    /// Event yang dipanggil ketika waktu mencapai tepat jam 12 malam (00:00 / 12:00 AM) untuk memicu time loop.
    /// </summary>
    public static event System.Action OnMidnightReached;

    [Header("UI References")]
    [Tooltip("Image UI untuk ikon jam.")]
    [SerializeField] private Image _clockIcon;

    [Tooltip("TextMeshPro (TMP_Text) untuk menampilkan teks waktu jam.")]
    [SerializeField] private TMP_Text _timeText;

    [Tooltip("Apakah ikon jam otomatis dinonaktifkan saat pertama kali game dimulai (saat prolog).")]
    [SerializeField] private bool _hideClockIconOnStart = true;

    [Header("Time Speed Settings")]
    [Tooltip("Berapa detik di dunia nyata untuk 1 menit di dalam game (default: 10 detik).")]
    [SerializeField] private float _realSecondsPerInGameMinute = 10f;

    [Header("Initial Time Settings (Prolog)")]
    [Tooltip("Jam awal saat game dimulai (format 24 jam, default 15 = 3 sore).")]
    [Range(0, 23)]
    [SerializeField] private int _startHour = 15; // 3 sore (15)

    [Tooltip("Menit awal saat game dimulai (default 10).")]
    [Range(0, 59)]
    [SerializeField] private int _startMinute = 10; // 10 menit

    [Header("State")]
    [Tooltip("Status apakah waktu sedang berjalan.")]
    [SerializeField] private bool _isTimeRunning = true;

    private int _currentHour;
    private int _currentMinute;
    private float _secondTimer = 0f;
    private bool _hasTriggeredMidnight = false;

    public int CurrentHour => _currentHour;
    public int CurrentMinute => _currentMinute;

    public bool IsTimeRunning
    {
        get => _isTimeRunning;
        set => _isTimeRunning = value;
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

        // Set jam awal saat game dimulai (3:10 PM)
        SetTime(_startHour, _startMinute);
    }

    private void Start()
    {
        // Pastikan ikon jam nonaktif di awal jika game dimulai dari fase prolog
        if (_hideClockIconOnStart)
        {
            if (GameManager.Instance != null && GameManager.Instance.SkipProlog)
            {
                SetClockIconActive(true);
                SetTimeTo10PM();
                return;
            }

            SetClockIconActive(false);
        }
    }

    private void Update()
    {
        if (!_isTimeRunning) return;

        TickTime();
    }

    private void TickTime()
    {
        _secondTimer += Time.deltaTime;

        if (_secondTimer >= _realSecondsPerInGameMinute)
        {
            _secondTimer -= _realSecondsPerInGameMinute;
            AdvanceMinute();
        }
    }

    private void AdvanceMinute()
    {
        _currentMinute++;
        if (_currentMinute >= 60)
        {
            _currentMinute = 0;
            _currentHour = (_currentHour + 1) % 24;
        }

        UpdateTimeDisplay();

        // Cek jika waktu mencapai jam 12 malam (00:00)
        if (_currentHour == 0 && _currentMinute == 0 && !_hasTriggeredMidnight)
        {
            _hasTriggeredMidnight = true;
            OnMidnightReached?.Invoke();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerTimeLoop();
            }
            else if (TimeLoopDialogue.Instance != null)
            {
                TimeLoopDialogue.Instance.StartTimeLoop();
            }
        }
    }

    /// <summary>
    /// Mengatur waktu jam dan menit tertentu secara langsung (format 24 jam).
    /// Contoh: SetTime(15, 10) untuk 03:10 PM, atau SetTime(22, 0) untuk 10:00 PM.
    /// </summary>
    public void SetTime(int hour24, int minute)
    {
        _currentHour = Mathf.Clamp(hour24, 0, 23);
        _currentMinute = Mathf.Clamp(minute, 0, 59);
        _secondTimer = 0f;
        _hasTriggeredMidnight = false;

        UpdateTimeDisplay();

        if (_currentHour == 0 && _currentMinute == 0)
        {
            _hasTriggeredMidnight = true;
            OnMidnightReached?.Invoke();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerTimeLoop();
            }
            else if (TimeLoopDialogue.Instance != null)
            {
                TimeLoopDialogue.Instance.StartTimeLoop();
            }
        }
    }

    /// <summary>
    /// Memperbarui tampilan UI jam dengan format 12 jam (AM/PM).
    /// Khusus tengah malam, jam tetap menampilkan 00:00 AM (bukan 12:00 AM).
    /// </summary>
    public void UpdateTimeDisplay()
    {
        if (_timeText == null) return;

        int displayHour = _currentHour % 12;
        // Jika _currentHour == 0 (tengah malam), tetap gunakan 00 AM (tidak boleh berubah jadi 12)
        if (_currentHour != 0 && displayHour == 0)
        {
            displayHour = 12;
        }

        string period = (_currentHour >= 12) ? "PM" : "AM";
        string formattedTime = $"{displayHour:D2}:{_currentMinute:D2} {period}";

        _timeText.text = formattedTime;
    }

    /// <summary>
    /// Shortcut untuk mengatur jam menjadi jam 10 malam (10:00 PM).
    /// </summary>
    public void SetTimeTo10PM()
    {
        SetTime(22, 0);
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan tampilan ikon jam.
    /// </summary>
    public void SetClockIconActive(bool isActive)
    {
        if (_clockIcon != null)
        {
            _clockIcon.gameObject.SetActive(isActive);
        }
    }
}
