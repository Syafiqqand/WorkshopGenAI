using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PrologManager : MonoBehaviour
{
    public enum Speaker
    {
        Ren,
        Ketua
    }

    [System.Serializable]
    public class DialogLine
    {
        [Tooltip("Karakter yang sedang berbicara saat kalimat ini muncul.")]
        public Speaker Speaker;

        [TextArea(2, 5)]
        [Tooltip("Isi kalimat teks dialog.")]
        public string Text;
    }

    [Header("UI Text References")]
    [Tooltip("Komponen TextMeshPro (TMP_Text) untuk menampilkan teks dialog.")]
    [SerializeField] private TMP_Text _dialogText;

    [Tooltip("Opsional: TextMeshPro untuk menampilkan nama pembicara saat ini.")]
    [SerializeField] private TMP_Text _speakerNameText;

    [Header("Character Images")]
    [Tooltip("Image UI untuk karakter Ren.")]
    [SerializeField] private Image _imageRen;

    [Tooltip("Image UI untuk karakter Ketua.")]
    [SerializeField] private Image _imageKetua;

    [Header("Dialogue Box & Delay Settings")]
    [Tooltip("GameObject background dialog (Textbox) yang ikut disembunyikan sebelum dialog pertama muncul.")]
    [SerializeField] private GameObject _dialogueBox;

    [Tooltip("Jeda waktu (detik) setelah masuk gameplay sebelum karakter, bg dialog, dan dialog muncul.")]
    [SerializeField] private float _initialDialogueDelay = 2.0f;

    [Header("Speaker Display Style")]
    [Tooltip("Jika dicentang, karakter yang tidak sedang bicara akan disembunyikan. Jika tidak dicentang, akan digelapkan (dimmed).")]
    [SerializeField] private bool _hideInactiveSpeaker = false;

    [Tooltip("Warna untuk karakter yang sedang aktif berbicara.")]
    [SerializeField] private Color _activeSpeakerColor = Color.white;

    [Tooltip("Warna untuk karakter yang sedang diam / tidak berbicara.")]
    [SerializeField] private Color _inactiveSpeakerColor = new Color(0.45f, 0.45f, 0.45f, 0.8f);

    [Header("Dialog List")]
    [Tooltip("Daftar dialog berurutan. Setiap elemen memiliki dropdown pemilihan pembicara (Ren / Ketua) dan isi teks.")]
    [SerializeField] private DialogLine[] _dialogLines = new DialogLine[]
    {
        new DialogLine { Speaker = Speaker.Ren, Text = "Ketua, saya sudah datang untuk menerima penugasan." },
        new DialogLine { Speaker = Speaker.Ketua, Text = "Bagus. Ada sebuah kereta malam yang membutuhkan penyelidikan dari korps kita." },
        new DialogLine { Speaker = Speaker.Ren, Text = "Apa yang harus saya lakukan di sana, Ketua?" },
        new DialogLine { Speaker = Speaker.Ketua, Text = "Naiklah ke kereta itu, selidiki gangguan yang terjadi, lalu hentikan sumber ancamannya." },
        new DialogLine { Speaker = Speaker.Ren, Text = "Dimengerti. Saya akan menyelesaikan tugas ini." },
        new DialogLine { Speaker = Speaker.Ketua, Text = "Sebelum berangkat, bawa jam tangan antik ini. Pakailah selama menjalankan misi." },
        new DialogLine { Speaker = Speaker.Ren, Text = "Jam tangan antik? Baik, Ketua. Saya akan memakainya." },
        new DialogLine { Speaker = Speaker.Ketua, Text = "Berangkatlah. Tetap waspada dan jangan bertindak gegabah." },
        new DialogLine { Speaker = Speaker.Ren, Text = "Saya mengerti. Saya berangkat sekarang." }
    };

    [Header("Dialog Jam")]
    [Tooltip("GameObject panel/image jam tangan yang ditampilkan saat dialog jam.")]
    [SerializeField] private GameObject _panelImageJamTangan;

    [Tooltip("Daftar teks dialog untuk dialog jam (monolog Ren setelah diberi jam antik).")]
    [TextArea(2, 5)]
    [SerializeField] private string[] _clockDialogLines = new string[]
    {
        "Kenapa Ketua memberiku jam tangan antik ini? Beliau bahkan tidak menjelaskan apa pun tentangnya.",
        "(Dan kenapa angka 10 di antara angka-angka lainnya terlihat berbeda sendiri?)",
        "...",
        "Apa pun alasannya, aku tak akan menemukan jawabannya hanya dengan menatap jam ini. Fokus dulu pada misi.",
        "Saatnya berangkat. Semoga semuanya berjalan lancar."
    };

    [Header("Typewriter Settings")]
    [Tooltip("Kecepatan animasi mengetik (detik per karakter). Makin kecil nilainya makin cepat.")]
    [Range(0.01f, 0.1f)]
    [SerializeField] private float _typingSpeed = 0.03f;

    [Header("Settings")]
    [Tooltip("Mulai dialog secara otomatis saat GameObject ini aktif jika belum dipanggil GameManager.")]
    [SerializeField] private bool _autoStartOnAwake = true;

    public enum ProloguePhase
    {
        PrologKarakter,
        DialogJam,
        Completed
    }

    private ProloguePhase _currentPhase = ProloguePhase.PrologKarakter;
    private int _currentLineIndex = 0;
    private int _clockLineIndex = 0;
    private bool _isTyping = false;
    private bool _isTransitioning = false;
    private bool _hasStarted = false;
    private bool _isExternallyControlled = false;
    private Coroutine _typingCoroutine;
    private Coroutine _delayCoroutine;

    private void Awake()
    {
        EnsureDialogueBoxReference();
    }

    private void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.SkipProlog)
        {
            gameObject.SetActive(false);
            return;
        }

        if (_autoStartOnAwake && !_hasStarted && !_isExternallyControlled)
        {
            StartPrologue(useInitialDelay: true);
        }
    }

    private void EnsureDialogueBoxReference()
    {
        if (_dialogueBox == null)
        {
            Transform tb = transform.Find("Textbox");
            if (tb == null) tb = transform.Find("TextBox");
            if (tb != null)
            {
                _dialogueBox = tb.gameObject;
            }
        }
    }

    /// <summary>
    /// Menyembunyikan seluruh elemen dialog (asset karakter, bg dialog/textbox, nama, dan teks dialog)
    /// agar saat awal masuk scene hanya background prolog yang tampil sebelum jeda 2 detik selesai.
    /// </summary>
    public void PrepareInitialHiddenState()
    {
        _isExternallyControlled = true;
        _isTransitioning = true;
        _isTyping = false;

        if (_delayCoroutine != null)
        {
            StopCoroutine(_delayCoroutine);
            _delayCoroutine = null;
        }

        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
            _typingCoroutine = null;
        }

        EnsureDialogueBoxReference();

        if (_imageRen != null) _imageRen.gameObject.SetActive(false);
        if (_imageKetua != null) _imageKetua.gameObject.SetActive(false);
        if (_dialogueBox != null) _dialogueBox.SetActive(false);
        if (_panelImageJamTangan != null) _panelImageJamTangan.SetActive(false);

        if (_speakerNameText != null)
        {
            _speakerNameText.text = "";
            _speakerNameText.gameObject.SetActive(false);
        }

        if (_dialogText != null)
        {
            _dialogText.text = "";
            _dialogText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        HandleInput();
    }

    /// <summary>
    /// Memulai alur prolog (secara default menunggu jeda awal terlebih dahulu sebelum memunculkan dialog).
    /// </summary>
    public void StartPrologue()
    {
        StartPrologue(useInitialDelay: true);
    }

    /// <summary>
    /// Memulai alur prolog dari dialog karakter pertama dengan opsi jeda awal sebelum UI dialog muncul.
    /// </summary>
    public void StartPrologue(bool useInitialDelay)
    {
        _hasStarted = true;
        _isExternallyControlled = true;

        // Pastikan player dan input gameplay tidak aktif selama prolog
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPlayerActive(false);
        }

        _currentPhase = ProloguePhase.PrologKarakter;
        _currentLineIndex = 0;
        _clockLineIndex = 0;

        if (useInitialDelay && _initialDialogueDelay > 0f)
        {
            PrepareInitialHiddenState();
            _delayCoroutine = StartCoroutine(DelayedStartDialogueRoutine(_initialDialogueDelay));
        }
        else
        {
            BeginFirstDialogue();
        }
    }

    private IEnumerator DelayedStartDialogueRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        _delayCoroutine = null;
        BeginFirstDialogue();
    }

    private void BeginFirstDialogue()
    {
        EnsureDialogueBoxReference();
        _isTransitioning = false;

        // Sembunyikan panel image jam tangan di awal dialog karakter
        if (_panelImageJamTangan != null)
        {
            _panelImageJamTangan.SetActive(false);
        }

        if (_dialogueBox != null)
        {
            _dialogueBox.SetActive(true);
        }

        if (_speakerNameText != null)
        {
            _speakerNameText.gameObject.SetActive(true);
        }

        if (_dialogText != null)
        {
            _dialogText.gameObject.SetActive(true);
        }

        DisplayCurrentLine();
    }

    private void HandleInput()
    {
        // Jangan proses input jika sedang dalam masa transisi layar atau transisi sedang aktif
        if (_isTransitioning) return;
        if (Transition.Instance != null && Transition.Instance.IsTransitioning) return;

        // Tombol interaksi untuk next atau skip: Tombol Space atau Klik Kiri Mouse
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (_isTyping)
            {
                // Kondisi 1: Jika animasi text mengetik belum selesai, tampilkan langsung semua isi teks
                SkipTypewriter();
            }
            else
            {
                // Kondisi 2: Jika animasi text sudah selesai, lanjut ke dialog berikutnya
                if (_currentPhase == ProloguePhase.PrologKarakter)
                {
                    _currentLineIndex++;
                    DisplayCurrentLine();
                }
                else if (_currentPhase == ProloguePhase.DialogJam)
                {
                    _clockLineIndex++;
                    DisplayClockLine();
                }
            }
        }
    }

    private void DisplayCurrentLine()
    {
        // Jika seluruh dialog karakter sudah habis, lanjut ke alur dialog jam / transisi
        if (_dialogLines == null || _dialogLines.Length == 0 || _currentLineIndex >= _dialogLines.Length)
        {
            if (!_isTransitioning)
            {
                _isTransitioning = true;
                OnInitialDialogueFinished();
            }
            return;
        }

        DialogLine line = _dialogLines[_currentLineIndex];

        // Perbarui tampilan gambar karakter yang sedang bicara
        UpdateSpeakerVisual(line.Speaker);

        // Mulai animasi efek mengetik teks
        StartTyping(line.Text);
    }

    private void OnInitialDialogueFinished()
    {
        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
        }

        // Cek apakah ada dialog jam
        if (_clockDialogLines != null && _clockDialogLines.Length > 0)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartClockDialogueTransition();
            }
            else
            {
                SetupClockDialogueVisuals();
                StartClockDialogue();
            }
        }
        else
        {
            EndPrologue();
        }
    }

    /// <summary>
    /// Menyiapkan visual UI untuk Dialog Jam (dipanggil di tengah transisi saat layar hitam).
    /// </summary>
    public void SetupClockDialogueVisuals()
    {
        _isTransitioning = true;
        _currentPhase = ProloguePhase.DialogJam;
        _clockLineIndex = 0;

        // Nonaktifkan gambar karakter Ren dan Ketua
        if (_imageRen != null) _imageRen.gameObject.SetActive(false);
        if (_imageKetua != null) _imageKetua.gameObject.SetActive(false);

        // Hanya aktifkan panel image jam tangan, bg dialog, name text, dan isi text dialog
        EnsureDialogueBoxReference();
        if (_dialogueBox != null) _dialogueBox.SetActive(true);
        if (_panelImageJamTangan != null) _panelImageJamTangan.SetActive(true);
        if (_dialogText != null) _dialogText.gameObject.SetActive(true);

        if (_speakerNameText != null)
        {
            _speakerNameText.gameObject.SetActive(true);
            _speakerNameText.text = "Ren";
        }

        if (_dialogText != null)
        {
            _dialogText.text = "";
        }

        // Update jam langsung ke jam setengah 4 sore (15:30) saat layar hitam agar tidak terlihat player
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.SetTime(15, 30);
        }
    }

    /// <summary>
    /// Memulai alur teks Dialog Jam (dipanggil saat transisi selesai).
    /// </summary>
    public void StartClockDialogue()
    {
        _isTransitioning = false;
        _currentPhase = ProloguePhase.DialogJam;
        _clockLineIndex = 0;

        // Pastikan jam sudah 15:30 jika belum
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.SetTime(15, 30);
        }

        DisplayClockLine();
    }

    private void DisplayClockLine()
    {
        // Jika seluruh dialog jam sudah selesai, akhiri prolog sepenuhnya
        if (_clockDialogLines == null || _clockDialogLines.Length == 0 || _clockLineIndex >= _clockDialogLines.Length)
        {
            if (!_isTransitioning)
            {
                _isTransitioning = true;
                EndPrologue();
            }
            return;
        }

        // Pastikan nama pembicara tetap "Ren" sepanjang dialog jam
        if (_speakerNameText != null)
        {
            _speakerNameText.text = "Ren";
        }

        StartTyping(_clockDialogLines[_clockLineIndex]);
    }

    private void StartTyping(string text)
    {
        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
        }
        _typingCoroutine = StartCoroutine(TypewriterRoutine(text));
    }

    private IEnumerator TypewriterRoutine(string fullText)
    {
        _isTyping = true;

        if (_dialogText != null)
        {
            _dialogText.text = "";

            for (int i = 0; i < fullText.Length; i++)
            {
                _dialogText.text += fullText[i];
                yield return new WaitForSeconds(_typingSpeed);
            }
        }

        _isTyping = false;
    }

    private void SkipTypewriter()
    {
        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
        }

        if (_dialogText != null)
        {
            if (_currentPhase == ProloguePhase.PrologKarakter)
            {
                if (_dialogLines != null && _currentLineIndex < _dialogLines.Length)
                {
                    _dialogText.text = _dialogLines[_currentLineIndex].Text;
                }
            }
            else if (_currentPhase == ProloguePhase.DialogJam)
            {
                if (_clockDialogLines != null && _clockLineIndex < _clockDialogLines.Length)
                {
                    _dialogText.text = _clockDialogLines[_clockLineIndex];
                }
            }
        }

        _isTyping = false;
    }

    private void UpdateSpeakerVisual(Speaker speaker)
    {
        bool isRen = speaker == Speaker.Ren;

        if (_hideInactiveSpeaker)
        {
            if (_imageRen != null) _imageRen.gameObject.SetActive(isRen);
            if (_imageKetua != null) _imageKetua.gameObject.SetActive(!isRen);
        }
        else
        {
            // Sorot karakter yang aktif berbicara, dan redupkan karakter yang tidak berbicara
            if (_imageRen != null)
            {
                _imageRen.gameObject.SetActive(true);
                _imageRen.color = isRen ? _activeSpeakerColor : _inactiveSpeakerColor;
                _imageRen.transform.localScale = isRen ? Vector3.one * 1.05f : Vector3.one;
            }

            if (_imageKetua != null)
            {
                _imageKetua.gameObject.SetActive(true);
                _imageKetua.color = !isRen ? _activeSpeakerColor : _inactiveSpeakerColor;
                _imageKetua.transform.localScale = !isRen ? Vector3.one * 1.05f : Vector3.one;
            }
        }

        if (_speakerNameText != null)
        {
            _speakerNameText.text = isRen ? "Ren" : "Ketua";
        }
    }

    private void EndPrologue()
    {
        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
        }

        // Beritahu GameManager bahwa prolog telah selesai
        if (GameManager.Instance != null)
        {
            GameManager.Instance.CompletePrologue();
        }
        else
        {
            // Fallback mandiri jika GameManager belum ada di scene
            gameObject.SetActive(false);

            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.enabled = true;
            }

            if (GameInput.Instance != null)
            {
                GameInput.Instance.SetInputActive(true);
            }
        }
    }
}
