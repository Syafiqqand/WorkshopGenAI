using System.Collections;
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

    private bool _isClockTransitionRunning = false;
    private bool _isPrologueCompleteRunning = false;
    private bool _isScenarioTransitionRunning = false;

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

                    // Saat Fade Out selesai seluruhnya, mulai gameplay dan aktifkan player
                    StartGameplayFlow();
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
    /// Dipanggil saat dialog Skenario Duduk selesai: memutar transisi Fade In, jeda 2 detik saat layar hitam
    /// (ubah sprite gerbong & loncat jam ke 23:50), lalu membuka dialog Setelah Skenario Duduk dengan background dialog aktif.
    /// </summary>
    public void OnSittingScenarioFinished()
    {
        if (_isScenarioTransitionRunning) return;
        _isScenarioTransitionRunning = true;

        StartCoroutine(ScenarioTransitionRoutine(Dialogue.ScenarioType.SetelahDuduk, 23, 50));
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
            });
        }
        else
        {
            _isScenarioTransitionRunning = false;
            SetPlayerActive(true);
        }
    }

    /// <summary>
    /// Memulai dialog Enemy Kloningan 1 tanpa transisi.
    /// </summary>
    public void StartEnemyKloningDialogue()
    {
        SetPlayerActive(false);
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
            EnemyManager.Instance.SpawnEnemyKloning1();
        }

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
