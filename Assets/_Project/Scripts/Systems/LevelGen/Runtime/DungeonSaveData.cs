using System;

namespace Project.Systems.LevelGen
{
    [Serializable]
    public sealed class DungeonSaveData
    {
        public bool HasDungeon;
        public int Seed;
    }
}
