# NAD-Mini: Demo-Benutzer und Testdaten

Alle Daten sind synthetisch (C-007). Stand: 19.12.2026, Code-Stand `65032fd`.

> **Nicht einchecken.** Das Passwort stammt aus den lokalen user-secrets (`Demo:Passwort`) und gehört nicht ins
> Repository (siehe AGENTS.md, «Daten und Sicherheit»).

## Starten

```
docker compose up -d                 # PostgreSQL auf localhost:5433
dotnet run --project src/Nad.Web     # http://localhost:5177
```

Die Demo-Daten werden beim Start eingespielt (`Demo:DatenEinspielen`), aber nur, solange die Datenbank noch keine
Person enthält. Die Zeitpunkte der Protokolleinträge sind relativ zum **Zeitpunkt des ersten Einspielens**. Für frische
Daten: Datenbank leeren (`docker compose down -v`) und neu starten.

## Benutzer

Alle Benutzer haben dasselbe Passwort: **`password`**

| Benutzername    | Name                   | Rolle                       | Zuordnung                          | Zugang                                   |
|-----------------|------------------------|-----------------------------|------------------------------------|------------------------------------------|
| `register-bern` | Einwohnerregister Bern | Einwohnerregister           | Gemeinde Bern (BFS 351)            | Schnittstelle UC-001 (HTTP Basic)        |
| `register-thun` | Einwohnerregister Thun | Einwohnerregister           | Gemeinde Thun (BFS 942)            | Schnittstelle UC-001 (HTTP Basic)        |
| `s.keller`      | Sandra Keller          | Sachbearbeitende            | Steueramt Kanton Bern              | Weboberfläche (UC-002 noch Entwurf)      |
| `m.roth`        | Marco Roth             | Sachbearbeitende            | Zentrale Ausgleichsstelle          | Weboberfläche (UC-002 noch Entwurf)      |
| `d.weber`       | Daniel Weber           | Datenschutzverantwortliche  | –                                  | Weboberfläche: `/zugriffsprotokoll`      |

Anmeldung in der Weboberfläche unter `http://localhost:5177/anmelden`. Ruft eine Sachbearbeitende
`/zugriffsprotokoll` auf, erscheint «Kein Zugriff» (UC-003 A1).

## Personen

Alle Personen: Geburtstag 12.03., Stichtag 01.10.2026.

| AHV-Nummer         | Name    | Vorname | Geburtsdatum | Wohnadresse                     | Wohnsitzgemeinde | Wohnsitzstatus |
|--------------------|---------|---------|--------------|---------------------------------|------------------|----------------|
| `756.1234.5678.97` | Muster  | Anna    | 12.03.1985   | Bahnhofstrasse 12, 3000 Bern    | Bern (351)       | Wohnhaft       |
| `756.2345.6789.15` | Meier   | Peter   | 12.03.1970   | Marktgasse 5, 3600 Thun         | Thun (942)       | Wohnhaft       |
| `756.3456.7891.25` | Meier   | Peter   | 12.03.1970   | Seestrasse 41, 3011 Bern        | Bern (351)       | Wohnhaft       |
| `756.4567.8912.33` | Brunner | Lea     | 12.03.1999   | Kramgasse 8, 3011 Bern          | Bern (351)       | Weggezogen     |

Die AHV-Nummer kann mit oder ohne Punkte eingegeben werden (`7561234567897`).

Ungültige AHV-Nummern zum Testen der Prüfung:

| Eingabe            | Grund                    |
|--------------------|--------------------------|
| `756.1234.5678.90` | falsche Prüfziffer       |
| `755.1234.5678.97` | beginnt nicht mit 756    |
| `756.1234.5678`    | keine 13 Ziffern         |

## Stammdaten

**Berechtigte Stellen und ihre Zwecke**

| Berechtigte Stelle              | Ebene  | Zwecke                                              |
|---------------------------------|--------|-----------------------------------------------------|
| Steueramt Kanton Bern           | Kanton | Steuerveranlagung (StHG), Bezug Quellensteuer (StHG)|
| Zentrale Ausgleichsstelle       | Bund   | Zustellung Versicherungsentscheid (AHVG)            |
| Betreibungsamt Bern-Mittelland  | Kanton | Zustellung Betreibungsurkunde (SchKG)               |

**Gemeinden:** Bern 351, Köniz 355, Biel/Bienne 371, Thun 942 (BE), Zürich 261 (ZH), Basel 2701 (BS),
Lausanne 5586 (VD), Genève 6621 (GE).

## Zugriffsprotokoll (UC-003) – Benutzer `d.weber`

**Protokolleinträge** (Zeitpunkt relativ zum Einspielen):

| # | Zeitpunkt     | Berechtigte Stelle        | Sachbearbeitende | Zweck                             | Identifikationsmerkmale         | Treffer | Gefundene Person          |
|---|---------------|---------------------------|------------------|-----------------------------------|---------------------------------|---------|---------------------------|
| 1 | vor 3 Stunden | Zentrale Ausgleichsstelle | Marco Roth       | Zustellung Versicherungsentscheid | AHV-Nummer 756.4567.8912.33     | 1       | Brunner Lea               |
| 2 | vor 1 Tag     | Steueramt Kanton Bern     | Sandra Keller    | Bezug Quellensteuer               | Meier, Peter, 12.03.1970        | 2       | – (mehrere Treffer)       |
| 3 | vor 2 Tagen   | Steueramt Kanton Bern     | Sandra Keller    | Steuerveranlagung                 | AHV-Nummer 756.1234.5678.97     | 1       | Muster Anna               |
| 4 | vor 45 Tagen  | Zentrale Ausgleichsstelle | Marco Roth       | Zustellung Versicherungsentscheid | Unbekannt, Max, 01.01.1960      | 0       | – (kein Treffer)          |

