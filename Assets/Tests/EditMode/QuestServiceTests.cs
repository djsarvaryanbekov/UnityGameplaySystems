using NUnit.Framework;
using Project.Core.Events;
using Project.Systems.Inventory;
using Project.Systems.Quest;
using UnityEngine;

namespace Project.Tests.EditMode
{
    /// <summary>
    /// These tests verify the architecture's load-bearing claim: an item added to InventoryService
    /// progresses a CollectItemObjective in QuestService with no direct reference between them.
    /// The event bus is the only link.
    /// </summary>
    public class QuestServiceTests
    {
        private ItemData _ore;
        private CollectItemObjective _collectObj;
        private QuestData _quest;
        private QuestService _service;
        private InventoryService _inv;
        private EventBus _bus;

        [SetUp]
        public void SetUp()
        {
            _ore = ScriptableObject.CreateInstance<ItemData>();
            SetMaxStack(_ore, 50);

            _collectObj = ScriptableObject.CreateInstance<CollectItemObjective>();
            SetObjectiveFields(_collectObj, _ore, amount: 3);

            _quest = ScriptableObject.CreateInstance<QuestData>();
            SetQuestObjectives(_quest, new ObjectiveData[] { _collectObj });

            _bus = new EventBus();
            _inv = new InventoryService(10, _bus, null);
            _service = new QuestService(_bus, _inv, questRegistry: null);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var o in new Object[] { _ore, _collectObj, _quest })
                Object.DestroyImmediate(o);
        }

        [Test]
        public void TryStart_AddsActiveQuest()
        {
            bool started = _service.TryStart(_quest);
            Assert.IsTrue(started);
            Assert.IsNotNull(_service.GetRuntime(_quest));
        }

        [Test]
        public void TryStart_Twice_ReturnsFalseSecondTime()
        {
            _service.TryStart(_quest);
            bool secondStart = _service.TryStart(_quest);
            Assert.IsFalse(secondStart);
        }

        [Test]
        public void CollectObjective_TicksOnItemAddedEvent()
        {
            _service.TryStart(_quest);
            var runtime = _service.GetRuntime(_quest);

            _inv.TryAdd(_ore, 2);

            Assert.AreEqual(2, runtime.Objectives[0].Current);
            Assert.AreEqual(QuestState.Active, runtime.State);
        }

        [Test]
        public void QuestCompletes_WhenAllObjectivesComplete()
        {
            _service.TryStart(_quest);
            var runtime = _service.GetRuntime(_quest);
            QuestState? finalState = null;
            _service.OnQuestRewarded += r => finalState = r.State;

            _inv.TryAdd(_ore, 3);

            Assert.IsTrue(runtime.Objectives[0].IsComplete);
            Assert.AreEqual(QuestState.Rewarded, finalState);
        }

        [Test]
        public void CompletedObjective_IgnoresFurtherEvents()
        {
            _service.TryStart(_quest);
            var runtime = _service.GetRuntime(_quest);
            _inv.TryAdd(_ore, 3);
            _inv.TryAdd(_ore, 5);
            Assert.AreEqual(3, runtime.Objectives[0].Current);
        }

        private static void SetMaxStack(ItemData item, int max)
        {
            typeof(ItemData)
                .GetField("_maxStack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(item, max);
        }

        private static void SetObjectiveFields(CollectItemObjective o, ItemData item, int amount)
        {
            var t = typeof(CollectItemObjective);
            var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            t.GetField("_item", bf).SetValue(o, item);
            t.GetField("_amount", bf).SetValue(o, amount);
        }

        private static void SetQuestObjectives(QuestData q, ObjectiveData[] objectives)
        {
            typeof(QuestData)
                .GetField("_objectives", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(q, objectives);
        }
    }
}
