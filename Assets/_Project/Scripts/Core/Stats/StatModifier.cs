using System;

namespace Project.Core.Stats
{
    /// <summary>
    /// One additive stat change. Equipment, buffs, and passive abilities all use this shape.
    /// </summary>
    [Serializable]
    public struct StatModifier
    {
        public StatType Stat;
        public int Amount;
    }
}
