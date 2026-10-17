using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EnemyAnimationController : MonoBehaviour
{
    [Header("Animation State Names")]
    [Tooltip("Nama state animasi idle di Animator Controller.")]
    [SerializeField] private string _idleStateName = "Enemy";

    [Tooltip("Nama state animasi walking di Animator Controller.")]
    [SerializeField] private string _walkingStateName = "EnemyWalking";

    [Tooltip("Nama state animasi serangan 1 di Animator Controller.")]
    [SerializeField] private string _attack1StateName = "EnemyAttack";

    [Tooltip("Nama state animasi serangan 2 di Animator Controller.")]
    [SerializeField] private string _attack2StateName = "EnemyAttack 2";

    [Tooltip("Nama state animasi saat terkena damage.")]
    [SerializeField] private string _takeDamageStateName = "EnemyTakeDamage";

    [Tooltip("Nama state animasi parry musuh.")]
    [SerializeField] private string _parryStateName = "EnemyParry";

    [Tooltip("Nama state animasi kematian musuh.")]
    [SerializeField] private string _deathStateName = "EnemyDeath";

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
        if (string.IsNullOrEmpty(_currentAnimationState))
        {
            PlayIdle();
        }
    }

    /// <summary>
    /// Memainkan animasi langsung berdasarkan nama state di Animator Controller.
    /// </summary>
    public void PlayAnimation(string stateName, bool forceRestart = false)
    {
        if (string.IsNullOrEmpty(stateName) || _animator == null) return;

        if (!forceRestart && _currentAnimationState == stateName) return;

        _animator.Play(stateName, -1, 0f);
        _currentAnimationState = stateName;
    }

    public void PlayIdle() => PlayAnimation(_idleStateName);
    public void PlayWalking() => PlayAnimation(_walkingStateName);
    public void PlayAttack1(bool forceRestart = true) => PlayAnimation(_attack1StateName, forceRestart);
    public void PlayAttack2(bool forceRestart = true) => PlayAnimation(_attack2StateName, forceRestart);
    public void PlayTakeDamage() => PlayAnimation(_takeDamageStateName, true);
    public void PlayParry(bool forceRestart = false) => PlayAnimation(_parryStateName, forceRestart);
    public void PlayDeath() => PlayAnimation(_deathStateName, true);
}
