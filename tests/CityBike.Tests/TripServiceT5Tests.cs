using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests;

public class TripServiceT5Tests : TripServiceTestBase
{
    [Fact]
    public void EndTrip_PaymentFails_ReturnsPaymentFailed()
    {
        // Arrange
        GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));
        Payments.Setup(p => p.Charge(42, 55m)).Returns(false);

        // Act
        EndTripResult result = Service.EndTrip(1);

        // Assert
        Assert.Equal(EndTripResult.PaymentFailed, result);
    }

    [Fact(Skip = "Bugg 1: resan sparas som avslutad trots misslyckad betalning, se docs/fynd.md")]
    public void EndTrip_PaymentFails_TripIsNotSavedAsEnded()
    {
        // Arrange
        Trip trip = GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));
        Payments.Setup(p => p.Charge(42, 55m)).Returns(false);

        // Act
        Service.EndTrip(1);

        // Assert
        Assert.Null(trip.EndedAtUtc);
        Assert.Null(trip.Price);
        Trips.Verify(r => r.Save(It.Is<Trip>(t => t.EndedAtUtc != null)), Times.Never());
    }

    [Fact(Skip = "Bugg 1: det går inte att försöka betala igen efter misslyckad betalning, se docs/fynd.md")]
    public void EndTrip_PaymentFailsThenSucceeds_SecondAttemptCompletes()
    {
        // Arrange
        GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));
        Payments.SetupSequence(p => p.Charge(42, 55m))
            .Returns(false)
            .Returns(true);

        // Act
        EndTripResult firstAttempt = Service.EndTrip(1);
        EndTripResult secondAttempt = Service.EndTrip(1);

        // Assert
        Assert.Equal(EndTripResult.PaymentFailed, firstAttempt);
        Assert.Equal(EndTripResult.Completed, secondAttempt);
    }

    [Fact]
    public void EndTrip_PaymentFails_ChargesCustomerExactlyOnceWithCorrectAmount()
    {
        // Arrange
        GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));
        Payments.Setup(p => p.Charge(42, 55m)).Returns(false);

        // Act
        Service.EndTrip(1);

        // Assert
        Payments.Verify(p => p.Charge(42, 55m), Times.Once());
    }
}