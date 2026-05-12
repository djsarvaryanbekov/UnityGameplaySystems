using System;
using System.Collections.Generic;
using Project.Core.Events;

namespace Project.Systems.Quest
{
    public sealed class QuestRuntime
    {
        private readonly List<ObjectiveRuntime> _objectives = new();
        private readonly Action _onObjectiveProgress;

        public QuestData Definition { get; }
        public QuestState State { get; private set; } = QuestState.Inactive;
        public IReadOnlyList<ObjectiveRuntime> Objectives => _objectives;

        public event Action OnStateChanged;
        public event Action OnProgressChanged;

        public QuestRuntime(QuestData def, IEventBus bus)
        {
            Definition = def;
            _onObjectiveProgress = OnObjectiveProgress;
            foreach (var obj in def.Objectives)
            {
                var runtime = obj.CreateRuntime(bus);
                runtime.OnProgressChanged += _onObjectiveProgress;
                _objectives.Add(runtime);
            }
        }

        public void Start()
        {
            if (State != QuestState.Inactive) return;
            foreach (var o in _objectives) o.Activate();
            State = QuestState.Active;
            OnStateChanged?.Invoke();
        }

        public void MarkRewarded()
        {
            if (State != QuestState.Completed) return;
            State = QuestState.Rewarded;
            OnStateChanged?.Invoke();
        }

        public void ForceState(QuestState state) { State = state; OnStateChanged?.Invoke(); }

        private void OnObjectiveProgress()
        {
            OnProgressChanged?.Invoke();
            if (State != QuestState.Active) return;

            foreach (var o in _objectives)
                if (!o.IsComplete) return;

            // All objectives complete — close subscriptions, mark complete.
            foreach (var o in _objectives) o.Deactivate();
            State = QuestState.Completed;
            OnStateChanged?.Invoke();
        }
    }
}
