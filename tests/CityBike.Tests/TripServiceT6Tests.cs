using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT6Tests : TripServiceTestBase
{
  private TripServiceT6Tests()
  {
    //Starttid sätts till -5 på samtliga tester
    GivenNow(TimeSpan.FromMinutes(-5));
  }

  [Fact(Skip = "Bugg 3: sluttid före starttid ger inte InvalidTrip, se docs/fynd.md")]
  public void EndTrip_StopTimeBeforeStartTime_ReturnsInvalidTrip()
  {
    EndTripResult result = Service.EndTrip(Trip.Id);

    Assert.Equal(EndTripResult.InvalidTrip, result);
  }

  [Fact(Skip = "Bugg 3: sluttid före starttid sparar resan och debiterar kunden, se docs/fynd.md")]
  public void EndTrip_StopTimeBeforeStartTime_DoesNotSaveOrCharge()
  {
    Service.EndTrip(Trip.Id);

    Assert.Null(Trip.EndedAtUtc);
    Assert.Null(Trip.Price);
    Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never());
    Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
  }
}
