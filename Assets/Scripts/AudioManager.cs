using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public enum BgmType
    {
        None = 0,
        MainMenu,
        AfterPrologue,
        AfterTimeSkip,
        FightKloningan,
        FightKurotsuki,
        TimeLoop,
        Win
    }

    public enum SfxType
    {
        Click,
        Hover,
        Slash1,
        Slash2,
        Slash3,
        ClockTickTimeLoop,
        DashRen,
        ParryRen,
        FootstepRen1,
        FootstepRen2,
        ParryIblis,
        Attack1Iblis,
        Attack2Iblis,
        FootstepIblis1,
        FootstepIblis2
    }

    [System.Serializable]
    public struct AudioClipSetting
    {
        public AudioClip Clip;

        [Range(0f, 1f)]
        public float Volume;

        public AudioClipSetting(AudioClip clip, float volume = 1f)
        {
            Clip = clip;
            Volume = volume;
        }
    }

    [Header("Master Volume Settings")]
    [Tooltip("Volume utama untuk seluruh BGM (0 - 1).")]
    [Range(0f, 1f)]
    [SerializeField] private float _masterBgmVolume = 1f;

    [Tooltip("Volume utama untuk seluruh SFX (0 - 1).")]
    [Range(0f, 1f)]
    [SerializeField] private float _masterSfxVolume = 1f;

    [Header("BGM Fade & Death Volume Settings")]
    [Tooltip("Durasi fade out BGM lama saat pergantian BGM (detik).")]
    [SerializeField] private float _bgmFadeOutDuration = 0.5f;

    [Tooltip("Durasi fade in BGM baru saat pergantian BGM (detik).")]
    [SerializeField] private float _bgmFadeInDuration = 0.5f;

    [Tooltip("Skala volume BGM saat player mati (misal 0.25 = 25% dari volume normal).")]
    [Range(0f, 1f)]
    [SerializeField] private float _playerDeathBgmScale = 0.25f;

    [Tooltip("Durasi penurunan volume BGM saat player mati (detik).")]
    [SerializeField] private float _deathVolumeFadeDuration = 0.6f;

    [Header("Audio Sources (Opsional, dibuat otomatis jika kosong)")]
    [SerializeField] private AudioSource _bgmSource;
    [SerializeField] private AudioSource _sfxSource;

    [Header("Scene Names")]
    [SerializeField] private string _mainMenuSceneName = "MainMenu";
    [SerializeField] private string _gameplaySceneName = "Gameplay";

    [Header("BGM Clips & Volumes")]
    [SerializeField] private AudioClipSetting _bgmMainMenu = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _bgmAfterPrologue = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _bgmAfterTimeSkip = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _bgmFightKloningan = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _bgmFightKurotsuki = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _bgmTimeLoop = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _bgmWin = new AudioClipSetting(null, 1f);

    [Header("SFX Clips & Volumes")]
    [SerializeField] private AudioClipSetting _sfxClick = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxHover = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxSlash1 = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxSlash2 = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxSlash3 = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxClockTickTimeLoop = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxDashRen = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxParryRen = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxFootstepRen1 = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxFootstepRen2 = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxParryIblis = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxAttack1Iblis = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxAttack2Iblis = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxFootstepIblis1 = new AudioClipSetting(null, 1f);
    [SerializeField] private AudioClipSetting _sfxFootstepIblis2 = new AudioClipSetting(null, 1f);

    private BgmType _currentBgm = BgmType.None;
    private BgmType _targetBgm = BgmType.None;
    private float _bgmVolumeScale = 1f;
    private float _bgmFadeFactor = 1f;
    private Coroutine _bgmTransitionCoroutine;
    private Coroutine _bgmScaleCoroutine;

    public BgmType CurrentBgm => _currentBgm;
    public float MasterBgmVolume => _masterBgmVolume;
    public float MasterSfxVolume => _masterSfxVolume;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            EnsureAudioSources();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (Instance != this) return;

        string activeScene = SceneManager.GetActiveScene().name;
        if (activeScene.Equals(_mainMenuSceneName, System.StringComparison.OrdinalIgnoreCase))
        {
            PlayBgm(BgmType.MainMenu, useFade: true);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void OnValidate()
    {
        _masterBgmVolume = Mathf.Clamp01(_masterBgmVolume);
        _masterSfxVolume = Mathf.Clamp01(_masterSfxVolume);
        _playerDeathBgmScale = Mathf.Clamp01(_playerDeathBgmScale);
        _bgmFadeOutDuration = Mathf.Max(0f, _bgmFadeOutDuration);
        _bgmFadeInDuration = Mathf.Max(0f, _bgmFadeInDuration);
        _deathVolumeFadeDuration = Mathf.Max(0f, _deathVolumeFadeDuration);

        if (Application.isPlaying && Instance == this)
        {
            ApplyCurrentBgmVolume();
        }
    }

    private void EnsureAudioSources()
    {
        if (_bgmSource == null)
        {
            Transform bgmChild = transform.Find("BGM Source");
            if (bgmChild != null)
            {
                _bgmSource = bgmChild.GetComponent<AudioSource>();
            }

            if (_bgmSource == null)
            {
                GameObject bgmObj = new GameObject("BGM Source");
                bgmObj.transform.SetParent(transform);
                _bgmSource = bgmObj.AddComponent<AudioSource>();
            }
        }

        _bgmSource.loop = true;
        _bgmSource.playOnAwake = false;

        if (_sfxSource == null)
        {
            Transform sfxChild = transform.Find("SFX Source");
            if (sfxChild != null)
            {
                _sfxSource = sfxChild.GetComponent<AudioSource>();
            }

            if (_sfxSource == null)
            {
                GameObject sfxObj = new GameObject("SFX Source");
                sfxObj.transform.SetParent(transform);
                _sfxSource = sfxObj.AddComponent<AudioSource>();
            }
        }

        _sfxSource.loop = false;
        _sfxSource.playOnAwake = false;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != this) return;

        // Pulihkan skala volume normal setiap berpindah/memuat ulang scene
        ResetBgmVolumeScaleImmediate();

        if (scene.name.Equals(_mainMenuSceneName, System.StringComparison.OrdinalIgnoreCase))
        {
            PlayBgm(BgmType.MainMenu, useFade: true);
        }
        else if (scene.name.Equals(_gameplaySceneName, System.StringComparison.OrdinalIgnoreCase))
        {
            // Hentikan/fade-out BGM sebelumnya agar Prolog dimulai dalam suasana tenang
            // (Jika SkipProlog aktif, GameManager.Start akan langsung memutar BGM Setelah Prolog)
            StopBgm(useFade: true);
        }
    }

    /// <summary>
    /// Mengatur master volume BGM (0 - 1) dan langsung memperbarui BGM yang sedang diputar.
    /// </summary>
    public void SetMasterBgmVolume(float volume)
    {
        _masterBgmVolume = Mathf.Clamp01(volume);
        ApplyCurrentBgmVolume();
    }

    /// <summary>
    /// Mengatur master volume SFX (0 - 1).
    /// </summary>
    public void SetMasterSfxVolume(float volume)
    {
        _masterSfxVolume = Mathf.Clamp01(volume);
    }

    /// <summary>
    /// Memutar BGM tertentu dengan transisi fade out BGM lama lalu fade in BGM baru.
    /// </summary>
    public void PlayBgm(BgmType type, bool useFade = true)
    {
        if (type == BgmType.None)
        {
            StopBgm(useFade);
            return;
        }

        EnsureAudioSources();
        AudioClipSetting setting = GetBgmSetting(type);
        if (setting.Clip == null)
        {
            return;
        }

        // Jika BGM yang sama sudah aktif atau sedang dituju, cukup pastikan volumenya sesuai
        if (_targetBgm == type && (_bgmTransitionCoroutine != null || (_bgmSource.isPlaying && _bgmSource.clip == setting.Clip)))
        {
            ApplyCurrentBgmVolume();
            return;
        }

        _targetBgm = type;

        if (_bgmTransitionCoroutine != null)
        {
            StopCoroutine(_bgmTransitionCoroutine);
            _bgmTransitionCoroutine = null;
        }

        if (!useFade || (_bgmFadeOutDuration <= 0.001f && _bgmFadeInDuration <= 0.001f))
        {
            _currentBgm = type;
            _bgmSource.clip = setting.Clip;
            _bgmFadeFactor = 1f;
            ApplyCurrentBgmVolume();
            _bgmSource.Play();
            return;
        }

        _bgmTransitionCoroutine = StartCoroutine(TransitionBgmRoutine(type, setting));
    }

    /// <summary>
    /// Menghentikan BGM yang sedang berjalan (opsional dengan fade out).
    /// </summary>
    public void StopBgm(bool useFade = true)
    {
        EnsureAudioSources();
        _targetBgm = BgmType.None;

        if (_bgmTransitionCoroutine != null)
        {
            StopCoroutine(_bgmTransitionCoroutine);
            _bgmTransitionCoroutine = null;
        }

        if (!_bgmSource.isPlaying)
        {
            _currentBgm = BgmType.None;
            _bgmFadeFactor = 0f;
            _bgmSource.volume = 0f;
            return;
        }

        if (!useFade || _bgmFadeOutDuration <= 0.001f)
        {
            _bgmSource.Stop();
            _bgmSource.clip = null;
            _currentBgm = BgmType.None;
            _bgmFadeFactor = 0f;
            _bgmSource.volume = 0f;
            return;
        }

        _bgmTransitionCoroutine = StartCoroutine(FadeOutAndStopBgmRoutine());
    }

    /// <summary>
    /// Mengecilkan volume BGM saat player mati tanpa menghentikan BGM battle,
    /// atau mengembalikannya ke volume normal.
    /// </summary>
    public void SetPlayerDeathBgmVolume(bool isDead)
    {
        float targetScale = isDead ? _playerDeathBgmScale : 1f;

        if (_bgmScaleCoroutine != null)
        {
            StopCoroutine(_bgmScaleCoroutine);
            _bgmScaleCoroutine = null;
        }

        if (_deathVolumeFadeDuration <= 0.001f)
        {
            _bgmVolumeScale = targetScale;
            ApplyCurrentBgmVolume();
            return;
        }

        _bgmScaleCoroutine = StartCoroutine(FadeBgmVolumeScaleRoutine(targetScale, _deathVolumeFadeDuration));
    }

    public void ResetBgmVolumeScaleImmediate()
    {
        if (_bgmScaleCoroutine != null)
        {
            StopCoroutine(_bgmScaleCoroutine);
            _bgmScaleCoroutine = null;
        }

        _bgmVolumeScale = 1f;
        ApplyCurrentBgmVolume();
    }

    /// <summary>
    /// Memutar SFX berdasarkan kategori SfxType.
    /// </summary>
    public void PlaySfx(SfxType type)
    {
        EnsureAudioSources();
        AudioClipSetting setting = GetSfxSetting(type);
        if (setting.Clip == null) return;

        float finalVolume = Mathf.Clamp01(setting.Volume * _masterSfxVolume);
        _sfxSource.PlayOneShot(setting.Clip, finalVolume);
    }

    public void PlayClickSfx() => PlaySfx(SfxType.Click);
    public void PlayHoverSfx() => PlaySfx(SfxType.Hover);
    public void PlayClockTickTimeLoopSfx() => PlaySfx(SfxType.ClockTickTimeLoop);
    public void PlayDashRenSfx() => PlaySfx(SfxType.DashRen);
    public void PlayParryRenSfx() => PlaySfx(SfxType.ParryRen);
    public void PlayFootstepRenSfx(int stepIndex) => PlaySfx((stepIndex % 2 == 0) ? SfxType.FootstepRen1 : SfxType.FootstepRen2);
    public void PlayParryIblisSfx() => PlaySfx(SfxType.ParryIblis);
    public void PlayAttackIblisSfx(bool isAttack2) => PlaySfx(isAttack2 ? SfxType.Attack2Iblis : SfxType.Attack1Iblis);
    public void PlayFootstepIblisSfx(int stepIndex) => PlaySfx((stepIndex % 2 == 0) ? SfxType.FootstepIblis1 : SfxType.FootstepIblis2);

    /// <summary>
    /// Memutar SFX tebasan pedang sesuai index combo (0 = Slash 1, 1 = Slash 2, 2 = Slash 3).
    /// </summary>
    public void PlaySlashSfx(int comboIndex)
    {
        switch (comboIndex)
        {
            case 0:
                PlaySfx(SfxType.Slash1);
                break;
            case 1:
                PlaySfx(SfxType.Slash2);
                break;
            default:
                PlaySfx(SfxType.Slash3);
                break;
        }
    }

    private IEnumerator TransitionBgmRoutine(BgmType nextType, AudioClipSetting nextSetting)
    {
        // 1. Fade out BGM lama jika sedang berjalan
        if (_bgmSource.isPlaying && _bgmSource.clip != null && _bgmFadeFactor > 0f)
        {
            float startFactor = _bgmFadeFactor;
            float elapsedOut = 0f;
            float fadeOutDur = Mathf.Max(0.01f, _bgmFadeOutDuration);

            while (elapsedOut < fadeOutDur)
            {
                elapsedOut += Time.unscaledDeltaTime;
                _bgmFadeFactor = Mathf.Lerp(startFactor, 0f, elapsedOut / fadeOutDur);
                ApplyCurrentBgmVolume();
                yield return null;
            }
        }

        _bgmSource.Stop();
        _bgmFadeFactor = 0f;
        ApplyCurrentBgmVolume();

        // 2. Ganti ke BGM baru lalu Fade In
        _currentBgm = nextType;
        _bgmSource.clip = nextSetting.Clip;
        _bgmSource.Play();

        float elapsedIn = 0f;
        float fadeInDur = Mathf.Max(0.01f, _bgmFadeInDuration);
        while (elapsedIn < fadeInDur)
        {
            elapsedIn += Time.unscaledDeltaTime;
            _bgmFadeFactor = Mathf.Lerp(0f, 1f, elapsedIn / fadeInDur);
            ApplyCurrentBgmVolume();
            yield return null;
        }

        _bgmFadeFactor = 1f;
        ApplyCurrentBgmVolume();
        _bgmTransitionCoroutine = null;
    }

    private IEnumerator FadeOutAndStopBgmRoutine()
    {
        float startFactor = _bgmFadeFactor;
        float elapsed = 0f;
        float fadeOutDur = Mathf.Max(0.01f, _bgmFadeOutDuration);

        while (elapsed < fadeOutDur)
        {
            elapsed += Time.unscaledDeltaTime;
            _bgmFadeFactor = Mathf.Lerp(startFactor, 0f, elapsed / fadeOutDur);
            ApplyCurrentBgmVolume();
            yield return null;
        }

        _bgmSource.Stop();
        _bgmSource.clip = null;
        _currentBgm = BgmType.None;
        _bgmFadeFactor = 0f;
        _bgmSource.volume = 0f;
        _bgmTransitionCoroutine = null;
    }

    private IEnumerator FadeBgmVolumeScaleRoutine(float targetScale, float duration)
    {
        float startScale = _bgmVolumeScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            _bgmVolumeScale = Mathf.Lerp(startScale, targetScale, elapsed / duration);
            ApplyCurrentBgmVolume();
            yield return null;
        }

        _bgmVolumeScale = targetScale;
        ApplyCurrentBgmVolume();
        _bgmScaleCoroutine = null;
    }

    private void ApplyCurrentBgmVolume()
    {
        if (_bgmSource == null) return;

        if (_currentBgm == BgmType.None)
        {
            _bgmSource.volume = 0f;
            return;
        }

        AudioClipSetting setting = GetBgmSetting(_currentBgm);
        _bgmSource.volume = Mathf.Clamp01(setting.Volume * _masterBgmVolume * _bgmVolumeScale * _bgmFadeFactor);
    }

    private AudioClipSetting GetBgmSetting(BgmType type)
    {
        switch (type)
        {
            case BgmType.MainMenu: return _bgmMainMenu;
            case BgmType.AfterPrologue: return _bgmAfterPrologue;
            case BgmType.AfterTimeSkip: return _bgmAfterTimeSkip;
            case BgmType.FightKloningan: return _bgmFightKloningan;
            case BgmType.FightKurotsuki: return _bgmFightKurotsuki;
            case BgmType.TimeLoop: return _bgmTimeLoop;
            case BgmType.Win: return _bgmWin;
            default: return default;
        }
    }

    private AudioClipSetting GetSfxSetting(SfxType type)
    {
        switch (type)
        {
            case SfxType.Click: return _sfxClick;
            case SfxType.Hover: return _sfxHover;
            case SfxType.Slash1: return _sfxSlash1;
            case SfxType.Slash2: return _sfxSlash2;
            case SfxType.Slash3: return _sfxSlash3;
            case SfxType.ClockTickTimeLoop: return _sfxClockTickTimeLoop;
            case SfxType.DashRen: return _sfxDashRen;
            case SfxType.ParryRen: return _sfxParryRen;
            case SfxType.FootstepRen1: return _sfxFootstepRen1;
            case SfxType.FootstepRen2: return _sfxFootstepRen2;
            case SfxType.ParryIblis: return _sfxParryIblis;
            case SfxType.Attack1Iblis: return _sfxAttack1Iblis;
            case SfxType.Attack2Iblis: return _sfxAttack2Iblis;
            case SfxType.FootstepIblis1: return _sfxFootstepIblis1;
            case SfxType.FootstepIblis2: return _sfxFootstepIblis2;
            default: return default;
        }
    }
}
