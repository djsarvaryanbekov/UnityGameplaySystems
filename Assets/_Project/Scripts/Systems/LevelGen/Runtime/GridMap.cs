namespace Project.Systems.LevelGen
{
    /// <summary>
    /// Plain 2D array of TileType. No Unity dependencies — testable in EditMode without a scene.
    /// </summary>
    public sealed class GridMap
    {
        private readonly TileType[,] _tiles;
        public int Width { get; }
        public int Height { get; }

        public GridMap(int width, int height)
        {
            Width = width;
            Height = height;
            _tiles = new TileType[width, height];
        }

        public TileType Get(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return TileType.Empty;
            return _tiles[x, y];
        }

        public void Set(int x, int y, TileType t)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return;
            _tiles[x, y] = t;
        }
    }
}
