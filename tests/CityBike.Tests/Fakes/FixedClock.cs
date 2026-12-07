using CityBike.Core;

namespace CityBike.Tests.Fakes;

internal sealed class FixedClock : IClock
{
    public FixedClock(DateTime now)
    {
        UtcNow = now;
    }

    public DateTime UtcNow { get; }
}
