using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT6Tests : TripServiceTestBase
{
  [Theory]
  [InlineData(-2)]
  [InlineData(-1)]
  public void EndTrip_StopTimeBeforeStartTime_ReturnsInvalidTrip(int minutesAfterStart)
  {
    GivenNow(TimeSpan.FromMinutes(minutesAfterStart));

    EndTripResult result = Service.EndTrip(Trip.Id);

    Assert.Equal(EndTripResult.InvalidTrip, result);
  }

  [Theory]
  [InlineData(-2)]
  [InlineData(-1)]
  public void EndTrip_StopTimeBeforeStartTime_DoesNotSaveOrCharge(int minutesAfterStart)
  {
    GivenNow(TimeSpan.FromMinutes(minutesAfterStart));

    Service.EndTrip(Trip.Id);

    Assert.Null(Trip.EndedAtUtc);
    Assert.Null(Trip.Price);
    Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never());
    Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
  }
}
