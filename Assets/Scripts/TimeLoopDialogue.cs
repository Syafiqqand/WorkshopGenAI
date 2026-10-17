using System;
using System.Collections;
using TMPro;
using UnityEngine;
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

    [Header("Background Dialog")]
    [Tooltip("GameObject background dialog. Otomatis dinonaktifkan (tanpa background) sesuai permintaan.")]
    [SerializeField] private GameObject _dialogBackground;

    [Header("Dialog Lines Time Loop")]
    [Tooltip("Daftar dialog khusus saat waktu mencapai jam 12 malam (00:00) / Time Loop terjadi.")]
    [SerializeField] private Dialogue.DialogueLine[] _timeLoopDialogLines = new Dialogue.DialogueLine[]
    {
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoPanik, Text = "Hah?! Keretanya... seluruh gerbong mulai lenyap tertelan kegelapan?!" },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.Kurotsuki, Text = "Waktumu sudah habis, Yumo. Seluruh kereta ini sudah menjadi milikku!" },
        new Dialogue.DialogueLine { Speaker = Dialogue.Speaker.YumoPanik, Text = "Sialan... tubuhku... ditarik kembali?!" }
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

    public bool IsTimeLoopRunning => _isTimeLoopRunning;
    public GameObject TimeLoopTransitionObject => _timeLoopTransitionObject;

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
    /// Memulai sesi dialog Time Loop (dipanggil oleh GameManager saat layar Fade In sudah tertutup).
    /// </summary>
    public void StartDialogueSession(Action onCompleted)
    {
        gameObject.SetActive(true);
        ResolveReferences();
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
        if (_timeLoopDialogLines == null || _timeLoopDialogLines.Length == 0 || _currentIndex >= _timeLoopDialogLines.Length)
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

        Dialogue.DialogueLine currentLine = _timeLoopDialogLines[_currentIndex];

        if (_nameText != null)
        {
            _nameText.gameObject.SetActive(true);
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

        if (_dialogText != null && _timeLoopDialogLines != null && _currentIndex < _timeLoopDialogLines.Length)
        {
            _dialogText.text = _timeLoopDialogLines[_currentIndex].Text ?? "";
        }

        _isTyping = false;
    }

    private void FinishDialogueSession()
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

        gameObject.SetActive(false);
        _isDialogueActive = false;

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

        // 3. Setelah Fade Out selesai, aktifkan kembali kontrol player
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

        // 6. Reset waktu kembali ke jam 10:00 PM (22:00) dan aktifkan kembali waktu
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.SetClockIconActive(true);
            TimeManager.Instance.SetTimeTo10PM();
            TimeManager.Instance.IsTimeRunning = true;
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
    }

    private void HideAllCharacterImages()
    {
        if (_yumoDefaultImage != null) _yumoDefaultImage.gameObject.SetActive(false);
        if (_yumoMarahImage != null) _yumoMarahImage.gameObject.SetActive(false);
        if (_yumoPanikImage != null) _yumoPanikImage.gameObject.SetActive(false);
        if (_yumoSenangImage != null) _yumoSenangImage.gameObject.SetActive(false);
        if (_kurotsukiImage != null) _kurotsukiImage.gameObject.SetActive(false);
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
    }
}
