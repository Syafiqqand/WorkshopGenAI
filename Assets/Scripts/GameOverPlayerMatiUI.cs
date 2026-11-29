using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverPlayerMatiUI : MonoBehaviour
{
    public static GameOverPlayerMatiUI Instance { get; private set; }

    [Header("Buttons")]
    [Tooltip("Tombol untuk me-restart level / memuat ulang scene Gameplay.")]
    [SerializeField] private Button _restartButton;

    [Tooltip("Tombol untuk kembali ke Main Menu.")]
    [SerializeField] private Button _backToMenuButton;

    [Header("Settings")]
    [Tooltip("Nama scene Gameplay saat restart.")]
    [SerializeField] private string _gameplaySceneName = "Gameplay";

    [Tooltip("Nama scene Main Menu.")]
    [SerializeField] private string _mainMenuSceneName = "MainMenu";

    private void Awake()
    {
        Instance = this;
        FindButtonsIfNeeded();
        SetupButtonListeners();
    }

    private void OnEnable()
    {
        FindButtonsIfNeeded();
        SetupButtonListeners();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        if (_restartButton != null)
        {
            _restartButton.onClick.RemoveListener(OnRestartClicked);
        }
        if (_backToMenuButton != null)
        {
            _backToMenuButton.onClick.RemoveListener(OnBackToMenuClicked);
        }
    }

    private void FindButtonsIfNeeded()
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] == null) continue;
            string objName = buttons[i].gameObject.name.ToLower();

            if (_restartButton == null && objName.Equals("restart button"))
            {
                _restartButton = buttons[i];
            }
            else if (_backToMenuButton == null && (objName.Contains("(1)") || objName.Contains("menu") || objName.Contains("back")))
            {
                _backToMenuButton = buttons[i];
            }
        }

        // Fallback jika belum terdeteksi dari nama
        if (_restartButton == null && buttons.Length > 0)
        {
            _restartButton = buttons[0];
        }
        if (_backToMenuButton == null && buttons.Length > 1)
        {
            _backToMenuButton = buttons[1];
        }
    }

    private void SetupButtonListeners()
    {
        if (_restartButton != null)
        {
            _restartButton.onClick.RemoveListener(OnRestartClicked);
            _restartButton.onClick.AddListener(OnRestartClicked);
            MenuButtonAudio.AttachTo(_restartButton);
        }

        if (_backToMenuButton != null)
        {
            _backToMenuButton.onClick.RemoveListener(OnBackToMenuClicked);
            _backToMenuButton.onClick.AddListener(OnBackToMenuClicked);
            MenuButtonAudio.AttachTo(_backToMenuButton);
        }
    }

    /// <summary>
    /// Menampilkan panel Game Over (Player Mati) dan membawa panel ke urutan terdepan di layar Canvas.
    /// </summary>
    public void ShowGameOver()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        Time.timeScale = 1f;

        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }

        FindButtonsIfNeeded();
        SetupButtonListeners();
    }

    /// <summary>
    /// Menyembunyikan panel Game Over.
    /// </summary>
    public void HideGameOver()
    {
        gameObject.SetActive(false);
    }

    public void OnRestartClicked()
    {
        Time.timeScale = 1f;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ResetBgmVolumeScaleImmediate();
        }
        string activeScene = SceneManager.GetActiveScene().name;
        string targetScene = !string.IsNullOrEmpty(_gameplaySceneName) ? _gameplaySceneName : activeScene;
        SceneManager.LoadScene(targetScene);
    }

    public void OnBackToMenuClicked()
    {
        Time.timeScale = 1f;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ResetBgmVolumeScaleImmediate();
        }
        string targetMenu = !string.IsNullOrEmpty(_mainMenuSceneName) ? _mainMenuSceneName : "MainMenu";
        SceneManager.LoadScene(targetMenu);
    }
}
