using System.Collections.Generic;

namespace Project.Systems.LevelGen
{
    public sealed class DungeonResult
    {
        public int Seed;
        public GridMap Map;
        public List<Room> Rooms;
    }
}
