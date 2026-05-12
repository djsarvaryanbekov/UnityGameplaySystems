using System;
using Project.Systems.Inventory;
using UnityEngine;

namespace Project.Systems.Quest
{
    [Serializable]
    public struct QuestReward
    {
        public ItemData Item;
        [Min(1)] public int Amount;
    }
}
