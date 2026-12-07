using CityBike.Core;

namespace CityBike.Tests.Fakes;

internal sealed class SwitchablePaymentClient : IPaymentClient
{
    public bool Succeeds { get; set; } = true;
    public int Calls { get; private set; }

    public bool Charge(int customerId, decimal amount)
    {
        Calls++;
        return Succeeds;
    }
}
