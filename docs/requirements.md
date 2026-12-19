# Anforderungskatalog: Nationaler Adressdienst (NAD), Demo «NAD-Mini»

**Quelle:** docs/vision.md
**Stand:** 15.12.2026

Der Katalog beschreibt bewusst einen schlanken ersten Umfang: Adressmutationen aus den Einwohnerregistern übernehmen,
Adresse und Wohnsitz einer Person durch eine berechtigte Stelle abfragen und das Zugriffsprotokoll einsehen. Weitere
Funktionen der Vision sind als zurückgestellt erfasst.

## Funktionale Anforderungen

| ID     | Title                              | User Story                                                                                                                                                               | Priority | Status          |
|--------|------------------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------|----------|-----------------|
| FR-001 | Adressmutation übernehmen          | Als Einwohnerregister will ich eine Adressmutation (Zuzug, Umzug, Wegzug) an den NAD liefern, damit die Adresse der Person im NAD aktuell ist.                        | High     | Verifiziert             |
| FR-002 | Fehlerhafte Mutation zurückmelden  | Als Einwohnerregister will ich zu einer fehlerhaften Adressmutation eine Rückmeldung mit dem Grund erhalten, damit ich die Daten im Register korrigieren kann.          | High     | Verifiziert             |
| FR-003 | Person suchen                      | Als Sachbearbeitende einer berechtigten Stelle will ich eine Person anhand von Identifikationsmerkmalen suchen, damit ich sie eindeutig finde.                         | High     | Verifiziert     |
| FR-004 | Adresse und Wohnsitz anzeigen      | Als Sachbearbeitende einer berechtigten Stelle will ich die aktuelle Adresse und die Wohnsitzgemeinde der gefundenen Person sehen, damit ich sie erreichen und die Zuständigkeit klären kann. | High     | Verifiziert     |
| FR-005 | Zweck angeben                      | Als Sachbearbeitende einer berechtigten Stelle will ich bei jeder Abfrage den gesetzlichen Zweck angeben, damit der Zugriff auf den Auftrag meiner Stelle beschränkt bleibt. | High     | Verifiziert     |
| FR-006 | Abfrage protokollieren             | Als Datenschutzverantwortliche will ich, dass jede Abfrage mit Stelle, Sachbearbeitenden, Zweck und Zeitpunkt protokolliert wird, damit jeder Zugriff nachvollziehbar ist. | High     | Verifiziert     |
| FR-007 | Zugriffsprotokoll einsehen         | Als Datenschutzverantwortliche will ich das Zugriffsprotokoll nach Person, berechtigter Stelle und Zeitraum filtern, damit ich Zugriffe prüfen kann.                    | High     | Verifiziert             |
| FR-008 | Berechtigte Stelle verwalten       | Als Administratorin des NAD will ich berechtigte Stellen mit ihren zulässigen Zwecken erfassen und ändern, damit nur berechtigte Stellen Daten abfragen.               | Medium   | Zurückgestellt  |
| FR-009 | Massenabfrage                      | Als Sachbearbeitende einer berechtigten Stelle will ich viele Personen in einer Abfrage suchen, damit ich grosse Versände vorbereiten kann.                             | Low      | Zurückgestellt  |
| FR-010 | Abfrage über Schnittstelle         | Als Fachanwendung einer berechtigten Stelle will ich Adressen über eine Schnittstelle abfragen, damit die Abfrage ohne manuelle Erfassung erfolgt.                     | Medium   | Zurückgestellt  |
| FR-011 | Adressqualität prüfen              | Als Datenschutzverantwortliche will ich Adressen mit weiteren Datenquellen abgleichen lassen, damit die gelieferten Adressen von geprüfter Qualität sind.              | Medium   | Zurückgestellt  |
| FR-012 | Daten nach Ablauf der Frist löschen | Als Datenschutzverantwortliche will ich, dass Adressen und Protokolleinträge nach Ablauf der Aufbewahrungsfrist gelöscht werden, damit keine Daten länger als erlaubt bestehen. | High     | Zurückgestellt  |
| FR-013 | Auskunft an betroffene Person      | Als Person will ich Auskunft erhalten, welche berechtigten Stellen meine Adresse abgefragt haben, damit ich die Bearbeitung meiner Daten prüfen kann.                 | Medium   | Zurückgestellt  |

