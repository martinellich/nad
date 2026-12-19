# Use Case: Adresse abfragen

## Übersicht

**Use-Case-ID:** UC-002  
**Use-Case-Name:** Adresse abfragen  
**Primärer Akteur:** Sachbearbeitende  
**Ziel:** Die Sachbearbeitende erhält die aktuelle oder, nach einem Wegzug, die letzte bekannte Wohnadresse und Wohnsitzgemeinde einer Person für einen zulässigen Zweck ihrer berechtigten Stelle.  
**Auslösendes Ereignis:** Die Sachbearbeitende will eine Person für einen Auftrag ihrer berechtigten Stelle erreichen.  
**Status:** Abgeschlossen  

**Anforderungen:** [FR-003, FR-004, FR-005, FR-006, NFR-002, C-001](../requirements.md)  
**Schichten:** UI  
**Mockup:** [Maske «Adresse abfragen»](../mockups/uc-002-adresse-abfragen.md)  

## Vorbedingungen

- Ein Benutzer ist im NAD angemeldet.
- Jeder berechtigten Stelle ist mindestens ein Zweck zugeordnet.

## Hauptablauf

1. Die Sachbearbeitende öffnet die Maske «Adresse abfragen».
2. Das System prüft, ob der angemeldete Benutzer die Rolle Sachbearbeitende hat.
3. Das System zeigt die zulässigen Zwecke ihrer berechtigten Stelle zur Auswahl.
4. Die Sachbearbeitende wählt den Zweck, wählt die Suche mit AHV-Nummer und gibt die AHV-Nummer der Person ein.
5. Die Sachbearbeitende startet die Abfrage.
6. Das System prüft den Zweck und die Identifikationsmerkmale.
7. Das System sucht die Personen, die zu den Identifikationsmerkmalen passen, und findet genau einen Treffer.
8. Das System schreibt einen Protokolleintrag.
9. Das System zeigt Name, Vorname, Geburtsdatum, Wohnadresse, Wohnsitzgemeinde und Stichtag der Person.

## Alternativabläufe

### A1: Keine Berechtigung

**Auslöser:** Der angemeldete Benutzer hat nicht die Rolle Sachbearbeitende (Schritt 2)  
**Ablauf:**

1. Das System verweigert den Zugriff, zeigt keine Daten einer Person und schreibt keinen Protokolleintrag.
2. Der Use Case endet.

### A2: Suche mit Name, Vorname und Geburtsdatum

**Auslöser:** Die Sachbearbeitende kennt die AHV-Nummer nicht (Schritt 4)  
**Ablauf:**

1. Die Sachbearbeitende wählt den Zweck, wählt die Suche mit Name, Vorname und Geburtsdatum und gibt diese drei Angaben ein.
2. Der Use Case wird bei Schritt 5 fortgesetzt.

### A3: Ungültige Eingabe

**Auslöser:** Kein Zweck ist gewählt, die Identifikationsmerkmale sind unvollständig oder die AHV-Nummer ist ungültig (Schritt 6)  
**Ablauf:**

1. Das System zeigt bei jedem betroffenen Feld, was fehlt oder ungültig ist, und schreibt keinen Protokolleintrag.
2. Der Use Case wird bei Schritt 4 fortgesetzt.

### A4: Kein Treffer

**Auslöser:** Keine Person passt zu den Identifikationsmerkmalen (Schritt 7)  
**Ablauf:**

1. Das System schreibt einen Protokolleintrag mit null Treffern.
2. Das System meldet «Keine Person gefunden».
3. Der Use Case endet.

### A5: Mehrere Treffer

**Auslöser:** Mehr als eine Person passt zu Name, Vorname und Geburtsdatum (Schritt 7)  
**Ablauf:**

1. Das System schreibt einen Protokolleintrag mit der Anzahl Treffer.
2. Das System meldet die Anzahl Treffer und verlangt die AHV-Nummer, ohne Daten einer Person zu zeigen.
3. Der Use Case wird bei Schritt 4 fortgesetzt.

### A6: Person ist weggezogen

**Auslöser:** Der Wohnsitzstatus der gefundenen Person ist «Weggezogen» (Schritt 9)  
**Ablauf:**

1. Das System zeigt die Daten der Person mit dem Hinweis «Weggezogen am <Stichtag>, neue Wohnsitzgemeinde unbekannt»; Wohnadresse und Wohnsitzgemeinde sind als letzte bekannte Werte gekennzeichnet.
2. Der Use Case endet.

## Nachbedingungen

### Erfolgsfall

- Die Sachbearbeitende sieht die Wohnadresse und die Wohnsitzgemeinde genau einer Person; nach einem Wegzug sind sie als letzte bekannte Werte gekennzeichnet.
- Ein Protokolleintrag mit Zeitpunkt, Sachbearbeitender, berechtigter Stelle, Zweck, Identifikationsmerkmalen, Anzahl Treffer und gefundener Person ist gespeichert.

### Fehlerfall

- Jede durchgeführte Abfrage ist protokolliert, auch ohne Treffer oder mit mehreren Treffern.
- Ohne genau einen Treffer sieht der Benutzer keine Daten einer Person.

## Geschäftsregeln

### BR-001: Zweckbindung

Eine Sachbearbeitende kann nur die Zwecke wählen, die ihrer berechtigten Stelle zugeordnet sind. Ohne Zweck findet keine Abfrage statt.

### BR-002: Identifikationsmerkmale

Die Sachbearbeitende wählt eine von zwei Suchen: mit der AHV-Nummer, oder mit Name, Vorname und Geburtsdatum zusammen. Es zählen nur die Angaben der gewählten Suche; nur sie werden gesucht und protokolliert. Die AHV-Nummer muss gültig sein (UC-001 BR-002). Name und Vorname werden ohne Unterschied von Gross- und Kleinschreibung verglichen.

### BR-003: Daten nur bei genau einem Treffer

Das System zeigt die Daten einer Person nur, wenn genau eine Person zu den Identifikationsmerkmalen passt. Bei mehreren Treffern zeigt es nur deren Anzahl.

### BR-004: Jede Abfrage wird protokolliert

Jede durchgeführte Abfrage erzeugt genau einen Protokolleintrag mit Zeitpunkt, Sachbearbeitender, berechtigter Stelle, Zweck, Identifikationsmerkmalen und Anzahl Treffer; bei genau einem Treffer zusätzlich mit der gefundenen Person. Die AHV-Nummer wird im Format 756.XXXX.XXXX.XX protokolliert (UC-001 BR-002), Name, Vorname und Geburtsdatum so, wie sie eingegeben wurden. Eine zurückgewiesene Eingabe (A3) und ein verweigerter Zugriff (A1) sind keine Abfrage.

### BR-005: Nur Sachbearbeitende

Nur Sachbearbeitende einer berechtigten Stelle fragen Adressen ab. Datenschutzverantwortliche und Einwohnerregister haben keinen Zugriff darauf.
