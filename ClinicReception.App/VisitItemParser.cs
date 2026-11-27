using System.Globalization;
using ClinicReception.Core.Domain;
using ClinicReception.Core.Errors;

namespace ClinicReception.App;

/// <summary>Барикада: перетворює рядки вводу на позицію прийому.</summary>
public static class VisitItemParser
{
    // Без роздільника тисяч: інакше "2,50" мовчки стало б числом 250.
    private const NumberStyles PriceStyle = NumberStyles.AllowDecimalPoint
        | NumberStyles.AllowLeadingWhite
        | NumberStyles.AllowTrailingWhite;

    /// <summary>Розбирає код послуги, кількість і ціну.</summary>
    /// <param name="serviceCode">Код послуги.</param>
    /// <param name="quantity">Кількість, ціле число більше 0.</param>
    /// <param name="price">Ціна, не менше 0, дробова частина через крапку.</param>
    /// <returns>Готова позиція або пояснення помилки.</returns>
    public static Result<VisitItem> Parse(string? serviceCode, string? quantity, string? price)
    {
        if (string.IsNullOrWhiteSpace(serviceCode))
        {
            return Result<VisitItem>.Fail("Код послуги порожній");
        }

        if (!int.TryParse(quantity, CultureInfo.InvariantCulture, out int count) || count <= 0)
        {
            return Result<VisitItem>.Fail("Кількість — ціле число більше 0");
        }

        if (!decimal.TryParse(price, PriceStyle, CultureInfo.InvariantCulture, out decimal cost))
        {
            return Result<VisitItem>.Fail(
                "Ціна — число не менше 0, дробова частина через крапку");
        }

        return Result<VisitItem>.Ok(new VisitItem(serviceCode.Trim(), count, cost));
    }

    /// <summary>Рахує рядки, які є цілим числом.</summary>
    /// <param name="rows">Введені значення кількості.</param>
    /// <returns>Кількість чисел.</returns>
    public static int CountValidQuantities(string[] rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        int count = 0;
        foreach (string row in rows)
        {
            try
            {
                int.Parse(row, CultureInfo.InvariantCulture);
                count++;
            }
            catch (FormatException)
            {
            }
        }

        return count;
    }
}
