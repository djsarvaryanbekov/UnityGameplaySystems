using System;
using Project.Core.Events;

namespace Project.Systems.Quest
{
    public sealed class CraftItemObjectiveRuntime : ObjectiveRuntime
    {
        private readonly CraftItemObjective _def;
        private readonly Action<ItemCraftedEvent> _onCrafted;

        public override int Target => _def.Amount;

        public CraftItemObjectiveRuntime(CraftItemObjective def, IEventBus bus) : base(def, bus)
        {
            _def = def;
            _onCrafted = OnCrafted;
        }

        public override void Activate() => Bus.Subscribe(_onCrafted);
        public override void Deactivate() => Bus.Unsubscribe(_onCrafted);

        private void OnCrafted(ItemCraftedEvent evt)
        {
            if (evt.Recipe != _def.Recipe) return;
            if (IsComplete) return;
            Current++;
            RaiseProgressChanged();
        }
    }
}
