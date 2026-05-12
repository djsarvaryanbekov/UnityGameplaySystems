using System.Collections.Generic;
using UnityEngine;

namespace Project.Systems.LevelGen
{
    /// <summary>
    /// Spawns one primitive cube per non-empty tile. Suitable for a portfolio demo, not production.
    /// In a real project this would be a tilemap or instanced mesh — IDungeonRenderer lets you swap.
    /// </summary>
    public sealed class PrimitiveDungeonRenderer : MonoBehaviour, IDungeonRenderer
    {
        [SerializeField] private Material _floorMaterial;
        [SerializeField] private Material _wallMaterial;
        [SerializeField] private float _tileSize = 1f;
        [SerializeField] private float _wallHeight = 1f;

        private readonly List<GameObject> _spawned = new();
        private Transform _root;

        private void Awake()
        {
            _root = new GameObject("DungeonRoot").transform;
            _root.SetParent(transform, false);
        }

        public void Render(DungeonResult result)
        {
            Clear();
            if (result?.Map == null) return;

            for (int x = 0; x < result.Map.Width; x++)
                for (int y = 0; y < result.Map.Height; y++)
                {
                    var t = result.Map.Get(x, y);
                    if (t == TileType.Empty) continue;
                    SpawnTile(t, x, y);
                }
        }

        public void Clear()
        {
            foreach (var go in _spawned) if (go != null) Destroy(go);
            _spawned.Clear();
        }

        private void SpawnTile(TileType type, int x, int y)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.SetParent(_root, false);
            go.name = $"{type}_{x}_{y}";

            float yScale = type == TileType.Wall ? _wallHeight : 0.1f;
            float yPos   = type == TileType.Wall ? _wallHeight * 0.5f : 0f;

            go.transform.localPosition = new Vector3(x * _tileSize, yPos, y * _tileSize);
            go.transform.localScale = new Vector3(_tileSize, yScale, _tileSize);

            var rend = go.GetComponent<MeshRenderer>();
            if (rend != null) rend.sharedMaterial = type == TileType.Wall ? _wallMaterial : _floorMaterial;

            // Floor tiles should be walk-through for the player capsule.
            if (type == TileType.Floor) Destroy(go.GetComponent<Collider>());

            _spawned.Add(go);
        }
    }
}
