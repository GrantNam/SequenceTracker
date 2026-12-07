using Xunit;

namespace SequenceTracker.Tests
{
    // Some production code writes to static state (AppConstants.CARTYPES,
    // EventAggregator.Instance, AutoRefreshService.isOnAutoRefresh).
    // xUnit runs different test classes in parallel by default; putting every class that
    // touches that shared state into this one collection makes them run one at a time.
    [CollectionDefinition(Name, DisableParallelization = true)]
    public class GlobalStateCollection
    {
        public const string Name = "Global state";
    }
}
