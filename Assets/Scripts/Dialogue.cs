using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    public enum ScenarioType
    {
        Duduk,
        Toilet,
        SetelahDuduk,
        SetelahToilet,
        EnemyKloning1,
        EnemyKloning2,
        EnemyKloningMati,
        EnemyRealDialogue,
        EnemyRealBattle,
        Win
    }

    public enum Speaker
    {
        YumoDefault,
        YumoMarah,
        YumoPanik,
        YumoSenang,
        Kurotsuki,
        JamTanganAntik,
        JamTanganAntikJam10,
        JamTanganAntikJam12
    }

    [System.Serializable]
    public class DialogueLine
    {
        [Tooltip("Karakter yang sedang berbicara. Name Text dan Image akan otomatis menyesuaikan.")]
        public Speaker Speaker;

        [TextArea(2, 5)]
        [Tooltip("Isi kalimat teks dialog.")]
        public string Text;
    }

    [Header("UI References")]
    [Tooltip("Komponen TextMeshPro (TMP_Text) untuk menampilkan teks isi dialog.")]
    [SerializeField] private TMP_Text _dialogText;

    [Tooltip("Komponen TextMeshPro (TMP_Text) untuk menampilkan nama pembicara (Name Text TMP).")]
    [SerializeField] private TMP_Text _nameText;

    [Header("Character Images - Yumo")]
    [Tooltip("Image UI untuk karakter Yumo ekspresi Default.")]
    [SerializeField] private Image _yumoDefaultImage;

    [Tooltip("Image UI untuk karakter Yumo ekspresi Marah.")]
    [SerializeField] private Image _yumoMarahImage;

    [Tooltip("Image UI untuk karakter Yumo ekspresi Panik.")]
    [SerializeField] private Image _yumoPanikImage;

    [Tooltip("Image UI untuk karakter Yumo ekspresi Senang.")]
    [SerializeField] private Image _yumoSenangImage;

    [Header("Character Images - Kurotsuki")]
    [Tooltip("Image UI untuk karakter Kurotsuki (iblis).")]
    [SerializeField] private Image _kurotsukiImage;

    [Header("Item / Sprite - Jam Tangan Antik (Opsional)")]
    [Tooltip("Image UI untuk menampilkan visual jam tangan antik pada panel dialog jika ada.")]
    [SerializeField] private Image _jamTanganAntikImage;

    [Tooltip("Sprite visual jam tangan antik saat pukul 12 (00:00).")]
    [SerializeField] private Sprite _jamTanganAntikJam12Sprite;

    [Tooltip("Sprite visual jam tangan antik saat pukul 10 (22:00).")]
    [SerializeField] private Sprite _jamTanganAntikJam10Sprite;

    [Header("Background Dialog")]
    [Tooltip("GameObject background dialog yang dapat diaktifkan atau dinonaktifkan (misal nonaktif di Duduk/Toilet awal, dan aktif di Setelah Skenario).")]
    [SerializeField] private GameObject _dialogBackground;

    [Tooltip("Opsional fallback: referensi teks khusus skenario duduk (jika sebelumnya sudah di-assign).")]
    [SerializeField] private TMP_Text _dudukDialogText;

    [Tooltip("Opsional fallback: referensi teks khusus skenario toilet (jika sebelumnya sudah di-assign).")]
    [SerializeField] private TMP_Text _toiletDialogText;

    [Header("Skenario Duduk")]
    [Tooltip("Daftar dialog untuk Skenario Duduk.")]
    [SerializeField] private DialogueLine[] _dudukDialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "Aku duduk sebentar saja. Dari sini aku bisa mengamati keadaan gerbong." },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "Kalau ada sesuatu yang mencurigakan, aku pasti akan menyadarinya." }
    };

    [Header("Skenario Toilet")]
    [Tooltip("Daftar dialog untuk Skenario Toilet (jalur setelah time loop).")]
    [SerializeField] private DialogueLine[] _toiletDialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "(Di percobaan sebelumnya, aku duduk di salah satu kursi... lalu sihir itu membuatku tertidur tanpa kusadari.)" },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "(Aku tak akan mengulangi kesalahan itu. Kalau aku duduk lagi, aku bisa kehilangan waktu yang berharga.)" },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "(Sihirnya tampaknya ditanam di sekitar tempat duduk. Toilet ini seharusnya berada di luar jangkauannya.)" },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "Aku akan bersembunyi di sini sampai sihir tidur itu selesai dilancarkan. Setelah itu, barulah aku keluar dan bergerak." }
    };

    [Header("Skenario Toilet (Loop Pertama / Loop 0)")]
    [Tooltip("Daftar dialog toilet jika pemain memilih toilet di percobaan pertama sebelum pernah mengalami time loop.")]
    [SerializeField] private DialogueLine[] _toiletInitialDialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "(Aura di sekitar kursi penumpang terasa aneh. Sebaiknya aku bersembunyi di toilet ini dulu untuk mencari perlindungan.)" },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "Aku akan bertahan di sini sampai situasi di gerbong mereda, lalu keluar menyelidiki." }
    };

    [Header("Setelah skenario duduk")]
    [Tooltip("Daftar dialog setelah Skenario Duduk.")]
    [SerializeField] private DialogueLine[] _setelahDudukDialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.YumoPanik, Text = "Hah?! Aku tertidur?! Kapan aku tertidur?!" },
        new DialogueLine { Speaker = Speaker.YumoPanik, Text = "Semua penumpang juga tidak sadarkan diri... apa yang terjadi di sini?" },
        new DialogueLine { Speaker = Speaker.YumoPanik, Text = "Tunggu... sudah selarut ini?! Aku kehilangan banyak waktu!" },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "Kursi-kursi ini... apa ada sesuatu yang memengaruhi orang yang duduk di sini?" },
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Ini bukan kebetulan. Ada iblis di kereta ini dan dia sudah mulai bergerak." },
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Aku harus menemukannya sebelum terlambat. Tidak ada waktu untuk disia-siakan lagi!" }
    };

    [Header("Setelah Skenario Toilet")]
    [Tooltip("Daftar dialog setelah Skenario Toilet.")]
    [SerializeField] private DialogueLine[] _setelahToiletDialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "Sudah cukup lama. Aku harus melihat keadaan gerbong sekarang." },
        new DialogueLine { Speaker = Speaker.YumoSenang, Text = "Seperti dugaanku... semua orang yang duduk di kursi tertidur, tetapi aku baik-baik saja." },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "Berarti pengaruhnya memang berkaitan dengan area tempat duduk." },
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Siapa pun pelakunya, aku harus menemukannya sebelum semua penumpang menjadi korban." }
    };

    [Header("Enemy Kloningan 1")]
    [Tooltip("Daftar dialog untuk skenario Enemy Kloningan 1.")]
    [SerializeField] private DialogueLine[] _enemyKloning1DialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "(Aura ini... bukan milik manusia biasa. Ada sesuatu di dalam tubuh orang itu.)" },
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Hei! Aku tahu kau mendengarku. Keluar dari tubuh orang itu!" },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Hm. Indramu lumayan tajam, pemburu muda." },
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Lepaskan dia! Jangan jadikan penumpang tak bersalah sebagai tempat persembunyianmu!" },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Kau datang untuk menyelamatkan mereka? Kalau begitu, cobalah bertahan hidup lebih dulu." },
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Aku akan menghentikanmu sekarang!" },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Mari kita lihat berapa lama tekadmu bertahan." }
    };

    [Header("Enemy Kloningan 2")]
    [Tooltip("Daftar dialog untuk skenario Enemy Kloningan 2.")]
    [SerializeField] private DialogueLine[] _enemyKloning2DialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Ketemu juga kau! Jadi ini yang bersembunyi di atas kereta!" },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Hm. Kau ternyata lebih gigih daripada yang kukira, pemburu muda." },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "Apa yang sedang kau lakukan di sini? Apa hubunganmu dengan kejadian di kereta ini?" },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Kau mencari jawaban, tetapi waktu terus berjalan. Kau sebaiknya lebih khawatir tentang apa yang akan terjadi saat waktunya habis." },
        new DialogueLine { Speaker = Speaker.YumoPanik, Text = "Apa maksudmu? Apa yang akan terjadi pada penumpang saat tengah malam tiba?" },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Kau akan melihat sendiri... jika masih sempat." },
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Berhenti menghindar dan hadapi aku! Aku akan menghentikanmu!" }
    };

    [Header("Dialog Enemy Kloning Mati")]
    [Tooltip("Daftar dialog saat enemy kloning mati / berhasil dikalahkan.")]
    [SerializeField] private DialogueLine[] _enemyKloningMatiDialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Wujudnya sudah hancur... tapi kenapa auranya belum benar-benar hilang?" },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "Benar. Ini bukan tubuh yang kucari. Aku masih harus menemukan sumber aura yang sebenarnya." },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Baru sekarang kau menyadarinya? Wujud yang kau kalahkan hanyalah tiruan." },
        new DialogueLine { Speaker = Speaker.YumoPanik, Text = "Jadi aku belum menghentikanmu... dan waktu terus berjalan!" },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Cari aku kalau bisa. Setiap detik yang kau buang mendekatkan kereta ini pada malam terakhirnya." },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "(Aura terkuat itu mengarah ke gerbong depan. Aku harus memeriksanya sekarang.)" }
    };

    [Header("Dialog Menuju Enemy Real (Trigger 1)")]
    [Tooltip("Daftar dialog player saat menyentuh trigger pertama kemunculan Enemy Real (tanpa background).")]
    [SerializeField] private DialogueLine[] _enemyRealDialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "(Aura iblisnya makin kuat... sampai-sampai sulit bernapas di dekat gerbong ini.)" },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "(Suara mesin masih terdengar, tetapi ada sesuatu yang terasa salah di balik pintu itu.)" },
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Apa pun yang menungguku di depan, aku harus menghentikannya sebelum tengah malam." }
    };

    [Header("Dialog Enemy Real Muncul (Sebelum Final Battle)")]
    [Tooltip("Daftar dialog saat Enemy Real muncul dan melakukan serangan kejutan, sebelum final battle dimulai (tanpa background).")]
    [SerializeField] private DialogueLine[] _enemyRealBattleDialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Akhirnya kau sampai juga, Yumo. Aku mulai bosan menunggu." },
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Kurotsuki! Aku sudah mengikutimu sampai ke sini. Lepaskan kereta ini!" },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Lepaskan? Aku hanya sedang mengambil apa yang sudah berada dalam genggamanku." },
        new DialogueLine { Speaker = Speaker.YumoPanik, Text = "Aura ini... jauh lebih kuat daripada semua yang kutemui sebelumnya!" },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Tengah malam semakin dekat. Setelah penyatuan ini selesai, tak ada seorang pun yang bisa melarikan diri." },
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Aku tidak peduli seberapa kuat dirimu. Aku akan menghentikanmu di sini!" },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Kalau begitu, bertahanlah dari seranganku!" }
    };

    [Header("Dialog Kemenangan (Win)")]
    [Tooltip("Daftar dialog kemenangan setelah Enemy Real dikalahkan sebelum Panel Win aktif.")]
    [SerializeField] private DialogueLine[] _winDialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Tidak...! Penyatuanku dengan kereta... terputus?!" },
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Berakhirlah, Kurotsuki! Kereta ini dan semua penumpangnya bukan milikmu!" },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Mustahil... waktunya belum habis... bagaimana kau bisa menghentikanku?!" },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "Jarum jam belum mencapai dua belas. Aku berhasil menghentikannya tepat waktu." },
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Aku... tak akan lenyap begitu saja...!" },
        new DialogueLine { Speaker = Speaker.YumoSenang, Text = "Sudah selesai... akhirnya aura itu menghilang." },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "Para penumpang harus segera diperiksa. Yang penting mereka masih punya kesempatan untuk selamat." },
        new DialogueLine { Speaker = Speaker.YumoDefault, Text = "Ketua memberiku jam ini tanpa penjelasan. Setelah semua aman, aku harus mencari tahu asal-usulnya." }
    };

    [Header("Typewriter Settings")]
    [Tooltip("Kecepatan animasi mengetik (detik per karakter). Makin kecil nilainya makin cepat.")]
    [Range(0.01f, 0.1f)]
    [SerializeField] private float _typingSpeed = 0.03f;

    [Header("Settings")]
    [Tooltip("Mulai dialog secara otomatis saat GameObject panel ini diaktifkan.")]
    [SerializeField] private bool _autoStartOnEnable = true;

    [Tooltip("Default skenario jika panel diaktifkan langsung tanpa dipanggil melalui GameManager.")]
    [SerializeField] private ScenarioType _defaultScenario = ScenarioType.Duduk;

    private ScenarioType _currentScenario = ScenarioType.Duduk;
    private int _currentIndex = 0;
    private bool _isTyping = false;
    private bool _isTransitioning = false;
    private Coroutine _typingCoroutine;
    private System.Action _onDialogueCompleteCallback;

    private void Awake()
    {
        SetDialogBackgroundActive(false);
    }

    private void OnEnable()
    {
        // Pastikan player dan seluruh input gameplay nonaktif selama panel dialog aktif
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPlayerActive(false);
        }

        if (_autoStartOnEnable)
        {
            StartDialogue(_defaultScenario);
        }
    }

    private void Update()
    {
        HandleInput();
    }

    /// <summary>
    /// Memulai skenario dialog tertentu (Duduk, Toilet, SetelahDuduk, SetelahToilet, EnemyKloning, EnemyReal, Win).
    /// </summary>
    public void StartDialogue(ScenarioType scenario, System.Action onComplete = null)
    {
        _onDialogueCompleteCallback = onComplete;
        _isTransitioning = false;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPlayerActive(false);
        }

        _currentScenario = scenario;
        _currentIndex = 0;

        // Atur background dialog: nonaktif untuk skenario awal (Duduk/Toilet), Enemy Kloningan (1, 2, Mati), Enemy Real (Dialog 1 & Battle), dan Win, aktif untuk setelah skenario
        if (scenario == ScenarioType.Duduk || scenario == ScenarioType.Toilet || 
            scenario == ScenarioType.EnemyKloning1 || scenario == ScenarioType.EnemyKloning2 || 
            scenario == ScenarioType.EnemyKloningMati || scenario == ScenarioType.EnemyRealDialogue || 
            scenario == ScenarioType.EnemyRealBattle || scenario == ScenarioType.Win)
        {
            SetDialogBackgroundActive(false);
        }
        else if (scenario == ScenarioType.SetelahDuduk || scenario == ScenarioType.SetelahToilet)
        {
            SetDialogBackgroundActive(true);
        }

        ClearInactiveText();
        DisplayCurrentText();
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan GameObject background dialog.
    /// </summary>
    public void SetDialogBackgroundActive(bool active)
    {
        if (_dialogBackground != null)
        {
            _dialogBackground.SetActive(active);
        }
    }

    // Overload untuk kompatibilitas
    public void StartDialogue(ScenarioType scenario) => StartDialogue(scenario, null);
    public void StartDialogue() => StartDialogue(_defaultScenario, null);

    private void HandleInput()
    {
        // Jangan proses input jika sedang dalam masa transisi layar atau dialog sedang beralih
        if (_isTransitioning) return;
        if (Transition.Instance != null && Transition.Instance.IsTransitioning) return;

        // Lanjut ke teks berikutnya atau lewati animasi mengetik dengan tombol Spasi atau Klik Kiri Mouse
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (_isTyping)
            {
                // Kondisi 1: Jika animasi mengetik belum selesai, tampilkan langsung seluruh teks kalimat ini
                SkipTypewriter();
            }
            else
            {
                // Kondisi 2: Jika animasi mengetik sudah selesai, lanjut ke teks berikutnya
                _currentIndex++;
                DisplayCurrentText();
            }
        }
    }

    private TMP_Text GetActiveTextMesh()
    {
        if (_dialogText != null) return _dialogText;

        if (_currentScenario == ScenarioType.Toilet || _currentScenario == ScenarioType.SetelahToilet)
        {
            return _toiletDialogText != null ? _toiletDialogText : _dudukDialogText;
        }
        return _dudukDialogText != null ? _dudukDialogText : _toiletDialogText;
    }

    private DialogueLine[] GetActiveLines()
    {
        switch (_currentScenario)
        {
            case ScenarioType.Duduk:
                return _dudukDialogLines;
            case ScenarioType.Toilet:
                if (GameManager.Instance != null && GameManager.Instance.LoopCount == 0 && _toiletInitialDialogLines != null && _toiletInitialDialogLines.Length > 0)
                {
                    return _toiletInitialDialogLines;
                }
                return _toiletDialogLines;
            case ScenarioType.SetelahDuduk:
                return _setelahDudukDialogLines;
            case ScenarioType.SetelahToilet:
                return _setelahToiletDialogLines;
            case ScenarioType.EnemyKloning1:
                return _enemyKloning1DialogLines;
            case ScenarioType.EnemyKloning2:
                if (_enemyKloning2DialogLines != null && _enemyKloning2DialogLines.Length > 0)
                {
                    return _enemyKloning2DialogLines;
                }
                return _enemyKloning1DialogLines;
            case ScenarioType.EnemyKloningMati:
                return _enemyKloningMatiDialogLines;
            case ScenarioType.EnemyRealDialogue:
                return _enemyRealDialogLines;
            case ScenarioType.EnemyRealBattle:
                return _enemyRealBattleDialogLines;
            case ScenarioType.Win:
                return _winDialogLines;
            default:
                return _dudukDialogLines;
        }
    }

    private void ClearInactiveText()
    {
        if (_toiletDialogText != null && _dudukDialogText != null && _toiletDialogText != _dudukDialogText)
        {
            if (_currentScenario == ScenarioType.Duduk || _currentScenario == ScenarioType.SetelahDuduk)
            {
                _toiletDialogText.text = "";
            }
            else
            {
                _dudukDialogText.text = "";
            }
        }
    }

    private void DisplayCurrentText()
    {
        DialogueLine[] lines = GetActiveLines();

        // Jika seluruh teks dalam skenario sudah selesai, lanjut ke tahap berikutnya
        if (lines == null || lines.Length == 0 || _currentIndex >= lines.Length)
        {
            if (!_isTransitioning)
            {
                _isTransitioning = true;
                EndCurrentScenario();
            }
            return;
        }

        DialogueLine currentLine = lines[_currentIndex];

        // 1. Tampilkan nama karakter pada Name Text (TMP) (Yumo untuk ekspresi Yumo & jam tangan, Kurotsuki untuk Kurotsuki)
        if (_nameText != null)
        {
            _nameText.gameObject.SetActive(true);
            _nameText.text = GetSpeakerDisplayName(currentLine.Speaker);
        }

        // 2. Aktifkan Image karakter yang sesuai berdasarkan dropdown
        UpdateSpeakerVisual(currentLine.Speaker);

        // 3. Putar animasi mengetik untuk isi teks
        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
        }
        _typingCoroutine = StartCoroutine(TypewriterRoutine(currentLine.Text));
    }

    private string GetSpeakerDisplayName(Speaker speaker)
    {
        return (speaker == Speaker.Kurotsuki) ? "Kurotsuki" : "Yumo";
    }

    private void UpdateSpeakerVisual(Speaker speaker)
    {
        if (_yumoDefaultImage != null) _yumoDefaultImage.gameObject.SetActive(speaker == Speaker.YumoDefault);
        if (_yumoMarahImage != null) _yumoMarahImage.gameObject.SetActive(speaker == Speaker.YumoMarah);
        if (_yumoPanikImage != null) _yumoPanikImage.gameObject.SetActive(speaker == Speaker.YumoPanik);
        if (_yumoSenangImage != null) _yumoSenangImage.gameObject.SetActive(speaker == Speaker.YumoSenang);
        if (_kurotsukiImage != null) _kurotsukiImage.gameObject.SetActive(speaker == Speaker.Kurotsuki);

        if (_jamTanganAntikImage != null)
        {
            bool isJam = (speaker == Speaker.JamTanganAntik || 
                          speaker == Speaker.JamTanganAntikJam10 || 
                          speaker == Speaker.JamTanganAntikJam12);
            _jamTanganAntikImage.gameObject.SetActive(isJam);

            if (isJam)
            {
                if (speaker == Speaker.JamTanganAntikJam10 && _jamTanganAntikJam10Sprite != null)
                {
                    _jamTanganAntikImage.sprite = _jamTanganAntikJam10Sprite;
                }
                else if (speaker == Speaker.JamTanganAntikJam12 && _jamTanganAntikJam12Sprite != null)
                {
                    _jamTanganAntikImage.sprite = _jamTanganAntikJam12Sprite;
                }
                else if (_jamTanganAntikJam10Sprite != null)
                {
                    _jamTanganAntikImage.sprite = _jamTanganAntikJam10Sprite;
                }
            }
        }
    }

    private void HideAllCharacterImages()
    {
        if (_yumoDefaultImage != null) _yumoDefaultImage.gameObject.SetActive(false);
        if (_yumoMarahImage != null) _yumoMarahImage.gameObject.SetActive(false);
        if (_yumoPanikImage != null) _yumoPanikImage.gameObject.SetActive(false);
        if (_yumoSenangImage != null) _yumoSenangImage.gameObject.SetActive(false);
        if (_kurotsukiImage != null) _kurotsukiImage.gameObject.SetActive(false);
        if (_jamTanganAntikImage != null) _jamTanganAntikImage.gameObject.SetActive(false);
    }

    private IEnumerator TypewriterRoutine(string fullText)
    {
        _isTyping = true;
        TMP_Text activeText = GetActiveTextMesh();

        if (activeText != null)
        {
            activeText.text = "";

            if (!string.IsNullOrEmpty(fullText))
            {
                for (int i = 0; i < fullText.Length; i++)
                {
                    activeText.text += fullText[i];
                    yield return new WaitForSeconds(_typingSpeed);
                }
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

        TMP_Text activeText = GetActiveTextMesh();
        DialogueLine[] lines = GetActiveLines();

        if (activeText != null && lines != null && _currentIndex < lines.Length)
        {
            activeText.text = lines[_currentIndex].Text ?? "";
        }

        _isTyping = false;
    }

    /// <summary>
    /// Menangani akhir dari skenario dialog yang sedang aktif.
    /// </summary>
    private void EndCurrentScenario()
    {
        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
        }

        HideAllCharacterImages();
        SetDialogBackgroundActive(false);

        System.Action callback = _onDialogueCompleteCallback;
        _onDialogueCompleteCallback = null;

        if (GameManager.Instance != null)
        {
            if (_currentScenario == ScenarioType.Duduk)
            {
                GameManager.Instance.OnSittingScenarioFinished();
            }
            else if (_currentScenario == ScenarioType.Toilet)
            {
                GameManager.Instance.OnToiletScenarioFinished();
            }
            else if (_currentScenario == ScenarioType.EnemyKloning1)
            {
                GameManager.Instance.OnEnemyKloningDialogueFinished();
            }
            else if (_currentScenario == ScenarioType.EnemyKloning2)
            {
                GameManager.Instance.OnEnemyKloning2DialogueFinished();
            }
            else if (_currentScenario == ScenarioType.EnemyKloningMati)
            {
                GameManager.Instance.OnEnemyKloningMatiDialogueFinished();
            }
            else if (_currentScenario == ScenarioType.EnemyRealDialogue)
            {
                GameManager.Instance.OnEnemyRealDialogueFinished();
            }
            else if (_currentScenario == ScenarioType.EnemyRealBattle)
            {
                GameManager.Instance.OnEnemyRealBattleDialogueFinished();
            }
            else if (_currentScenario == ScenarioType.Win)
            {
                GameManager.Instance.OnWinDialogueFinished();
            }
            else
            {
                // SetelahDuduk atau SetelahToilet selesai -> kembali ke gameplay
                GameManager.Instance.EndDialogueScenario();
            }
        }
        else
        {
            // Fallback jika tidak ada GameManager
            gameObject.SetActive(false);

            if (EnemyManager.Instance != null && _currentScenario == ScenarioType.EnemyKloning1)
            {
                EnemyManager.Instance.SpawnEnemyKloning1();
            }
            else if (EnemyManager.Instance != null && _currentScenario == ScenarioType.EnemyKloning2)
            {
                EnemyManager.Instance.ActivateEnemyKloning2AI();
            }
            else if (EnemyManager.Instance != null && _currentScenario == ScenarioType.EnemyRealBattle)
            {
                EnemyManager.Instance.ActivateEnemyRealAI();
            }
            else if (_currentScenario == ScenarioType.EnemyKloningMati)
            {
                EnemyController[] enemies = FindObjectsOfType<EnemyController>();
                for (int i = 0; i < enemies.Length; i++)
                {
                    if (enemies[i] != null && enemies[i].IsDead)
                    {
                        enemies[i].NotifyDeathDialogueFinished();
                    }
                }
            }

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

        callback?.Invoke();
    }

    /// <summary>
    /// Menghentikan paksa sesi dialog reguler yang sedang berjalan (misal saat terpotong oleh Time Loop).
    /// </summary>
    public void ForceStopDialogue()
    {
        StopAllCoroutines();
        _isTyping = false;
        _isTransitioning = false;
        _onDialogueCompleteCallback = null;
        HideAllCharacterImages();
        SetDialogBackgroundActive(false);
        gameObject.SetActive(false);
    }
}
