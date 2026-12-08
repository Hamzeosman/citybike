using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT4Tests : TripServiceTestBase
{
    [Fact]
    public void EndTrip_paymentSucceeds_SavesEndedTripWithPrice()
    {
        GivenNow(TimeSpan.FromMinutes(1));

        Payments
            .Setup(p => p.Charge(Trip.CustomerId, 12.5m))
            .Returns(true);

        var result = Service.EndTrip(Trip.Id);

        Assert.Equal(EndTripResult.Completed, result);
        Assert.Equal(Start.AddMinutes(1), Trip.EndedAtUtc);
        Assert.Equal(12.5m, Trip.Price);

        Payments.Verify(
            p => p.Charge(Trip.CustomerId, 12.5m),
            Times.Once());

        Trips.Verify(
            r => r.Save(Trip),
            Times.Once());
    }
}
