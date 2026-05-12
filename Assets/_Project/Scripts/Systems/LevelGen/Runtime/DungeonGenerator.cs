using System.Collections.Generic;

namespace Project.Systems.LevelGen
{
    /// <summary>
    /// Pure-C# room-and-corridor generator. Deterministic: same seed -> same dungeon.
    /// Uses System.Random (not UnityEngine.Random) to avoid touching global state.
    /// </summary>
    public sealed class DungeonGenerator
    {
        private readonly DungeonGenerationSettings _settings;

        public DungeonGenerator(DungeonGenerationSettings settings) => _settings = settings;

        public DungeonResult Generate(int seed)
        {
            var rng = new System.Random(seed);
            var map = new GridMap(_settings.Width, _settings.Height);
            var rooms = new List<Room>();

            // 1) Place non-overlapping rooms.
            for (int attempt = 0; attempt < _settings.MaxAttempts; attempt++)
            {
                int w = rng.Next(_settings.MinRoomSize, _settings.MaxRoomSize + 1);
                int h = rng.Next(_settings.MinRoomSize, _settings.MaxRoomSize + 1);
                int x = rng.Next(1, _settings.Width - w - 1);
                int y = rng.Next(1, _settings.Height - h - 1);
                var candidate = new Room(x, y, w, h);

                bool overlaps = false;
                foreach (var r in rooms)
                    if (candidate.Overlaps(r, _settings.RoomMargin)) { overlaps = true; break; }
                if (overlaps) continue;

                CarveRoom(map, candidate);
                rooms.Add(candidate);
            }

            // 2) Connect each room to the previous with an L-shaped corridor.
            for (int i = 1; i < rooms.Count; i++) CarveCorridor(map, rooms[i - 1], rooms[i], rng);

            // 3) Walls bordering floors.
            AddWalls(map);

            return new DungeonResult { Seed = seed, Map = map, Rooms = rooms };
        }

        private static void CarveRoom(GridMap map, Room r)
        {
            for (int x = r.X; x < r.X + r.W; x++)
                for (int y = r.Y; y < r.Y + r.H; y++)
                    map.Set(x, y, TileType.Floor);
        }

        private static void CarveCorridor(GridMap map, Room a, Room b, System.Random rng)
        {
            int sx = a.CenterX, sy = a.CenterY, ex = b.CenterX, ey = b.CenterY;
            bool horizontalFirst = rng.Next(2) == 0;

            if (horizontalFirst)
            {
                for (int x = System.Math.Min(sx, ex); x <= System.Math.Max(sx, ex); x++) map.Set(x, sy, TileType.Floor);
                for (int y = System.Math.Min(sy, ey); y <= System.Math.Max(sy, ey); y++) map.Set(ex, y, TileType.Floor);
            }
            else
            {
                for (int y = System.Math.Min(sy, ey); y <= System.Math.Max(sy, ey); y++) map.Set(sx, y, TileType.Floor);
                for (int x = System.Math.Min(sx, ex); x <= System.Math.Max(sx, ex); x++) map.Set(x, ey, TileType.Floor);
            }
        }

        private static void AddWalls(GridMap map)
        {
            for (int x = 0; x < map.Width; x++)
                for (int y = 0; y < map.Height; y++)
                {
                    if (map.Get(x, y) != TileType.Empty) continue;
                    if (HasFloorNeighbor(map, x, y)) map.Set(x, y, TileType.Wall);
                }
        }

        private static bool HasFloorNeighbor(GridMap map, int x, int y)
        {
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    if (map.Get(x + dx, y + dy) == TileType.Floor) return true;
                }
            return false;
        }
    }
}
