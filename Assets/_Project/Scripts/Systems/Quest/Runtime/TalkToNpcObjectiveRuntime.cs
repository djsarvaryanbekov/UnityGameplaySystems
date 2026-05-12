using System;
using Project.Core.Events;

namespace Project.Systems.Quest
{
    public sealed class TalkToNpcObjectiveRuntime : ObjectiveRuntime
    {
        private readonly TalkToNpcObjective _def;
        private readonly Action<NpcTalkedEvent> _onNpcTalked;

        public override int Target => 1;

        public TalkToNpcObjectiveRuntime(TalkToNpcObjective def, IEventBus bus) : base(def, bus)
        {
            _def = def;
            _onNpcTalked = OnNpcTalked;
        }

        public override void Activate() => Bus.Subscribe(_onNpcTalked);
        public override void Deactivate() => Bus.Unsubscribe(_onNpcTalked);

        private void OnNpcTalked(NpcTalkedEvent evt)
        {
            if (evt.NpcId != _def.NpcId) return;
            if (IsComplete) return;
            Current = 1;
            RaiseProgressChanged();
        }
    }
}
