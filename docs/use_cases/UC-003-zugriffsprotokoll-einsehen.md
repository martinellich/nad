# Use Case: Zugriffsprotokoll einsehen

## Übersicht

**Use-Case-ID:** UC-003  
**Use-Case-Name:** Zugriffsprotokoll einsehen  
**Primärer Akteur:** Datenschutzverantwortliche  
**Ziel:** Die Datenschutzverantwortliche sieht, welche berechtigte Stelle wann und zu welchem Zweck nach einer Person gesucht hat, und kann so die Rechtmässigkeit der Zugriffe prüfen.  
**Auslösendes Ereignis:** Die Datenschutzverantwortliche will Zugriffe prüfen, zum Beispiel für ein Audit oder eine Anfrage der Aufsicht.  
**Status:** Entwurf  

**Anforderungen:** [FR-007, NFR-002, NFR-003](../requirements.md)  
**Schichten:** UI  

## Vorbedingungen

- Die Datenschutzverantwortliche ist angemeldet.

## Hauptablauf

1. Die Datenschutzverantwortliche öffnet das Zugriffsprotokoll.
2. Das System zeigt die Protokolleinträge der letzten 30 Tage, die neuesten zuerst, mit Zeitpunkt, berechtigter Stelle, Sachbearbeitender, Zweck, Identifikationsmerkmalen, Anzahl Treffer und gefundener Person.
3. Die Datenschutzverantwortliche filtert nach Zeitraum, berechtigter Stelle oder AHV-Nummer der gefundenen Person.
4. Das System zeigt die Protokolleinträge, die allen gesetzten Filtern entsprechen, und deren Anzahl.

## Alternativabläufe

### A1: Keine Protokolleinträge

**Auslöser:** Kein Protokolleintrag entspricht den Filtern (Schritt 4)  
**Ablauf:**

1. Das System meldet «Keine Protokolleinträge gefunden».
2. Der Use Case wird bei Schritt 3 fortgesetzt.

### A2: Ungültiger Zeitraum

**Auslöser:** Das Ende des Zeitraums liegt vor dem Beginn (Schritt 3)  
**Ablauf:**

1. Das System meldet beim Zeitraum, dass das Ende nicht vor dem Beginn liegen darf, und behält die bisherige Anzeige.
2. Der Use Case wird bei Schritt 3 fortgesetzt.

## Nachbedingungen

### Erfolgsfall

- Die Datenschutzverantwortliche sieht die Protokolleinträge, die ihren Filtern entsprechen.

### Fehlerfall

_Keine — der Use Case ändert keine Daten._

## Geschäftsregeln

### BR-001: Nur Datenschutzverantwortliche

Nur Datenschutzverantwortliche sehen das Zugriffsprotokoll. Sachbearbeitende haben keinen Zugriff darauf.

### BR-002: Protokoll nur lesen

Das Zugriffsprotokoll kann nur gelesen werden. Kein Protokolleintrag kann geändert oder gelöscht werden.

### BR-003: Filter nach Person

Der Filter nach AHV-Nummer zeigt die Protokolleinträge, deren gefundene Person diese AHV-Nummer hat. Suchen ohne genau einen Treffer erscheinen bei diesem Filter nicht.
