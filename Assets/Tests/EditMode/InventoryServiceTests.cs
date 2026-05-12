using NUnit.Framework;
using Project.Core.Events;
using Project.Systems.Inventory;
using UnityEngine;

namespace Project.Tests.EditMode
{
    public class InventoryServiceTests
    {
        private ItemData _stackable;
        private ItemData _nonStackable;
        private InventoryService _inv;

        [SetUp]
        public void SetUp()
        {
            _stackable = ScriptableObject.CreateInstance<ItemData>();
            SetMaxStack(_stackable, 10);
            _nonStackable = ScriptableObject.CreateInstance<ItemData>();
            SetMaxStack(_nonStackable, 1);

            _inv = new InventoryService(capacity: 5, bus: new EventBus(), registry: null);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_stackable);
            Object.DestroyImmediate(_nonStackable);
        }

        // ItemData._maxStack is private; reflection keeps the production API clean.
        private static void SetMaxStack(ItemData item, int max)
        {
            typeof(ItemData)
                .GetField("_maxStack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(item, max);
        }

        [Test]
        public void TryAdd_Stackable_StacksIntoOneSlot()
        {
            int added = _inv.TryAdd(_stackable, 7);
            Assert.AreEqual(7, added);
            Assert.AreEqual(7, _inv.CountOf(_stackable));

            int filledSlots = 0;
            foreach (var s in _inv.Slots) if (!s.IsEmpty) filledSlots++;
            Assert.AreEqual(1, filledSlots);
        }

        [Test]
        public void TryAdd_NonStackable_UsesOneSlotPerItem()
        {
            _inv.TryAdd(_nonStackable, 3);
            int filledSlots = 0;
            foreach (var s in _inv.Slots) if (!s.IsEmpty) filledSlots++;
            Assert.AreEqual(3, filledSlots);
        }

        [Test]
        public void TryAdd_BeyondCapacity_ReturnsPartialAmount()
        {
            int added = _inv.TryAdd(_nonStackable, 99);
            Assert.AreEqual(5, added);
            Assert.AreEqual(5, _inv.CountOf(_nonStackable));
        }

        [Test]
        public void TryAdd_FillsExistingStackFirst()
        {
            _inv.TryAdd(_stackable, 5);
            _inv.TryAdd(_stackable, 3);
            int filledSlots = 0;
            foreach (var s in _inv.Slots) if (!s.IsEmpty) filledSlots++;
            Assert.AreEqual(1, filledSlots);
            Assert.AreEqual(8, _inv.CountOf(_stackable));
        }

        [Test]
        public void TryRemove_RemovesExactAmount()
        {
            _inv.TryAdd(_stackable, 8);
            int removed = _inv.TryRemove(_stackable, 3);
            Assert.AreEqual(3, removed);
            Assert.AreEqual(5, _inv.CountOf(_stackable));
        }

        [Test]
        public void TryRemove_MoreThanExists_RemovesAllAvailable()
        {
            _inv.TryAdd(_stackable, 2);
            int removed = _inv.TryRemove(_stackable, 99);
            Assert.AreEqual(2, removed);
            Assert.AreEqual(0, _inv.CountOf(_stackable));
        }

        [Test]
        public void TryAdd_RaisesSlotChangedEvent()
        {
            int callCount = 0;
            _inv.OnSlotChanged += _ => callCount++;
            _inv.TryAdd(_stackable, 1);
            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void TryAdd_PublishesBusEvent()
        {
            var bus = new EventBus();
            var inv = new InventoryService(5, bus, null);
            int receivedAmount = 0;
            bus.Subscribe<ItemAddedEvent>(e => receivedAmount = e.Amount);

            inv.TryAdd(_stackable, 4);

            Assert.AreEqual(4, receivedAmount);
        }
    }
}