## Nicht-funktionale Anforderungen

| ID      | Title                      | Requirement                                                                                                    | Category      | Priority | Status          |
|---------|----------------------------|----------------------------------------------------------------------------------------------------------------|---------------|----------|-----------------|
| NFR-001 | Antwortzeit Abfrage        | 95 % der Abfragen zeigen das Ergebnis innerhalb von 1 Sekunde an.                                              | Performance   | High     | Offen           |
| NFR-002 | Anmeldung                  | 100 % der Masken und Schnittstellen verlangen eine Anmeldung; jede Sachbearbeitende gehört genau einer berechtigten Stelle an. | Security      | High     | Verifiziert         |
| NFR-003 | Unveränderbares Protokoll  | Keine Funktion und keine Schnittstelle kann einen Protokolleintrag ändern oder löschen, ausser der Löschung nach Ablauf der Aufbewahrungsfrist. | Security      | High     | Verifiziert             |
| NFR-004 | Verschlüsselung            | Alle Verbindungen zu Masken und Schnittstellen verwenden TLS 1.3.                                              | Security      | High     | Offen           |
| NFR-005 | Barrierefreiheit           | Alle Masken erfüllen WCAG 2.1 Stufe AA.                                                                        | Usability     | High     | Offen           |
| NFR-006 | Verfügbarkeit              | Der Dienst ist Montag bis Freitag von 7 bis 18 Uhr zu 99,5 % pro Monat verfügbar.                              | Availability  | Medium   | Offen           |
| NFR-007 | Mehrsprachigkeit           | Alle Masken und Meldungen sind auf Deutsch, Französisch und Italienisch verfügbar.                            | Usability     | Medium   | Zurückgestellt  |

## Randbedingungen

| ID    | Title                          | Constraint                                                                                                         | Category    | Source                      | Priority | Status |
|-------|--------------------------------|--------------------------------------------------------------------------------------------------------------------|-------------|-----------------------------|----------|--------|
| C-001 | Zweckbindung                   | Nur berechtigte Stellen erhalten Daten, und nur zur Erfüllung ihres gesetzlichen Auftrags; keine Nutzung für privatwirtschaftliche Zwecke. | Regulatory  | ADG, Geschäft 23.039        | High     | Verifiziert |
| C-002 | Datenschutz                    | Die Bearbeitung der Personendaten erfüllt das Datenschutzgesetz des Bundes.                                       | Regulatory  | DSG, SR 235.1               | High     | Offen  |
| C-003 | Informationssicherheit         | Der Dienst erfüllt das Informationssicherheitsgesetz des Bundes.                                                  | Regulatory  | ISG, SR 128                 | High     | Offen  |
| C-004 | Befristete Aufbewahrung        | Adressen und Protokolleinträge werden nur befristet aufbewahrt.                                                   | Regulatory  | ADG, Geschäft 23.039        | High     | Offen  |
| C-005 | Einwohnerregister führend      | Die Einwohnerregister bleiben die führenden Systeme; der NAD erhebt keine Daten direkt bei Personen.              | Business    |                             | High     | Verifiziert    |
| C-006 | Nur natürliche Personen        | Der NAD führt keine Adressen juristischer Personen.                                                               | Business    |                             | High     | Verifiziert    |
| C-007 | Keine Produktivdaten           | Entwicklung und Test verwenden ausschliesslich synthetische Personendaten.                                       | Operational |                             | High     | Offen  |
| C-008 | Entwicklungsplattform          | Quellcode, Spezifikation und Pipeline liegen auf Azure DevOps Server (on-prem) des BFS.                           | Technical   |                             | High     | Offen  |
