# Test Case: Zugriff nachvollzogen

## Übersicht

**ID:** TC-001  
**Ziel:** Ein Einwohnerregister liefert einen Zuzug, eine Sachbearbeitende fragt die neue Adresse ab, und die Datenschutzverantwortliche findet genau diese Abfrage im Zugriffsprotokoll.  
**Priorität:** Critical  
**Status:** Draft  
**Process:** [BP-001 Von der Adressmutation bis zur Prüfung des Zugriffs](../processes/BP-001-von-der-adressmutation-bis-zur-prüfung-des-zugriffs.bpmn) — Adressmutation geliefert → UC-001 Adressmutation übernehmen → Adressmutation übernommen? ja → Adresse benötigt → UC-002 Adresse abfragen → Prüfung des Zugriffs verlangt → UC-003 Zugriffsprotokoll einsehen → Zugriff nachvollzogen

## Rollen

- Einwohnerregister (liefert den Zuzug, Benutzer `register-bern`, Gemeinde Bern 351)
- Sachbearbeitende (fragt die Adresse ab, Benutzer `s.keller`, Steueramt Kanton Bern)
- Datenschutzverantwortliche (prüft den Zugriff, Benutzer `d.weber`)

## Vorbedingungen

- Die Stammdaten der Migration `Initial` sind vorhanden: Gemeinde Bern (351), berechtigte Stelle «Steueramt Kanton Bern» mit dem Zweck «Steuerveranlagung», die Benutzer `register-bern`, `s.keller` und `d.weber`.
- Keine Person mit der AHV-Nummer 756.5556.6677.78 ist erfasst (synthetische Nummer, C-007).
- Das Demo-Passwort ist in der Konfiguration `Demo:Passwort` gesetzt.

## Ablauf

| Step | Name                      | Description                                                                                                   | Test Data                                                                                                                            | Use Case                                                        |
|------|---------------------------|---------------------------------------------------------------------------------------------------------------|--------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------|
| 1    | Zuzug liefern             | Das Einwohnerregister Bern liefert einen Zuzug einer noch nicht erfassten Person.                             | BFS 351, Zuzug, Stichtag 01.12.2026, AHV 756.5556.6677.78, Testfall, Lena, 14.07.1990, Bahnhofstrasse 12, 3011 Bern                  | [UC-001](../use_cases/UC-001-adressmutation-übernehmen.md)      |
| 2    | Übernahme prüfen          | Das System bestätigt den Empfang und meldet die Adressmutation als wirksam.                                   | -                                                                                                                                    | -                                                               |
| 3    | Adresse abfragen          | Die Sachbearbeitende fragt die Person mit dem Zweck «Steuerveranlagung» und der AHV-Nummer aus Schritt 1 ab.  | Zweck Steuerveranlagung, AHV 756.5556.6677.78                                                                                        | [UC-002](../use_cases/UC-002-adresse-abfragen.md)               |
| 4    | Adresse prüfen            | Das System zeigt die Wohnadresse aus Schritt 1 und die Wohnsitzgemeinde Bern.                                 | -                                                                                                                                    | -                                                               |
| 5    | Zugriffsprotokoll filtern | Die Datenschutzverantwortliche öffnet das Zugriffsprotokoll und filtert nach der AHV-Nummer aus Schritt 1.    | AHV 756.5556.6677.78                                                                                                                 | [UC-003](../use_cases/UC-003-zugriffsprotokoll-einsehen.md)     |
| 6    | Abfrage im Protokoll prüfen | Das System zeigt genau einen Protokolleintrag: die Abfrage aus Schritt 3.                                   | -                                                                                                                                    | -                                                               |

## Validierung

1. **Genau ein Protokolleintrag**: Das Zugriffsprotokoll zeigt zur AHV-Nummer 756.5556.6677.78 die Anzahl 1.
2. **Abfrage nachvollziehbar**: Der Eintrag nennt das Steueramt Kanton Bern, Sandra Keller, den Zweck Steuerveranlagung, einen Treffer und die gefundene Person Testfall Lena.

## Nachbedingungen

- Die Person Testfall Lena (AHV 756.5556.6677.78, Bahnhofstrasse 12, 3011 Bern, Wohnsitzgemeinde 351, Wohnhaft) ist erfasst.
- Eine Adressmutation (Zuzug, Stichtag 01.12.2026) zu dieser Person ist gespeichert.
- Ein Protokolleintrag der Abfrage aus Schritt 3 ist gespeichert. Protokolleinträge können nicht gelöscht werden (NFR-003): der Test braucht eine eigene Datenbank, die er nach dem Lauf als Ganzes verwirft.
