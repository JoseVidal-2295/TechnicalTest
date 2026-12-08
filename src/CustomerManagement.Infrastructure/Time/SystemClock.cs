using CustomerManagement.Application.Abstractions;

namespace CustomerManagement.Infrastructure.Time;

internal sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
