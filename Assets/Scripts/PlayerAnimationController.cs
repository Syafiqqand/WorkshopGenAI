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

    private Animator _animator;
    private string _currentAnimationState;

    public string CurrentAnimationState => _currentAnimationState;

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
    }

    private void Start()
    {
        // Mainkan animasi idle sebagai animasi awal
        PlayIdle();
    }

    /// <summary>
    /// Memainkan animasi langsung berdasarkan nama state tanpa perlu transisi di Animator.
    /// </summary>
    public void PlayAnimation(string stateName)
    {
        if (string.IsNullOrEmpty(stateName) || _animator == null) return;

        // Cegah replay animasi yang sama setiap frame agar clip tidak restart terus dari frame 0
        if (_currentAnimationState == stateName) return;

        _animator.Play(stateName);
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
}
