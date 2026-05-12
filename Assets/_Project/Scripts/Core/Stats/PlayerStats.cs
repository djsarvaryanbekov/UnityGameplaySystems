using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Core.Stats
{
    /// <summary>
    /// Runtime stat container on the Player. Holds base values + a list of active modifiers keyed by source.
    /// Final value = base + sum(modifiers).
    /// </summary>
    public sealed class PlayerStats : MonoBehaviour, IPlayerStats
    {
        [Serializable]
        private struct BaseStat { public StatType Stat; public int Value; }

        [SerializeField] private BaseStat[] _baseStats =
        {
            new() { Stat = StatType.MaxHealth, Value = 100 },
            new() { Stat = StatType.MaxMana,   Value = 50  },
            new() { Stat = StatType.Attack,    Value = 10  },
            new() { Stat = StatType.Defense,   Value = 5   },
            new() { Stat = StatType.MoveSpeed, Value = 5   },
        };

        [SerializeField] private int _maxMana = 50;
        [SerializeField] private int _currentMana = 50;

        private readonly Dictionary<StatType, int> _base = new();
        private readonly Dictionary<object, List<StatModifier>> _modifiersBySource = new();

        public event Action<StatType> OnChanged;
        public event Action<int, int> OnManaChanged;

        public int CurrentMana => _currentMana;
        public int MaxMana => _maxMana;

        private void Awake()
        {
            foreach (var b in _baseStats) _base[b.Stat] = b.Value;
        }

        public int GetValue(StatType stat)
        {
            int v = _base.TryGetValue(stat, out var b) ? b : 0;
            foreach (var list in _modifiersBySource.Values)
                for (int i = 0; i < list.Count; i++)
                    if (list[i].Stat == stat) v += list[i].Amount;
            return v;
        }

        public void AddModifier(object source, StatModifier mod)
        {
            if (source == null) source = this;
            if (!_modifiersBySource.TryGetValue(source, out var list))
                _modifiersBySource[source] = list = new List<StatModifier>();
            list.Add(mod);
            OnChanged?.Invoke(mod.Stat);
        }

        public void RemoveModifiersFromSource(object source)
        {
            if (source == null) return;
            if (!_modifiersBySource.TryGetValue(source, out var list)) return;

            var affected = new HashSet<StatType>();
            foreach (var m in list) affected.Add(m.Stat);

            _modifiersBySource.Remove(source);
            foreach (var s in affected) OnChanged?.Invoke(s);
        }

        public bool TrySpendMana(int amount)
        {
            if (amount <= 0) return true;
            if (_currentMana < amount) return false;
            _currentMana -= amount;
            OnManaChanged?.Invoke(_currentMana, _maxMana);
            return true;
        }

        public void RestoreMana(int amount)
        {
            if (amount <= 0) return;
            _currentMana = Mathf.Min(_maxMana, _currentMana + amount);
            OnManaChanged?.Invoke(_currentMana, _maxMana);
        }
    }
}
