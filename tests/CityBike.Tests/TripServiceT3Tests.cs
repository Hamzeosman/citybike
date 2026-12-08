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
  public void TripService_PartialSecondStarted_CountAsNewSecondStart
  (double partialStartedSecond, double expectedPriceAsDouble)
    {
        decimal expectedPrice = (decimal) expectedPriceAsDouble; //får error om inlinedata är double och decimal

        GivenNow(TimeSpan.FromSeconds(partialStartedSecond));
        Payments.Setup(p => p.Charge(Trip.CustomerId, expectedPrice)).Returns(true);

        EndTripResult result = Service.EndTrip(Trip.Id);

        Assert.Equal(EndTripResult.Completed, result);
        Assert.Equal(expectedPrice, Trip.Price);
        Payments.Verify(p => p.Charge(Trip.CustomerId, expectedPrice), Times.Once());
    }

    [Theory]
    [InlineData(5700.1)]
    [InlineData(5760.0)]
    [InlineData(5760.1)]
    [InlineData(9999.99)]
    public void TripService_LongTrip_PriceIsCappedAt250(double partialStartedSecond)
    {
        GivenNow(TimeSpan.FromSeconds(partialStartedSecond));
        Payments.Setup(p => p.Charge(Trip.CustomerId, 250m)).Returns(true);

        EndTripResult result = Service.EndTrip(Trip.Id);

        Assert.Equal(EndTripResult.Completed, result);
        Assert.Equal(250m, Trip.Price);
        Payments.Verify(p => p.Charge(Trip.CustomerId, 250m), Times.Once());
    }
}
