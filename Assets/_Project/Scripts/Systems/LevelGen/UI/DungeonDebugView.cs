using System;
using Project.Core;
using Project.Core.Input;
using TMPro;
using UnityEngine;

namespace Project.Systems.LevelGen.UI
{
    /// <summary>
    /// Wires R (regenerate) to a new seed and drives the renderer. The DungeonPortalInteractable
    /// also calls Regenerate(); this MonoBehaviour exists so the player can keep regenerating
    /// while inside the dungeon without walking back to the portal.
    /// </summary>
    public sealed class DungeonDebugView : MonoBehaviour
    {
        [SerializeField] private DungeonGenerationSettings _settings;
        [SerializeField] private PrimitiveDungeonRenderer _renderer;
        [SerializeField] private TMP_Text _seedLabel;
        [SerializeField] private Transform _playerSpawnTarget;
        [SerializeField] private GameObject _player;

        private DungeonGenerator _generator;
        private DungeonState _state;
        private IInputProvider _input;
        private Action _onRegenerate;
        private Action<int> _onSeedChanged;

        private void Start()
        {
            _generator = new DungeonGenerator(_settings);
            _state = ServiceLocator.Get<DungeonState>();
            _input = ServiceLocator.Get<IInputProvider>();

            _onRegenerate = () => Regenerate(UnityEngine.Random.Range(int.MinValue, int.MaxValue));
            _onSeedChanged = s => { if (_seedLabel != null) _seedLabel.text = $"Seed: {s}"; RenderFromSeed(s); };

            _input.RegenerateDungeonPressed += _onRegenerate;
            _state.OnSeedChanged += _onSeedChanged;

            // If a save restored a seed before this view existed, render it now.
            if (_state.ActiveSeed.HasValue) RenderFromSeed(_state.ActiveSeed.Value);
        }

        private void OnDestroy()
        {
            if (_input != null) _input.RegenerateDungeonPressed -= _onRegenerate;
            if (_state != null) _state.OnSeedChanged -= _onSeedChanged;
        }

        public void Regenerate(int seed) => _state.SetSeed(seed);

        private void RenderFromSeed(int seed)
        {
            var result = _generator.Generate(seed);
            _renderer.Render(result);

            // Teleport the player into the first room so they don't spawn inside a wall.
            if (_player != null && result.Rooms.Count > 0)
            {
                var spawn = result.Rooms[0];
                var pos = new Vector3(spawn.CenterX, 1f, spawn.CenterY);
                var cc = _player.GetComponent<CharacterController>();
                if (cc != null) { cc.enabled = false; _player.transform.position = pos; cc.enabled = true; }
                else _player.transform.position = pos;
            }
            if (_seedLabel != null) _seedLabel.text = $"Seed: {seed}";
        }
    }
}
