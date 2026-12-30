# FinanceManager

Menadżer finansów osobistych

Celem aplikacji jest zarządzanie kontami, przychodami, wydatkami, budżetem miesięcznym i subskrypcjami oraz generowanie raportów

## Technologie
- C# i .NET 10
- ASP.NET Core Minimal API
- Swagger UI
- xUnit
- Dependency Injection
- LINQ
- Entity Framework Core i SQLite

## Architektura
| Projekt | Odpowiedzialność |
|---|---|
| Finance.Domain | Modele i reguły biznesowe |
| Finance.Application | Logika aplikacji, interfejsy i kontrakty |
| Finance.Infrastructure | Dostęp do bazy danych i usług zewnętrznych |
| Finance.Api | Endpointy, konfiguracja API i obsługa błędów |
| Finance.Tests | Testy jednostkowe i integracyjne |\

## Obsługa błędów

Obsługiwane przypadki:

- 400 - nieprawidłowe dane lub żądanie HTTP
- 404 - brak zasobu
- 409 - konflikt danych
- 500 - nieoczekiwany błąd serwera
- 503 - niedostępność usługi zewnętrznej

## Testy

Testy jednostkowe sprawdzają reguły domenowe MonthPeriod.

Testy integracyjne wykorzystują WebApplicationFactory
do sprawdzania endpointów, obsługi wyjątków,
odpowiedzi ProblemDetails i logowania.

Uruchomienie wszystkich testów:

```bash
dotnet test
```