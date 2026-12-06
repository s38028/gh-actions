## Continuous Integration (CI)

Projekt wykorzystuje GitHub Actions do automatycznego budowania, testowania i sprawdzania formatowania aplikacji napisanej w C#.

### Kiedy uruchamia się pipeline?

Pipeline CI uruchamia się:

- Ręcznie, za pomocą `workflow_dispatch`.
- Po wysłaniu zmian (`push`) do gałęzi `main`.
- Po utworzeniu lub aktualizacji Pull Requesta skierowanego do `main`.

Zmiany dotyczące wyłącznie plików Markdown (`.md`) są pomijane.

### Konfiguracja projektu

- Platforma: .NET 10
- Projekt aplikacji: `src/MyApp/MyApp.csproj`
- Projekt testowy: `tests/MyApp.Tests/MyApp.Tests.csproj`
- Rozwiązanie: `MyApp.slnx`
- Konfiguracja kompilacji: Release

### Kontrole CI

Pipeline składa się z trzech jobów:

- `build` — przywraca zależności, kompiluje, publikuje i uruchamia aplikację.
- `test` — uruchamia testy jednostkowe xUnit po poprawnym zakończeniu joba `build`.
- `format` — sprawdza poprawność formatowania kodu C# za pomocą `dotnet format --verify-no-changes`.

Wszystkie trzy kontrole muszą zakończyć się sukcesem, aby Pull Request mógł zostać połączony z gałęzią `main`.

### Artefakty

Pipeline zapisuje dwa rodzaje artefaktów:

- Aplikacja: `app-<commit-sha>`
- Raport testów: `test-results-<commit-sha>`

Raport testów jest generowany w formacie TRX i zapisywany w katalogu `./TestResults`.

Artefakty są przechowywane przez 7 dni.

Raport testów jest przesyłany również wtedy, gdy testy zakończą się niepowodzeniem.

### Logi i wyniki

Logi kompilacji, wyniki testów oraz informacje o formatowaniu kodu można znaleźć w zakładce **Actions** na GitHubie.

Aby pobrać artefakty, należy otworzyć wybrany przebieg workflow i przejść do sekcji **Artifacts**.
