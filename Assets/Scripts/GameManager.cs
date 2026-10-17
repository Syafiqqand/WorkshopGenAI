using System.Collections;
using UnityEngine;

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

    [Header("Player Reference")]
    [Tooltip("Referensi ke PlayerController. Jika kosong, akan otomatis dicari di scene.")]
    [SerializeField] private PlayerController _player;

    private bool _isClockTransitionRunning = false;
    private bool _isPrologueCompleteRunning = false;
    private bool _isScenarioTransitionRunning = false;
    private bool _hasAnyKloningDied = false;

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
            EnemyManager.Instance.DeactivateAuraIblis();
            EnemyManager.Instance.SpawnEnemyKloning1();
        }

        SetPlayerActive(true);
    }

    /// <summary>
    /// Memulai dialog Enemy Kloningan 2 di atap gerbong.
    /// </summary>
    public void StartEnemyKloning2Dialogue()
    {
        SetPlayerActive(false);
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
    }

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
        // 1. Hentikan jalannya waktu
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.IsTimeRunning = false;
        }

        // 2. Matikan kontrol player dan input gameplay secara instan
        SetPlayerActive(false);

        // 3. Hentikan paksa seluruh dialog reguler yang mungkin sedang terbuka
        Dialogue[] activeDialogues = FindObjectsOfType<Dialogue>(true);
        for (int i = 0; i < activeDialogues.Length; i++)
        {
            if (activeDialogues[i] != null)
            {
                activeDialogues[i].ForceStopDialogue();
            }
        }

        // 4. Cari komponen TimeLoopDialogue (bahkan jika GameObject-nya nonaktif di scene)
        TimeLoopDialogue timeLoopDiag = TimeLoopDialogue.Instance ?? FindObjectOfType<TimeLoopDialogue>(true);

        // Cari GameObject Transisi khusus Time Loop (GameObject "Lose (Time Loop)")
        GameObject timeLoopTransObj = null;
        Transition timeLoopTrans = null;

        if (timeLoopDiag != null && timeLoopDiag.TimeLoopTransitionObject != null)
        {
            timeLoopTransObj = timeLoopDiag.TimeLoopTransitionObject;
        }

        if (timeLoopTransObj == null)
        {
            // Fallback cari GameObject bernama "Lose (Time Loop)" di scene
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
            timeLoopTrans = timeLoopTransObj.GetComponent<Transition>();
            if (timeLoopTrans == null)
            {
                timeLoopTrans = timeLoopTransObj.GetComponentInChildren<Transition>(true);
            }
        }

        // 5. Matikan transisi reguler lain agar tidak tumpang tindih
        Transition[] allTransitions = FindObjectsOfType<Transition>(true);
        for (int i = 0; i < allTransitions.Length; i++)
        {
            if (allTransitions[i] != null && (timeLoopTransObj == null || allTransitions[i].gameObject != timeLoopTransObj))
            {
                allTransitions[i].StopAllCoroutines();
                allTransitions[i].gameObject.SetActive(false);
            }
        }

        // 6. Matikan AI serta hentikan seluruh musuh di scene
        EnemyController[] enemies = FindObjectsOfType<EnemyController>();
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null)
            {
                enemies[i].StopAllCoroutines();
                enemies[i].SetAIActive(false);
            }
        }

        // 7. Putar transisi khusus Time Loop bagian Fade In (stay di frame terakhir / layar tertutup)
        if (timeLoopTrans != null)
        {
            timeLoopTrans.gameObject.SetActive(true);
            bool fadeInCompleted = false;
            timeLoopTrans.PlayFadeIn(() => fadeInCompleted = true, deactivateOnComplete: false);
            while (!fadeInCompleted) yield return null;
        }
        else if (timeLoopTransObj != null)
        {
            timeLoopTransObj.SetActive(true);
            Animator anim = timeLoopTransObj.GetComponent<Animator>() ?? timeLoopTransObj.GetComponentInChildren<Animator>(true);
            if (anim != null)
            {
                anim.Play("Fade In", -1, 0f);
                yield return null;
                float duration = anim.GetCurrentAnimatorStateInfo(0).length;
                if (duration <= 0.01f) duration = 1.0f;
                yield return new WaitForSeconds(duration);
            }
            else
            {
                yield return new WaitForSeconds(1.0f);
            }
        }
        else if (_transition != null)
        {
            _transition.gameObject.SetActive(true);
            bool fadeInCompleted = false;
            _transition.PlayFadeIn(() => fadeInCompleted = true, deactivateOnComplete: false);
            while (!fadeInCompleted) yield return null;
        }

        // 8. Tampilkan dialog Time Loop (layar sedang tertutup transisi)
        if (timeLoopDiag != null)
        {
            bool dialogueFinished = false;
            timeLoopDiag.StartDialogueSession(() => dialogueFinished = true);
            while (!dialogueFinished) yield return null;
        }
        else
        {
            yield return new WaitForSeconds(1.0f);
        }

        // 9. Reset kondisi game saat layar MASIH tertutup penuh oleh transisi
        ResetTimeLoopWorldState();

        yield return new WaitForSeconds(0.3f);

        // 10. Putar transisi Time Loop bagian Fade Out
        if (timeLoopTrans != null)
        {
            bool fadeOutCompleted = false;
            timeLoopTrans.PlayFadeOut(() => fadeOutCompleted = true);
            while (!fadeOutCompleted) yield return null;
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
        else if (_transition != null)
        {
            bool fadeOutCompleted = false;
            _transition.PlayFadeOut(() => fadeOutCompleted = true);
            while (!fadeOutCompleted) yield return null;
        }

        // 11. Aktifkan kembali kontrol player
        SetPlayerActive(true);
        _isTimeLoopRunning = false;
    }

    /// <summary>
    /// Mengembalikan player ke Gerbong 2 Depan, mereset jam ke 10:00 PM,
    /// serta mengembalikan kondisi kereta, trigger, dan musuh ke awal loop.
    /// </summary>
    public void ResetTimeLoopWorldState()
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
        ResetLoopState();

        // 6. Reset waktu kembali ke jam 10:00 PM dan aktifkan kembali waktu
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.SetClockIconActive(true);
            TimeManager.Instance.SetTimeTo10PM();
            TimeManager.Instance.IsTimeRunning = true;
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
