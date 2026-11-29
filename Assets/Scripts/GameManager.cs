using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    /// <summary>
    /// Event yang dipanggil saat dialog kematian enemy kloning telah selesai dibaca.
    /// </summary>
    public static event System.Action OnEnemyDeathDialogueFinished;

    [Header("Prologue Settings")]
    [InspectorName("Skip Prolog")]
    [Tooltip("Jika dicentang, game akan langsung masuk ke gameplay tanpa memutar prolog.")]
    [SerializeField] private bool _skipProlog = false;

    [Tooltip("GameObject root prolog (berisi semua UI prolog dan komponen PrologManager).")]
    [SerializeField] private GameObject _prologueObject;

    [Header("Transition Settings")]
    [Tooltip("Komponen Transition untuk memutar animasi Fade In dan Fade Out saat berpindah dari prolog ke gameplay.")]
    [SerializeField] private Transition _transition;

    [Header("Panel Dialog")]
    [Tooltip("GameObject panel UI untuk seluruh dialog skenario (Duduk, Toilet, dll).")]
    [SerializeField] private GameObject _dialoguePanel;

    [Header("Win Panel")]
    [Tooltip("GameObject Panel Win yang berada di hirarki (berisi Image dan Animator dengan animasi Fade In).")]
    [SerializeField] private GameObject _winPanel;

    [Tooltip("Jeda waktu sebelum panel Win muncul setelah Enemy Real kalah (detik). Selama jeda ini, input player sudah mati.")]
    [SerializeField] private float _winPanelDelay = 2.0f;

    [Tooltip("Durasi panel Win aktif sebelum teks 'Press F to return to Main Menu' muncul (detik).")]
    [SerializeField] private float _winDisplayDuration = 3.0f;

    [Tooltip("Objek teks 'Press \"F\" to return to Main Menu' pada Panel Win.")]
    [SerializeField] private TMP_Text _winPromptText;

    [Tooltip("Durasi setengah siklus kedip teks prompt Win (detik). Makin besar makin lama kedipnya.")]
    [SerializeField] private float _winPromptBlinkHalfPeriod = 1.1f;

    [Tooltip("Nama scene Main Menu yang akan dimuat setelah kemenangan.")]
    [SerializeField] private string _mainMenuSceneName = "MainMenu";

    [Header("Player Death Game Over")]
    [Tooltip("GameObject Panel Game Over saat player kehabisan HP ('GameOver(Player Mati)').")]
    [SerializeField] private GameObject _playerDeathGameOverPanel;

    [Header("Tutorial UI Settings")]
    [Tooltip("Komponen atau GameObject Tutorial UI yang akan aktif setelah prolog selesai.")]
    [SerializeField] private TutorialUI _tutorialUI;

    [Header("Objective UI Settings")]
    [Tooltip("Komponen ObjectiveManager untuk menampilkan teks tujuan / step pemain.")]
    [SerializeField] private ObjectiveManager _objectiveManager;

    public GameObject WinPanel => _winPanel;
    public float WinPanelDelay => _winPanelDelay;
    public float WinDisplayDuration => _winDisplayDuration;
    public string MainMenuSceneName => _mainMenuSceneName;
    public GameObject PlayerDeathGameOverPanel => _playerDeathGameOverPanel;
    public TutorialUI TutorialUI => _tutorialUI;
    public ObjectiveManager ObjectiveManager => _objectiveManager;

    [Header("Player Reference")]
    [Tooltip("Referensi ke PlayerController. Jika kosong, akan otomatis dicari di scene.")]
    [SerializeField] private PlayerController _player;

    private bool _isClockTransitionRunning = false;
    private bool _isPrologueCompleteRunning = false;
    private bool _isScenarioTransitionRunning = false;
    private bool _hasAnyKloningDied = false;
    private bool _playEntryFadeOutOnStart = false;

    public bool HasAnyKloningDied => _hasAnyKloningDied;

    public bool SkipProlog
    {
        get => _skipProlog;
        set => _skipProlog = value;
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

        if (_skipProlog && _prologueObject != null)
        {
            _prologueObject.SetActive(false);
        }

        FindPlayerIfNeeded();
        FindTransitionIfNeeded();

        _playEntryFadeOutOnStart = MainMenuManager.ConsumeEntryFadeOutFlag();
        if (_playEntryFadeOutOnStart && _transition != null)
        {
            _transition.SetBlackScreenImmediate();
        }
    }

    private void Start()
    {
        FindPlayerIfNeeded();
        FindTransitionIfNeeded();
        FindPlayerDeathGameOverPanelIfNeeded();
        FindTutorialUIIfNeeded();
        FindObjectiveManagerIfNeeded();

        // Pastikan transisi dalam keadaan nonaktif di awal, kecuali baru berpindah dari Main Menu
        if (_transition != null && !_playEntryFadeOutOnStart)
        {
            _transition.gameObject.SetActive(false);
        }

        // Pastikan panel dialog nonaktif di awal
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        // Pastikan panel GameOver player mati nonaktif di awal
        if (_playerDeathGameOverPanel != null)
        {
            _playerDeathGameOverPanel.SetActive(false);
        }

        // Pastikan Tutorial UI nonaktif di awal saat prolog berjalan
        if (_tutorialUI != null)
        {
            _tutorialUI.gameObject.SetActive(false);
        }

        // Pastikan Panel Tujuan nonaktif saat prolog berjalan
        if (!_skipProlog && _objectiveManager != null)
        {
            _objectiveManager.HidePanel();
        }

        if (_playEntryFadeOutOnStart && _transition != null)
        {
            _playEntryFadeOutOnStart = false;

            if (_skipProlog || _prologueObject == null)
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

                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayBgm(AudioManager.BgmType.AfterPrologue);
                }

                _transition.PlayFadeOut(onComplete: () => StartGameplayFlow());
            }
            else
            {
                SetPlayerActive(false);
                _prologueObject.SetActive(true);

                PrologManager prologManager = GetPrologManager();
                if (prologManager != null)
                {
                    // Sembunyikan karakter, bg dialog, dan teks dialog agar saat Fade Out hanya BG prolog yang tampil
                    prologManager.PrepareInitialHiddenState();
                }

                _transition.PlayFadeOut(onComplete: () =>
                {
                    StartPrologueFlow();
                });
            }
            return;
        }

        // Saat game pertama kali dimulai, cek apakah prolog dilewati
        if (_skipProlog)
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

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayBgm(AudioManager.BgmType.AfterPrologue);
            }

            StartGameplayFlow();
        }
        else if (_prologueObject != null)
        {
            StartPrologueFlow();
        }
        else
        {
            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.SetClockIconActive(true);
                TimeManager.Instance.SetTimeTo10PM();
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayBgm(AudioManager.BgmType.AfterPrologue);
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
            prologManager.StartPrologue(useInitialDelay: true);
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
        if (_isClockTransitionRunning) return;
        _isClockTransitionRunning = true;

        SetPlayerActive(false);

        if (_transition != null)
        {
            _transition.PlayFadeInOut(
                onBlackScreen: () =>
                {
                    // Di tengah transisi (layar tertutup hitam):
                    // 1. Aktifkan ikon jam dan update waktu ke 15:30 saat layar hitam agar tidak terlihat player
                    if (TimeManager.Instance != null)
                    {
                        TimeManager.Instance.SetClockIconActive(true);
                        TimeManager.Instance.SetTime(15, 30);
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
                    _isClockTransitionRunning = false;

                    // Setelah transisi selesai, mulai teks Dialog Jam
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
            _isClockTransitionRunning = false;

            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.SetClockIconActive(true);
                TimeManager.Instance.SetTime(15, 30);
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
        if (_isPrologueCompleteRunning) return;
        _isPrologueCompleteRunning = true;

        // Tetap pastikan player dan input nonaktif selama animasi transisi berjalan
        SetPlayerActive(false);

        // Langsung putar BGM Setelah Prolog saat transisi setelah prolog dimulai (aktif saat Tutorial UI)
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBgm(AudioManager.BgmType.AfterPrologue);
        }

        if (_transition != null)
        {
            _transition.PlayFadeInOut(
                onBlackScreen: () =>
                {
                    // Saat layar sedang tertutup penuh hitam (di tengah transisi), sembunyikan UI prolog
                    if (_prologueObject != null)
                    {
                        _prologueObject.SetActive(false);
                    }

                    // Update jam ke 10 malam (22:00 / 10:00 PM) saat layar hitam agar tidak terlihat oleh player
                    if (TimeManager.Instance != null)
                    {
                        TimeManager.Instance.SetClockIconActive(true);
                        TimeManager.Instance.SetTimeTo10PM();
                    }
                },
                onComplete: () =>
                {
                    _isPrologueCompleteRunning = false;

                    // Saat Fade Out selesai seluruhnya, cek apakah ada Tutorial UI sebelum memulai gameplay
                    HandlePrologueFinished();
                }
            );
        }
        else
        {
            _isPrologueCompleteRunning = false;

            if (_prologueObject != null)
            {
                _prologueObject.SetActive(false);
            }

            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.SetClockIconActive(true);
                TimeManager.Instance.SetTimeTo10PM();
            }

            HandlePrologueFinished();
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
    /// Dipanggil saat dialog Skenario Duduk selesai: memutar transisi Fade In, jeda 2 detik saat layar hitam
    /// (ubah sprite gerbong & loncat jam ke 23:55 / 11:55 PM), lalu membuka dialog Setelah Skenario Duduk dengan background dialog aktif.
    /// </summary>
    public void OnSittingScenarioFinished()
    {
        if (_isScenarioTransitionRunning) return;
        _isScenarioTransitionRunning = true;

        StartCoroutine(ScenarioTransitionRoutine(Dialogue.ScenarioType.SetelahDuduk, 23, 55));
    }

    /// <summary>
    /// Dipanggil saat dialog Skenario Toilet selesai: memutar transisi Fade In, jeda 2 detik saat layar hitam
    /// (ubah sprite gerbong & loncat jam ke 22:45), lalu membuka dialog Setelah Skenario Toilet dengan background dialog aktif.
    /// </summary>
    public void OnToiletScenarioFinished()
    {
        if (_isScenarioTransitionRunning) return;
        _isScenarioTransitionRunning = true;

        StartCoroutine(ScenarioTransitionRoutine(Dialogue.ScenarioType.SetelahToilet, 22, 45));
    }

    private IEnumerator ScenarioTransitionRoutine(Dialogue.ScenarioType afterScenario, int targetHour, int targetMinute)
    {
        // Pastikan player dan seluruh input gameplay tetap nonaktif
        SetPlayerActive(false);

        // Sembunyikan panel dialog skenario pertama sebelum memutar transisi
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        if (_transition != null)
        {
            bool fadeInCompleted = false;
            // Putar Fade In dan tahan layar tetap hitam
            _transition.PlayFadeIn(onComplete: () => { fadeInCompleted = true; }, deactivateOnComplete: false);

            while (!fadeInCompleted)
            {
                yield return null;
            }

            // Saat layar tertutup hitam penuh (tengah transisi):
            // 1. Ubah sprite kereta menjadi sprite penumpang tertidur
            if (TrainSpriteController.Instance != null)
            {
                TrainSpriteController.Instance.ApplySleepingSprites();
            }

            // Buka akses trigger gerbong atas setelah penumpang tidur
            if (TriggerDoor.Instance != null)
            {
                TriggerDoor.Instance.UnlockRoofAccess();
            }

            // Aktifkan Aura Iblis saat penumpang sudah tidur semua
            if (EnemyManager.Instance != null)
            {
                EnemyManager.Instance.ActivateAuraIblis();
            }

            // 2. Ganti waktu saat layar hitam agar loncatan waktu tidak terlihat sama sekali oleh player
            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.SetTime(targetHour, targetMinute);
            }

            // Mulai BGM Setelah Time Skip (penumpang tertidur & aura iblis muncul)
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayBgm(AudioManager.BgmType.AfterTimeSkip);
            }

            // 3. Jeda 2 detik saat layar hitam sesuai permintaan
            yield return new WaitForSeconds(2f);

            // Buka dialog Setelah Skenario (otomatis mengaktifkan background dialog)
            OpenDialoguePanel(afterScenario);

            // Nonaktifkan GameObject transisi agar panel dialog dan background-nya terlihat
            _transition.gameObject.SetActive(false);

            _isScenarioTransitionRunning = false;
        }
        else
        {
            if (TrainSpriteController.Instance != null)
            {
                TrainSpriteController.Instance.ApplySleepingSprites();
            }

            if (TriggerDoor.Instance != null)
            {
                TriggerDoor.Instance.UnlockRoofAccess();
            }

            if (EnemyManager.Instance != null)
            {
                EnemyManager.Instance.ActivateAuraIblis();
            }

            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.SetTime(targetHour, targetMinute);
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayBgm(AudioManager.BgmType.AfterTimeSkip);
            }

            yield return new WaitForSeconds(2f);

            OpenDialoguePanel(afterScenario);

            _isScenarioTransitionRunning = false;
        }
    }

    private void StartScenarioInternal(Dialogue.ScenarioType scenarioType)
    {
        // Nonaktifkan pergerakan player dan input saat skenario berlangsung
        SetPlayerActive(false);

        // Langsung tampilkan dialog skenario (Duduk atau Toilet) saat player menekan E (tanpa background dialog)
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
    /// Mengakhiri skenario dialog: tutup panel, putar transisi Fade Out untuk kembali ke gameplay, lalu aktifkan player.
    /// </summary>
    public void EndDialogueScenario()
    {
        if (_isScenarioTransitionRunning) return;
        _isScenarioTransitionRunning = true;

        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        // Tetap pastikan player & input nonaktif selama animasi transisi Fade Out berjalan
        SetPlayerActive(false);

        if (_transition != null)
        {
            _transition.PlayFadeOut(onComplete: () =>
            {
                _isScenarioTransitionRunning = false;
                // Setelah fade out selesai seluruhnya, aktifkan kembali player dan seluruh input pergerakannya
                SetPlayerActive(true);
                // Tujuan nomor 2: Temukan sumber aura mencurigakan
                SetObjective(ObjectiveType.FindSuspiciousAura);
            });
        }
        else
        {
            _isScenarioTransitionRunning = false;
            SetPlayerActive(true);
            SetObjective(ObjectiveType.FindSuspiciousAura);
        }
    }

    /// <summary>
    /// Memulai dialog Enemy Kloningan 1 tanpa transisi.
    /// </summary>
    public void StartEnemyKloningDialogue()
    {
        SetPlayerActive(false);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBgm(AudioManager.BgmType.FightKloningan);
        }

        OpenDialoguePanel(Dialogue.ScenarioType.EnemyKloning1);
    }

    /// <summary>
    /// Dipanggil saat dialog Enemy Kloningan 1 selesai: menutup panel dialog tanpa transisi,
    /// memanggil spawn prefab Enemy Kloningan di titik spawn yang ditentukan, lalu mengembalikan kontrol player.
    /// </summary>
    public void OnEnemyKloningDialogueFinished()
    {
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        if (EnemyManager.Instance != null)
        {
            EnemyManager.Instance.DeactivateAuraIblis();
            EnemyManager.Instance.SpawnEnemyKloning1();
        }

        SetPlayerActive(true);
        // Tujuan nomor 3: Kalahkan iblis yang menghadangmu
        SetObjective(ObjectiveType.DefeatBlockingDemon);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBgm(AudioManager.BgmType.FightKloningan);
        }
    }

    /// <summary>
    /// Memulai dialog Enemy Kloningan 2 di atap gerbong.
    /// </summary>
    public void StartEnemyKloning2Dialogue()
    {
        SetPlayerActive(false);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBgm(AudioManager.BgmType.FightKloningan);
        }

        OpenDialoguePanel(Dialogue.ScenarioType.EnemyKloning2);
    }

    /// <summary>
    /// Dipanggil saat dialog Enemy Kloningan 2 selesai: menutup panel dialog,
    /// mengaktifkan AI Enemy Kloningan 2 untuk memulai battle, dan mengembalikan kontrol player.
    /// </summary>
    public void OnEnemyKloning2DialogueFinished()
    {
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        if (EnemyManager.Instance != null)
        {
            EnemyManager.Instance.ActivateEnemyKloning2AI();
        }

        SetPlayerActive(true);
        // Tujuan nomor 3: Kalahkan iblis yang menghadangmu
        SetObjective(ObjectiveType.DefeatBlockingDemon);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBgm(AudioManager.BgmType.FightKloningan);
        }
    }

    /// <summary>
    /// Memulai dialog saat Enemy Kloning berhasil dikalahkan / mati dengan jeda waktu tertentu.
    /// Selama jeda dan selama dialog berlangsung, kontrol player dinonaktifkan.
    /// </summary>
    public void StartEnemyKloningMatiDialogue(float delay = 2.0f)
    {
        // Langsung nonaktifkan input dan pergerakan player seketika musuh mati
        SetPlayerActive(false);

        if (delay > 0f)
        {
            StartCoroutine(EnemyKloningMatiDialogueRoutine(delay));
        }
        else
        {
            OpenDialoguePanel(Dialogue.ScenarioType.EnemyKloningMati);
        }
    }

    private IEnumerator EnemyKloningMatiDialogueRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        OpenDialoguePanel(Dialogue.ScenarioType.EnemyKloningMati);
    }

    /// <summary>
    /// Dipanggil saat dialog Enemy Kloning Mati selesai: menutup panel dialog,
    /// memberi tahu musuh agar menghilang 1 detik kemudian, dan mengembalikan kontrol player.
    /// </summary>
    public void OnEnemyKloningMatiDialogueFinished()
    {
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        NotifyKloningDied();

        OnEnemyDeathDialogueFinished?.Invoke();

        // Notifikasi langsung semua EnemyController yang sedang mati
        EnemyController[] enemies = FindObjectsOfType<EnemyController>();
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null && enemies[i].IsDead)
            {
                enemies[i].NotifyDeathDialogueFinished();
            }
        }

        SetPlayerActive(true);
        // Tujuan nomor 4: Cari tubuh asli iblis di atap atau gerbong lain
        SetObjective(ObjectiveType.FindRealBody);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBgm(AudioManager.BgmType.AfterTimeSkip);
        }
    }

    /// <summary>
    /// Mencatat bahwa setidaknya satu kloningan enemy telah berhasil dikalahkan.
    /// </summary>
    public void NotifyKloningDied()
    {
        _hasAnyKloningDied = true;
        if (EnemyManager.Instance != null && !EnemyManager.Instance.HasAnyKloningDied)
        {
            EnemyManager.Instance.NotifyKloningDied();
        }
    }

    /// <summary>
    /// Memulai dialog player saat menyentuh trigger kemunculan Enemy Real (tanpa background).
    /// </summary>
    public void StartEnemyRealDialogue()
    {
        SetPlayerActive(false);
        OpenDialoguePanel(Dialogue.ScenarioType.EnemyRealDialogue);
    }

    /// <summary>
    /// Dipanggil saat dialog menuju Enemy Real selesai: menutup panel dialog dan mengembalikan kontrol player.
    /// </summary>
    public void OnEnemyRealDialogueFinished()
    {
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }
        SetPlayerActive(true);
    }

    /// <summary>
    /// Memulai dialog setelah Enemy Real melancarkan serangan kejutan (tanpa background).
    /// </summary>
    public void StartEnemyRealBattleDialogue()
    {
        SetPlayerActive(false);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBgm(AudioManager.BgmType.FightKurotsuki);
        }

        OpenDialoguePanel(Dialogue.ScenarioType.EnemyRealBattle);
    }

    /// <summary>
    /// Dipanggil saat dialog konfrontasi Enemy Real selesai: menutup panel dialog,
    /// mengaktifkan kembali kontrol player dan AI Enemy Real untuk memulai final battle.
    /// </summary>
    public void OnEnemyRealBattleDialogueFinished()
    {
        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        if (EnemyManager.Instance != null)
        {
            EnemyManager.Instance.ActivateEnemyRealAI();
        }

        SetPlayerActive(true);
        // Tujuan nomor 5: Kalahkan Kurotsuki
        SetObjective(ObjectiveType.DefeatKurotsuki);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBgm(AudioManager.BgmType.FightKurotsuki);
        }
    }

    private int _loopCount = 0;
    public int LoopCount => _loopCount;

    private bool _isTimeLoopRunning = false;
    public bool IsTimeLoopRunning => _isTimeLoopRunning;

    /// <summary>
    /// Memulai alur Time Loop saat jam 00:00 AM atau dipanggil manual.
    /// Menghentikan seluruh aktivitas yang sedang berjalan dan memutar urutan Time Loop.
    /// </summary>
    public void TriggerTimeLoop()
    {
        if (_isTimeLoopRunning) return;
        _isTimeLoopRunning = true;

        StartCoroutine(TimeLoopSequenceRoutine());
    }

    private IEnumerator TimeLoopSequenceRoutine()
    {
        // =========================================================================
        // LANGKAH 1: Jam 00:00 AM -> Input player dan AI enemy mati seketika
        // (apapun yang sedang dilakukan player atau musuh, dialog biasa langsung terhenti)
        // =========================================================================
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.IsTimeRunning = false;
        }

        SetPlayerActive(false);

        // Sembunyikan panel tujuan selama urutan time loop berlangsung
        HideObjective();

        // Hentikan paksa seluruh dialog reguler
        Dialogue[] activeDialogues = FindObjectsOfType<Dialogue>(true);
        for (int i = 0; i < activeDialogues.Length; i++)
        {
            if (activeDialogues[i] != null)
            {
                activeDialogues[i].ForceStopDialogue();
            }
        }

        // Matikan AI serta hentikan seluruh musuh di scene
        EnemyController[] enemies = FindObjectsOfType<EnemyController>();
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null)
            {
                enemies[i].StopAllCoroutines();
                enemies[i].SetAIActive(false);
            }
        }

        // Cari komponen TimeLoopDialogue (aktifkan jika sebelumnya dinonaktifkan di hierarki)
        TimeLoopDialogue timeLoopDiag = TimeLoopDialogue.Instance ?? FindObjectOfType<TimeLoopDialogue>(true);
        if (timeLoopDiag != null)
        {
            timeLoopDiag.gameObject.SetActive(true);
        }

        // Cari Transisi Biasa (Bukan transisi Time Loop)
        FindTransitionIfNeeded();
        Transition regularTrans = _transition;
        if (regularTrans == null)
        {
            Transition[] allTrans = FindObjectsOfType<Transition>(true);
            for (int i = 0; i < allTrans.Length; i++)
            {
                if (allTrans[i] != null && allTrans[i].gameObject.name != "Lose (Time Loop)")
                {
                    regularTrans = allTrans[i];
                    break;
                }
            }
        }

        // Cari Transisi Khusus Time Loop (GameObject "Lose (Time Loop)")
        GameObject timeLoopTransObj = null;
        Transition timeLoopTrans = null;

        if (timeLoopDiag != null && timeLoopDiag.TimeLoopTransitionObject != null)
        {
            timeLoopTransObj = timeLoopDiag.TimeLoopTransitionObject;
        }

        if (timeLoopTransObj == null)
        {
            GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
            for (int i = 0; i < allObjects.Length; i++)
            {
                if (allObjects[i] != null && allObjects[i].scene.isLoaded && allObjects[i].name == "Lose (Time Loop)")
                {
                    timeLoopTransObj = allObjects[i];
                    break;
                }
            }
        }

        if (timeLoopTransObj != null)
        {
            timeLoopTrans = timeLoopTransObj.GetComponent<Transition>() ?? timeLoopTransObj.GetComponentInChildren<Transition>(true);
        }

        // =========================================================================
        // LANGKAH 2: Transisi biasa (Fade In saja dan stay di frame terakhir Fade In)
        // =========================================================================
        // Putar BGM Time Loop sejak layar transisi mulai gelap
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ResetBgmVolumeScaleImmediate();
            AudioManager.Instance.PlayBgm(AudioManager.BgmType.TimeLoop);
        }

        if (regularTrans != null)
        {
            regularTrans.gameObject.SetActive(true);
            bool regFadeInDone = false;
            regularTrans.PlayFadeIn(() => regFadeInDone = true, deactivateOnComplete: false);
            while (!regFadeInDone) yield return null;
        }
        else
        {
            yield return new WaitForSeconds(0.5f);
        }

        // =========================================================================
        // LANGKAH 3: Dialog Time Loop Bagian 1 (di atas layar transisi biasa)
        // =========================================================================
        if (timeLoopDiag != null)
        {
            bool firstDialogDone = false;
            timeLoopDiag.StartFirstDialogueSession(() => firstDialogDone = true);
            while (!firstDialogDone) yield return null;
        }
        else
        {
            yield return new WaitForSeconds(1.0f);
        }

        // =========================================================================
        // LANGKAH 4: Urutan gambar Game Over (1 per 1, 3 detik per gambar, animasi fade in fade out alpha)
        // Seluruh input player nonaktif dan gambar berjalan otomatis sampai selesai.
        // Panel dialog time loop dimatikan agar bersih dan tidak menimpa gambar.
        // =========================================================================
        yield return StartCoroutine(PlayGameOverSequenceRoutine(timeLoopDiag));

        // Matikan transisi biasa (karena transisi time loop yang akan menutupi layar)
        if (regularTrans != null)
        {
            regularTrans.gameObject.SetActive(false);
        }

        // =========================================================================
        // LANGKAH 5: Transisi Time Loop langsung aktif di atas Game Over
        // Gambar Game Over terakhir baru dinonaktifkan di tengah-tengah transisi Fade In dimainkan
        // =========================================================================
        if (timeLoopTrans != null)
        {
            timeLoopTrans.gameObject.SetActive(true);
            timeLoopTrans.transform.SetAsLastSibling();

            bool timeLoopFadeInDone = false;
            timeLoopTrans.PlayFadeIn(() =>
            {
                timeLoopFadeInDone = true;
                if (timeLoopDiag != null) timeLoopDiag.DeactivateAllGameOverImages();
            }, deactivateOnComplete: false);

            // Tunggu hingga di tengah-tengah transisi dimainkan (sekitar 0.4 detik)
            yield return new WaitForSeconds(0.4f);

            // Nonaktifkan gambar Game Over di tengah-tengah transisi
            if (timeLoopDiag != null)
            {
                timeLoopDiag.DeactivateAllGameOverImages();
            }

            // Tunggu sampai Fade In selesai penuh dan stay di frame terakhir
            while (!timeLoopFadeInDone) yield return null;
        }
        else if (timeLoopTransObj != null)
        {
            timeLoopTransObj.SetActive(true);
            timeLoopTransObj.transform.SetAsLastSibling();

            Animator anim = timeLoopTransObj.GetComponent<Animator>() ?? timeLoopTransObj.GetComponentInChildren<Animator>(true);
            if (anim != null)
            {
                anim.Play("Fade In", -1, 0f);
                yield return null;
                float duration = anim.GetCurrentAnimatorStateInfo(0).length;
                if (duration <= 0.01f) duration = 1.0f;

                // Tunggu hingga setengah durasi transisi
                yield return new WaitForSeconds(duration * 0.5f);

                // Nonaktifkan gambar Game Over di tengah-tengah transisi
                if (timeLoopDiag != null)
                {
                    timeLoopDiag.DeactivateAllGameOverImages();
                }

                // Tunggu sisa durasi transisi
                yield return new WaitForSeconds(duration * 0.5f);
            }
            else
            {
                yield return new WaitForSeconds(0.5f);
                if (timeLoopDiag != null) timeLoopDiag.DeactivateAllGameOverImages();
                yield return new WaitForSeconds(0.5f);
            }
        }
        else
        {
            yield return new WaitForSeconds(0.5f);
            if (timeLoopDiag != null) timeLoopDiag.DeactivateAllGameOverImages();
        }

        // =========================================================================
        // LANGKAH 6: Dialog lagi ("Dialog Reset Time" di script TimeLoopDialogue)
        // Pada saat ini juga ubah jam ke 10:00 PM dan reset world ke kondisi awal tanpa prolog
        // =========================================================================
        ResetTimeLoopWorldState(keepTimePaused: true);

        if (timeLoopDiag != null)
        {
            bool resetDialogDone = false;
            timeLoopDiag.StartResetTimeDialogueSession(() => resetDialogDone = true);
            while (!resetDialogDone) yield return null;
        }
        else
        {
            yield return new WaitForSeconds(1.0f);
        }

        // =========================================================================
        // LANGKAH 7: Mainkan animasi transisi Time Loop Fade Out
        // Player sudah reset semua stat & spawn di Gerbong 2 Depan untuk mengulang game
        // =========================================================================
        // Kembali ke BGM Setelah Prolog saat waktu di-reset ke pukul 22:00
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBgm(AudioManager.BgmType.AfterPrologue);
        }

        if (timeLoopTrans != null)
        {
            bool timeLoopFadeOutDone = false;
            timeLoopTrans.PlayFadeOut(() => timeLoopFadeOutDone = true);
            while (!timeLoopFadeOutDone) yield return null;
        }
        else if (timeLoopTransObj != null)
        {
            Animator anim = timeLoopTransObj.GetComponent<Animator>() ?? timeLoopTransObj.GetComponentInChildren<Animator>(true);
            if (anim != null)
            {
                anim.Play("Fade Out", -1, 0f);
                yield return null;
                float duration = anim.GetCurrentAnimatorStateInfo(0).length;
                if (duration <= 0.01f) duration = 1.0f;
                yield return new WaitForSeconds(duration);
            }
            timeLoopTransObj.SetActive(false);
        }

        // =========================================================================
        // LANGKAH 8: Dialog Spawn Ulang saat player sudah spawn ulang di pos gerbong 2 depan
        // =========================================================================
        if (timeLoopDiag != null && timeLoopDiag.HasSpawnUlangDialogue())
        {
            bool spawnUlangDone = false;
            timeLoopDiag.StartSpawnUlangDialogueSession(() => spawnUlangDone = true);
            while (!spawnUlangDone) yield return null;
        }

        // Waktu mulai berjalan kembali dari jam 10:00 PM
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.IsTimeRunning = true;
        }

        // Aktifkan kembali kontrol player
        SetPlayerActive(true);
        _isTimeLoopRunning = false;

        // Tujuan nomor 6: Temukan cara menghindari sihir tidur
        SetObjective(ObjectiveType.AvoidSleepMagic);

        if (timeLoopDiag != null)
        {
            timeLoopDiag.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Mengembalikan player ke Gerbong 2 Depan, mereset jam ke 10:00 PM,
    /// serta mengembalikan kondisi kereta, trigger, dan musuh ke awal loop.
    /// </summary>
    public void ResetTimeLoopWorldState(bool keepTimePaused = false)
    {
        // 1. Pindahkan player kembali ke posisi awal naik kereta (Gerbong 2 depan)
        Transform spawnPoint = null;
        if (TriggerDoor.Instance != null)
        {
            spawnPoint = TriggerDoor.Instance.SpawnPosGerbong2Depan;
        }

        FindPlayerIfNeeded();
        PlayerController player = _player;
        if (player != null)
        {
            if (spawnPoint != null)
            {
                Vector3 targetPos = spawnPoint.position;
                targetPos.z = player.transform.position.z;

                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.position = targetPos;
                    rb.velocity = Vector2.zero;
                }
                player.transform.position = targetPos;
                Physics2D.SyncTransforms();
            }

            // Kembalikan HP player ke maksimal
            player.ResetHealth();
        }

        // 2. Snap kamera langsung ke posisi baru player
        CameraController cam = FindObjectOfType<CameraController>();
        if (cam != null)
        {
            cam.SnapToTarget();
        }

        // 3. Kunci kembali akses atap dan kembalikan sprite gerbong ke normal
        if (TriggerDoor.Instance != null)
        {
            TriggerDoor.Instance.LockRoofAccess();
        }

        if (TrainSpriteController.Instance != null)
        {
            TrainSpriteController.Instance.RestoreNormalSprites();
        }

        if (TriggerInteract.Instance != null)
        {
            TriggerInteract.Instance.SetRoofState(false);
            TriggerInteract.Instance.ResetTriggers();
        }

        // 4. Bersihkan dan reset musuh serta aura iblis
        if (EnemyManager.Instance != null)
        {
            EnemyManager.Instance.SetRoofState(false);
            EnemyManager.Instance.ResetEnemies();
        }

        // 5. Reset status progression di GameManager
        _loopCount++;
        ResetLoopState();

        // 6. Reset waktu kembali ke jam 10:00 PM
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.SetClockIconActive(true);
            TimeManager.Instance.SetTimeTo10PM();
            TimeManager.Instance.IsTimeRunning = !keepTimePaused;
        }
    }

    /// <summary>
    /// Mereset flag status transisi dan progress loop di GameManager saat time loop berulang.
    /// </summary>
    public void ResetLoopState()
    {
        _hasAnyKloningDied = false;
        _isClockTransitionRunning = false;
        _isPrologueCompleteRunning = false;
        _isScenarioTransitionRunning = false;
    }

    // Alias untuk kompatibilitas script lain
    public void EndSittingScenario() => EndDialogueScenario();

    private void HandlePrologueFinished()
    {
        FindTutorialUIIfNeeded();

        if (_tutorialUI != null)
        {
            // Pastikan player tetap nonaktif saat tutorial tampil
            SetPlayerActive(false);

            // Buka Tutorial UI, lalu setelah selesai baru mulai gameplay
            _tutorialUI.StartTutorial(onCompleteCallback: () =>
            {
                StartGameplayFlow();
            });
        }
        else
        {
            StartGameplayFlow();
        }
    }

    private void StartGameplayFlow()
    {
        // Aktifkan kembali player dan seluruh input pergerakannya
        SetPlayerActive(true);

        // Tampilkan teks tujuan:
        // Percobaan pertama (loop 0) -> "Selidiki keadaan di dalam kereta."
        // Setelah time loop (loop > 0) -> "Temukan cara menghindari sihir tidur."
        if (_loopCount == 0)
        {
            SetObjective(ObjectiveType.InvestigateTrain);
        }
        else
        {
            SetObjective(ObjectiveType.AvoidSleepMagic);
        }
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

    /// <summary>
    /// Memutar urutan gambar-gambar Game Over (satu per satu dengan durasi 3 detik dan fade in fade out alpha).
    /// Panel dialog time loop dinonaktifkan sepenuhnya agar tidak menimpa gambar.
    /// Input player dinonaktifkan selama gambar berlangsung.
    /// </summary>
    private IEnumerator PlayGameOverSequenceRoutine(TimeLoopDialogue timeLoopDiag)
    {
        // 1. Matikan input player
        SetPlayerActive(false);
        if (GameInput.Instance != null)
        {
            GameInput.Instance.SetInputActive(false);
        }

        // 2. Matikan panel dialog time loop dan panel dialog umum agar layar bersih dan tidak menimpa gambar
        if (timeLoopDiag != null)
        {
            timeLoopDiag.DeactivateDialoguePanel();
        }

        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
            HideObjective();
        }

        GameObject goPanel = (timeLoopDiag != null) ? timeLoopDiag.GameOverPanel : null;
        if (goPanel == null)
        {
            yield return new WaitForSeconds(1.0f);
            yield break;
        }

        goPanel.SetActive(true);
        goPanel.transform.SetAsLastSibling();

        Image imgRenderer = (timeLoopDiag != null) ? timeLoopDiag.GameOverImageRenderer : null;
        if (imgRenderer == null)
        {
            imgRenderer = goPanel.GetComponent<Image>() ?? goPanel.GetComponentInChildren<Image>(true);
        }

        CanvasGroup cg = EnsureCanvasGroup(goPanel);
        Sprite[] sprites = (timeLoopDiag != null) ? timeLoopDiag.GameOverSprites : null;
        float imgDuration = 3f;
        float fadeDuration = 0.5f;

        if (sprites == null || sprites.Length == 0)
        {
            if (cg != null) cg.alpha = 0f;
            yield return StartCoroutine(FadeCanvasGroupRoutine(cg, 0f, 1f, fadeDuration));
            yield return new WaitForSeconds(imgDuration);
            yield break;
        }

        if (cg != null) cg.alpha = 0f;
        for (int i = 0; i < sprites.Length; i++)
        {
            Sprite s = sprites[i];
            if (s == null) continue;

            if (imgRenderer != null)
            {
                imgRenderer.sprite = s;
                imgRenderer.enabled = true;
            }

            // Putar SFX Jarum Jam (TimeLoop) saat gambar ke-3 (index 2) dimainkan
            if (i == 2 && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayClockTickTimeLoopSfx();
            }

            // Fade In alpha 0 -> 1
            yield return StartCoroutine(FadeCanvasGroupRoutine(cg, 0f, 1f, fadeDuration));

            // Durasi tampil per gambar (3 detik)
            yield return new WaitForSeconds(imgDuration);

            // Fade Out jika bukan gambar terakhir
            if (i < sprites.Length - 1)
            {
                yield return StartCoroutine(FadeCanvasGroupRoutine(cg, 1f, 0f, fadeDuration));
            }
            // Gambar terakhir sengaja dibiarkan di alpha 1 agar transisi Time Loop Fade In menutup di atasnya
        }
    }

    /// <summary>
    /// Dipanggil seketika saat Enemy Real HP mencapai 0.
    /// Mematikan seluruh input player secara instan dan menghentikan jalannya waktu.
    /// Animasi kematian Enemy Real dibiarkan bermain hingga selesai sebelum alur Win dimulai.
    /// </summary>
    public void OnEnemyRealDefeated()
    {
        // 1. Matikan seluruh kontrol dan input player seketika saat enemy real kalah
        SetPlayerActive(false);
        if (GameInput.Instance != null)
        {
            GameInput.Instance.SetInputActive(false);
        }

        // 2. Hentikan jalannya waktu
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.IsTimeRunning = false;
        }

        // Putar BGM Kemenangan
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ResetBgmVolumeScaleImmediate();
            AudioManager.Instance.PlayBgm(AudioManager.BgmType.Win);
        }

        // 3. Hentikan AI musuh-musuh lain (kloningan) jika masih ada di scene
        EnemyController[] enemies = FindObjectsOfType<EnemyController>();
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null && enemies[i].EnemyType != EnemyType.EnemyReal)
            {
                enemies[i].StopAllCoroutines();
                enemies[i].SetAIActive(false);
            }
        }
    }

    private bool _isWinDialogueFinished = false;

    /// <summary>
    /// Dipanggil saat dialog kemenangan (ScenarioType.Win) selesai dibaca.
    /// </summary>
    public void OnWinDialogueFinished()
    {
        _isWinDialogueFinished = true;
    }

    /// <summary>
    /// Memulai jeda sebelum memunculkan Panel Win dengan animasi Fade In.
    /// Dipanggil setelah animasi kematian Enemy Real selesai dimainkan.
    /// </summary>
    public void StartWinSequence()
    {
        StartWinSequence(_winPanelDelay);
    }

    /// <summary>
    /// Memulai jeda sebelum memunculkan Panel Win dengan durasi jeda kustom (detik).
    /// </summary>
    public void StartWinSequence(float delay)
    {
        StartCoroutine(WinSequenceRoutine(delay));
    }

    /// <summary>
    /// Mengaktifkan panel Win dengan jeda (default 2 detik sesuai setting).
    /// </summary>
    public void TriggerWin() => StartWinSequence();

    /// <summary>
    /// Mengaktifkan panel Win dengan jeda kustom.
    /// </summary>
    public void TriggerWin(float delay) => StartWinSequence(delay);

    private IEnumerator WinSequenceRoutine(float delay)
    {
        // 1. Pastikan input player mati dan waktu berhenti
        SetPlayerActive(false);
        if (GameInput.Instance != null)
        {
            GameInput.Instance.SetInputActive(false);
        }
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.IsTimeRunning = false;
        }

        // Putar BGM Kemenangan
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ResetBgmVolumeScaleImmediate();
            AudioManager.Instance.PlayBgm(AudioManager.BgmType.Win);
        }

        // 2. Tampilkan Dialog Kemenangan (ScenarioType.Win) sesaat setelah animasi mati musuh selesai
        _isWinDialogueFinished = false;
        Dialogue diag = null;
        if (_dialoguePanel != null)
        {
            diag = _dialoguePanel.GetComponent<Dialogue>() ?? _dialoguePanel.GetComponentInChildren<Dialogue>(true);
        }
        if (diag == null)
        {
            diag = FindObjectOfType<Dialogue>(true);
        }

        if (diag != null)
        {
            _dialoguePanel = diag.gameObject;
            _dialoguePanel.SetActive(true);
            _dialoguePanel.transform.SetAsLastSibling();
            diag.StartDialogue(Dialogue.ScenarioType.Win, () => _isWinDialogueFinished = true);

            // Tunggu hingga player menyelesaikan seluruh baris dialog kemenangan
            while (!_isWinDialogueFinished && _dialoguePanel.activeSelf)
            {
                yield return null;
            }

            _dialoguePanel.SetActive(false);
            HideObjective();
        }

        // 3. Jeda waktu (default 2 detik) setelah dialog kemenangan selesai
        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay);
        }

        // Pastikan input player tetap nonaktif saat panel Win tampil
        SetPlayerActive(false);
        if (GameInput.Instance != null)
        {
            GameInput.Instance.SetInputActive(false);
        }

        // 4. Aktifkan GameObject Panel Win dan berikan efek Fade In
        if (_winPanel != null)
        {
            _winPanel.SetActive(true);
            _winPanel.transform.SetAsLastSibling();

            TMP_Text promptText = EnsureWinPromptText();
            if (promptText != null)
            {
                promptText.gameObject.SetActive(false);
            }

            CanvasGroup cg = EnsureCanvasGroup(_winPanel);
            if (cg != null)
            {
                cg.alpha = 0f;
            }

            Animator anim = _winPanel.GetComponent<Animator>() ?? _winPanel.GetComponentInChildren<Animator>(true);
            if (anim != null)
            {
                if (anim.HasState(0, Animator.StringToHash("Fade In")))
                {
                    anim.Play("Fade In", -1, 0f);
                }
                else if (anim.HasState(0, Animator.StringToHash("FadeIn")))
                {
                    anim.Play("FadeIn", -1, 0f);
                }
                else
                {
                    anim.enabled = true;
                }
            }

            // Animasi Fade In halus (alpha 0 -> 1) selama 0.8 detik (tetap stay di frame terakhir)
            if (cg != null)
            {
                yield return StartCoroutine(FadeCanvasGroupRoutine(cg, 0f, 1f, 0.8f));
            }

            // Tunggu 3 detik saat image Win aktif sebelum memunculkan teks prompt kembali
            if (_winDisplayDuration > 0f)
            {
                yield return new WaitForSeconds(_winDisplayDuration);
            }

            // Tampilkan teks "Press "F" to return to Main Menu" dengan efek kedip lambat dan tunggu tombol F
            Coroutine blinkCoroutine = null;
            if (promptText != null)
            {
                promptText.gameObject.SetActive(true);
                blinkCoroutine = StartCoroutine(BlinkWinPromptRoutine(promptText));
            }

            while (!Input.GetKeyDown(KeyCode.F))
            {
                yield return null;
            }

            if (blinkCoroutine != null)
            {
                StopCoroutine(blinkCoroutine);
            }
            if (promptText != null)
            {
                Color c = promptText.color;
                c.a = 1f;
                promptText.color = c;
            }

            // Transisi Fade Out sebelum kembali ke Main Menu
            if (_transition != null)
            {
                _transition.gameObject.SetActive(true);
                _transition.transform.SetAsLastSibling();

                if (cg != null)
                {
                    StartCoroutine(FadeCanvasGroupRoutine(cg, 1f, 0f, 0.8f));
                }

                bool transDone = false;
                _transition.PlayFadeIn(() => transDone = true, deactivateOnComplete: false);
                while (!transDone) yield return null;
            }
            else
            {
                if (anim != null && (anim.HasState(0, Animator.StringToHash("Fade Out")) || anim.HasState(0, Animator.StringToHash("FadeOut"))))
                {
                    anim.Play("Fade Out", -1, 0f);
                }

                if (cg != null)
                {
                    yield return StartCoroutine(FadeCanvasGroupRoutine(cg, 1f, 0f, 0.8f));
                }
                else
                {
                    yield return new WaitForSeconds(0.8f);
                }
            }

            // Kembali ke scene Main Menu
            if (!string.IsNullOrEmpty(_mainMenuSceneName))
            {
                SceneManager.LoadScene(_mainMenuSceneName);
            }
        }
        else
        {
            yield return new WaitForSeconds(_winDisplayDuration);
            while (!Input.GetKeyDown(KeyCode.F))
            {
                yield return null;
            }
            if (!string.IsNullOrEmpty(_mainMenuSceneName))
            {
                SceneManager.LoadScene(_mainMenuSceneName);
            }
        }
    }

    private TMP_Text EnsureWinPromptText()
    {
        if (_winPromptText != null) return _winPromptText;

        if (_winPanel != null)
        {
            _winPromptText = _winPanel.GetComponentInChildren<TMP_Text>(true);
        }

        return _winPromptText;
    }

    private IEnumerator BlinkWinPromptRoutine(TMP_Text promptText)
    {
        if (promptText == null) yield break;

        float halfPeriod = Mathf.Max(0.2f, _winPromptBlinkHalfPeriod);
        float elapsed = 0f;

        while (true)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.PingPong(elapsed / halfPeriod, 1f);
            float alpha = Mathf.SmoothStep(1f, 0.12f, t);

            Color c = promptText.color;
            c.a = alpha;
            promptText.color = c;

            yield return null;
        }
    }

    private CanvasGroup EnsureCanvasGroup(GameObject obj)
    {
        if (obj == null) return null;
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = obj.AddComponent<CanvasGroup>();
        }
        return cg;
    }

    private IEnumerator FadeCanvasGroupRoutine(CanvasGroup cg, float startAlpha, float endAlpha, float duration)
    {
        if (cg == null) yield break;

        if (duration <= 0f)
        {
            cg.alpha = endAlpha;
            yield break;
        }

        cg.alpha = startAlpha;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            yield return null;
        }
        cg.alpha = endAlpha;
    }

    private void FindPlayerDeathGameOverPanelIfNeeded()
    {
        if (_playerDeathGameOverPanel == null)
        {
            // 1. Cari melalui semua Canvas (mencakup objek aktif maupun inaktif)
            Canvas[] canvases = FindObjectsOfType<Canvas>(true);
            for (int i = 0; i < canvases.Length; i++)
            {
                Transform[] allChildren = canvases[i].GetComponentsInChildren<Transform>(true);
                for (int j = 0; j < allChildren.Length; j++)
                {
                    if (allChildren[j] != null)
                    {
                        string cleanName = allChildren[j].gameObject.name.Replace(" ", "");
                        if (cleanName.Equals("GameOver(PlayerMati)", System.StringComparison.OrdinalIgnoreCase))
                        {
                            _playerDeathGameOverPanel = allChildren[j].gameObject;
                            break;
                        }
                    }
                }
                if (_playerDeathGameOverPanel != null) break;
            }

            // 2. Fallback pencarian di seluruh hierarki scene
            if (_playerDeathGameOverPanel == null)
            {
                Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
                for (int i = 0; i < allTransforms.Length; i++)
                {
                    if (allTransforms[i] != null && allTransforms[i].gameObject.scene.isLoaded)
                    {
                        string cleanName = allTransforms[i].gameObject.name.Replace(" ", "");
                        if (cleanName.Equals("GameOver(PlayerMati)", System.StringComparison.OrdinalIgnoreCase))
                        {
                            _playerDeathGameOverPanel = allTransforms[i].gameObject;
                            break;
                        }
                    }
                }
            }
        }

        if (_playerDeathGameOverPanel != null && _playerDeathGameOverPanel.GetComponent<GameOverPlayerMatiUI>() == null)
        {
            _playerDeathGameOverPanel.AddComponent<GameOverPlayerMatiUI>();
        }
    }

    /// <summary>
    /// Menampilkan panel Game Over saat player kehabisan HP dan mati.
    /// </summary>
    public void ShowPlayerDeathGameOver()
    {
        FindPlayerDeathGameOverPanelIfNeeded();

        if (_playerDeathGameOverPanel != null)
        {
            _playerDeathGameOverPanel.SetActive(true);
            _playerDeathGameOverPanel.transform.SetAsLastSibling();

            GameOverPlayerMatiUI ui = _playerDeathGameOverPanel.GetComponent<GameOverPlayerMatiUI>();
            if (ui != null)
            {
                ui.ShowGameOver();
            }
        }
        else if (GameOverPlayerMatiUI.Instance != null)
        {
            GameOverPlayerMatiUI.Instance.ShowGameOver();
        }
    }

    /// <summary>
    /// Menyembunyikan panel Game Over player mati.
    /// </summary>
    public void HidePlayerDeathGameOver()
    {
        if (_playerDeathGameOverPanel != null)
        {
            GameOverPlayerMatiUI ui = _playerDeathGameOverPanel.GetComponent<GameOverPlayerMatiUI>();
            if (ui != null)
            {
                ui.HideGameOver();
            }
            else
            {
                _playerDeathGameOverPanel.SetActive(false);
            }
        }
        else if (GameOverPlayerMatiUI.Instance != null)
        {
            GameOverPlayerMatiUI.Instance.HideGameOver();
        }
    }

    private void FindTutorialUIIfNeeded()
    {
        if (_tutorialUI == null)
        {
            _tutorialUI = FindObjectOfType<TutorialUI>(true);
        }

        if (_tutorialUI == null)
        {
            Canvas[] canvases = FindObjectsOfType<Canvas>(true);
            for (int i = 0; i < canvases.Length; i++)
            {
                Transform[] allChildren = canvases[i].GetComponentsInChildren<Transform>(true);
                for (int j = 0; j < allChildren.Length; j++)
                {
                    if (allChildren[j] != null)
                    {
                        string cleanName = allChildren[j].gameObject.name.Replace(" ", "");
                        if (cleanName.Equals("TutorialUI", System.StringComparison.OrdinalIgnoreCase))
                        {
                            _tutorialUI = allChildren[j].GetComponent<TutorialUI>();
                            if (_tutorialUI == null)
                            {
                                _tutorialUI = allChildren[j].gameObject.AddComponent<TutorialUI>();
                            }
                            break;
                        }
                    }
                }
                if (_tutorialUI != null) break;
            }
        }
    }

    public void SetObjective(ObjectiveType type)
    {
        FindObjectiveManagerIfNeeded();
        if (_objectiveManager != null)
        {
            _objectiveManager.SetObjective(type);
        }
    }

    public void SetObjective(int stepNumber)
    {
        FindObjectiveManagerIfNeeded();
        if (_objectiveManager != null)
        {
            _objectiveManager.SetObjective(stepNumber);
        }
    }

    public void HideObjective()
    {
        FindObjectiveManagerIfNeeded();
        if (_objectiveManager != null)
        {
            _objectiveManager.HidePanel();
        }
    }

    private void FindObjectiveManagerIfNeeded()
    {
        if (_objectiveManager == null)
        {
            _objectiveManager = ObjectiveManager.Instance ?? FindObjectOfType<ObjectiveManager>(true);
        }

        if (_objectiveManager == null)
        {
            Canvas[] canvases = FindObjectsOfType<Canvas>(true);
            for (int i = 0; i < canvases.Length; i++)
            {
                Transform[] allChildren = canvases[i].GetComponentsInChildren<Transform>(true);
                for (int j = 0; j < allChildren.Length; j++)
                {
                    if (allChildren[j] != null)
                    {
                        string cleanName = allChildren[j].gameObject.name.Replace(" ", "");
                        if (cleanName.Equals("Tujuan", System.StringComparison.OrdinalIgnoreCase))
                        {
                            _objectiveManager = allChildren[j].GetComponent<ObjectiveManager>();
                            if (_objectiveManager == null)
                            {
                                _objectiveManager = allChildren[j].gameObject.AddComponent<ObjectiveManager>();
                            }
                            break;
                        }
                    }
                }
                if (_objectiveManager != null) break;
            }
        }
    }

    [ContextMenu("Test Start Tutorial")]
    public void TestStartTutorial()
    {
        FindTutorialUIIfNeeded();
        if (_tutorialUI != null)
        {
            SetPlayerActive(false);
            _tutorialUI.StartTutorial(onCompleteCallback: () =>
            {
                StartGameplayFlow();
            });
        }
    }

    /// <summary>
    /// Alias untuk memicu panel Win.
    /// </summary>
    public void ShowWinPanel() => StartWinSequence();
}
