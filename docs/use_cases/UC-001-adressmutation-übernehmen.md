# Use Case: Adressmutation übernehmen

## Übersicht

**Use-Case-ID:** UC-001  
**Use-Case-Name:** Adressmutation übernehmen  
**Primärer Akteur:** Einwohnerregister  
**Ziel:** Der NAD übernimmt die Adressmutation einer Person, damit berechtigte Stellen ihre aktuelle Wohnadresse und Wohnsitzgemeinde erhalten.  
**Auslösendes Ereignis:** Ein Einwohnerregister liefert eine Adressmutation (Zuzug, Umzug oder Wegzug).  
**Status:** Implementiert  

**Anforderungen:** [FR-001, FR-002, NFR-002, C-005, C-006](../requirements.md)  
**Schichten:** API  

## Vorbedingungen

- Das Einwohnerregister ist angemeldet und genau einer im NAD erfassten Gemeinde zugeordnet.

## Hauptablauf

1. Das Einwohnerregister liefert eine Adressmutation mit BFS-Gemeindenummer, Mutationsart, Stichtag, AHV-Nummer, Name, Vorname, Geburtsdatum und, bei Zuzug und Umzug, der neuen Wohnadresse.
2. Das System prüft die Adressmutation nach BR-001, BR-002, BR-003 und BR-005.
3. Das System sucht die Person mit der AHV-Nummer und prüft, ob ihr Geburtsdatum mit dem gelieferten übereinstimmt.
4. Das System prüft, ob die Adressmutation wirksam ist (BR-004).
5. Das System übernimmt Name, Vorname, Wohnadresse, Wohnsitzgemeinde und Stichtag in die Daten der Person und setzt den Wohnsitzstatus auf «Wohnhaft».
6. Das System speichert die Adressmutation mit dem Zeitpunkt der Übernahme.
7. Das System bestätigt dem Einwohnerregister den Empfang und meldet, ob die Adressmutation wirksam ist.

## Alternativabläufe

### A1: Unvollständige oder ungültige Adressmutation

**Auslöser:** Die Adressmutation verletzt BR-001, BR-002, BR-003 oder BR-005 (Schritt 2)  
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

### A4: Geburtsdatum passt nicht zur AHV-Nummer

**Auslöser:** Die Person ist erfasst, aber ihr Geburtsdatum weicht vom gelieferten ab (Schritt 3)  
**Ablauf:**

1. Das System weist die Adressmutation mit dem Grund «Geburtsdatum passt nicht zur AHV-Nummer» zurück.
2. Der Use Case endet.

### A5: Adressmutation ist nicht wirksam

**Auslöser:** Die Adressmutation ist nach BR-004 nicht wirksam (Schritt 4)  
**Ablauf:**

1. Das System lässt die Daten der Person unverändert.
2. Der Use Case wird bei Schritt 6 fortgesetzt.

### A6: Wegzug

**Auslöser:** Die Adressmutation ist wirksam und die Mutationsart ist Wegzug (Schritt 5)  
**Ablauf:**

1. Das System setzt den Wohnsitzstatus der Person auf «Weggezogen» und übernimmt Name, Vorname und Stichtag; Wohnadresse und Wohnsitzgemeinde bleiben als letzte bekannte Werte erhalten.
2. Der Use Case wird bei Schritt 6 fortgesetzt.

## Nachbedingungen

### Erfolgsfall

- Die Adressmutation ist mit dem Zeitpunkt der Übernahme gespeichert.
- Nach einem wirksamen Zuzug oder Umzug hat die Person die Wohnadresse, die Wohnsitzgemeinde und den Stichtag dieser Adressmutation und den Wohnsitzstatus «Wohnhaft».
- Nach einem wirksamen Wegzug hat die Person den Wohnsitzstatus «Weggezogen» mit dem Stichtag des Wegzugs und ihrer letzten bekannten Wohnadresse und Wohnsitzgemeinde.
- Eine nicht wirksame Adressmutation hat die Daten der Person nicht verändert.

### Fehlerfall

- Die Daten der Person sind unverändert.
- Eine zurückgewiesene Adressmutation ist nicht gespeichert.

## Geschäftsregeln

### BR-001: Pflichtangaben

BFS-Gemeindenummer, Mutationsart, Stichtag, AHV-Nummer, Name, Vorname und Geburtsdatum sind immer Pflicht. Bei Zuzug und Umzug sind zusätzlich Strasse, Postleitzahl und Ort Pflicht; die Hausnummer ist freiwillig. Die Postleitzahl ist vierstellig (1000 bis 9999). Ein Wegzug enthält keine Wohnadresse; ein Wegzug mit Wohnadresse wird zurückgewiesen.

### BR-002: Gültige AHV-Nummer

Die AHV-Nummer hat 13 Ziffern, beginnt mit 756 und hat eine gültige Prüfziffer nach EAN-13. Sie wird mit oder ohne Punkte angenommen und im Format 756.XXXX.XXXX.XX gespeichert und angezeigt.

### BR-003: Gemeinde des Einwohnerregisters

Die BFS-Gemeindenummer der Adressmutation ist die Gemeinde, der das liefernde Einwohnerregister zugeordnet ist. Eine Adressmutation für eine andere Gemeinde wird zurückgewiesen.

### BR-004: Wirksamkeit

Eine Adressmutation ist wirksam, wenn ihr Stichtag nicht vor dem Stichtag der letzten wirksamen Adressmutation der Person liegt; bei gleichem Stichtag gilt die zuletzt empfangene. Diese Bedingung gilt für jede Mutationsart. Ein Umzug oder Wegzug ist zusätzlich nur wirksam, wenn die Person den Wohnsitzstatus «Wohnhaft» hat und die liefernde Gemeinde ihre Wohnsitzgemeinde ist. Ein Zuzug ist aus jeder Gemeinde wirksam, auch für eine weggezogene Person, und setzt die liefernde Gemeinde als Wohnsitzgemeinde. Die erste Adressmutation einer neu erfassten Person ist immer wirksam. Eine nicht wirksame Adressmutation wird gespeichert, ändert die Person aber nicht.

### BR-005: Stichtag nicht in der Zukunft

Der Stichtag liegt nicht nach dem Tag des Empfangs. Eine Adressmutation mit einem späteren Stichtag wird zurückgewiesen.

### BR-006: Einwohnerregister ist führend

Name und Vorname einer wirksamen Adressmutation ersetzen die bisherigen Werte der Person. Das Geburtsdatum einer erfassten Person ändert sich nicht; eine Adressmutation mit einem anderen Geburtsdatum wird zurückgewiesen.
