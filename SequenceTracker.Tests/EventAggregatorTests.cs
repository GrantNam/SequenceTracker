using System;
using System.Collections.Generic;
using Xunit;

namespace SequenceTracker.Tests
{
    // Each test creates its own EventAggregator instead of using EventAggregator.Instance,
    // so tests never see each other's subscriptions and can run in parallel.
    public class EventAggregatorTests
    {
        private class TestEvent
        {
            public int Value { get; set; }
        }

        private class OtherEvent { }

        [Fact]
        public void Publish_InvokesSubscribedHandler_WithEventData()
        {
            var aggregator = new EventAggregator();
            TestEvent received = null;
            aggregator.Subscribe<TestEvent>(e => received = e);

            var sent = new TestEvent { Value = 42 };
            aggregator.Publish(sent);

            Assert.Same(sent, received);
        }

        [Fact]
        public void Publish_InvokesAllHandlers_InSubscriptionOrder()
        {
            var aggregator = new EventAggregator();
            var calls = new List<string>();
            aggregator.Subscribe<TestEvent>(e => calls.Add("first"));
            aggregator.Subscribe<TestEvent>(e => calls.Add("second"));

            aggregator.Publish(new TestEvent());

            Assert.Equal(new[] { "first", "second" }, calls);
        }

        [Fact]
        public void Publish_WithNoSubscribers_DoesNotThrow()
        {
            var aggregator = new EventAggregator();

            var ex = Record.Exception(() => aggregator.Publish(new TestEvent()));

            Assert.Null(ex);
        }

        [Fact]
        public void Publish_OnlyReachesHandlersOfThatEventType()
        {
            var aggregator = new EventAggregator();
            int testEventCalls = 0;
            int otherEventCalls = 0;
            aggregator.Subscribe<TestEvent>(e => testEventCalls++);
            aggregator.Subscribe<OtherEvent>(e => otherEventCalls++);

            aggregator.Publish(new OtherEvent());

            Assert.Equal(0, testEventCalls);
            Assert.Equal(1, otherEventCalls);
        }

        [Fact]
        public void Unsubscribe_StopsFurtherDelivery()
        {
            var aggregator = new EventAggregator();
            int calls = 0;
            Action<TestEvent> handler = e => calls++;
            aggregator.Subscribe(handler);

            aggregator.Publish(new TestEvent());
            aggregator.Unsubscribe(handler);
            aggregator.Publish(new TestEvent());

            Assert.Equal(1, calls);
        }

        [Fact]
        public void Unsubscribe_HandlerThatWasNeverSubscribed_DoesNotThrow()
        {
            var aggregator = new EventAggregator();

            var ex = Record.Exception(() => aggregator.Unsubscribe<TestEvent>(e => { }));

            Assert.Null(ex);
        }

        [Fact]
        public void Subscribe_NullHandler_ThrowsArgumentNullException()
        {
            var aggregator = new EventAggregator();

            Assert.Throws<ArgumentNullException>(() => aggregator.Subscribe<TestEvent>(null));
        }

        [Fact]
        public void Unsubscribe_NullHandler_ThrowsArgumentNullException()
        {
            var aggregator = new EventAggregator();

            Assert.Throws<ArgumentNullException>(() => aggregator.Unsubscribe<TestEvent>(null));
        }

        [Fact]
        public void Handler_CanUnsubscribeItselfDuringPublish()
        {
            // Publish copies the handler list before invoking, so modifying the
            // subscriptions from inside a handler must not break the loop.
            var aggregator = new EventAggregator();
            int calls = 0;
            Action<TestEvent> handler = null;
            handler = e =>
            {
                calls++;
                aggregator.Unsubscribe(handler);
            };
            aggregator.Subscribe(handler);

            aggregator.Publish(new TestEvent());
            aggregator.Publish(new TestEvent());

            Assert.Equal(1, calls);
        }
    }
}
