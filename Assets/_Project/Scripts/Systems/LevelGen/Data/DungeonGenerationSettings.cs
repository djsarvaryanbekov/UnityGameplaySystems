using UnityEngine;

namespace Project.Systems.LevelGen
{
    [CreateAssetMenu(menuName = "Project/LevelGen/Settings", fileName = "DungeonGenerationSettings")]
    public sealed class DungeonGenerationSettings : ScriptableObject
    {
        [Header("Grid")]
        [SerializeField, Min(16)] private int _width = 48;
        [SerializeField, Min(16)] private int _height = 48;

        [Header("Rooms")]
        [SerializeField, Min(1)]  private int _maxAttempts = 30;
        [SerializeField, Min(3)]  private int _minRoomSize = 4;
        [SerializeField, Min(3)]  private int _maxRoomSize = 9;
        [SerializeField, Min(1)]  private int _roomMargin = 1;

        public int Width => _width;
        public int Height => _height;
        public int MaxAttempts => _maxAttempts;
        public int MinRoomSize => _minRoomSize;
        public int MaxRoomSize => _maxRoomSize;
        public int RoomMargin => _roomMargin;
    }
}
