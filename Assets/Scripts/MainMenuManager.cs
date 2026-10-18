using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Tombol Play untuk memulai permainan dari awal (prolog).")]
    [SerializeField] private Button _playButton;

    [Header("Scene Settings")]
    [Tooltip("Nama scene gameplay yang akan dimuat saat tombol Play diklik.")]
    [SerializeField] private string _gameplaySceneName = "Gameplay";

    [Header("Transition Settings (Opsional)")]
    [Tooltip("Komponen Transition untuk animasi fade sebelum berpindah scene jika ada.")]
    [SerializeField] private Transition _transition;

    private bool _isLoading = false;

    private void Awake()
    {
        // Cari otomatis tombol Play jika belum di-assign di Inspector
        if (_playButton == null)
        {
            _playButton = GetComponentInChildren<Button>(true);
            if (_playButton == null)
            {
                _playButton = FindObjectOfType<Button>(true);
            }
        }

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
        }
    }

    private void OnDestroy()
    {
        if (_playButton != null)
        {
            _playButton.onClick.RemoveListener(OnPlayButtonClicked);
        }
    }

    /// <summary>
    /// Memulai permainan dan berpindah ke scene Gameplay (memulai awal game / prolog).
    /// </summary>
    public void PlayGame()
    {
        if (_isLoading) return;
        _isLoading = true;

        if (_playButton != null)
        {
            _playButton.interactable = false;
        }

        StartCoroutine(LoadGameplayRoutine());
    }

    private void OnPlayButtonClicked()
    {
        PlayGame();
    }

    private IEnumerator LoadGameplayRoutine()
    {
        // Jika ada komponen transisi di Main Menu, putar transisi fade terlebih dahulu
        if (_transition != null)
        {
            _transition.gameObject.SetActive(true);
            bool transitionDone = false;
            _transition.PlayFadeIn(() => transitionDone = true, deactivateOnComplete: false);
            while (!transitionDone) yield return null;
        }

        SceneManager.LoadScene(_gameplaySceneName);
    }
}

