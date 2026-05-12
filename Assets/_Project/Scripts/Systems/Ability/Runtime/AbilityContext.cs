using Project.Core.Stats;
using Project.Systems.Inventory;
using UnityEngine;

namespace Project.Systems.Ability
{
    /// <summary>
    /// What an ability effect needs to do its work. Assembled fresh per cast.
    /// Effects never touch ServiceLocator — they read from this struct.
    /// </summary>
    public readonly struct AbilityContext
    {
        public readonly GameObject Caster;
        public readonly Transform CasterTransform;
        public readonly IPlayerStats Stats;
        public readonly IInventory Inventory;
        public readonly Transform CameraTransform;

        public AbilityContext(GameObject caster, IPlayerStats stats, IInventory inventory, Transform camera)
        {
            Caster = caster;
            CasterTransform = caster != null ? caster.transform : null;
            Stats = stats;
            Inventory = inventory;
            CameraTransform = camera;
        }
    }
}
