using System;
using Xunit;

namespace SequenceTracker.Tests
{
    [Collection(GlobalStateCollection.Name)]
    public class AutoRefreshServiceTests : IDisposable
    {
        private readonly bool _originalIsOnAutoRefresh = AutoRefreshService.isOnAutoRefresh;

        public void Dispose()
        {
            AutoRefreshService.isOnAutoRefresh = _originalIsOnAutoRefresh;
        }

        [Fact]
        public void NewService_StartsDisabled()
        {
            var service = new AutoRefreshService();

            Assert.False(service.autoRefreshEnabled);
        }

        [Fact]
        public void AutoRefreshEnabled_CanBeToggled()
        {
            var service = new AutoRefreshService();
            service.Initialize();

            service.autoRefreshEnabled = true;
            Assert.True(service.autoRefreshEnabled);

            service.autoRefreshEnabled = false;
            Assert.False(service.autoRefreshEnabled);
        }

        [Fact]
        public void OnTimerTick_WhenDisabled_ClearsAutoRefreshFlag_AndPublishesNothing()
        {
            var service = new AutoRefreshService();
            service.Initialize();
            AutoRefreshService.isOnAutoRefresh = true;

            int published = 0;
            Action<AutoRefreshRequestedEvent> handler = e => published++;
            EventAggregator.Instance.Subscribe(handler);
            try
            {
                service.OnTimerTick(null, EventArgs.Empty);
            }
            finally
            {
                EventAggregator.Instance.Unsubscribe(handler);
            }

            Assert.False(AutoRefreshService.isOnAutoRefresh);
            Assert.Equal(0, published);
        }
    }
}
