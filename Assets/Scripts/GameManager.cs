using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Prologue Settings")]
    [Tooltip("GameObject root prolog (berisi semua UI prolog dan komponen PrologManager).")]
    [SerializeField] private GameObject _prologueObject;

    [Header("Transition Settings")]
    [Tooltip("Komponen Transition untuk memutar animasi Fade In dan Fade Out saat berpindah dari prolog ke gameplay.")]
    [SerializeField] private Transition _transition;

    [Header("Panel Dialog")]
    [Tooltip("GameObject panel UI untuk seluruh dialog skenario (Duduk, Toilet, dll).")]
    [SerializeField] private GameObject _dialoguePanel;

    [Header("Player Reference")]
    [Tooltip("Referensi ke PlayerController. Jika kosong, akan otomatis dicari di scene.")]
    [SerializeField] private PlayerController _player;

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

        FindPlayerIfNeeded();
        FindTransitionIfNeeded();
    }

    private void Start()
    {
        FindPlayerIfNeeded();
        FindTransitionIfNeeded();

        // Pastikan transisi dalam keadaan nonaktif di awal
        if (_transition != null)
        {
            _transition.gameObject.SetActive(false);
        }

        // Pastikan panel dialog nonaktif di awal
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        // Saat game pertama kali dimulai, masuk ke prolog terlebih dahulu jika ada
        if (_prologueObject != null)
        {
            StartPrologueFlow();
        }
        else
        {
            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.SetClockIconActive(true);
            }
            StartGameplayFlow();
        }
    }

    private void StartPrologueFlow()
    {
        // Nonaktifkan player dan seluruh input gameplay saat prolog berlangsung
        SetPlayerActive(false);

        _prologueObject.SetActive(true);

        PrologManager prologManager = GetPrologManager();
        if (prologManager != null)
        {
            prologManager.StartPrologue();
        }
    }

    /// <summary>
    /// Mengambil komponen PrologManager dari referensi GameObject prolog.
    /// </summary>
    public PrologManager GetPrologManager()
    {
        if (_prologueObject == null) return null;
        PrologManager pm = _prologueObject.GetComponent<PrologManager>();
        if (pm == null)
        {
            pm = _prologueObject.GetComponentInChildren<PrologManager>(true);
        }
        return pm;
    }

    /// <summary>
    /// Dipanggil saat dialog awal prolog selesai untuk memutar transisi Fade In/Out menuju Dialog Jam.
    /// </summary>
    public void StartClockDialogueTransition()
    {
        SetPlayerActive(false);

        if (_transition != null)
        {
            _transition.PlayFadeInOut(
                onBlackScreen: () =>
                {
                    // Di tengah transisi (layar tertutup hitam):
                    // 1. Aktifkan ikon jam
                    if (TimeManager.Instance != null)
                    {
                        TimeManager.Instance.SetClockIconActive(true);
                    }

                    // 2. Siapkan visual Dialog Jam (sembunyikan gambar karakter, aktifkan panel image jam tangan & textbox)
                    PrologManager pm = GetPrologManager();
                    if (pm != null)
                    {
                        pm.SetupClockDialogueVisuals();
                    }
                },
                onComplete: () =>
                {
                    // Setelah transisi selesai, mulai teks Dialog Jam dan update jam ke 15:30 (setengah 4 sore)
                    PrologManager pm = GetPrologManager();
                    if (pm != null)
                    {
                        pm.StartClockDialogue();
                    }
                }
            );
        }
        else
        {
            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.SetClockIconActive(true);
            }

            PrologManager pm = GetPrologManager();
            if (pm != null)
            {
                pm.SetupClockDialogueVisuals();
                pm.StartClockDialogue();
            }
        }
    }

    /// <summary>
    /// Dipanggil saat seluruh rangkaian prolog (termasuk dialog jam) selesai untuk masuk ke gameplay utama.
    /// </summary>
    public void CompletePrologue()
    {
        // Tetap pastikan player dan input nonaktif selama animasi transisi berjalan
        SetPlayerActive(false);

        if (_transition != null)
        {
            _transition.PlayFadeInOut(
                onBlackScreen: () =>
                {
                    // Saat layar sedang tertutup penuh hitam, sembunyikan UI prolog
                    if (_prologueObject != null)
                    {
                        _prologueObject.SetActive(false);
                    }

                    if (TimeManager.Instance != null)
                    {
                        TimeManager.Instance.SetClockIconActive(true);
                    }
                },
                onComplete: () =>
                {
                    // Update jam menjadi jam 10 malam (10:00 PM) setelah transisi prolog selesai
                    if (TimeManager.Instance != null)
                    {
                        TimeManager.Instance.SetTimeTo10PM();
                    }

                    // Saat Fade Out selesai seluruhnya, mulai gameplay dan aktifkan player
                    StartGameplayFlow();
                }
            );
        }
        else
        {
            if (_prologueObject != null)
            {
                _prologueObject.SetActive(false);
            }

            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.SetClockIconActive(true);
                TimeManager.Instance.SetTimeTo10PM();
            }

            StartGameplayFlow();
        }
    }

    /// <summary>
    /// Memulai skenario duduk kursi: nonaktifkan player & input, putar transisi Fade In, lalu buka panel dialog.
    /// </summary>
    public void StartSittingScenario()
    {
        if (TriggerInteract.Instance != null)
        {
            TriggerInteract.Instance.DisableAllTriggers();
        }
        StartScenarioInternal(Dialogue.ScenarioType.Duduk);
    }

    /// <summary>
    /// Memulai skenario toilet (bersembunyi): nonaktifkan player & input, putar transisi Fade In, lalu buka panel dialog.
    /// </summary>
    public void StartToiletScenario()
    {
        if (TriggerInteract.Instance != null)
        {
            TriggerInteract.Instance.DisableAllTriggers();
        }
        StartScenarioInternal(Dialogue.ScenarioType.Toilet);
    }

    /// <summary>
    /// Dipanggil saat dialog Skenario Duduk selesai: memutar transisi, mengubah sprite gerbong menjadi tidur,
    /// meloncatkan waktu ke 23:50 (karena player ikut ketiduran), lalu membuka dialog Setelah Skenario Duduk.
    /// </summary>
    public void OnSittingScenarioFinished()
    {
        SetPlayerActive(false);

        // Sembunyikan panel dialog sebelum memutar transisi
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        if (_transition != null)
        {
            _transition.PlayFadeInOut(
                onBlackScreen: () =>
                {
                    // Ubah sprite kereta menjadi sprite penumpang tidur
                    if (TrainSpriteController.Instance != null)
                    {
                        TrainSpriteController.Instance.ApplySleepingSprites();
                    }

                    // Waktu loncat ke 23:50
                    if (TimeManager.Instance != null)
                    {
                        TimeManager.Instance.SetTime(23, 50);
                    }
                },
                onComplete: () =>
                {
                    // Lanjut ke dialog Setelah Skenario Duduk
                    OpenDialoguePanel(Dialogue.ScenarioType.SetelahDuduk);
                }
            );
        }
        else
        {
            if (TrainSpriteController.Instance != null)
            {
                TrainSpriteController.Instance.ApplySleepingSprites();
            }

            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.SetTime(23, 50);
            }

            OpenDialoguePanel(Dialogue.ScenarioType.SetelahDuduk);
        }
    }

    /// <summary>
    /// Dipanggil saat dialog Skenario Toilet selesai: memutar transisi, mengubah sprite gerbong menjadi tidur,
    /// meloncatkan waktu ke 22:45 (karena player sembunyi sampai sihir iblis selesai), lalu membuka dialog Setelah Skenario Toilet.
    /// </summary>
    public void OnToiletScenarioFinished()
    {
        SetPlayerActive(false);

        // Sembunyikan panel dialog sebelum memutar transisi
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        if (_transition != null)
        {
            _transition.PlayFadeInOut(
                onBlackScreen: () =>
                {
                    // Ubah sprite kereta menjadi sprite penumpang tidur
                    if (TrainSpriteController.Instance != null)
                    {
                        TrainSpriteController.Instance.ApplySleepingSprites();
                    }

                    // Waktu loncat ke 22:45
                    if (TimeManager.Instance != null)
                    {
                        TimeManager.Instance.SetTime(22, 45);
                    }
                },
                onComplete: () =>
                {
                    // Lanjut ke dialog Setelah Skenario Toilet
                    OpenDialoguePanel(Dialogue.ScenarioType.SetelahToilet);
                }
            );
        }
        else
        {
            if (TrainSpriteController.Instance != null)
            {
                TrainSpriteController.Instance.ApplySleepingSprites();
            }

            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.SetTime(22, 45);
            }

            OpenDialoguePanel(Dialogue.ScenarioType.SetelahToilet);
        }
    }

    private void StartScenarioInternal(Dialogue.ScenarioType scenarioType)
    {
        // Nonaktifkan pergerakan player dan input saat skenario berlangsung
        SetPlayerActive(false);

        // Langsung tampilkan dialog skenario (Duduk atau Toilet) saat player menekan E
        OpenDialoguePanel(scenarioType);
    }

    private void OpenDialoguePanel(Dialogue.ScenarioType scenarioType)
    {
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(true);

            Dialogue dialogue = _dialoguePanel.GetComponent<Dialogue>();
            if (dialogue == null)
            {
                dialogue = _dialoguePanel.GetComponentInChildren<Dialogue>(true);
            }

            if (dialogue != null)
            {
                dialogue.StartDialogue(scenarioType);
            }
        }
    }

    /// <summary>
    /// Mengakhiri skenario dialog: tutup panel dan kembalikan ke gameplay biasa.
    /// </summary>
    public void EndDialogueScenario()
    {
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        // Aktifkan kembali player dan seluruh input pergerakannya
        SetPlayerActive(true);
    }

    // Alias untuk kompatibilitas script lain
    public void EndSittingScenario() => EndDialogueScenario();

    private void StartGameplayFlow()
    {
        // Aktifkan kembali player dan seluruh input pergerakannya
        SetPlayerActive(true);
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan pergerakan player dan input gameplay.
    /// </summary>
    public void SetPlayerActive(bool isActive)
    {
        FindPlayerIfNeeded();

        if (_player != null)
        {
            _player.enabled = isActive;

            Rigidbody2D rb = _player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
            }
        }

        if (GameInput.Instance != null)
        {
            GameInput.Instance.SetInputActive(isActive);
        }
    }

    private void FindPlayerIfNeeded()
    {
        if (_player == null)
        {
            _player = FindObjectOfType<PlayerController>();
        }
    }

    private void FindTransitionIfNeeded()
    {
        if (_transition == null)
        {
            _transition = FindObjectOfType<Transition>(true);
        }
    }
}
