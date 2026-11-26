# Аудит SOLID коду з теки Legacy

| Принцип | Доказ у коді | Наслідок (майбутня зміна вимог) | Засіб |
|---|---|---|---|
| SRP | `AppointmentManager` рахує суму й пише файл і лист у `Place`, будує звіт у `BuildCsvReport`, архівує в `Archive` | Новий формат звіту змушує редагувати клас, у якому рахуються гроші | Поділити на сервіс, сховище і формувач звіту |
| OCP | `Place`: ланцюжок `if (customerType == "regular") ... else if "vip" ... "staff"` | Знижка для пенсіонерів вимагає правити перевірений метод `Place` | `IPricingPolicy` і окрема реалізація на кожен тип клієнта |
| LSP | `ArchivedAppointment.AddLine` кидає `NotSupportedException`, хоча успадковує `LegacyAppointment` | Копіювання позицій в архів у `Archive` падає на першому ж `AddLine` | Композиція: архів містить запис і не має `AddLine` |
| ISP | `IAppointmentStore`: 7 методів, серед них `SendEmail`, `Backup`, `PrintInvoice` | Сховище в базі даних буде змушене реалізувати пошту й друк | Вузькі інтерфейси: сховище окремо, `INotifier` окремо |
| DIP | `private readonly FileAppointmentStore _store = new ...; SmtpMailer _mailer = new ...` | Заміна листів на SMS або файлу на базу вимагає правити `AppointmentManager`, а тест без файлів неможливий | Залежності як інтерфейси в конструкторі |

Причин для зміни в `AppointmentManager` п'ять: правила знижок, спосіб зберігання,
сповіщення, формат і виведення звіту, правила архівування.

Із 7 методів `IAppointmentStore` менеджеру потрібні дії лише двох: `SaveToFile` і `SendEmail`.

Зміни назв: `OrderManager` → `AppointmentManager`, `LegacyOrder` → `LegacyAppointment`,
`ArchivedOrder` → `ArchivedAppointment`, `IOrderStore` → `IAppointmentStore`,
`FileOrderStore` → `FileAppointmentStore`. `FileAppointmentStore` і `SmtpMailer` дописані,
щоб код компілювався; поштовий клієнт є заглушкою. Параметр `to` перейменовано на `recipient`
(вимога аналізатора CA1716).

## Після рефакторингу

Код «до» видалено з гілки, він лишився в коміті `0f3b5c1`.

| Принцип | Було | Стало |
|---|---|---|
| SRP | `AppointmentManager` рахує, зберігає, сповіщає, звітує, архівує | `AppointmentService`, `InMemoryAppointmentRepository`, `AppointmentCsvReport` |
| OCP | `if/else` за типом клієнта | `IPricingPolicy` і словник політик у `Program.cs` |
| LSP | `ArchivedAppointment : LegacyAppointment`, `AddLine` кидає виняток | `ArchivedAppointment` містить `Appointment`, методу додавання немає |
| ISP | `IAppointmentStore` із 7 методами | `IAppointmentRepository` і `INotifier` |
| DIP | `new FileAppointmentStore()`, `new SmtpMailer()` у полях | три інтерфейси в конструкторі сервісу |

Свідомі відмінності від старого коду:

- Знижка 50 грн за суму понад 1000 лишилася в `AppointmentService.TotalOf`.
- `Place` більше не змінює стан: для цього є метод `Confirm`.
- Замість файлів сховище в пам'яті, замість пошти сповіщення в `TextWriter`.
- Архівувати можна лише запис у кінцевому стані, інакше його позиції могли б змінитися.
- У CSV додано перенос рядка після кожного запису, стан пишеться назвою, а не числом.
