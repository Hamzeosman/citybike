using CityBike.Core;
using Moq; 

namespace CityBike.Tests;


public class TripServiceT1Tests : TripServiceTestBase
{
    private const int unknownTripId = 50;
    
    [Fact]
    public void EndTrip_UnknownTrip_ReturnsTripNotFoundAndDoesNotCharge()
    {
        Trips.Setup(r => r.GetById(unknownTripId)).Returns((Trip?)null);

        var result = Service.EndTrip(unknownTripId);

        Assert.Equal(EndTripResult.TripNotFound, result);

        Payments.Verify(
            p => p.Charge(It.IsAny<int>(),It.IsAny<decimal>()),
            Times.Never());
    }
    [Fact]
    public void EndTrip_UnknownTrip_DoesNotSaveTrip()
    {
        Trips.Setup(r => r.GetById(unknownTripId)).Returns((Trip?)null);

        Service.EndTrip(unknownTripId);

        Trips.Verify(
            r => r.Save(It.IsAny<Trip>()),
            Times.Never());
    }
}