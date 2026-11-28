namespace ClinicReception.App;

/// <summary>Пункт меню.</summary>
/// <param name="Key">Що ввести.</param>
/// <param name="Title">Назва.</param>
/// <param name="Run">Дія.</param>
public sealed record MenuItem(string Key, string Title, Action Run);
