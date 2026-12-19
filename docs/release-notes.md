# Release Notes

## 0.1.0 — 2026-12-19

Erstes Release.

### Neu

- **Adressmutation übernehmen** — Ein Einwohnerregister liefert Zuzug, Umzug und Wegzug seiner Gemeinde an den NAD. Es erhält eine Bestätigung, ob die Adressmutation wirksam ist, oder bei einer Zurückweisung jeden Grund einzeln. (UC-001)
- **Adresse abfragen** — Als Sachbearbeitende fragen Sie für einen zulässigen Zweck Ihrer berechtigten Stelle eine Person mit der AHV-Nummer oder mit Name, Vorname und Geburtsdatum ab. Sie sehen Wohnadresse und Wohnsitzgemeinde, wenn genau eine Person passt, nach einem Wegzug als letzte bekannte Werte. Jede Abfrage wird protokolliert. (UC-002)
- **Zugriffsprotokoll einsehen** — Als Datenschutzverantwortliche sehen Sie die Protokolleinträge der letzten 30 Tage und filtern sie nach Zeitraum, berechtigter Stelle und AHV-Nummer der gefundenen Person. (UC-003)

### Gelieferte Anforderungen

| ID      | Anforderung                                                                                                                                              |
|---------|----------------------------------------------------------------------------------------------------------------------------------------------------------|
| FR-001  | Als Einwohnerregister will ich eine Adressmutation (Zuzug, Umzug, Wegzug) an den NAD liefern, damit die Adresse der Person im NAD aktuell ist.          |
| FR-002  | Als Einwohnerregister will ich zu einer fehlerhaften Adressmutation eine Rückmeldung mit dem Grund erhalten, damit ich die Daten im Register korrigieren kann. |
| FR-003  | Als Sachbearbeitende einer berechtigten Stelle will ich eine Person anhand von Identifikationsmerkmalen suchen, damit ich sie eindeutig finde.          |
| FR-004  | Als Sachbearbeitende einer berechtigten Stelle will ich die aktuelle Adresse und die Wohnsitzgemeinde der gefundenen Person sehen, damit ich sie erreichen und die Zuständigkeit klären kann. |
| FR-005  | Als Sachbearbeitende einer berechtigten Stelle will ich bei jeder Abfrage den gesetzlichen Zweck angeben, damit der Zugriff auf den Auftrag meiner Stelle beschränkt bleibt. |
| FR-006  | Als Datenschutzverantwortliche will ich, dass jede Abfrage mit Stelle, Sachbearbeitenden, Zweck und Zeitpunkt protokolliert wird, damit jeder Zugriff nachvollziehbar ist. |
| FR-007  | Als Datenschutzverantwortliche will ich das Zugriffsprotokoll nach Person, berechtigter Stelle und Zeitraum filtern, damit ich Zugriffe prüfen kann.    |
| NFR-002 | 100 % der Masken und Schnittstellen verlangen eine Anmeldung; jede Sachbearbeitende gehört genau einer berechtigten Stelle an.                          |
| NFR-003 | Keine Funktion und keine Schnittstelle kann einen Protokolleintrag ändern oder löschen, ausser der Löschung nach Ablauf der Aufbewahrungsfrist.        |
| C-001   | Nur berechtigte Stellen erhalten Daten, und nur zur Erfüllung ihres gesetzlichen Auftrags; keine Nutzung für privatwirtschaftliche Zwecke.             |
| C-005   | Die Einwohnerregister bleiben die führenden Systeme; der NAD erhebt keine Daten direkt bei Personen.                                                   |
| C-006   | Der NAD führt keine Adressen juristischer Personen.                                                                                                     |
