namespace Project.Systems.LevelGen
{
    public readonly struct Room
    {
        public readonly int X, Y, W, H;
        public Room(int x, int y, int w, int h) { X = x; Y = y; W = w; H = h; }

        public int CenterX => X + W / 2;
        public int CenterY => Y + H / 2;

        public bool Overlaps(Room other, int margin = 0) =>
            X - margin < other.X + other.W &&
            X + W + margin > other.X &&
            Y - margin < other.Y + other.H &&
            Y + H + margin > other.Y;
    }
}
