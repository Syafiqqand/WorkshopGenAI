public interface IDamageable
{
    int CurrentHealth { get; }
    int MaxHealth { get; }
    bool IsDead { get; }
    void TakeDamage(int damage);
    void TakeDamage(int damage, UnityEngine.Vector2 knockbackDirection);
    void TakeDamage(int damage, UnityEngine.Vector2 knockbackDirection, bool isHeavyAttack);
}
