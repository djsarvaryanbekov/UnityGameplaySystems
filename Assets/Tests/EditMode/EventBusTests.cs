using NUnit.Framework;
using Project.Core.Events;

namespace Project.Tests.EditMode
{
    public class EventBusTests
    {
        private readonly struct TestEvent { public readonly int Value; public TestEvent(int v) { Value = v; } }

        [Test]
        public void Publish_DeliversToSubscriber()
        {
            var bus = new EventBus();
            int received = 0;
            bus.Subscribe<TestEvent>(e => received = e.Value);

            bus.Publish(new TestEvent(42));

            Assert.AreEqual(42, received);
        }

        [Test]
        public void Publish_DeliversToMultipleSubscribers()
        {
            var bus = new EventBus();
            int a = 0, b = 0;
            bus.Subscribe<TestEvent>(e => a = e.Value);
            bus.Subscribe<TestEvent>(e => b = e.Value);

            bus.Publish(new TestEvent(7));

            Assert.AreEqual(7, a);
            Assert.AreEqual(7, b);
        }

        [Test]
        public void Unsubscribe_StopsDelivery()
        {
            var bus = new EventBus();
            int received = 0;
            System.Action<TestEvent> handler = e => received = e.Value;

            bus.Subscribe(handler);
            bus.Unsubscribe(handler);
            bus.Publish(new TestEvent(99));

            Assert.AreEqual(0, received);
        }

        [Test]
        public void Publish_WithNoSubscribers_DoesNotThrow()
        {
            var bus = new EventBus();
            Assert.DoesNotThrow(() => bus.Publish(new TestEvent(1)));
        }

        [Test]
        public void SubscriberCanUnsubscribeMidPublish()
        {
            // Verifies the GetInvocationList() snapshot in EventBus.Publish — without it, a handler
            // unsubscribing itself during dispatch would corrupt the iteration.
            var bus = new EventBus();
            int received = 0;
            System.Action<TestEvent> self = null;
            self = e =>
            {
                received = e.Value;
                bus.Unsubscribe(self);
            };
            bus.Subscribe(self);

            Assert.DoesNotThrow(() => bus.Publish(new TestEvent(5)));
            Assert.AreEqual(5, received);
        }
    }
}
