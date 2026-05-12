using System;
using System.Collections.Generic;
using Project.Core.Events;
using Project.Core.Stats;
using Project.Systems.Inventory;
using Project.Systems.Save;
using UnityEngine;

namespace Project.Systems.Ability
{
    /// <summary>
    /// Per-ability cooldown state. Validates and dispatches activations, publishes AbilityUsedEvent.
    /// Ticked by a single MonoBehaviour driver each frame.
    /// </summary>
    public sealed class AbilityService : IAbilityService, ISaveable
    {
        private readonly Dictionary<AbilityData, AbilityRuntime> _runtimes = new();
        private readonly IPlayerStats _stats;
        private readonly IInventory _inventory;
        private readonly IEventBus _bus;
        private readonly AbilityRegistry _registry;
        private Transform _cameraTransform;

        public event Action<AbilityData> OnAbilityUsed;
        public event Action<AbilityData, float> OnCooldownTick;

        public string SaveKey => "abilities";

        public AbilityService(IPlayerStats stats, IInventory inventory, IEventBus bus, AbilityRegistry registry)
        {
            _stats = stats ?? throw new ArgumentNullException(nameof(stats));
            _inventory = inventory;
            _bus = bus;
            _registry = registry;
        }

        public void SetCameraTransform(Transform t) => _cameraTransform = t;

        private AbilityRuntime GetOrCreate(AbilityData a)
        {
            if (!_runtimes.TryGetValue(a, out var r)) _runtimes[a] = r = new AbilityRuntime(a);
            return r;
        }

        public bool TryActivate(AbilityData ability, GameObject caster)
        {
            if (ability == null || caster == null) return false;

            var runtime = GetOrCreate(ability);
            if (!runtime.IsReady) return false;

            if (ability.CostType == ResourceType.Mana && ability.Cost > 0)
                if (!_stats.TrySpendMana(ability.Cost)) return false;

            var ctx = new AbilityContext(caster, _stats, _inventory, _cameraTransform);
            if (ability.Effects != null)
                foreach (var effect in ability.Effects)
                    if (effect != null) effect.Apply(ctx);

            runtime.CooldownRemaining = ability.Cooldown;

            _bus?.Publish(new AbilityUsedEvent(ability));
            OnAbilityUsed?.Invoke(ability);
            return true;
        }

        public float GetCooldownRemaining(AbilityData ability) =>
            _runtimes.TryGetValue(ability, out var r) ? r.CooldownRemaining : 0f;

        public void Tick(float deltaTime)
        {
            foreach (var r in _runtimes.Values)
            {
                if (r.CooldownRemaining <= 0f) continue;
                r.CooldownRemaining = Mathf.Max(0f, r.CooldownRemaining - deltaTime);
                OnCooldownTick?.Invoke(r.Definition, r.CooldownRemaining);
            }
        }

        public object CaptureState()
        {
            var dto = new AbilitySaveData { Entries = new AbilitySaveData.Entry[_runtimes.Count] };
            int i = 0;
            foreach (var kvp in _runtimes)
            {
                dto.Entries[i++] = new AbilitySaveData.Entry
                {
                    AbilityId = kvp.Key.Id.ToString(),
                    CooldownRemaining = kvp.Value.CooldownRemaining
                };
            }
            return dto;
        }

        public void RestoreState(object state)
        {
            _runtimes.Clear();
            if (state is string json && !string.IsNullOrEmpty(json) && _registry != null)
            {
                var dto = JsonUtility.FromJson<AbilitySaveData>(json);
                if (dto?.Entries != null)
                {
                    foreach (var e in dto.Entries)
                    {
                        var def = _registry.Resolve(e.AbilityId);
                        if (def != null) _runtimes[def] = new AbilityRuntime(def) { CooldownRemaining = e.CooldownRemaining };
                    }
                }
            }
        }
    }
}
