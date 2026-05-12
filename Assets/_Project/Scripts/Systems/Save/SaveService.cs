using System;
using Project.Core.Events;
using UnityEngine;

namespace Project.Systems.Save
{
    /// <summary>
    /// Orchestrates save and load across all registered ISaveables. Knows nothing about
    /// Inventory, Equipment, Quest, or any other system — only ISaveable.
    /// </summary>
    public sealed class SaveService
    {
        private const int CurrentVersion = 1;

        private readonly ISaveRegistry _registry;
        private readonly ISaveProvider _provider;
        private readonly ISaveSerializer _serializer;
        private readonly IEventBus _bus;

        public SaveService(ISaveRegistry registry, ISaveProvider provider,
                           ISaveSerializer serializer, IEventBus bus)
        {
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
            _bus = bus;
        }

        public bool Exists(string slot) => _provider.Exists(slot);

        public void Save(string slot)
        {
            var data = new GameSaveData { Version = CurrentVersion };

            foreach (var saveable in _registry.All)
            {
                try
                {
                    var state = saveable.CaptureState();
                    if (state == null) continue;
                    var blob = JsonUtility.ToJson(state);
                    data.Set(saveable.SaveKey, blob);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Save: capture failed for {saveable.SaveKey}: {e}");
                }
            }

            _provider.Write(slot, _serializer.Serialize(data));
            Debug.Log($"Saved to slot '{slot}'.");
        }

        public bool Load(string slot)
        {
            if (!_provider.Exists(slot)) return false;

            var payload = _provider.Read(slot);
            var data = _serializer.Deserialize(payload);
            if (data == null) { Debug.LogWarning($"Save '{slot}' could not be parsed."); return false; }
            if (data.Version > CurrentVersion)
            {
                Debug.LogWarning($"Save '{slot}' version {data.Version} > supported {CurrentVersion}.");
                return false;
            }

            foreach (var saveable in _registry.All)
            {
                try
                {
                    if (!data.TryGet(saveable.SaveKey, out var blob))
                    {
                        saveable.RestoreState(null);
                        continue;
                    }
                    saveable.RestoreState(blob);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Save: restore failed for {saveable.SaveKey}: {e}");
                }
            }

            _bus?.Publish(new SaveLoadedEvent(slot));
            Debug.Log($"Loaded slot '{slot}'.");
            return true;
        }
    }
}
