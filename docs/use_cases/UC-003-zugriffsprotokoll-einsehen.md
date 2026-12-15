# Use Case: Zugriffsprotokoll einsehen

## Übersicht

**Use-Case-ID:** UC-003  
**Use-Case-Name:** Zugriffsprotokoll einsehen  
**Primärer Akteur:** Datenschutzverantwortliche  
**Ziel:** Die Datenschutzverantwortliche sieht, welche berechtigte Stelle wann und zu welchem Zweck nach einer Person gesucht hat, und kann so die Rechtmässigkeit der Zugriffe prüfen.  
**Auslösendes Ereignis:** Die Datenschutzverantwortliche will Zugriffe prüfen, zum Beispiel für ein Audit oder eine Anfrage der Aufsicht.  
**Status:** Implementiert  

**Anforderungen:** [FR-007, NFR-002, NFR-003](../requirements.md)  
**Schichten:** UI  

## Vorbedingungen

- Ein Benutzer ist im NAD angemeldet.

## Hauptablauf

1. Die Datenschutzverantwortliche öffnet das Zugriffsprotokoll.
2. Das System prüft, ob der angemeldete Benutzer die Rolle Datenschutzverantwortliche hat.
3. Das System zeigt die Protokolleinträge von heute und den 29 Tagen davor, die neuesten zuerst, mit Zeitpunkt, berechtigter Stelle, Sachbearbeitender, Zweck, Identifikationsmerkmalen, Anzahl Treffer und, bei genau einem Treffer, AHV-Nummer, Name und Vorname der gefundenen Person, und deren Anzahl.
4. Die Datenschutzverantwortliche setzt einen oder mehrere Filter: Zeitraum, berechtigte Stelle, AHV-Nummer der gefundenen Person.
5. Das System prüft die Filter.
6. Das System zeigt die Protokolleinträge, die allen gesetzten Filtern entsprechen, und deren Anzahl.

## Alternativabläufe

### A1: Keine Berechtigung

**Auslöser:** Der angemeldete Benutzer hat nicht die Rolle Datenschutzverantwortliche (Schritt 2)  
**Ablauf:**

1. Das System verweigert den Zugriff und zeigt keinen Protokolleintrag.
2. Der Use Case endet.

### A2: Keine Protokolleinträge zu den Filtern

**Auslöser:** Kein Protokolleintrag entspricht den Filtern (Schritt 6)  
**Ablauf:**

1. Das System meldet «Keine Protokolleinträge gefunden».
2. Der Use Case wird bei Schritt 4 fortgesetzt.

### A3: Ungültiger Filter

**Auslöser:** Das Ende des Zeitraums liegt vor dem Beginn, oder die AHV-Nummer ist ungültig (Schritt 5)  
**Ablauf:**

1. Das System meldet beim betroffenen Filter, was ungültig ist, und behält die bisherige Anzeige.
2. Der Use Case wird bei Schritt 4 fortgesetzt.

### A4: Keine Protokolleinträge in den letzten 30 Tagen

**Auslöser:** Heute und in den 29 Tagen davor gibt es keinen Protokolleintrag (Schritt 3)  
**Ablauf:**

1. Das System meldet «Keine Protokolleinträge gefunden».
2. Der Use Case wird bei Schritt 4 fortgesetzt.

## Nachbedingungen

### Erfolgsfall

- Die Datenschutzverantwortliche sieht die Protokolleinträge, die ihren Filtern entsprechen, und deren Anzahl.

### Fehlerfall

_Keine — der Use Case ändert keine Daten._

## Geschäftsregeln

### BR-001: Nur Datenschutzverantwortliche

Nur Datenschutzverantwortliche sehen das Zugriffsprotokoll. Sachbearbeitende und Einwohnerregister haben keinen Zugriff darauf.

### BR-002: Protokoll nur lesen

Das Zugriffsprotokoll kann in diesem Use Case nur gelesen werden. Kein Benutzer kann einen Protokolleintrag ändern oder löschen; die Löschung nach Ablauf der Aufbewahrungsfrist (NFR-003, C-004) ist nicht Teil des NAD-Mini.

### BR-003: Filter nach Person

Der Filter nach AHV-Nummer zeigt die Protokolleinträge, deren gefundene Person diese AHV-Nummer hat. Suchen ohne genau einen Treffer erscheinen bei diesem Filter nicht. Die AHV-Nummer muss gültig sein (UC-001 BR-002).

### BR-004: Zeitraum

Ein Zeitraum umfasst seinen ersten und seinen letzten Tag. Ohne gesetzten Zeitraum gelten heute und die 29 Tage davor. Ist nur der Beginn gesetzt, reicht der Zeitraum bis heute; ist nur das Ende gesetzt, umfasst er alle Tage bis zum Ende.
