# ADR-001: .NET 10 mit Blazor und EF Core

**Status:** Accepted
**Date:** 2026-12-15
**Requirements:** C-008, NFR-002, NFR-003

## Context

- C-008 verlangt, dass Quellcode, Spezifikation und Pipeline auf dem Azure DevOps Server (on-prem) des BFS liegen.
  Build und Tests müssen ohne Cloud-Dienst auf einem eigenen Build-Agent laufen.
- NFR-002 verlangt eine Anmeldung auf allen Masken und Schnittstellen.
- NFR-003 verlangt, dass kein Protokolleintrag geändert oder gelöscht werden kann. Das soll nicht nur der Code,
  sondern auch die Datenbank durchsetzen.
- Das BFS will Vendor Lock-in und Lizenzrisiken vermeiden (Pflichtenheft, Bewertungspunkt 3).

## Decision

- Use .NET 10 (LTS) und C# mit einer Blazor Web App (Interactive Server) für die Masken und ASP.NET Core Minimal
  APIs für die Schnittstelle des Einwohnerregisters (UC-001), in einem Projekt.
- Use Vertical Slices: ein Ordner `Features/UCXXX_<Name>/` pro Use Case mit Page, Command oder Query, Handler und
  Validator.
- Use EF Core 10 mit PostgreSQL (Npgsql) und EF-Core-Migrationen.
- Use xUnit mit PostgreSQL in Testcontainers für Handler-Tests, bUnit für Pages und Playwright für .NET für die
  Browser-Tests der Testfälle. Architekturregeln prüft ein Test mit ArchUnitNET.
- Use Cookie-Anmeldung für die Masken und HTTP Basic für die Schnittstelle, mit synthetischen Demo-Benutzern
  (C-007). In der Produktion ersetzt die Anmeldung des Bundes (eIAM) beides.
- Die Tabelle der Protokolleinträge erlaubt nur INSERT und SELECT: ein Datenbank-Trigger weist UPDATE und DELETE
  zurück.

## Consequences

- Der Stack ist Open Source (MIT, PostgreSQL-Lizenz) und läuft on-prem auf jedem Build-Agent mit Docker.
- Ein Projekt, eine Sprache: das Team braucht kein separates Frontend und keine zweite API für die Masken.
- Die Construction-Skills kommen aus dem Plugin `aiup-blazor-dotnet`: `/ef-migration`, `/implement`,
  `/dotnet-test`, `/bunit-test`, `/playwright-test`, `/coverage-check`.
- Die Löschung nach Ablauf der Aufbewahrungsfrist (C-004, OQ-006) braucht später einen eigenen, berechtigten Weg am
  Trigger vorbei.
- **Alternatives considered:** Java mit Spring Boot, Vaadin Flow und jOOQ: gleichwertig, aber das NAD-Team setzt
  auf .NET. SQLite statt PostgreSQL in den Tests: prüft weder Trigger noch die Constraints der Produktion.
