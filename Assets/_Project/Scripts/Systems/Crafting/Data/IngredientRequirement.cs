using System;
using Project.Systems.Inventory;
using UnityEngine;

namespace Project.Systems.Crafting
{
    [Serializable]
    public struct IngredientRequirement
    {
        public ItemData Item;
        [Min(1)] public int Amount;
    }
}
