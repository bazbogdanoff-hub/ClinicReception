namespace ClinicReception.Core.Application;

/// <summary>Результат дії, помилка якої очікувана: значення або пояснення.</summary>
/// <typeparam name="T">Тип значення.</typeparam>
[System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1000:Do not declare static members on generic types",
    Justification = "Ok і Fail — фабрики з методички ЛР5.")]
public readonly struct Result<T>
{
    private Result(bool isSuccess, T? value, string error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    /// <summary>Чи вдалася дія.</summary>
    public bool IsSuccess { get; }

    /// <summary>Значення, якщо дія вдалася.</summary>
    public T? Value { get; }

    /// <summary>Пояснення помилки, порожнє при успіху.</summary>
    public string Error { get; }

    /// <summary>Успішний результат.</summary>
    /// <param name="value">Значення.</param>
    /// <returns>Результат зі значенням.</returns>
    public static Result<T> Ok(T value) => new(true, value, string.Empty);

    /// <summary>Невдалий результат.</summary>
    /// <param name="error">Пояснення для користувача.</param>
    /// <returns>Результат із помилкою.</returns>
    public static Result<T> Fail(string error) => new(false, default, error);
}
