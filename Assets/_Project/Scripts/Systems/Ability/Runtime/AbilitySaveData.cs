using System;

namespace Project.Systems.Ability
{
    [Serializable]
    public sealed class AbilitySaveData
    {
        [Serializable]
        public struct Entry { public string AbilityId; public float CooldownRemaining; }
        public Entry[] Entries;
    }
}