**Suchen und erwartetes Ergebnis**

| Filter                                                   | Ergebnis                                                    |
|----------------------------------------------------------|-------------------------------------------------------------|
| ohne Filter (heute und die 29 Tage davor)                | 3 Einträge (#1–#3); #4 ist älter                            |
| Zeitraum: Beginn = heute − 60 Tage                       | 4 Einträge                                                  |
| Zeitraum: nur Ende = heute − 30 Tage                     | 1 Eintrag (#4)                                              |
| Berechtigte Stelle: Steueramt Kanton Bern                | 2 Einträge (#2, #3)                                         |
| Berechtigte Stelle: Zentrale Ausgleichsstelle            | 1 Eintrag (#1); mit Zeitraum −60 Tage: 2 (#1, #4)           |
| Berechtigte Stelle: Betreibungsamt Bern-Mittelland       | «Keine Protokolleinträge gefunden»                          |
| AHV-Nummer `756.1234.5678.97`                            | 1 Eintrag (#3, Muster Anna)                                 |
| AHV-Nummer `756.4567.8912.33`                            | 1 Eintrag (#1, Brunner Lea)                                 |
| AHV-Nummer `756.2345.6789.15` (Meier Thun)               | «Keine Protokolleinträge gefunden» – #2 hatte 2 Treffer (BR-003) |
| AHV-Nummer `756.1234.5678.90`                            | Fehler «AHV-Nummer ist ungültig.»                           |
| Ende vor Beginn                                          | Fehler «Das Ende darf nicht vor dem Beginn liegen.»         |

## Adresse abfragen (UC-002) – `s.keller`, `m.roth`

UC-002 ist im Status **Entwurf** und noch nicht umgesetzt. Die Demo-Personen sind auf diese Fälle ausgelegt:

| Suche                                               | Fall                          |
|-----------------------------------------------------|-------------------------------|
| AHV-Nummer `756.1234.5678.97`                       | Hauptablauf: genau ein Treffer (Muster Anna) |
| Muster, Anna, 12.03.1985                            | A1: Suche mit Name, Vorname, Geburtsdatum   |
| `muster`, `ANNA`, 12.03.1985                        | A1: Gross-/Kleinschreibung egal (BR-002)    |
| Meier, Peter, 12.03.1970                            | A4: mehrere Treffer (2)                     |
| AHV-Nummer `756.4567.8912.33`                       | A5: Person ist weggezogen (Brunner Lea)     |
| Unbekannt, Max, 01.01.1960                          | A3: kein Treffer                            |
| AHV-Nummer `756.1234.5678.90`                       | A2: ungültige Identifikationsmerkmale       |

## Adressmutation übernehmen (UC-001) – Schnittstelle

`POST http://localhost:5177/api/adressmutationen` mit HTTP Basic (`register-bern` oder `register-thun`, Passwort
`password`). Die BFS-Gemeindenummer muss die des Einwohnerregisters sein (BR-003). Mutationsarten: `Zuzug`, `Umzug`,
`Wegzug` (Wegzug ohne Wohnadresse).

Umzug von Anna Muster innerhalb Bern:

```
curl -u register-bern:password -H 'Content-Type: application/json' \
  http://localhost:5177/api/adressmutationen -d '{
    "bfsNummer": 351, "mutationsart": "Umzug", "stichtag": "2026-12-01",
    "ahvNummer": "756.1234.5678.97", "name": "Muster", "vorname": "Anna", "geburtsdatum": "1985-03-12",
    "strasse": "Länggassstrasse", "hausnummer": "20", "postleitzahl": 3012, "ort": "Bern" }'
```

Weitere Fälle mit denselben Personen:

| Variante                                                         | Erwartet                                        |
|------------------------------------------------------------------|-------------------------------------------------|
| Zuzug mit neuer, gültiger AHV-Nummer (z. B. `756.9876.5432.17`) | übernommen, Person neu erfasst, wirksam (A2)    |
| Umzug mit AHV-Nummer, die nicht erfasst ist                      | zurückgewiesen: Person unbekannt (A3)           |
| Umzug Anna Muster mit Geburtsdatum 1985-03-13                    | zurückgewiesen: «Geburtsdatum passt nicht zur AHV-Nummer» (A4) |
| Umzug Anna Muster mit Stichtag 2026-09-01 (vor 01.10.2026)       | übernommen, aber nicht wirksam (BR-004)         |
| Umzug Peter Meier `756.2345.6789.15` über `register-bern`        | übernommen, nicht wirksam: Wohnsitzgemeinde ist Thun (BR-004) |
| `bfsNummer` 942 mit Benutzer `register-bern`                     | zurückgewiesen (BR-003)                         |

