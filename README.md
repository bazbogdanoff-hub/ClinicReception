# ClinicReception

![CI](https://github.com/bazbogdanoff-hub/ClinicReception/actions/workflows/ci.yml/badge.svg)

Навчальний проєкт з дисципліни «Конструювання програмного забезпечення».
Варіант № 4: запис пацієнтів на прийом до лікаря.

## Склад рішення

- `ClinicReception.Core` — логіка предметної області (бібліотека класів)
- `ClinicReception.App` — консольний застосунок (введення, виведення, файли)
- `ClinicReception.Tests` — тести xUnit

## Вимоги

.NET SDK 10.0 або новіший, Git.

## Складання та запуск

```
dotnet build
dotnet run --project ClinicReception.App
```

Наприкінці програма просить код послуги, кількість і ціну (дробова частина через крапку).
Порожній код — вихід. Коди завершення: 0 — успіх, 1 — порушене правило, 2 — внутрішня помилка.

## Тести

```
dotnet test
```

## Конвеєр і критерії якості

GitHub Actions (`.github/workflows/ci.yml`) запускається на push у `main` та `feature/**` і на pull request у `main`.

| Крок | Що ламає збірку |
|---|---|
| `dotnet format --verify-no-changes` | код не відформатовано |
| `dotnet build -c Release` | будь-яке попередження |
| `dotnet test -c Release` | хоч один червоний тест |
| поріг покриття | менше 60 % рядків `ClinicReception.Core` |

Код послуги — до 20 символів, кількість — від 1 до 1000.

## Помилки, журнал і файли

- Класифікація помилок: `docs/errors.md`.
- Журнал подій виводиться в консоль (`Microsoft.Extensions.Logging`).
- Програма створює `audit.log` і `appointments.csv` у поточній теці; у Git вони не потрапляють.

## Стандарт кодування

Правила описано у файлі `CODING_STANDARD.md` і закріплено в `.editorconfig`.
Перевірка: `dotnet format --verify-no-changes`

## Автор

Базь Богдан, група 471
