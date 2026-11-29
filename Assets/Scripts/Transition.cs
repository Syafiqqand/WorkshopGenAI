using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Transition : MonoBehaviour
{
    [Header("Animator Reference")]
    [Tooltip("Komponen Animator yang berisi state animasi Fade In dan Fade Out.")]
    [SerializeField] private Animator _animator;

    [Tooltip("Komponen Image overlay transisi (opsional, dicari otomatis jika kosong).")]
    [SerializeField] private Image _transitionImage;

    [Header("Animation State Names")]
    [Tooltip("Nama state animasi Fade In di Animator Controller.")]
    [SerializeField] private string _fadeInStateName = "Fade In";

    [Tooltip("Nama state animasi Fade Out di Animator Controller.")]
    [SerializeField] private string _fadeOutStateName = "Fade Out";

    public static Transition Instance { get; private set; }

    private Coroutine _transitionCoroutine;
    private bool _isTransitioning = false;

    public bool IsTransitioning => _isTransitioning;

    private void Awake()
    {
        Instance = this;

        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
            if (_animator == null)
            {
                _animator = GetComponentInChildren<Animator>(true);
            }
        }

        EnsureImageReference();
    }

    private void EnsureImageReference()
    {
        if (_transitionImage == null)
        {
            _transitionImage = GetComponent<Image>();
            if (_transitionImage == null)
            {
                _transitionImage = GetComponentInChildren<Image>(true);
            }
        }
    }

    /// <summary>
    /// Langsung menampilkan layar hitam penuh (alpha = 1) tanpa menunggu satu frame animator.
    /// Berguna saat baru berpindah scene agar tidak ada kilatan frame terang sebelum Fade Out berjalan.
    /// </summary>
    public void SetBlackScreenImmediate()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        EnsureImageReference();

        if (_transitionImage != null)
        {
            Color c = _transitionImage.color;
            c.a = 1f;
            _transitionImage.color = c;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void OnDisable()
    {
        _isTransitioning = false;
    }

    /// <summary>
    /// Memulai rangkaian transisi: Fade In -> callback onBlackScreen -> Fade Out -> callback onComplete -> Nonaktifkan GameObject.
    /// </summary>
    public void PlayFadeInOut(Action onBlackScreen = null, Action onComplete = null)
    {
        // Jika transisi sedang berjalan, abaikan panggilan berulang (misal klik berulang dari player)
        if (_isTransitioning) return;

        gameObject.SetActive(true);
        _isTransitioning = true;

        if (_transitionCoroutine != null)
        {
            StopCoroutine(_transitionCoroutine);
        }
        _transitionCoroutine = StartCoroutine(FadeInOutRoutine(onBlackScreen, onComplete));
    }

    private IEnumerator FadeInOutRoutine(Action onBlackScreen, Action onComplete)
    {
        // 1. Putar Fade In dan tunggu persis sepanjang durasi asli animasinya
        yield return StartCoroutine(PlayStateAndWait(_fadeInStateName));

        // Layar sedang tertutup penuh: eksekusi aksi (misal matikan UI prolog)
        onBlackScreen?.Invoke();

        // 2. Langsung lanjutkan dengan Fade Out dan tunggu persis sepanjang durasi asli animasinya
        yield return StartCoroutine(PlayStateAndWait(_fadeOutStateName));

        _isTransitioning = false;

        // Transisi selesai: eksekusi aksi (misal aktifkan player & gameplay input)
        onComplete?.Invoke();

        // Pastikan GameObject transisi kembali nonaktif
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Memutar hanya animasi Fade In (layar menggelap / tertutup penuh) lalu mengeksekusi onComplete.
    /// </summary>
    public void PlayFadeIn(Action onComplete = null, bool deactivateOnComplete = false)
    {
        // Jika transisi sedang berjalan, abaikan panggilan berulang
        if (_isTransitioning) return;

        gameObject.SetActive(true);
        _isTransitioning = true;

        if (_transitionCoroutine != null)
        {
            StopCoroutine(_transitionCoroutine);
        }
        _transitionCoroutine = StartCoroutine(FadeInOnlyRoutine(onComplete, deactivateOnComplete));
    }

    private IEnumerator FadeInOnlyRoutine(Action onComplete, bool deactivateOnComplete)
    {
        // Putar Fade In dan tunggu sampai selesai
        yield return StartCoroutine(PlayStateAndWait(_fadeInStateName));

        _isTransitioning = false;

        // Eksekusi aksi setelah layar gelap penuh
        onComplete?.Invoke();

        if (deactivateOnComplete)
        {
            // Pastikan GameObject transisi kembali nonaktif jika diminta
            gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Memutar hanya animasi Fade Out (layar perlahan terbuka dari gelap ke transparan) lalu mengeksekusi onComplete.
    /// </summary>
    public void PlayFadeOut(Action onComplete = null)
    {
        // Jika transisi sedang berjalan, abaikan panggilan berulang
        if (_isTransitioning) return;

        SetBlackScreenImmediate();
        _isTransitioning = true;

        if (_transitionCoroutine != null)
        {
            StopCoroutine(_transitionCoroutine);
        }
        _transitionCoroutine = StartCoroutine(FadeOutOnlyRoutine(onComplete));
    }

    private IEnumerator FadeOutOnlyRoutine(Action onComplete)
    {
        // Putar Fade Out dan tunggu sampai selesai
        yield return StartCoroutine(PlayStateAndWait(_fadeOutStateName));

        _isTransitioning = false;

        // Eksekusi aksi setelah layar kembali terang
        onComplete?.Invoke();

        // Pastikan GameObject transisi kembali nonaktif
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Memutar state animasi tertentu dan otomatis menunggu sampai durasi asli klip animasi tersebut selesai.
    /// </summary>
    private IEnumerator PlayStateAndWait(string stateName)
    {
        if (_animator == null) yield break;

        _animator.Play(stateName, -1, 0f);

        // Tunggu satu frame agar Animator mengevaluasi dan berpindah ke state baru
        yield return null;

        // Ambil panjang durasi dari state yang sedang berjalan
        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
        float duration = stateInfo.length;

        // Sesuaikan dengan kecepatan putar (speed) jika ada
        if (stateInfo.speed > 0f)
        {
            duration /= stateInfo.speed;
        }

        // Fallback jika stateInfo belum siap membaca length
        if (duration <= 0.01f)
        {
            duration = GetClipDuration(stateName);
        }

        if (duration > 0.01f)
        {
            yield return new WaitForSeconds(duration);
        }
    }

    /// <summary>
    /// Mencari durasi asli file AnimationClip berdasarkan nama state/clip.
    /// </summary>
    private float GetClipDuration(string stateOrClipName)
    {
        if (_animator != null && _animator.runtimeAnimatorController != null)
        {
            foreach (AnimationClip clip in _animator.runtimeAnimatorController.animationClips)
            {
                if (clip != null && (clip.name.Equals(stateOrClipName, StringComparison.OrdinalIgnoreCase) || stateOrClipName.Contains(clip.name)))
                {
                    return clip.length;
                }
            }
        }
        return 0.5f; // Fallback aman
    }
}
