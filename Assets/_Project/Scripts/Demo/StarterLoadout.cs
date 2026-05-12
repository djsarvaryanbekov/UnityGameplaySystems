using System;
using Project.Systems.Equipment;
using Project.Systems.Inventory;
using UnityEngine;

namespace Project.Demo
{
    /// <summary>
    /// Player's starting items. Applied once on scene start by StarterLoadoutApplier.
    /// Lets the demo open with a non-empty inventory so the equipment slot UI demonstrates itself.
    /// </summary>
    [CreateAssetMenu(menuName = "Project/Demo/Starter Loadout", fileName = "StarterLoadout")]
    public sealed class StarterLoadout : ScriptableObject
    {
        [Serializable]
        public struct StartingItem
        {
            public ItemData Item;
            [Min(1)] public int Amount;
        }

        public StartingItem[] Items;
        public EquipmentItemData[] StartingEquipment;
    }
}
