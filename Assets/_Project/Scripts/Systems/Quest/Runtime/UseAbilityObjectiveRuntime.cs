using System;
using Project.Core.Events;

namespace Project.Systems.Quest
{
    public sealed class UseAbilityObjectiveRuntime : ObjectiveRuntime
    {
        private readonly UseAbilityObjective _def;
        private readonly Action<AbilityUsedEvent> _onAbilityUsed;

        public override int Target => _def.Amount;

        public UseAbilityObjectiveRuntime(UseAbilityObjective def, IEventBus bus) : base(def, bus)
        {
            _def = def;
            _onAbilityUsed = OnAbilityUsed;
        }

        public override void Activate() => Bus.Subscribe(_onAbilityUsed);
        public override void Deactivate() => Bus.Unsubscribe(_onAbilityUsed);

        private void OnAbilityUsed(AbilityUsedEvent evt)
        {
            if (evt.Ability != _def.Ability) return;
            if (IsComplete) return;
            Current++;
            RaiseProgressChanged();
        }
    }
}
