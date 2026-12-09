using System.Linq.Expressions;

namespace CityBike.Core;

public class TripService
{
    private readonly ITripRepository _trips;
    private readonly IPaymentClient _payments;
    private readonly IClock _clock;
    private readonly PriceCalculator _priceCalculator;

    public TripService(
        ITripRepository trips,
        IPaymentClient payments,
        IClock clock,
        PriceCalculator priceCalculator)
    {
        _trips = trips;
        _payments = payments;
        _clock = clock;
        _priceCalculator = priceCalculator;
    }

    public EndTripResult EndTrip(int tripId)
    {
        try
        {
            Trip? trip = _trips.GetById(tripId);

            if (trip is null)
            {
                return EndTripResult.TripNotFound;
            }

            if (trip.EndedAtUtc is not null)
            {
                return EndTripResult.AlreadyEnded;
            }

            DateTime now = _clock.UtcNow;
            int seconds = (int)Math.Ceiling((now - trip.StartedAtUtc).TotalSeconds);
            try
            {
                decimal price = _priceCalculator.Calculate(seconds);
                bool paid = _payments.Charge(trip.CustomerId, price);

                if (paid)
                {
                    trip.EndedAtUtc = now;
                    trip.Price = price;
                    _trips.Save(trip);
                }

                return paid ? EndTripResult.Completed : EndTripResult.PaymentFailed;
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine("Error vid prisuträkning: " + e);
                return EndTripResult.InvalidTrip;
            }
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine("Error vid betalning: " + e);
            return EndTripResult.PaymentFailed;
        }
    }
}
