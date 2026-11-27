using ClinicReception.Core.Abstractions;
using ClinicReception.Core.Domain;

namespace ClinicReception.Tests;

/// <summary>Стаб: на будь-яку позицію називає ту саму ціну.</summary>
internal sealed class StubPricingPolicy : IPricingPolicy
{
    private readonly decimal _price;

    /// <summary>Запам'ятовує ціну, яку повертатиме.</summary>
    /// <param name="price">Ціна за будь-яку позицію.</param>
    public StubPricingPolicy(decimal price) => _price = price;

    /// <inheritdoc />
    public decimal PriceOf(VisitItem line) => _price;
}
