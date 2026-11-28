using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    [Header("Animation State Names")]
    [Tooltip("Nama state animasi idle di Animator Controller.")]
    [SerializeField] private string _idleStateName = "Idle";

    [Tooltip("Nama state animasi walking di Animator Controller.")]
    [SerializeField] private string _walkingStateName = "Walking";

    [Tooltip("Nama state animasi dash di Animator Controller.")]
    [SerializeField] private string _dashStateName = "Dash";

    [Tooltip("Daftar nama state animasi slash/attack combo di Animator Controller secara berurutan.")]
    [SerializeField] private string[] _slashComboStates = new string[] { "Slash", "Slash 2", "Slash 3" };

    [Tooltip("Nama state animasi parry di Animator Controller.")]
    [SerializeField] private string _parryStateName = "Parry";

    [Tooltip("Nama state animasi saat player terkena serangan musuh.")]
    [SerializeField] private string _takeDamageStateName = "TakeDamage";

    [Tooltip("Nama state animasi death di Animator Controller.")]
    [SerializeField] private string _deathStateName = "Death";

    private Animator _animator;
    private string _currentAnimationState;
    private bool _isDead = false;

    public string CurrentAnimationState => _currentAnimationState;
    public int SlashComboCount => _slashComboStates != null ? _slashComboStates.Length : 0;
    public bool IsDead => _isDead;
    public string DeathStateName => _deathStateName;

    private void Reset()
    {
        _animator = GetComponent<Animator>();
    }

    private void Awake()
    {
        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }

        if (_slashComboStates == null || _slashComboStates.Length == 0)
        {
            _slashComboStates = new string[] { "Slash", "Slash 2", "Slash 3" };
        }
    }

    private void Start()
    {
        // Mainkan animasi idle sebagai animasi awal jika belum dalam status mati
        if (!_isDead)
        {
            PlayIdle();
        }
    }

    /// <summary>
    /// Memainkan animasi langsung berdasarkan nama state tanpa perlu transisi di Animator.
    /// </summary>
    public void PlayAnimation(string stateName, bool forceRestart = false)
    {
        if (string.IsNullOrEmpty(stateName) || _animator == null) return;

        // Jika player sudah mati, cegah animasi lain memotong animasi Death
        if (_isDead && !stateName.Equals(_deathStateName, System.StringComparison.OrdinalIgnoreCase)) return;

        // Cegah replay animasi yang sama setiap frame agar clip tidak restart terus dari frame 0
        if (!forceRestart && _currentAnimationState == stateName) return;

        _animator.Play(stateName, -1, 0f);
        _currentAnimationState = stateName;
    }

    /// <summary>
    /// Memainkan animasi Idle.
    /// </summary>
    public void PlayIdle()
    {
        PlayAnimation(_idleStateName);
    }

    /// <summary>
    /// Memainkan animasi Walking.
    /// </summary>
    public void PlayWalking()
    {
        PlayAnimation(_walkingStateName);
    }

    /// <summary>
    /// Memainkan animasi Dash.
    /// </summary>
    public void PlayDash()
    {
        PlayAnimation(_dashStateName);
    }

    /// <summary>
    /// Memainkan animasi Parry saat player menahan tombol Shift.
    /// </summary>
    public void PlayParry()
    {
        PlayAnimation(_parryStateName);
    }

    /// <summary>
    /// Memainkan animasi Slash/Attack berdasarkan nomor urut kombo (0 = Slash 1, 1 = Slash 2, 2 = Slash 3).
    /// </summary>
    public void PlaySlash(int comboIndex = 0, bool forceRestart = false)
    {
        if (_slashComboStates != null && _slashComboStates.Length > 0)
        {
            int index = Mathf.Clamp(comboIndex, 0, _slashComboStates.Length - 1);
            PlayAnimation(_slashComboStates[index], forceRestart);
        }
    }

    /// <summary>
    /// Memainkan animasi TakeDamage saat terkena serangan.
    /// </summary>
    public void PlayTakeDamage()
    {
        PlayAnimation(_takeDamageStateName, true);
    }

    /// <summary>
    /// Memainkan animasi Death saat HP player habis dan mengunci animator di state ini agar stay di frame terakhir.
    /// </summary>
    public void PlayDeath()
    {
        _isDead = true;
        PlayAnimation(_deathStateName, forceRestart: true);
    }

    /// <summary>
    /// Mereset status mati agar animasi normal dapat dimainkan kembali (misal saat restart/respawn).
    /// </summary>
    public void ResetDeathState()
    {
        _isDead = false;
    }

    /// <summary>
    /// Mengambil durasi animasi death (dalam detik) dari runtime Animator Controller atau fallback.
    /// </summary>
    public float GetDeathAnimationDuration()
    {
        if (_animator != null && _animator.runtimeAnimatorController != null)
        {
            AnimationClip[] clips = _animator.runtimeAnimatorController.animationClips;
            if (clips != null)
            {
                for (int i = 0; i < clips.Length; i++)
                {
                    if (clips[i] != null && clips[i].name.Equals(_deathStateName, System.StringComparison.OrdinalIgnoreCase))
                    {
                        return clips[i].length;
                    }
                }
            }
        }
        return 0.75f;
    }
}
