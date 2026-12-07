using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT6Tests : TripServiceTestBase
{
  [Theory(Skip = "Bugg 3: sluttid före starttid ger inte InvalidTrip, se docs/fynd.md")]
  [InlineData(-2)]
  [InlineData(-1)]
  public void EndTrip_StopTimeBeforeStartTime_ReturnsInvalidTrip(int minutesAfterStart)
  {
    GivenNow(TimeSpan.FromMinutes(minutesAfterStart));

    EndTripResult result = Service.EndTrip(Trip.Id);

    Assert.Equal(EndTripResult.InvalidTrip, result);
  }

  [Theory(Skip = "Bugg 3: sluttid före starttid sparar resan och debiterar kunden, se docs/fynd.md")]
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
