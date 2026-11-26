using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Abstractions;

/// <summary>Правило ціноутворення для однієї позиції.</summary>
public interface IPricingPolicy
{
    /// <summary>Обчислює вартість позиції за правилом.</summary>
    /// <param name="line">Позиція прийому.</param>
    /// <returns>Вартість позиції.</returns>
    decimal PriceOf(VisitItem line);
}
