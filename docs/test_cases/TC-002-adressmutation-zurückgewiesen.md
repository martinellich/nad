# Test Case: Adressmutation zurückgewiesen

## Übersicht

**ID:** TC-002  
**Ziel:** Ein Einwohnerregister liefert eine Adressmutation für eine fremde Gemeinde, und das System weist sie zurück, ohne eine Person zu erfassen.  
**Priorität:** High  
**Status:** Draft  
**Process:** [BP-001 Von der Adressmutation bis zur Prüfung des Zugriffs](../processes/BP-001-von-der-adressmutation-bis-zur-prüfung-des-zugriffs.bpmn) — Adressmutation geliefert → UC-001 Adressmutation übernehmen → Adressmutation übernommen? nein → Adressmutation zurückgewiesen

## Rollen

- Einwohnerregister (liefert die Adressmutation, Benutzer `register-bern`, Gemeinde Bern 351)

## Vorbedingungen

- Die Stammdaten der Migration `Initial` sind vorhanden: Gemeinden Bern (351) und Thun (942), der Benutzer `register-bern`.
- Keine Person mit der AHV-Nummer 756.5556.6677.78 ist erfasst (synthetische Nummer, C-007).

## Ablauf

| Step | Name                    | Description                                                                                          | Test Data                                                                                                     | Use Case                                                   |
|------|-------------------------|------------------------------------------------------------------------------------------------------|---------------------------------------------------------------------------------------------------------------|------------------------------------------------------------|
| 1    | Zuzug für Thun liefern  | Das Einwohnerregister Bern liefert einen Zuzug mit der BFS-Gemeindenummer von Thun.                  | BFS 942, Zuzug, Stichtag 01.12.2026, AHV 756.5556.6677.78, Testfall, Lena, 14.07.1990, Marktgasse 5, 3600 Thun | [UC-001](../use_cases/UC-001-adressmutation-übernehmen.md) |
| 2    | Zurückweisung prüfen    | Das System weist die Adressmutation zurück und nennt die Gemeinde als Grund.                         | -                                                                                                             | -                                                          |

## Validierung

1. **Keine Person erfasst**: Eine Abfrage mit der AHV-Nummer 756.5556.6677.78 findet keine Person.

## Nachbedingungen

- Keine. Die zurückgewiesene Adressmutation wird nicht gespeichert.
