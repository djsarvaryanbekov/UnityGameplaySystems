using Project.Core;
using Project.Systems.Equipment;
using Project.Systems.Inventory;
using UnityEngine;

namespace Project.Demo
{
    /// <summary>
    /// Applies a StarterLoadout to the active inventory/equipment when the scene starts.
    /// </summary>
    public sealed class StarterLoadoutApplier : MonoBehaviour
    {
        [SerializeField] private StarterLoadout _loadout;

        private void Start()
        {
            if (_loadout == null) return;

            var inventory = ServiceLocator.Get<IInventory>();
            var equipment = ServiceLocator.Get<IEquipmentService>();

            if (_loadout.Items != null)
                foreach (var entry in _loadout.Items)
                    if (entry.Item != null) inventory.TryAdd(entry.Item, entry.Amount);

            if (_loadout.StartingEquipment != null)
                foreach (var eq in _loadout.StartingEquipment)
                    if (eq != null) equipment.TryEquip(eq);
        }
    }
}
