using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class TimeLoopDialogue : MonoBehaviour
{
    private static TimeLoopDialogue _instance;
    public static TimeLoopDialogue Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<TimeLoopDialogue>(true);
            }
            return _instance;
        }
        private set => _instance = value;
    }

    [Header("Transisi Khusus Time Loop")]
    [Tooltip("GameObject transisi khusus time loop (berisi Animator atau komponen Transition dengan warna khusus).")]
    [SerializeField] private GameObject _timeLoopTransitionObject;

    [Tooltip("Opsional: komponen Transition pada GameObject transisi jika ada.")]
    [SerializeField] private Transition _timeLoopTransition;

    [Header("UI Dialog Time Loop")]
    [Tooltip("Panel UI Dialog Time Loop. Jika kosong, otomatis mencari panel Dialogue yang ada di scene.")]
    [SerializeField] private GameObject _dialoguePanel;

    [Tooltip("Komponen TextMeshPro untuk menampilkan isi teks dialog.")]
    [SerializeField] private TMP_Text _dialogText;

    [Tooltip("Komponen TextMeshPro untuk menampilkan nama pembicara.")]
    [SerializeField] private TMP_Text _nameText;

    [Header("Character Images - Yumo")]
    [SerializeField] private Image _yumoDefaultImage;
    [SerializeField] private Image _yumoMarahImage;
    [SerializeField] private Image _yumoPanikImage;
    [SerializeField] private Image _yumoSenangImage;

    [Header("Character Images - Kurotsuki")]
    [SerializeField] private Image _kurotsukiImage;

    [Header("Item / Sprite - Jam Tangan Antik")]
    [Tooltip("Image UI untuk menampilkan visual jam tangan antik pada panel dialog.")]
    [SerializeField] private Image _jamTanganAntikImage;

    [Tooltip("Sprite visual jam tangan antik saat pukul 12 (00:00).")]
    [FormerlySerializedAs("_jamTanganAntikSprite")]
    [SerializeField] private Sprite _jamTanganAntikJam12Sprite;

    [Tooltip("Sprite visual jam tangan antik saat pukul 10 (22:00).")]
    [SerializeField] private Sprite _jamTanganAntikJam10Sprite;

    [Header("Panel Game Over")]
    [Tooltip("GameObject panel / tempat me-render visual Game Over di hirarki.")]
    [SerializeField] private GameObject _gameOverPanel;

    [Tooltip("Komponen Image pada panel GameOver tempat me-render sprite gambar. Jika kosong, otomatis mencari di _gameOverPanel.")]
    [SerializeField] private Image _gameOverImageRenderer;

    [Tooltip("Daftar Sprite gambar Game Over dari assets yang akan diputar satu per satu.")]
    [SerializeField] private Sprite[] _gameOverSprites;

    [Tooltip("Durasi tampil tiap sprite gambar Game Over sebelum transisi ke gambar berikutnya (detik).")]
    [SerializeField] private float _gameOverImageDuration = 3f;

    [Tooltip("Durasi transisi fade alpha antar gambar Game Over (detik).")]
    [SerializeField] private float _gameOverFadeDuration = 0.5f;

    [Header("Background Dialog")]
    [Tooltip("GameObject background dialog. Otomatis dinonaktifkan (tanpa background) sesuai permintaan.")]
    [SerializeField] private GameObject _dialogBackground;

    [Header("Dialog Lines Time Loop")]
    [Tooltip("Daftar dialog khusus saat waktu mencapai jam 12 malam (00:00) / Time Loop terjadi (sebelum Game Over).")]
    [SerializeField] private Dialogue.DialogueLine[] _timeLoopDialogLines = new Dialogue.DialogueLine[]
    {
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.JamTanganAntikJam12, Text = "Jarumnya... tepat di angka dua belas." },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoPanik, Text = "Apa yang terjadi?! Kegelapan merambat ke seluruh gerbong!" },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.Kurotsuki, Text = "Terlambat, Yumo. Tengah malam telah tiba. Kereta ini akhirnya menjadi milikku sepenuhnya!" },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoPanik, Text = "Tidak! Para penumpang... aku gagal menyelamatkan mereka!" },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.Kurotsuki, Text = "Mereka akan lenyap bersama kereta ini. Dan kau tak akan mampu menghentikannya." },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoPanik, Text = "Aku... tak bisa bergerak... semuanya menjadi gelap...!" }
    };

    [Header("Dialog Reset Time")]
    [Tooltip("Daftar dialog saat waktu di-reset ke jam 10:00 PM (setelah Game Over).")]
    [SerializeField] private Dialogue.DialogueLine[] _dialogResetTimeLines = new Dialogue.DialogueLine[]
    {
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.JamTanganAntikJam12, Text = "Tunggu... jam antik ini bergetar! Jarumnya mulai berputar mundur!" },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoPanik, Text = "Apa yang terjadi?! Bukankah semuanya sudah berakhir?!" },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoPanik, Text = "Suaranya... cahayanya... semuanya bergerak ke belakang!" },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoPanik, Text = "Jam ini... apa kau sedang membawaku kembali?!" }
    };

    [Header("Dialog Spawn Ulang")]
    [Tooltip("Daftar dialog yang muncul ketika player spawn ulang ke pos gerbong 2 depan.")]
    [SerializeField] private Dialogue.DialogueLine[] _dialogSpawnUlangLines = new Dialogue.DialogueLine[]
    {
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.JamTanganAntikJam10, Text = "Pukul sepuluh malam... jarumnya kembali ke posisi ini." },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoPanik, Text = "Aku kembali ke gerbong kedua?! Aku baru saja melihat seluruh kereta ditelan kegelapan!" },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoDefault, Text = "Ingatanku masih utuh. Jadi apa yang kualami tadi benar-benar terjadi." },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoDefault, Text = "Aku mengingat jam ini saat semuanya mulai gelap... lalu jarumnya berputar mundur." },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoDefault, Text = "Bukan Kurotsuki yang mengembalikan waktu. Jam antik ini yang membawaku kembali ke pukul sepuluh!" },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoMarah, Text = "Aku masih punya kesempatan. Kali ini aku tak akan membiarkan waktu terbuang begitu saja." },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoMarah, Text = "Aku harus menghindari sihir tidur, menemukan tubuh asli Kurotsuki, lalu mengalahkannya sebelum tengah malam!" }
    };

    [Header("Typewriter Settings")]
    [Tooltip("Kecepatan animasi mengetik (detik per karakter).")]
    [Range(0.01f, 0.1f)]
    [SerializeField] private float _typingSpeed = 0.03f;

    [Header("Reset Spawn Position")]
    [Tooltip("Titik spawn player saat kembali naik kereta di jam 10:00 PM (Gerbong 2 Depan).")]
    [SerializeField] private Transform _spawnPosGerbong2Depan;

    private int _currentIndex = 0;
    private bool _isTyping = false;
    private bool _isDialogueActive = false;
    private bool _isTimeLoopRunning = false;
    private Coroutine _typingCoroutine;
    private Action _onDialogueCompleteCallback;
    private Dialogue.DialogueLine[] _activeDialogLines;

    public bool IsTimeLoopRunning => _isTimeLoopRunning;
    public GameObject TimeLoopTransitionObject => _timeLoopTransitionObject;
    public GameObject DialoguePanel => _dialoguePanel;
    public GameObject GameOverPanel => _gameOverPanel;
    public Image GameOverImageRenderer => _gameOverImageRenderer;
    public Sprite[] GameOverSprites => _gameOverSprites;
    public Image JamTanganAntikImage => _jamTanganAntikImage;
    public Sprite JamTanganAntikJam12Sprite => _jamTanganAntikJam12Sprite;
    public Sprite JamTanganAntikJam10Sprite => _jamTanganAntikJam10Sprite;
    public Sprite JamTanganAntikSprite => _jamTanganAntikJam12Sprite != null ? _jamTanganAntikJam12Sprite : _jamTanganAntikJam10Sprite;
    public Dialogue.DialogueLine[] DialogSpawnUlangLines => _dialogSpawnUlangLines;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        ResolveReferences();

        // Pastikan transisi time loop nonaktif di awal
        if (_timeLoopTransitionObject != null)
        {
            _timeLoopTransitionObject.SetActive(false);
        }

        // Pastikan panel Game Over nonaktif di awal
        DeactivateGameOverPanel();

        // Pastikan background dialog nonaktif (tanpa background)
        SetDialogBackgroundActive(false);
    }

    private void OnEnable()
    {
        TimeManager.OnMidnightReached += HandleMidnightReached;
    }

    private void OnDisable()
    {
        TimeManager.OnMidnightReached -= HandleMidnightReached;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
        TimeManager.OnMidnightReached -= HandleMidnightReached;
    }

    private void HandleMidnightReached()
    {
        StartTimeLoop();
    }

    /// <summary>
    /// Memulai sesi dialog Time Loop bagian 1 (sebelum Game Over).
    /// </summary>
    public void StartFirstDialogueSession(Action onCompleted)
    {
        _activeDialogLines = _timeLoopDialogLines;
        StartDialogueInternal(onCompleted);
    }

    /// <summary>
    /// Memulai sesi dialog Reset Time bagian 2 (setelah transisi Time Loop Fade In dan reset jam ke 10:00 PM).
    /// </summary>
    public void StartResetTimeDialogueSession(Action onCompleted)
    {
        _activeDialogLines = (_dialogResetTimeLines != null && _dialogResetTimeLines.Length > 0)
            ? _dialogResetTimeLines
            : _timeLoopDialogLines;
        StartDialogueInternal(onCompleted);
    }

    /// <summary>
    /// Memulai sesi dialog Spawn Ulang bagian 3 (ketika player spawn ulang ke pos gerbong 2 depan).
    /// </summary>
    public void StartSpawnUlangDialogueSession(Action onCompleted)
    {
        _activeDialogLines = (_dialogSpawnUlangLines != null && _dialogSpawnUlangLines.Length > 0)
            ? _dialogSpawnUlangLines
            : null;

        if (_activeDialogLines == null || _activeDialogLines.Length == 0)
        {
            onCompleted?.Invoke();
            return;
        }

        StartDialogueInternal(onCompleted);
    }

    public bool HasSpawnUlangDialogue()
    {
        return _dialogSpawnUlangLines != null && _dialogSpawnUlangLines.Length > 0;
    }

    /// <summary>
    /// Default alias untuk kompatibilitas script lain.
    /// </summary>
    public void StartDialogueSession(Action onCompleted) => StartFirstDialogueSession(onCompleted);

    private void StartDialogueInternal(Action onCompleted)
    {
        gameObject.SetActive(true);
        ResolveReferences();
        ShowDialogueVisuals();
        SetDialogBackgroundActive(false);

        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(true);
            _dialoguePanel.transform.SetAsLastSibling();
        }

        _onDialogueCompleteCallback = onCompleted;
        _currentIndex = 0;
        _isDialogueActive = true;
        DisplayCurrentText();
    }

    private void Update()
    {
        if (!_isDialogueActive) return;

        // Lanjut ke kalimat berikutnya atau lewati efek mengetik dengan tombol Spasi atau Klik Kiri
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (_isTyping)
            {
                SkipTypewriter();
            }
            else
            {
                _currentIndex++;
                DisplayCurrentText();
            }
        }
    }

    /// <summary>
    /// Memulai alur Time Loop saat jam 12 malam (00:00).
    /// Menghentikan dan menimpa apapun yang sedang berjalan di dalam scene.
    /// </summary>
    public void StartTimeLoop()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerTimeLoop();
            return;
        }

        if (_isTimeLoopRunning) return;
        _isTimeLoopRunning = true;

        gameObject.SetActive(true);
        ForceHaltAllOtherActivities();
        StartCoroutine(TimeLoopSequenceRoutine());
    }

    /// <summary>
    /// Menghentikan paksa seluruh aktivitas yang sedang berjalan:
    /// dialog biasa, transisi reguler, AI musuh, coroutine GameManager, dan kontrol player.
    /// </summary>
    public void ForceHaltAllOtherActivities()
    {
        // 1. Hentikan jalannya waktu
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.IsTimeRunning = false;
        }

        // 2. Hentikan semua coroutine di GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StopAllCoroutines();
            GameManager.Instance.SetPlayerActive(false);
        }

        // 3. Hentikan semua dialog reguler yang sedang berjalan
        Dialogue[] activeDialogues = FindObjectsOfType<Dialogue>(true);
        for (int i = 0; i < activeDialogues.Length; i++)
        {
            if (activeDialogues[i] != null)
            {
                activeDialogues[i].ForceStopDialogue();
            }
        }

        // 4. Hentikan transisi lain di luar transisi khusus Time Loop
        Transition[] allTransitions = FindObjectsOfType<Transition>(true);
        for (int i = 0; i < allTransitions.Length; i++)
        {
            if (allTransitions[i] != null && (_timeLoopTransitionObject == null || allTransitions[i].gameObject != _timeLoopTransitionObject))
            {
                allTransitions[i].StopAllCoroutines();
                allTransitions[i].gameObject.SetActive(false);
            }
        }

        // 5. Hentikan AI serta serangan semua enemy di scene
        EnemyController[] enemies = FindObjectsOfType<EnemyController>();
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null)
            {
                enemies[i].StopAllCoroutines();
                enemies[i].SetAIActive(false);
            }
        }

        // 6. Matikan player movement & input secara absolut
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.StopAllCoroutines();
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
            }
            player.enabled = false;
        }

        if (GameInput.Instance != null)
        {
            GameInput.Instance.SetInputActive(false);
        }
    }

    private IEnumerator TimeLoopSequenceRoutine()
    {
        ForceHaltAllOtherActivities();

        // Putar transisi khusus Time Loop bagian Fade In (dan tahan di frame terakhir)
        yield return StartCoroutine(PlayTransitionFadeIn());

        // 3. Masuk ke sesi dialog Time Loop tanpa background
        ResolveReferences();
        SetDialogBackgroundActive(false);

        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(true);
            // Pastikan panel dialog berada di urutan render teratas agar tampil di atas layar transisi
            _dialoguePanel.transform.SetAsLastSibling();
        }

        _currentIndex = 0;
        _isDialogueActive = true;
        DisplayCurrentText();
    }

    private void DisplayCurrentText()
    {
        Dialogue.DialogueLine[] lines = (_activeDialogLines != null) ? _activeDialogLines : _timeLoopDialogLines;

        if (lines == null || lines.Length == 0 || _currentIndex >= lines.Length)
        {
            _isDialogueActive = false;
            if (_onDialogueCompleteCallback != null)
            {
                FinishDialogueSession();
            }
            else
            {
                StartCoroutine(FinishTimeLoopRoutine());
            }
            return;
        }

        Dialogue.DialogueLine currentLine = lines[_currentIndex];

        if (_nameText != null)
        {
            _nameText.gameObject.SetActive(true);
            // Jika sprite yang tampil adalah jam tangan antik atau ekspresi Yumo, nama dialog tetap memakai nama MC ("Yumo")
            _nameText.text = (currentLine.Speaker == Dialogue.Speaker.Kurotsuki) ? "Kurotsuki" : "Yumo";
        }

        UpdateSpeakerVisual(currentLine.Speaker);

        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
        }
        _typingCoroutine = StartCoroutine(TypewriterRoutine(currentLine.Text));
    }

    private IEnumerator TypewriterRoutine(string fullText)
    {
        _isTyping = true;

        if (_dialogText != null)
        {
            _dialogText.text = "";

            if (!string.IsNullOrEmpty(fullText))
            {
                for (int i = 0; i < fullText.Length; i++)
                {
                    _dialogText.text += fullText[i];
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

        Dialogue.DialogueLine[] lines = (_activeDialogLines != null) ? _activeDialogLines : _timeLoopDialogLines;

        if (_dialogText != null && lines != null && _currentIndex < lines.Length)
        {
            _dialogText.text = lines[_currentIndex].Text ?? "";
        }

        _isTyping = false;
    }

    private void FinishDialogueSession()
    {
        HideDialogueVisuals();

        Action callback = _onDialogueCompleteCallback;
        _onDialogueCompleteCallback = null;
        callback?.Invoke();
    }

    private IEnumerator FinishTimeLoopRoutine()
    {
        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
            _typingCoroutine = null;
        }

        HideAllCharacterImages();

        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        // 1. Eksekusi Reset Game saat layar masih tertutup penuh oleh transisi
        ResetGameState();

        // Jeda sejenak agar penataan ulang posisi dan visual selesai
        yield return new WaitForSeconds(0.3f);

        // 2. Putar transisi dialog time loop bagian Fade Out
        yield return StartCoroutine(PlayTransitionFadeOut());

        // 3. Dialog Spawn Ulang setelah player spawn ulang ke pos gerbong 2 depan
        if (HasSpawnUlangDialogue())
        {
            bool spawnUlangDone = false;
            StartSpawnUlangDialogueSession(() => spawnUlangDone = true);
            while (!spawnUlangDone) yield return null;
        }

        // 4. Setelah Fade Out & Dialog selesai, jalankan waktu dan aktifkan kembali kontrol player
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.IsTimeRunning = true;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPlayerActive(true);
        }

        _isTimeLoopRunning = false;
    }

    /// <summary>
    /// Mengembalikan posisi player ke gerbong 2 depan, mereset jam ke 10:00 PM,
    /// serta mengembalikan kondisi kereta, trigger, dan musuh ke awal loop.
    /// </summary>
    private void ResetGameState()
    {
        // 1. Pindahkan player kembali ke posisi awal naik kereta (Gerbong 2 depan)
        Transform spawnPoint = _spawnPosGerbong2Depan;
        if (spawnPoint == null && TriggerDoor.Instance != null)
        {
            spawnPoint = TriggerDoor.Instance.SpawnPosGerbong2Depan;
        }

        PlayerController player = FindObjectOfType<PlayerController>();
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
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetLoopState();
        }

        // 6. Reset waktu kembali ke jam 10:00 PM (22:00) dan tahan sementara waktu hingga dialog spawn ulang selesai
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.SetClockIconActive(true);
            TimeManager.Instance.SetTimeTo10PM();
            TimeManager.Instance.IsTimeRunning = false;
        }
    }

    private IEnumerator PlayTransitionFadeIn()
    {
        if (_timeLoopTransitionObject == null)
        {
            if (Transition.Instance != null)
            {
                bool completed = false;
                Transition.Instance.PlayFadeIn(() => completed = true, deactivateOnComplete: false);
                while (!completed) yield return null;
            }
            yield break;
        }

        _timeLoopTransitionObject.SetActive(true);

        Transition trans = _timeLoopTransition != null ? _timeLoopTransition : _timeLoopTransitionObject.GetComponent<Transition>();
        if (trans != null)
        {
            bool completed = false;
            trans.PlayFadeIn(() => completed = true, deactivateOnComplete: false);
            while (!completed) yield return null;
        }
        else
        {
            Animator anim = _timeLoopTransitionObject.GetComponent<Animator>();
            if (anim == null) anim = _timeLoopTransitionObject.GetComponentInChildren<Animator>(true);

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
    }

    private IEnumerator PlayTransitionFadeOut()
    {
        if (_timeLoopTransitionObject == null)
        {
            if (Transition.Instance != null)
            {
                bool completed = false;
                Transition.Instance.PlayFadeOut(() => completed = true);
                while (!completed) yield return null;
            }
            yield break;
        }

        Transition trans = _timeLoopTransition != null ? _timeLoopTransition : _timeLoopTransitionObject.GetComponent<Transition>();
        if (trans != null)
        {
            bool completed = false;
            trans.PlayFadeOut(() => completed = true);
            while (!completed) yield return null;
        }
        else
        {
            Animator anim = _timeLoopTransitionObject.GetComponent<Animator>();
            if (anim == null) anim = _timeLoopTransitionObject.GetComponentInChildren<Animator>(true);

            if (anim != null)
            {
                anim.Play("Fade Out", -1, 0f);
                yield return null;
                float duration = anim.GetCurrentAnimatorStateInfo(0).length;
                if (duration <= 0.01f) duration = 1.0f;
                yield return new WaitForSeconds(duration);
            }
            else
            {
                yield return new WaitForSeconds(1.0f);
            }
            _timeLoopTransitionObject.SetActive(false);
        }
    }

    private void SetDialogBackgroundActive(bool active)
    {
        if (_dialogBackground != null)
        {
            _dialogBackground.SetActive(active);
        }
    }

    private void UpdateSpeakerVisual(Dialogue.Speaker speaker)
    {
        if (_yumoDefaultImage != null) _yumoDefaultImage.gameObject.SetActive(speaker == Dialogue.Speaker.YumoDefault);
        if (_yumoMarahImage != null) _yumoMarahImage.gameObject.SetActive(speaker == Dialogue.Speaker.YumoMarah);
        if (_yumoPanikImage != null) _yumoPanikImage.gameObject.SetActive(speaker == Dialogue.Speaker.YumoPanik);
        if (_yumoSenangImage != null) _yumoSenangImage.gameObject.SetActive(speaker == Dialogue.Speaker.YumoSenang);
        if (_kurotsukiImage != null) _kurotsukiImage.gameObject.SetActive(speaker == Dialogue.Speaker.Kurotsuki);

        if (_jamTanganAntikImage != null)
        {
            bool isJam = (speaker == Dialogue.Speaker.JamTanganAntik ||
                          speaker == Dialogue.Speaker.JamTanganAntikJam10 ||
                          speaker == Dialogue.Speaker.JamTanganAntikJam12);

            _jamTanganAntikImage.gameObject.SetActive(isJam);

            if (isJam)
            {
                Sprite targetSprite = null;

                if (speaker == Dialogue.Speaker.JamTanganAntikJam10)
                {
                    targetSprite = _jamTanganAntikJam10Sprite != null ? _jamTanganAntikJam10Sprite : _jamTanganAntikJam12Sprite;
                }
                else if (speaker == Dialogue.Speaker.JamTanganAntikJam12)
                {
                    targetSprite = _jamTanganAntikJam12Sprite != null ? _jamTanganAntikJam12Sprite : _jamTanganAntikJam10Sprite;
                }
                else // Dialogue.Speaker.JamTanganAntik (default / backward compatible)
                {
                    if (_activeDialogLines == _dialogSpawnUlangLines && _jamTanganAntikJam10Sprite != null)
                    {
                        targetSprite = _jamTanganAntikJam10Sprite;
                    }
                    else
                    {
                        targetSprite = _jamTanganAntikJam12Sprite != null ? _jamTanganAntikJam12Sprite : _jamTanganAntikJam10Sprite;
                    }
                }

                if (targetSprite != null)
                {
                    _jamTanganAntikImage.sprite = targetSprite;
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

    private void ResolveReferences()
    {
        if (_dialoguePanel == null)
        {
            Dialogue dialogueComp = FindObjectOfType<Dialogue>(true);
            if (dialogueComp != null)
            {
                _dialoguePanel = dialogueComp.gameObject;

                if (_dialogText == null) _dialogText = dialogueComp.GetComponentInChildren<TMP_Text>(true);
            }
        }

        if (_timeLoopTransition == null && _timeLoopTransitionObject != null)
        {
            _timeLoopTransition = _timeLoopTransitionObject.GetComponent<Transition>();
            if (_timeLoopTransition == null)
            {
                _timeLoopTransition = _timeLoopTransitionObject.GetComponentInChildren<Transition>(true);
            }
        }

        if (_spawnPosGerbong2Depan == null && TriggerDoor.Instance != null)
        {
            _spawnPosGerbong2Depan = TriggerDoor.Instance.SpawnPosGerbong2Depan;
        }

        if (_gameOverImageRenderer == null && _gameOverPanel != null)
        {
            _gameOverImageRenderer = _gameOverPanel.GetComponent<Image>() ?? _gameOverPanel.GetComponentInChildren<Image>(true);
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

        cg.alpha = startAlpha;
        if (duration <= 0.001f)
        {
            cg.alpha = endAlpha;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(startAlpha, endAlpha, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        cg.alpha = endAlpha;
    }

    /// <summary>
    /// Memutar seluruh sprite gambar Game Over satu per satu pada GameOverPanel.
    /// Tiap sprite berdurasi 3 detik dengan animasi Fade In dan Fade Out alpha per pergantian sprite.
    /// Input player dinonaktifkan secara otomatis dan sequence berjalan sendiri hingga selesai.
    /// </summary>
    public IEnumerator PlayGameOverSequenceRoutine()
    {
        // 1. Matikan seluruh visual dialog time loop agar bersih dan tidak menimpa gambar
        HideDialogueVisuals();

        // 2. Pastikan input player mati
        if (GameInput.Instance != null)
        {
            GameInput.Instance.SetInputActive(false);
        }

        if (_gameOverPanel == null)
        {
            yield return new WaitForSeconds(1.0f);
            yield break;
        }

        _gameOverPanel.SetActive(true);
        _gameOverPanel.transform.SetAsLastSibling();

        if (_gameOverImageRenderer == null)
        {
            _gameOverImageRenderer = _gameOverPanel.GetComponent<Image>() ?? _gameOverPanel.GetComponentInChildren<Image>(true);
        }

        CanvasGroup cg = EnsureCanvasGroup(_gameOverPanel);

        // Jika tidak ada sprite di array, cukup tampilkan panel game over default selama 3 detik
        if (_gameOverSprites == null || _gameOverSprites.Length == 0)
        {
            cg.alpha = 0f;
            yield return FadeCanvasGroupRoutine(cg, 0f, 1f, _gameOverFadeDuration);
            yield return new WaitForSeconds(_gameOverImageDuration);
            yield break;
        }

        // Siapkan panel
        cg.alpha = 0f;

        // Putar tiap sprite dari array
        for (int i = 0; i < _gameOverSprites.Length; i++)
        {
            Sprite currentSprite = _gameOverSprites[i];
            if (currentSprite == null) continue;

            if (_gameOverImageRenderer != null)
            {
                _gameOverImageRenderer.sprite = currentSprite;
                _gameOverImageRenderer.enabled = true;
            }

            // 1. Animasi Fade In (alpha 0 -> 1) tanpa StartCoroutine bersarang
            yield return FadeCanvasGroupRoutine(cg, 0f, 1f, _gameOverFadeDuration);

            // 2. Durasi tampil gambar (default 3 detik)
            yield return new WaitForSeconds(_gameOverImageDuration);

            // 3. Jika bukan gambar terakhir, lakukan Fade Out (alpha 1 -> 0) sebelum beralih ke sprite berikutnya
            if (i < _gameOverSprites.Length - 1)
            {
                yield return FadeCanvasGroupRoutine(cg, 1f, 0f, _gameOverFadeDuration);
            }
            // Sprite terakhir sengaja dibiarkan tetap tampak (alpha 1) agar transisi Time Loop Fade In
            // langsung menutupi di atasnya dan dinonaktifkan di tengah transisi
        }
    }

    /// <summary>
    /// Menonaktifkan GameObject panel Game Over.
    /// </summary>
    public void DeactivateGameOverPanel()
    {
        if (_gameOverPanel != null)
        {
            _gameOverPanel.SetActive(false);
        }
    }

    /// <summary>
    /// Alias untuk DeactivateGameOverPanel demi kompatibilitas.
    /// </summary>
    public void DeactivateAllGameOverImages() => DeactivateGameOverPanel();

    /// <summary>
    /// Menyembunyikan seluruh visual dialog (panel, teks, speaker, karakter, background)
    /// agar tidak menimpa gambar-gambar Game Over saat ditampilkan.
    /// </summary>
    public void HideDialogueVisuals()
    {
        _isDialogueActive = false;

        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
            _typingCoroutine = null;
        }

        HideAllCharacterImages();
        SetDialogBackgroundActive(false);

        if (_dialoguePanel != null && _dialoguePanel != gameObject)
        {
            _dialoguePanel.SetActive(false);
        }

        // Matikan seluruh child visual di bawah Dialog TimeLoop
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child != null)
            {
                child.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Menonaktifkan panel dialog Time Loop dan seluruh GameObject-nya
    /// agar layar benar-benar bersih dan tidak menimpa gambar-gambar Time Loop.
    /// </summary>
    public void DeactivateDialoguePanel()
    {
        HideDialogueVisuals();

        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(false);
        }

        gameObject.SetActive(false);
    }

    /// <summary>
    /// Mengaktifkan kembali visual dialog untuk sesi berikutnya.
    /// </summary>
    public void ShowDialogueVisuals()
    {
        gameObject.SetActive(true);

        if (_dialoguePanel != null)
        {
            _dialoguePanel.SetActive(true);
            _dialoguePanel.transform.SetAsLastSibling();
        }

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child != null && child.gameObject != _dialogBackground)
            {
                child.gameObject.SetActive(true);
            }
        }
    }
}
