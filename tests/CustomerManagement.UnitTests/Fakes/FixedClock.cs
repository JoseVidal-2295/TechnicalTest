using CustomerManagement.Application.Abstractions;

namespace CustomerManagement.UnitTests.Fakes;

internal sealed class FixedClock : IClock
{
    public FixedClock(DateTime utcNow)
    {
        UtcNow = utcNow;
    }

    public DateTime UtcNow { get; }
}
