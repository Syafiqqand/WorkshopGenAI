using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Tombol Play untuk memulai permainan dari awal (prolog).")]
    [SerializeField] private Button _playButton;

    [Tooltip("Tombol Quit untuk keluar dari permainan (atau menghentikan Play Mode di Editor).")]
    [SerializeField] private Button _quitButton;

    [Header("Scene Settings")]
    [Tooltip("Nama scene gameplay yang akan dimuat saat tombol Play diklik.")]
    [SerializeField] private string _gameplaySceneName = "Gameplay";

    [Header("Transition Settings (Opsional)")]
    [Tooltip("Komponen Transition untuk animasi fade sebelum berpindah scene jika ada.")]
    [SerializeField] private Transition _transition;

    public static bool ShouldPlayEntryFadeOut { get; private set; }

    private bool _isLoading = false;

    public static bool ConsumeEntryFadeOutFlag()
    {
        bool value = ShouldPlayEntryFadeOut;
        ShouldPlayEntryFadeOut = false;
        return value;
    }

    private void Awake()
    {
        // Cari otomatis tombol Play / Quit jika belum di-assign di Inspector
        FindButtonsIfNeeded();

        if (_transition == null)
        {
            _transition = FindObjectOfType<Transition>(true);
        }
    }

    private void Start()
    {
        if (_playButton != null)
        {
            _playButton.onClick.AddListener(OnPlayButtonClicked);
            MenuButtonAudio.AttachTo(_playButton);
        }

        if (_quitButton != null)
        {
            _quitButton.onClick.AddListener(OnQuitButtonClicked);
            MenuButtonAudio.AttachTo(_quitButton);
        }
    }

    private void OnDestroy()
    {
        if (_playButton != null)
        {
            _playButton.onClick.RemoveListener(OnPlayButtonClicked);
        }

        if (_quitButton != null)
        {
            _quitButton.onClick.RemoveListener(OnQuitButtonClicked);
        }
    }

    /// <summary>
    /// Memulai permainan dan berpindah ke scene Gameplay (memulai awal game / prolog).
    /// </summary>
    public void PlayGame()
    {
        if (_isLoading) return;
        _isLoading = true;

        SetButtonsInteractable(false);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopBgm(useFade: true);
        }

        StartCoroutine(LoadGameplayRoutine());
    }

    /// <summary>
    /// Keluar dari permainan pada build, atau menghentikan Play Mode saat di Unity Editor.
    /// Catatan WebGL: Application.Quit() menghentikan runtime WebGL, namun penutupan tab browser dikontrol oleh kebijakan browser.
    /// </summary>
    public void QuitGame()
    {
        if (_isLoading) return;
        _isLoading = true;

        SetButtonsInteractable(false);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnPlayButtonClicked()
    {
        PlayGame();
    }

    private void OnQuitButtonClicked()
    {
        QuitGame();
    }

    private void SetButtonsInteractable(bool interactable)
    {
        if (_playButton != null)
        {
            _playButton.interactable = interactable;
        }

        if (_quitButton != null)
        {
            _quitButton.interactable = interactable;
        }
    }

    private void FindButtonsIfNeeded()
    {
        if (_playButton != null && _quitButton != null) return;

        Button[] buttons = FindObjectsOfType<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            Button btn = buttons[i];
            if (btn == null) continue;

            string btnName = btn.gameObject.name;
            if (_quitButton == null && btn != _playButton &&
                (btnName.IndexOf("Quit", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                 btnName.IndexOf("Exit", System.StringComparison.OrdinalIgnoreCase) >= 0))
            {
                _quitButton = btn;
            }
            else if (_playButton == null && btn != _quitButton &&
                     btnName.IndexOf("Play", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                _playButton = btn;
            }
        }

        if (_playButton == null)
        {
            Button fallback = GetComponentInChildren<Button>(true);
            if (fallback != null && fallback != _quitButton)
            {
                _playButton = fallback;
            }
        }
    }

    private IEnumerator LoadGameplayRoutine()
    {
        // Jika ada komponen transisi di Main Menu, putar transisi Fade In terlebih dahulu
        // dan tandai agar scene Gameplay langsung memutar Fade Out saat masuk
        if (_transition != null)
        {
            ShouldPlayEntryFadeOut = true;
            _transition.gameObject.SetActive(true);
            _transition.transform.SetAsLastSibling();
            bool transitionDone = false;
            _transition.PlayFadeIn(() => transitionDone = true, deactivateOnComplete: false);
            while (!transitionDone) yield return null;
        }
        else
        {
            ShouldPlayEntryFadeOut = false;
        }

        SceneManager.LoadScene(_gameplaySceneName);
    }
}

