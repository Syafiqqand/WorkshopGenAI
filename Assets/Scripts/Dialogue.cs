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
        EnemyRealBattle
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

    [Header("Background Dialog")]
    [Tooltip("GameObject background dialog yang dapat diaktifkan atau dinonaktifkan (misal nonaktif di Duduk/Toilet awal, dan aktif di Setelah Skenario).")]
    [SerializeField] private GameObject _dialogBackground;

    [Tooltip("Opsional fallback: referensi teks khusus skenario duduk (jika sebelumnya sudah di-assign).")]
    [SerializeField] private TMP_Text _dudukDialogText;

    [Tooltip("Opsional fallback: referensi teks khusus skenario toilet (jika sebelumnya sudah di-assign).")]
    [SerializeField] private TMP_Text _toiletDialogText;

    [Header("Skenario Duduk")]
    [Tooltip("Daftar dialog untuk Skenario Duduk.")]
    [SerializeField] private DialogueLine[] _dudukDialogLines;

    [Header("Skenario Toilet")]
    [Tooltip("Daftar dialog untuk Skenario Toilet.")]
    [SerializeField] private DialogueLine[] _toiletDialogLines;

    [Header("Setelah skenario duduk")]
    [Tooltip("Daftar dialog setelah Skenario Duduk.")]
    [SerializeField] private DialogueLine[] _setelahDudukDialogLines;

    [Header("Setelah Skenario Toilet")]
    [Tooltip("Daftar dialog setelah Skenario Toilet.")]
    [SerializeField] private DialogueLine[] _setelahToiletDialogLines;

    [Header("Enemy Kloningan 1")]
    [Tooltip("Daftar dialog untuk skenario Enemy Kloningan 1.")]
    [SerializeField] private DialogueLine[] _enemyKloning1DialogLines;

    [Header("Enemy Kloningan 2")]
    [Tooltip("Daftar dialog untuk skenario Enemy Kloningan 2.")]
    [SerializeField] private DialogueLine[] _enemyKloning2DialogLines;

    [Header("Dialog Enemy Kloning Mati")]
    [Tooltip("Daftar dialog saat enemy kloning mati / berhasil dikalahkan.")]
    [SerializeField] private DialogueLine[] _enemyKloningMatiDialogLines;

    [Header("Dialog Menuju Enemy Real (Trigger 1)")]
    [Tooltip("Daftar dialog player saat menyentuh trigger pertama kemunculan Enemy Real (tanpa background).")]
    [SerializeField] private DialogueLine[] _enemyRealDialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.YumoPanik, Text = "Hawa ini berbeda dari sebelumnya... Ini pasti sosok aslinya!" }
    };

    [Header("Dialog Enemy Real Muncul (Sebelum Final Battle)")]
    [Tooltip("Daftar dialog saat Enemy Real muncul dan melakukan serangan kejutan, sebelum final battle dimulai (tanpa background).")]
    [SerializeField] private DialogueLine[] _enemyRealBattleDialogLines = new DialogueLine[]
    {
        new DialogueLine { Speaker = Speaker.Kurotsuki, Text = "Kukuku... kamu berhasil menghabisi tiruanku. Tapi hadapi aku yang sebenarnya!" },
        new DialogueLine { Speaker = Speaker.YumoMarah, Text = "Akhirnya kamu menampakkan diri, Kurotsuki! Kita selesaikan ini sekarang!" }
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
    /// Memulai skenario dialog tertentu (Duduk, Toilet, SetelahDuduk, SetelahToilet).
    /// </summary>
    public void StartDialogue(ScenarioType scenario)
    {
        _isTransitioning = false;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPlayerActive(false);
        }

        _currentScenario = scenario;
        _currentIndex = 0;

        // Atur background dialog: nonaktif untuk skenario awal (Duduk/Toilet), Enemy Kloningan (1, 2, Mati), dan Enemy Real (Dialog 1 & Battle), aktif untuk setelah skenario
        if (scenario == ScenarioType.Duduk || scenario == ScenarioType.Toilet || scenario == ScenarioType.EnemyKloning1 || scenario == ScenarioType.EnemyKloning2 || scenario == ScenarioType.EnemyKloningMati || scenario == ScenarioType.EnemyRealDialogue || scenario == ScenarioType.EnemyRealBattle)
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
    public void StartDialogue() => StartDialogue(_defaultScenario);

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

        // 1. Tampilkan nama karakter pada Name Text (TMP) (Yumo untuk ekspresi Yumo, Kurotsuki untuk Kurotsuki)
        if (_nameText != null)
        {
            _nameText.gameObject.SetActive(true);
            _nameText.text = GetSpeakerDisplayName(currentLine.Speaker);
        }

        // 2. Aktifkan Image karakter yang sesuai berdasarkan dropdown (Yumo Default, Marah, Panik, Senang, atau Kurotsuki)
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
    }

    private void HideAllCharacterImages()
    {
        if (_yumoDefaultImage != null) _yumoDefaultImage.gameObject.SetActive(false);
        if (_yumoMarahImage != null) _yumoMarahImage.gameObject.SetActive(false);
        if (_yumoPanikImage != null) _yumoPanikImage.gameObject.SetActive(false);
        if (_yumoSenangImage != null) _yumoSenangImage.gameObject.SetActive(false);
        if (_kurotsukiImage != null) _kurotsukiImage.gameObject.SetActive(false);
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
    }

    /// <summary>
    /// Menghentikan paksa sesi dialog reguler yang sedang berjalan (misal saat terpotong oleh Time Loop).
    /// </summary>
    public void ForceStopDialogue()
    {
        StopAllCoroutines();
        _isTyping = false;
        _isTransitioning = false;
        HideAllCharacterImages();
        SetDialogBackgroundActive(false);
        gameObject.SetActive(false);
    }
}
