using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Prologue Settings")]
    [Tooltip("GameObject root prolog (berisi semua UI prolog dan komponen PrologManager).")]
    [SerializeField] private GameObject _prologueObject;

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
    }

    private void Start()
    {
        FindPlayerIfNeeded();

        // Saat game pertama kali dimulai, masuk ke prolog terlebih dahulu jika ada
        if (_prologueObject != null)
        {
            StartPrologueFlow();
        }
        else
        {
            StartGameplayFlow();
        }
    }

    private void StartPrologueFlow()
    {
        // Nonaktifkan player dan seluruh input gameplay saat prolog berlangsung
        SetPlayerActive(false);

        _prologueObject.SetActive(true);

        PrologManager prologManager = _prologueObject.GetComponent<PrologManager>();
        if (prologManager == null)
        {
            prologManager = _prologueObject.GetComponentInChildren<PrologManager>(true);
        }

        if (prologManager != null)
        {
            prologManager.StartPrologue();
        }
    }

    /// <summary>
    /// Dipanggil saat seluruh dialog prolog selesai untuk memulai gameplay utama.
    /// </summary>
    public void CompletePrologue()
    {
        if (_prologueObject != null)
        {
            _prologueObject.SetActive(false);
        }

        StartGameplayFlow();
    }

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
}
