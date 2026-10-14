using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PrologManager : MonoBehaviour
{
    public enum Speaker
    {
        Yumo,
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
    [Tooltip("Image UI untuk karakter Yumo.")]
    [SerializeField] private Image _imageYumo;

    [Tooltip("Image UI untuk karakter Ketua.")]
    [SerializeField] private Image _imageKetua;

    [Header("Speaker Display Style")]
    [Tooltip("Jika dicentang, karakter yang tidak sedang bicara akan disembunyikan. Jika tidak dicentang, akan digelapkan (dimmed).")]
    [SerializeField] private bool _hideInactiveSpeaker = false;

    [Tooltip("Warna untuk karakter yang sedang aktif berbicara.")]
    [SerializeField] private Color _activeSpeakerColor = Color.white;

    [Tooltip("Warna untuk karakter yang sedang diam / tidak berbicara.")]
    [SerializeField] private Color _inactiveSpeakerColor = new Color(0.45f, 0.45f, 0.45f, 0.8f);

    [Header("Dialog List")]
    [Tooltip("Daftar dialog berurutan. Setiap elemen memiliki dropdown pemilihan pembicara (Yumo / Ketua) dan isi teks.")]
    [SerializeField] private DialogLine[] _dialogLines;

    [Header("Typewriter Settings")]
    [Tooltip("Kecepatan animasi mengetik (detik per karakter). Makin kecil nilainya makin cepat.")]
    [Range(0.01f, 0.1f)]
    [SerializeField] private float _typingSpeed = 0.03f;

    [Header("Settings")]
    [Tooltip("Mulai dialog secara otomatis saat GameObject ini aktif jika belum dipanggil GameManager.")]
    [SerializeField] private bool _autoStartOnAwake = true;

    private int _currentLineIndex = 0;
    private bool _isTyping = false;
    private Coroutine _typingCoroutine;

    private void Start()
    {
        if (_autoStartOnAwake)
        {
            StartPrologue();
        }
    }

    private void Update()
    {
        HandleInput();
    }

    /// <summary>
    /// Memulai alur prolog dari dialog pertama.
    /// </summary>
    public void StartPrologue()
    {
        // Pastikan player dan input gameplay tidak aktif selama prolog
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPlayerActive(false);
        }

        _currentLineIndex = 0;
        DisplayCurrentLine();
    }

    private void HandleInput()
    {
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
                _currentLineIndex++;
                DisplayCurrentLine();
            }
        }
    }

    private void DisplayCurrentLine()
    {
        // Jika seluruh dialog sudah habis, akhiri prolog dan mulai gameplay
        if (_dialogLines == null || _dialogLines.Length == 0 || _currentLineIndex >= _dialogLines.Length)
        {
            EndPrologue();
            return;
        }

        DialogLine line = _dialogLines[_currentLineIndex];

        // Perbarui tampilan gambar karakter yang sedang bicara
        UpdateSpeakerVisual(line.Speaker);

        // Mulai animasi efek mengetik teks
        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
        }
        _typingCoroutine = StartCoroutine(TypewriterRoutine(line.Text));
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

        if (_dialogText != null && _dialogLines != null && _currentLineIndex < _dialogLines.Length)
        {
            _dialogText.text = _dialogLines[_currentLineIndex].Text;
        }

        _isTyping = false;
    }

    private void UpdateSpeakerVisual(Speaker speaker)
    {
        bool isYumo = speaker == Speaker.Yumo;

        if (_hideInactiveSpeaker)
        {
            if (_imageYumo != null) _imageYumo.gameObject.SetActive(isYumo);
            if (_imageKetua != null) _imageKetua.gameObject.SetActive(!isYumo);
        }
        else
        {
            // Sorot karakter yang aktif berbicara, dan redupkan karakter yang tidak berbicara
            if (_imageYumo != null)
            {
                _imageYumo.gameObject.SetActive(true);
                _imageYumo.color = isYumo ? _activeSpeakerColor : _inactiveSpeakerColor;
                _imageYumo.transform.localScale = isYumo ? Vector3.one * 1.05f : Vector3.one;
            }

            if (_imageKetua != null)
            {
                _imageKetua.gameObject.SetActive(true);
                _imageKetua.color = !isYumo ? _activeSpeakerColor : _inactiveSpeakerColor;
                _imageKetua.transform.localScale = !isYumo ? Vector3.one * 1.05f : Vector3.one;
            }
        }

        if (_speakerNameText != null)
        {
            _speakerNameText.text = isYumo ? "Yumo" : "Ketua";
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
