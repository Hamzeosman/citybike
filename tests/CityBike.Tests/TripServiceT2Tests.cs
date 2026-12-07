using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests
{
    public class TripServiceT2Tests : TripServiceTestBase
    {

        private readonly Trip _trip;

        public TripServiceT2Tests()
        {
            _trip = GivenTrip();
            GivenNow(TimeSpan.FromMinutes(18));
        }

        [Fact]
        public void EndTrip_AlreadyEnded_ReturnAlreadyEndedAndNotCharged()
        {
            // Arrange
            Trip _trip = GivenTrip();
            _trip.StartedAtUtc = DateTime.UtcNow + TimeSpan.FromMinutes(-20);
            _trip.EndedAtUtc = DateTime.UtcNow + TimeSpan.FromMinutes(-10);

            // Act
            var result = Service.EndTrip(_trip.Id);

            // Assert
            Assert.Equal(EndTripResult.AlreadyEnded, result);
            Payments.Verify(p => p.Charge(_trip.CustomerId, It.IsAny<decimal>()), Times.Never());
        }

    }
}
