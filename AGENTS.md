# NAD-Mini: Regeln für Agenten

Diese Datei gilt für jeden Coding-Agenten (Claude Code, GitHub Copilot, Codex, Cursor). Sie ist das Harness des
Projekts: was hier steht, prüft der Build, soweit es prüfbar ist.

## Vorgehen: AI Unified Process

- Die Spezifikation unter `docs/` ist die Quelle der Wahrheit: `requirements.md`, `glossary.md`, `entity_model.md`,
  `use_cases/UC-*.md`, `processes/BP-*.bpmn`, `test_cases/TC-*.md`, `architecture/decisions/ADR-*.md`.
- Implementiert wird nur ein Use Case mit Status `Genehmigt`. Den Status setzt die Product Ownerin, nie ein Agent.
- Eine Lücke in der Spezifikation wird nicht mit einer Annahme geschlossen: sie kommt als Frage in
  `docs/open_questions.md` (`/open-questions`).
- Code und Tests ändern nie eine Datei unter `docs/`. Weicht der Code von der Spezifikation ab, gilt die
  Spezifikation.
- Begriffe aus `docs/glossary.md`; ein Wort aus der Spalte «Avoid» kommt weder in Code noch in Texten vor.

## Stack

Entschieden in [ADR-001](docs/architecture/decisions/ADR-001-dotnet-10-mit-blazor-und-ef-core.md): .NET 10, Blazor Web
App (Interactive Server), Minimal APIs, EF Core 10 mit PostgreSQL, xUnit, bUnit, Playwright für .NET. Construction-Skills
aus dem Plugin `aiup-blazor-dotnet`.

| Schritt         | Skill                                   |
|-----------------|-----------------------------------------|
| Schema          | `/ef-migration`                         |
| Umsetzung       | `/implement UC-XXX`                     |
| Handler-Tests   | `/dotnet-test UC-XXX`                   |
| Page-Tests      | `/bunit-test UC-XXX`                    |
| Browser-Tests   | `/playwright-test TC-XXX`               |
| Abdeckung       | `/coverage-check UC-XXX`                |

## Architekturregeln (geprüft in `tests/Nad.Tests/Architecture`)

- Ein Use Case ist ein Vertical Slice in `src/Nad.Web/Features/UCXXX_<Name>/`.
- Ein Slice greift nicht auf einen anderen Slice zu; Gemeinsames liegt in `Nad.Web.Data` oder `Nad.Web.Domain`.
- Razor-Komponenten greifen nicht direkt auf den `DbContext` zu, nur über Handler.
- Jede Geschäftsregel trägt im Code den Marker `// UC-XXX BR-YYY: <Regel in einem Satz>`.
- Jeder Test trägt `[UseCase("UC-XXX", Scenario = "...", BusinessRules = [...])]` oder `[TestCase("TC-XXX")]`.

## Daten und Sicherheit

- Nur synthetische Personendaten (C-007). Keine echten AHV-Nummern, keine Produktivdaten, auch nicht in Tests.
- Keine Zugangsdaten im Code oder in einem eingecheckten `appsettings*.json`; lokal über `dotnet user-secrets`.
- Protokolleinträge werden nur eingefügt und gelesen, nie geändert oder gelöscht (NFR-003); die Datenbank setzt das
  mit einem Trigger durch.

## Befehle

| Zweck        | Befehl                                                     |
|--------------|------------------------------------------------------------|
| Build        | `dotnet build`                                             |
| Tests        | `dotnet test` (braucht Docker für PostgreSQL)              |
| Migration    | `dotnet ef migrations add <Name> --project src/Nad.Web`    |
| Starten      | `dotnet run --project src/Nad.Web`                         |
| Spec-Lint    | `/spec-review` bzw. `spec_lint.py --docs docs`             |
