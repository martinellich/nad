# NAD-Mini

Demo zum Nationalen Adressdienst (NAD) des Bundesamts für Statistik: Einwohnerregister liefern Adressmutationen,
berechtigte Stellen fragen Adresse und Wohnsitz einer Person ab, und jede Abfrage ist im Zugriffsprotokoll
nachvollziehbar. Hintergrund und Ziele stehen in der [Vision](docs/vision.md).

Alle Personendaten sind synthetisch.

## Use Cases

| Use Case                                    | Akteur                     | Zugang                         | Status auf `main` | Status auf `demo/uc002-fertig` |
|---------------------------------------------|----------------------------|--------------------------------|-------------------|--------------------------------|
| UC-001 Adressmutation übernehmen            | Einwohnerregister          | `POST /api/adressmutationen`   | Implementiert     | Abgeschlossen                  |
| **UC-002 Adresse abfragen**                 | Sachbearbeitende           | `/adresse-abfragen`            | Entwurf           | Abgeschlossen                  |
| UC-003 Zugriffsprotokoll einsehen           | Datenschutzverantwortliche | `/zugriffsprotokoll`           | Implementiert     | Abgeschlossen                  |

### UC-002 Adresse abfragen

Die Sachbearbeitende wählt einen zulässigen Zweck ihrer berechtigten Stelle und sucht eine Person mit der AHV-Nummer
oder mit Name, Vorname und Geburtsdatum. Das System zeigt Wohnadresse und Wohnsitzgemeinde nur bei genau einem Treffer
und protokolliert jede Suche. Einzelheiten: [Spezifikation](docs/use_cases/UC-002-adresse-abfragen.md) und
[Mockup](docs/mockups/uc-002-adresse-abfragen.md).

Auf `main` ist UC-002 nur spezifiziert. Der Branch `demo/uc002-fertig` enthält die Umsetzung mit Tests:

```
git switch demo/uc002-fertig
```

## Starten

Voraussetzungen: .NET 10 SDK und Docker.

```
dotnet user-secrets set "Demo:Passwort" "<eigenes Passwort>" --project src/Nad.Web
docker compose up -d
dotnet run --project src/Nad.Web
```

Die Anwendung läuft unter <http://localhost:5177>, PostgreSQL auf Port 5433. Beim Start werden das Schema migriert und,
solange die Datenbank noch keine Person enthält, die Demo-Daten eingespielt. Ohne `Demo:Passwort` ist keine Anmeldung
möglich; es gilt für alle Demo-Benutzer.

Benutzer, Personen und Testfälle: [TESTDATEN.md](TESTDATEN.md). Datenbank zurücksetzen: `docker compose down -v`.

## Tests

```
dotnet test
```

Die Tests starten PostgreSQL mit Testcontainers, Docker muss also laufen. Die Browser-Tests brauchen zusätzlich das
Entwicklerzertifikat (`dotnet dev-certs https --trust`) und Chromium für Playwright. Chromium wird nach dem Build
einmalig installiert (braucht PowerShell):

```
pwsh tests/Nad.Tests/bin/Debug/net10.0/playwright.ps1 install chromium
```

## Aufbau

| Pfad                      | Inhalt                                                                  |
|---------------------------|-------------------------------------------------------------------------|
| `docs/`                   | Spezifikation, Quelle der Wahrheit                                      |
| `src/Nad.Web/Features/`   | Ein Vertical Slice pro Use Case                                         |
| `src/Nad.Web/Data/`       | EF-Core-Modell, Migrationen, Stamm- und Demo-Daten                      |
| `src/Nad.Web/Domain/`     | Gemeinsame Fachlogik                                                    |
| `tests/Nad.Tests/`        | Handler-, Page-, Browser- und Architekturtests                          |

Stack: .NET 10, Blazor Web App (Interactive Server), Minimal APIs, EF Core 10 und PostgreSQL, begründet in
[ADR-001](docs/architecture/decisions/ADR-001-dotnet-10-mit-blazor-und-ef-core.md).

## Mitarbeiten

Das Projekt folgt dem AI Unified Process: Umgesetzt wird nur ein Use Case mit Status `Genehmigt`, und den Status setzt
die Product Ownerin. Vorgehen und Architekturregeln für Menschen und Agenten stehen in [AGENTS.md](AGENTS.md).
