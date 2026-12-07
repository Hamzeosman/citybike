using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT2Tests : TripServiceTestBase
{
  [Fact]
  public void EndTrip_AlreadyEnded_ReturnAlreadyEndedAndNotCharged()
  {
    Trip.EndedAtUtc = DateTime.UtcNow + TimeSpan.FromMinutes(-10);

    var result = Service.EndTrip(Trip.Id);

    Assert.Equal(EndTripResult.AlreadyEnded, result);
    Payments.Verify(p => p.Charge(Trip.CustomerId, It.IsAny<decimal>()), Times.Never());
  }
}
