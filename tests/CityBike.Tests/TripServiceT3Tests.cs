using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT3Tests : TripServiceTestBase
{
  [Theory]
  [InlineData(60.0, 12.5)]
  [InlineData(60.1, 15.0)]
  [InlineData(60.01, 15.0)]
  [InlineData(60.001, 15.0)]
  public void TripService_PartialSecondStarted_ReturnAsIfNewSecondHasStarted
  (double PartialStartedSecond, double expectedPriceAsDouble)
    {
        decimal expectedPrice = (decimal) expectedPriceAsDouble; //får error om inlinedata är double och decimal

        GivenNow(TimeSpan.FromSeconds(PartialStartedSecond));
        Payments.Setup(p => p.Charge(Trip.CustomerId, expectedPrice)).Returns(true);


        EndTripResult result = Service.EndTrip(Trip.Id);


        Assert.Equal(EndTripResult.Completed, result);
        Assert.Equal(expectedPrice, Trip.Price);
        Payments.Verify(p => p.Charge(Trip.CustomerId, expectedPrice), Times.Once());
    }
}
