using UnityEngine;

namespace Project.Systems.Ability
{
    /// <summary>
    /// Anything that can take damage or be healed. The ability system targets this interface,
    /// not specific MonoBehaviour types. Player, enemies, training dummies all implement it.
    /// </summary>
    public interface IDamageable
    {
        int CurrentHealth { get; }
        int MaxHealth { get; }
        bool IsAlive { get; }

        void TakeDamage(int amount, GameObject source);
        void Heal(int amount, GameObject source);
    }
}
