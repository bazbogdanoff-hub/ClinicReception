using System.Globalization;

namespace ClinicReception.App;

/// <summary>Ввід і вивід тексту; повторює запит, поки значення неправильне.</summary>
public sealed class ConsoleIo
{
    private readonly TextReader _input;

    private readonly TextWriter _output;

    /// <summary>Створює ввід-вивід.</summary>
    /// <param name="input">Звідки читати.</param>
    /// <param name="output">Куди писати.</param>
    public ConsoleIo(TextReader input, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        _input = input;
        _output = output;
    }

    /// <summary>Друкує рядок.</summary>
    /// <param name="text">Текст.</param>
    public void Say(string text) => _output.WriteLine(text);

    /// <summary>Питає рядок.</summary>
    /// <param name="prompt">Підказка.</param>
    /// <returns>Введений текст без зайвих пробілів.</returns>
    /// <exception cref="EndOfStreamException">Ввід закінчився.</exception>
    public string Ask(string prompt)
    {
        _output.Write($"{prompt}: ");
        return _input.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    /// <summary>Питає непорожній текст.</summary>
    /// <param name="prompt">Підказка.</param>
    /// <returns>Текст.</returns>
    public string AskText(string prompt)
    {
        string text = Ask(prompt);
        while (text.Length == 0)
        {
            Say("Значення не може бути порожнім.");
            text = Ask(prompt);
        }

        return text;
    }

    /// <summary>Питає ціле число, більше за нуль.</summary>
    /// <param name="prompt">Підказка.</param>
    /// <returns>Число.</returns>
    public int AskNumber(string prompt)
    {
        int number;
        while (!int.TryParse(Ask(prompt), CultureInfo.InvariantCulture, out number)
            || number <= 0)
        {
            Say("Потрібне ціле число, більше за 0.");
        }

        return number;
    }

    /// <summary>Питає дату.</summary>
    /// <param name="prompt">Підказка.</param>
    /// <returns>Дата.</returns>
    public DateOnly AskDate(string prompt)
    {
        DateOnly date;
        while (!DateOnly.TryParseExact(
            Ask($"{prompt} (рррр-мм-дд)"),
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out date))
        {
            Say("Дату введіть так: 2026-12-01.");
        }

        return date;
    }

    /// <summary>Дає вибрати елемент зі списку.</summary>
    /// <typeparam name="T">Тип елемента.</typeparam>
    /// <param name="items">Непорожній список.</param>
    /// <param name="show">Як показати елемент.</param>
    /// <returns>Елемент або null, якщо введено 0.</returns>
    public T? Choose<T>(IReadOnlyList<T> items, Func<T, string> show)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(show);
        for (int i = 0; i < items.Count; i++)
        {
            Say($"  {i + 1}. {show(items[i])}");
        }

        int choice;
        while (!int.TryParse(Ask("Номер (0 - назад)"), out choice)
            || choice < 0 || choice > items.Count)
        {
            Say($"Введіть число від 0 до {items.Count}.");
        }

        return choice == 0 ? null : items[choice - 1];
    }
}
