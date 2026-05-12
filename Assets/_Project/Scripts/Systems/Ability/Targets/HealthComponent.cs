using System;
using UnityEngine;

namespace Project.Systems.Ability
{
    /// <summary>
    /// HP container. Attaches to the player and to any damageable scene object.
    /// Separate from PlayerStats — Stats holds modifier-driven ceilings; this holds current value.
    /// </summary>
    public sealed class HealthComponent : MonoBehaviour, IDamageable
    {
        [SerializeField] private int _maxHealth = 100;
        [SerializeField] private int _currentHealth = 100;

        public int CurrentHealth => _currentHealth;
        public int MaxHealth => _maxHealth;
        public bool IsAlive => _currentHealth > 0;

        public event Action<int, int> OnHealthChanged;
        public event Action OnDied;

        private void Awake()
        {
            if (_currentHealth <= 0) _currentHealth = _maxHealth;
        }

        public void TakeDamage(int amount, GameObject source)
        {
            if (!IsAlive || amount <= 0) return;
            _currentHealth = Mathf.Max(0, _currentHealth - amount);
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
            if (!IsAlive) OnDied?.Invoke();
        }

        public void Heal(int amount, GameObject source)
        {
            if (!IsAlive || amount <= 0) return;
            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        }

        public void SetMaxHealth(int newMax)
        {
            _maxHealth = Mathf.Max(1, newMax);
            if (_currentHealth > _maxHealth) _currentHealth = _maxHealth;
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        }
    }
}
