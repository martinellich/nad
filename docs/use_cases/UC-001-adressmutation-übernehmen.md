# Use Case: Adressmutation übernehmen

## Übersicht

**Use-Case-ID:** UC-001  
**Use-Case-Name:** Adressmutation übernehmen  
**Primärer Akteur:** Einwohnerregister  
**Ziel:** Der NAD übernimmt die Adressmutation einer Person, damit berechtigte Stellen ihre aktuelle Wohnadresse und Wohnsitzgemeinde erhalten.  
**Auslösendes Ereignis:** Ein Einwohnerregister liefert eine Adressmutation (Zuzug, Umzug oder Wegzug).  
**Status:** Entwurf  

**Anforderungen:** [FR-001, FR-002, C-005, C-006](../requirements.md)  
**Schichten:** API  

## Vorbedingungen

- Die Gemeinde des Einwohnerregisters ist im NAD mit ihrer BFS-Gemeindenummer erfasst.

## Hauptablauf

1. Das Einwohnerregister liefert eine Adressmutation mit BFS-Gemeindenummer, Mutationsart, Stichtag, AHV-Nummer, Name, Vorname, Geburtsdatum und, bei Zuzug und Umzug, der neuen Wohnadresse.
2. Das System prüft, ob die Adressmutation vollständig ist und die AHV-Nummer gültig ist.
3. Das System sucht die Person mit der AHV-Nummer.
4. Das System übernimmt Wohnadresse, Wohnsitzgemeinde und Stichtag in die Daten der Person und setzt den Wohnsitzstatus auf «Wohnhaft».
5. Das System speichert die Adressmutation mit dem Zeitpunkt der Übernahme.
6. Das System bestätigt dem Einwohnerregister die Übernahme.

## Alternativabläufe

### A1: Unvollständige oder ungültige Adressmutation

**Auslöser:** Eine Pflichtangabe fehlt, die AHV-Nummer ist ungültig oder die Gemeinde ist nicht erfasst (Schritt 2)  
**Ablauf:**

1. Das System weist die Adressmutation zurück und meldet dem Einwohnerregister jeden Grund einzeln.
2. Der Use Case endet.

### A2: Person ist im NAD noch nicht erfasst

**Auslöser:** Zur AHV-Nummer ist keine Person erfasst und die Mutationsart ist Zuzug (Schritt 3)  
**Ablauf:**

1. Das System erfasst die Person mit AHV-Nummer, Name, Vorname und Geburtsdatum.
2. Der Use Case wird bei Schritt 4 fortgesetzt.

### A3: Unbekannte Person bei Umzug oder Wegzug

**Auslöser:** Zur AHV-Nummer ist keine Person erfasst und die Mutationsart ist Umzug oder Wegzug (Schritt 3)  
**Ablauf:**

1. Das System weist die Adressmutation mit dem Grund «Person unbekannt» zurück.
2. Der Use Case endet.

### A4: Wegzug

**Auslöser:** Die Mutationsart ist Wegzug (Schritt 4)  
**Ablauf:**

1. Das System setzt den Wohnsitzstatus der Person auf «Weggezogen» und übernimmt den Stichtag; Wohnadresse und Wohnsitzgemeinde bleiben als letzte bekannte Werte erhalten.
2. Der Use Case wird bei Schritt 5 fortgesetzt.

### A5: Ältere Adressmutation

**Auslöser:** Der Stichtag liegt vor dem Stichtag der letzten übernommenen Adressmutation der Person (Schritt 4)  
**Ablauf:**

1. Das System speichert die Adressmutation, ändert die Daten der Person aber nicht.
2. Der Use Case wird bei Schritt 6 fortgesetzt.

### A6: Umzug aus einer anderen Gemeinde

**Auslöser:** Die Mutationsart ist Umzug und die liefernde Gemeinde ist nicht die Wohnsitzgemeinde der Person (Schritt 4)  
**Ablauf:**

1. Das System weist die Adressmutation mit dem Grund «Umzug nur innerhalb der Wohnsitzgemeinde» zurück.
2. Der Use Case endet.

## Nachbedingungen

### Erfolgsfall

- Die Adressmutation ist mit dem Zeitpunkt der Übernahme gespeichert.
- Die Person hat die Wohnadresse, die Wohnsitzgemeinde und den Stichtag der neuesten Adressmutation.

### Fehlerfall

- Die Daten der Person sind unverändert.
- Eine zurückgewiesene Adressmutation ist nicht gespeichert.

## Geschäftsregeln

### BR-001: Pflichtangaben

BFS-Gemeindenummer, Mutationsart, Stichtag, AHV-Nummer, Name, Vorname und Geburtsdatum sind immer Pflicht. Bei Zuzug und Umzug sind zusätzlich Strasse, Postleitzahl und Ort Pflicht; die Hausnummer ist freiwillig. Die Postleitzahl ist vierstellig (1000 bis 9999).

### BR-002: Gültige AHV-Nummer

Die AHV-Nummer hat 13 Ziffern, beginnt mit 756 und hat eine gültige Prüfziffer nach EAN-13. Sie wird im Format 756.XXXX.XXXX.XX geführt.

### BR-003: Neueste Adressmutation gilt

Die Daten der Person entsprechen immer der Adressmutation mit dem spätesten Stichtag. Eine Adressmutation mit einem früheren Stichtag wird gespeichert, ändert die Person aber nicht. Bei gleichem Stichtag gilt die zuletzt übernommene.

### BR-004: Umzug innerhalb der Gemeinde

Ein Umzug ändert nur die Wohnadresse innerhalb der Wohnsitzgemeinde. Wechselt eine Person die Gemeinde, liefert die neue Gemeinde einen Zuzug und die bisherige einen Wegzug.

### BR-005: Zuzug in eine neue Gemeinde

Ein Zuzug setzt die liefernde Gemeinde als Wohnsitzgemeinde, auch wenn die Person bisher in einer anderen Gemeinde wohnhaft war.
