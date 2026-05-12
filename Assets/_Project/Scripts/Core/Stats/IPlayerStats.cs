using System;

namespace Project.Core.Stats
{
    public interface IPlayerStats
    {
        event Action<StatType> OnChanged;
        event Action<int, int> OnManaChanged;

        int GetValue(StatType stat);
        int CurrentMana { get; }
        int MaxMana { get; }

        /// <summary>
        /// Adds a modifier tagged by an opaque source token. Source must be unique per stackable modifier
        /// (e.g. an EquipmentItemData SO, or a `new object()` per buff cast) so identical modifiers
        /// from different sources can be removed independently.
        /// </summary>
        void AddModifier(object source, StatModifier mod);

        /// <summary>Removes every modifier tagged with this source.</summary>
        void RemoveModifiersFromSource(object source);

        bool TrySpendMana(int amount);
        void RestoreMana(int amount);
    }
}
