using CityBike.Core;
using CityBike.Tests.Fakes;

namespace CityBike.Tests;

public class TripServiceIntegrationTests
{
  private static readonly DateTime Start = new(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);
  private readonly Trip _trip = new() { Id = 1, BikeId = 7, CustomerId = 42, StartedAtUtc = Start };
  private readonly InMemoryTripRepository _repository = new();
  private readonly SwitchablePaymentClient _payments = new();
  private readonly PriceCalculator _calculator = new();
  private readonly FixedClock _clock = new(Start.AddMinutes(18));
  private readonly TripService _service;

  public TripServiceIntegrationTests()
  {
    _repository.Add(_trip);
    _service = new TripService(_repository, _payments, _clock, _calculator);
  }

  [Fact]
  public void EndTrip_After18Minutes_CompletesAndStoresPrice()
  {
    var result = _service.EndTrip(_trip.Id);

    Assert.Equal(EndTripResult.Completed, result);
    Assert.Equal(55.0m, _repository.GetById(_trip.Id)!.Price);
  }

  [Fact]
  public void EndTrip_CalledTwice_ReturnsAlreadyEndedAndChargesOnce()
  {
    _service.EndTrip(_trip.Id);

    var second = _service.EndTrip(_trip.Id);

    Assert.Equal(EndTripResult.AlreadyEnded, second);
    Assert.Equal(1, _payments.Calls);
  }

  [Fact(Skip = "Bugg 1: det går inte att försöka betala igen efter misslyckad betalning, se docs/fynd.md")]
  public void EndTrip_FirstPaymentFails_SecondPaymentSucceeds_ReturnsCompleted()
  {
    _payments.Succeeds = false;
    var firstAttempt = _service.EndTrip(_trip.Id);

    _payments.Succeeds = true;
    var secondAttempt = _service.EndTrip(_trip.Id);

    Assert.Equal(EndTripResult.PaymentFailed, firstAttempt);
    Assert.Equal(EndTripResult.Completed, secondAttempt);
    Assert.Equal(2, _payments.Calls);
  }
}
