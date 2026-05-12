using System;
using Project.Core;
using Project.Core.Input;
using UnityEngine;

namespace Project.Systems.Ability.UI
{
    /// <summary>
    /// Five hotbar slots. Binds abilities in the inspector, listens for hotbar keys,
    /// asks the service to activate, renders cooldowns. Also drives the service Tick().
    /// </summary>
    public sealed class AbilityBarView : MonoBehaviour
    {
        [SerializeField] private AbilityData[] _bindings = new AbilityData[5];
        [SerializeField] private AbilitySlotView[] _slotViews = new AbilitySlotView[5];
        [SerializeField] private GameObject _caster;

        private IAbilityService _service;
        private IInputProvider _input;

        private Action<int> _onHotbarPressed;
        private Action<AbilityData, float> _onCooldownTick;

        private void Start()
        {
            _service = ServiceLocator.Get<IAbilityService>();
            _input = ServiceLocator.Get<IInputProvider>();

            for (int i = 0; i < _slotViews.Length && i < _bindings.Length; i++)
                if (_slotViews[i] != null) _slotViews[i].Bind(_bindings[i], i + 1);

            _onHotbarPressed = OnHotbarPressed;
            _onCooldownTick = OnCooldownTick;

            _input.HotbarPressed += _onHotbarPressed;
            _service.OnCooldownTick += _onCooldownTick;
        }

        private void OnDestroy()
        {
            if (_input != null) _input.HotbarPressed -= _onHotbarPressed;
            if (_service != null) _service.OnCooldownTick -= _onCooldownTick;
        }

        private void Update() => _service?.Tick(Time.deltaTime);

        private void OnHotbarPressed(int slotIndex)
        {
            int i = slotIndex - 1;
            if (i < 0 || i >= _bindings.Length) return;
            var ability = _bindings[i];
            if (ability == null || _caster == null) return;
            _service.TryActivate(ability, _caster);
        }

        private void OnCooldownTick(AbilityData ability, float remaining)
        {
            for (int i = 0; i < _bindings.Length; i++)
                if (_bindings[i] == ability && _slotViews[i] != null)
                    _slotViews[i].SetCooldown(remaining, ability.Cooldown);
        }
    }
}
