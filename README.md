# Menedżer finansów osobistych

Aplikacja ma pomóc w prowadzeniu kilku kont w PLN, EUR i USD. Użytkownik będzie zapisywać przychody i wydatki, ustalać miesięczne limity dla kategorii i sprawdzać, ile pieniędzy zostaje na dany miesiąc. Stałe opłaty trafią do wydatków dopiero po potwierdzeniu płatności.

Obecnie działa serwer ASP.NET Core z dokumentacją Swagger UI. Gotowe są też wspólne interfejsy i reguły wyznaczania miesięcy i terminów opłat. Baza danych, operacje na kontach, budżety i raporty są w planie.

## Uruchomienie

Zainstaluj [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). W katalogu z plikiem `Finance.slnx` wykonaj kolejno poniższe polecenia.

```sh
dotnet restore
dotnet build
dotnet test
dotnet run --project src/Finance.Api
```

Otwórz [Swagger UI](http://localhost:5043/swagger). Rozwiń `GET /health`, wybierz **Try it out**, a następnie **Execute**. Odpowiedź HTTP 200 zawiera `status` równy `ok` i czas serwera `utcNow`. Swagger działa lokalnie przy profilu `http` w środowisku `Development`.

## Architektura

| Projekt | Odpowiedzialność |
| --- | --- |
| [Finance.Domain](src/Finance.Domain) | Reguły finansowe i kalendarzowe niezależne od bazy danych i HTTP |
| [Finance.Application](src/Finance.Application) | Interfejsy i dane przekazywane między ewidencją, budżetami, opłatami i raportami |
| [Finance.Infrastructure](src/Finance.Infrastructure) | Miejsce na EF Core, SQLite, migracje i klienta kursów NBP |
| [Finance.Api](src/Finance.Api) | Trasy Minimal API, konfiguracja usług i Swagger UI |
| [Finance.Tests](tests/Finance.Tests) | Testy jednostkowe i testowe implementacje interfejsów |

## Jak łączą się moduły

[IFinanceReader](src/Finance.Application/Contracts/IFinanceReader.cs) służy do odczytu operacji, kategorii, waluty konta i opłaconych terminów. [IExpenseRecorder](src/Finance.Application/Contracts/IExpenseRecorder.cs) przyjmuje potwierdzoną płatność i zwraca identyfikator wydatku. W [testach](tests/Finance.Tests/Doubles) można podstawić dane bez uruchamiania bazy.

- Zakres dat obejmuje początek i pomija koniec. Dla marca są to daty od 1 marca włącznie do 1 kwietnia wyłącznie.
- `PaymentKey` łączy identyfikator opłaty i pierwszy dzień miesiąca należności. Jeśli marcowy rachunek opłacimy 2 kwietnia, marcowy termin zostaje rozliczony, a wydatek obciąża budżet kwietnia.
- `AmountMinor` oznacza grosze lub centy w walucie konta. `AmountPlnGrosz` to wycena w groszach po przeliczeniu na PLN.

## Co można sprawdzić w kodzie

| Mechanizm | Przykład |
| --- | --- |
| Wstrzykiwanie zależności | [Program.cs](src/Finance.Api/Program.cs) rejestruje `TimeProvider`. Obsługa `GET /health` dostaje zegar jako parametr. |
| C# i .NET | [PaymentKey](src/Finance.Application/Contracts/PaymentKey.cs) to rekord porównywany po wartościach pól. [MonthPeriod](src/Finance.Domain/MonthPeriod.cs) używa `DateOnly` do obliczeń kalendarzowych. |
| Dokumentacja API | Pakiet NuGet `Swashbuckle.AspNetCore` 10.3.1 generuje opis OpenAPI i udostępnia interaktywne wywołania w Swagger UI. |
| Testy jednostkowe | [MonthPeriodTests](tests/Finance.Tests/Domain/MonthPeriodTests.cs) sprawdzają m.in. rok przestępny i powrót terminu na 31 marca po krótkim lutym. `xunit` 2.9.3 dostarcza asercje i przypadki testowe. `Microsoft.NET.Test.Sdk` i `xunit.runner.visualstudio` umożliwiają ich wykrywanie i uruchamianie. |

## Podział pracy

**A** odpowiada za bazę danych, migracje, konta, kategorie, operacje, przelewy, salda i przeliczanie walut według kursów NBP.

**Osica** odpowiada za strukturę rozwiązania, konfigurację API, obsługę błędów i logowanie, budżety, opłaty cykliczne oraz raporty.

Każdy z nas pisze testy i dokumentuje własne moduły.
