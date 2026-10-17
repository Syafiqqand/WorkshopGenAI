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

    private Animator _animator;
    private string _currentAnimationState;

    public string CurrentAnimationState => _currentAnimationState;
    public int SlashComboCount => _slashComboStates != null ? _slashComboStates.Length : 0;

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
        // Mainkan animasi idle sebagai animasi awal
        PlayIdle();
    }

    /// <summary>
    /// Memainkan animasi langsung berdasarkan nama state tanpa perlu transisi di Animator.
    /// </summary>
    public void PlayAnimation(string stateName, bool forceRestart = false)
    {
        if (string.IsNullOrEmpty(stateName) || _animator == null) return;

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
}
