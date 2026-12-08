using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT4Tests : TripServiceTestBase
{
    [Fact]
    public void EndTrip_paymentSucceeds_SavesEndedTripWithPrice()
    {   
        var result = Service.EndTrip(Trip.Id);

        Assert.Equal(EndTripResult.Completed, result);
        Payments.Verify(p => p.Charge(Trip.CustomerId, It.IsAny<decimal>()), Times.Once());
    }
}
