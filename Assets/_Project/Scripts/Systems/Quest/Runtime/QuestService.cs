using System;
using System.Collections.Generic;
using Project.Core.Events;
using Project.Systems.Inventory;
using Project.Systems.Save;

namespace Project.Systems.Quest
{
    /// <summary>
    /// Manages active quests. Listens for quest completion to grant rewards.
    /// Depends on IInventory only to deliver item rewards — interface, not concrete.
    ///
    /// QuestService has ZERO compile-time references to Dialogue, Crafting, or Ability.
    /// Objectives reacting to events from those systems do so via the event bus.
    /// </summary>
    public sealed class QuestService : IQuestService, ISaveable
    {
        // (runtime, stateChangedHandler) — handler stored for clean unsubscribe.
        private readonly Dictionary<QuestData, (QuestRuntime runtime, Action onStateChanged)> _quests = new();
        private readonly IEventBus _bus;
        private readonly IInventory _inventory;
        private readonly QuestRegistry _registry;

        public event Action<QuestRuntime> OnQuestStarted;
        public event Action<QuestRuntime> OnQuestCompleted;
        public event Action<QuestRuntime> OnQuestRewarded;

        public string SaveKey => "quests";

        public IReadOnlyList<QuestRuntime> ActiveQuests
        {
            get
            {
                var list = new List<QuestRuntime>();
                foreach (var entry in _quests.Values)
                    if (entry.runtime.State == QuestState.Active || entry.runtime.State == QuestState.Completed)
                        list.Add(entry.runtime);
                return list;
            }
        }

        public QuestService(IEventBus bus, IInventory inventory, QuestRegistry registry)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _inventory = inventory;
            _registry = registry;
        }

        public bool TryStart(QuestData quest)
        {
            if (quest == null) return false;
            if (_quests.ContainsKey(quest)) return false;

            var runtime = new QuestRuntime(quest, _bus);
            Action onStateChanged = () => HandleStateChange(runtime);
            runtime.OnStateChanged += onStateChanged;
            _quests[quest] = (runtime, onStateChanged);

            runtime.Start();
            _bus.Publish(new QuestStartedEvent(quest));
            OnQuestStarted?.Invoke(runtime);
            return true;
        }

        public QuestRuntime GetRuntime(QuestData quest) =>
            _quests.TryGetValue(quest, out var entry) ? entry.runtime : null;

        private void HandleStateChange(QuestRuntime runtime)
        {
            if (runtime.State == QuestState.Completed)
            {
                _bus.Publish(new QuestCompletedEvent(runtime.Definition));
                OnQuestCompleted?.Invoke(runtime);
                GrantRewards(runtime);
            }
        }

        private void GrantRewards(QuestRuntime runtime)
        {
            // Null-check Rewards: ScriptableObject.CreateInstance does not initialize serialized
            // arrays the way editor-loaded assets do, so a freshly-created QuestData (or one
            // authored without rewards) may have a null Rewards field. Defensive guard ensures
            // GrantRewards never throws and MarkRewarded always runs.
            if (_inventory != null && runtime.Definition.Rewards != null)
            {
                foreach (var r in runtime.Definition.Rewards)
                    if (r.Item != null) _inventory.TryAdd(r.Item, r.Amount);
            }
            runtime.MarkRewarded();
            OnQuestRewarded?.Invoke(runtime);
        }

        // ----- ISaveable -----

        public object CaptureState()
        {
            var dto = new QuestSaveData { Quests = new QuestSaveData.QuestDto[_quests.Count] };
            int i = 0;
            foreach (var entry in _quests.Values)
            {
                var q = entry.runtime;
                var progress = new int[q.Objectives.Count];
                for (int j = 0; j < q.Objectives.Count; j++) progress[j] = q.Objectives[j].SnapshotProgress();

                dto.Quests[i++] = new QuestSaveData.QuestDto
                {
                    QuestId = q.Definition.Id.ToString(),
                    State = q.State,
                    Progress = progress
                };
            }
            return dto;
        }

        public void RestoreState(object state)
        {
            // Tear down existing quests cleanly.
            foreach (var entry in _quests.Values)
            {
                entry.runtime.OnStateChanged -= entry.onStateChanged;
                foreach (var o in entry.runtime.Objectives) o.Deactivate();
            }
            _quests.Clear();

            if (state is string json && !string.IsNullOrEmpty(json) && _registry != null)
            {
                var dto = UnityEngine.JsonUtility.FromJson<QuestSaveData>(json);
                if (dto?.Quests != null)
                {
                    foreach (var qDto in dto.Quests)
                    {
                        var def = _registry.Resolve(qDto.QuestId);
                        if (def == null) continue;

                        var runtime = new QuestRuntime(def, _bus);
                        Action onStateChanged = () => HandleStateChange(runtime);
                        runtime.OnStateChanged += onStateChanged;
                        _quests[def] = (runtime, onStateChanged);

                        if (qDto.State == QuestState.Active || qDto.State == QuestState.Completed)
                        {
                            runtime.Start();
                            for (int i = 0; i < runtime.Objectives.Count && i < qDto.Progress.Length; i++)
                                runtime.Objectives[i].RestoreProgress(qDto.Progress[i]);
                        }
                        else if (qDto.State == QuestState.Rewarded)
                        {
                            runtime.ForceState(QuestState.Rewarded);
                        }
                    }
                }
            }
        }
    }
}
