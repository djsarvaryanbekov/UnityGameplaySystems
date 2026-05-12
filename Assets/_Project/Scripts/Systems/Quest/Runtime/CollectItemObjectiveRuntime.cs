using System;
using Project.Core.Events;

namespace Project.Systems.Quest
{
    /// <summary>
    /// Subscribes to ItemAddedEvent and counts matches. Has zero references to InventoryService.
    /// </summary>
    public sealed class CollectItemObjectiveRuntime : ObjectiveRuntime
    {
        private readonly CollectItemObjective _def;
        private readonly Action<ItemAddedEvent> _onItemAdded;

        public override int Target => _def.Amount;

        public CollectItemObjectiveRuntime(CollectItemObjective def, IEventBus bus) : base(def, bus)
        {
            _def = def;
            _onItemAdded = OnItemAdded;
        }

        public override void Activate() => Bus.Subscribe(_onItemAdded);
        public override void Deactivate() => Bus.Unsubscribe(_onItemAdded);

        private void OnItemAdded(ItemAddedEvent evt)
        {
            if (evt.Item != _def.Item) return;
            if (IsComplete) return;

            Current += evt.Amount;
            if (Current > Target) Current = Target;
            RaiseProgressChanged();
        }
    }
}
