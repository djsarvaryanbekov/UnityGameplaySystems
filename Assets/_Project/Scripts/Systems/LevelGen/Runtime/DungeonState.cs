using System;
using Project.Core.Events;
using Project.Systems.Save;
using UnityEngine;

namespace Project.Systems.LevelGen
{
    /// <summary>
    /// Holds the active seed for the current dungeon. ISaveable: persists only the seed (~30 bytes).
    /// Regenerating from seed is faster than serializing thousands of tiles.
    /// </summary>
    public sealed class DungeonState : ISaveable
    {
        private readonly IEventBus _bus;
        public int? ActiveSeed { get; private set; }
        public string SaveKey => "dungeon";

        public event Action<int> OnSeedChanged;

        public DungeonState(IEventBus bus) => _bus = bus;

        public void SetSeed(int seed)
        {
            ActiveSeed = seed;
            OnSeedChanged?.Invoke(seed);
            _bus?.Publish(new LevelGeneratedEvent(seed));
        }

        public void Clear() => ActiveSeed = null;

        public object CaptureState() => new DungeonSaveData
        {
            HasDungeon = ActiveSeed.HasValue,
            Seed = ActiveSeed ?? 0
        };

        public void RestoreState(object state)
        {
            ActiveSeed = null;
            if (state is string json && !string.IsNullOrEmpty(json))
            {
                var dto = JsonUtility.FromJson<DungeonSaveData>(json);
                if (dto != null && dto.HasDungeon)
                {
                    ActiveSeed = dto.Seed;
                    OnSeedChanged?.Invoke(dto.Seed);
                }
            }
        }
    }
}
