using ClinicReception.Core.Domain;

namespace ClinicReception.Core.Application;

/// <summary>Звіт «завантаження лікаря за день».</summary>
/// <param name="Doctor">Лікар.</param>
/// <param name="Date">День.</param>
/// <param name="Busy">Зайняті слоти за часом.</param>
/// <param name="FreeCount">Кількість вільних слотів.</param>
/// <param name="Percent">Відсоток зайнятих слотів.</param>
public sealed record DoctorLoad(
    Doctor Doctor,
    DateOnly Date,
    IReadOnlyList<TimeSlot> Busy,
    int FreeCount,
    int Percent);
