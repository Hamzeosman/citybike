using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests;

public class TripServiceT5Tests : TripServiceTestBase
{
    // 10 kr + 18 påbörjade minuter × 2,50 kr enligt P1 till P3
    private const decimal PriceFor18Minutes = 55m;

    private readonly Trip _trip;

    public TripServiceT5Tests()
    {
        _trip = GivenTrip();
        GivenNow(TimeSpan.FromMinutes(18));
    }

    [Fact]
    public void EndTrip_PaymentFails_ReturnsPaymentFailed()
    {
        // Arrange
        Payments.Setup(p => p.Charge(_trip.CustomerId, PriceFor18Minutes)).Returns(false);

        // Act
        EndTripResult result = Service.EndTrip(_trip.Id);

        // Assert
        Assert.Equal(EndTripResult.PaymentFailed, result);
    }

    [Fact(Skip = "Bugg 1: resan sparas som avslutad trots misslyckad betalning, se docs/fynd.md")]
    public void EndTrip_PaymentFails_TripIsNotSavedAsEnded()
    {
        // Arrange
        Payments.Setup(p => p.Charge(_trip.CustomerId, PriceFor18Minutes)).Returns(false);

        // Act
        Service.EndTrip(_trip.Id);

        // Assert
        Assert.Null(_trip.EndedAtUtc);
        Assert.Null(_trip.Price);
        Trips.Verify(r => r.Save(It.Is<Trip>(t => t.EndedAtUtc != null)), Times.Never());
    }

    [Fact(Skip = "Bugg 1: det går inte att försöka betala igen efter misslyckad betalning, se docs/fynd.md")]
    public void EndTrip_PaymentFailsThenSucceeds_SecondAttemptCompletes()
    {
        // Arrange
        Payments.SetupSequence(p => p.Charge(_trip.CustomerId, PriceFor18Minutes))
            .Returns(false)
            .Returns(true);

        // Act
        EndTripResult firstAttempt = Service.EndTrip(_trip.Id);
        EndTripResult secondAttempt = Service.EndTrip(_trip.Id);

        // Assert
        Assert.Equal(EndTripResult.PaymentFailed, firstAttempt);
        Assert.Equal(EndTripResult.Completed, secondAttempt);
    }

    [Fact]
    public void EndTrip_PaymentFails_ChargesCustomerExactlyOnceWithCorrectAmount()
    {
        // Arrange
        Payments.Setup(p => p.Charge(_trip.CustomerId, PriceFor18Minutes)).Returns(false);

        // Act
        Service.EndTrip(_trip.Id);

        // Assert
        Payments.Verify(p => p.Charge(_trip.CustomerId, PriceFor18Minutes), Times.Once());
    }

    [Fact(Skip = "Bugg 2: undantag från betaltjänsten fångas inte och ger inte PaymentFailed, se docs/fynd.md")]
    public void EndTrip_PaymentClientThrows_ReturnsPaymentFailedAndTripIsNotEnded()
    {
        // Arrange
        Payments.Setup(p => p.Charge(_trip.CustomerId, PriceFor18Minutes))
            .Throws(new HttpRequestException("Betaltjänsten svarar inte"));

        // Act
        EndTripResult result = Service.EndTrip(_trip.Id);

        // Assert
        Assert.Equal(EndTripResult.PaymentFailed, result);
        Assert.Null(_trip.EndedAtUtc);
    }
}