using ClinicReception.Core.Domain;
using Microsoft.Extensions.Logging;

namespace ClinicReception.App;

/// <summary>Головне меню.</summary>
public sealed class Menu
{
    private const string ExitKey = "0";

    private readonly ConsoleIo _io;

    private readonly IReadOnlyList<MenuItem> _items;

    private readonly ILogger<Menu> _logger;

    /// <summary>Створює меню.</summary>
    /// <param name="io">Ввід-вивід.</param>
    /// <param name="items">Пункти.</param>
    /// <param name="logger">Журнал.</param>
    public Menu(ConsoleIo io, IReadOnlyList<MenuItem> items, ILogger<Menu> logger)
    {
        ArgumentNullException.ThrowIfNull(io);
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(logger);
        _io = io;
        _items = items;
        _logger = logger;
    }

    /// <summary>Працює, поки не вибрано вихід або не закінчився ввід.</summary>
    public void Run()
    {
        try
        {
            while (Step())
            {
                _io.Say(string.Empty);
            }
        }
        catch (EndOfStreamException)
        {
            _io.Say("Ввід закінчився, вихід.");
        }
    }

    private bool Step()
    {
        foreach (MenuItem entry in _items)
        {
            _io.Say($"{entry.Key,2}. {entry.Title}");
        }

        _io.Say($"{ExitKey,2}. Вихід");
        string key = _io.Ask("Дія");
        if (key == ExitKey)
        {
            return false;
        }

        MenuItem? item = _items.FirstOrDefault(i => i.Key == key);
        if (item is null)
        {
            _io.Say("Такої дії немає.");
            return true;
        }

        Execute(item);
        return true;
    }

    private void Execute(MenuItem item)
    {
        try
        {
            item.Run();
        }
        catch (DomainRuleException ex)
        {
            _logger.LogWarning("Відхилено правилом {Rule}", ex.Rule);
            _io.Say($"Не можна: {ex.Message}");
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException
            || (ex is IOException && ex is not EndOfStreamException))
        {
            _logger.LogError(ex, "Не збережено дані, дія {Action}", item.Title);
            _io.Say("Не вдалося зберегти дані. Перевірте доступ до теки data.");
        }
    }
}
