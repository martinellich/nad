# Entity Model: Nationaler Adressdienst (NAD), Demo «NAD-Mini»

## Entity Relationship Diagram

```mermaid
erDiagram
    GEMEINDE ||--o{ PERSON : "ist Wohnsitzgemeinde von"
    PERSON ||--o{ ADRESSMUTATION : "erhält"
    GEMEINDE ||--o{ ADRESSMUTATION : "liefert"
    BERECHTIGTE_STELLE ||--o{ STELLE_ZWECK : "darf abfragen für"
    ZWECK ||--o{ STELLE_ZWECK : "ist zulässig für"
    BERECHTIGTE_STELLE |o--o{ BENUTZER : "beschäftigt"
    GEMEINDE |o--o{ BENUTZER : "betreibt Einwohnerregister"
    BENUTZER ||--o{ PROTOKOLLEINTRAG : "löst aus"
    BERECHTIGTE_STELLE ||--o{ PROTOKOLLEINTRAG : "ist verantwortlich für"
    ZWECK ||--o{ PROTOKOLLEINTRAG : "begründet"
    PERSON |o--o{ PROTOKOLLEINTRAG : "ist betroffen von"
```

### GEMEINDE

Politische Gemeinde der Schweiz, deren Einwohnerregister Adressmutationen liefert.

| Attribute  | Description                             | Data Type | Length/Precision | Validation Rules                 |
|------------|-----------------------------------------|-----------|------------------|----------------------------------|
| bfs_nummer | BFS-Gemeindenummer                      | Integer   | 10               | Primary Key                      |
| name       | Amtlicher Name der Gemeinde             | String    | 100              | Not Null                         |
| kanton     | Kantonskürzel der Gemeinde              | String    | 2                | Not Null, Values: AG, AI, AR, BE, BL, BS, FR, GE, GL, GR, JU, LU, NE, NW, OW, SG, SH, SO, SZ, TG, TI, UR, VD, VS, ZG, ZH |

### PERSON

Natürliche Person mit ihrer aktuellen Wohnadresse und Wohnsitzgemeinde, wie die Einwohnerregister sie geliefert haben.

| Attribute               | Description                                                   | Data Type | Length/Precision | Validation Rules                               |
|-------------------------|---------------------------------------------------------------|-----------|------------------|------------------------------------------------|
| id                      | Eindeutige Kennung                                            | Long      | 19               | Primary Key, Sequence                          |
| ahv_nummer              | AHV-Nummer im Format 756.XXXX.XXXX.XX                         | String    | 16               | Not Null, Unique                               |
| name                    | Familienname                                                  | String    | 100              | Not Null                                       |
| vorname                 | Vorname                                                       | String    | 100              | Not Null                                       |
| geburtsdatum            | Geburtsdatum                                                  | Date      | -                | Not Null, Min: 1900-01-01, Max: 2100-12-31     |
| strasse                 | Strasse der Wohnadresse                                       | String    | 100              | Not Null                                       |
| hausnummer              | Hausnummer der Wohnadresse                                    | String    | 10               | Optional                                       |
| postleitzahl            | Postleitzahl der Wohnadresse                                  | Integer   | 10               | Not Null, Min: 1000, Max: 9999                 |
| ort                     | Ort der Wohnadresse                                           | String    | 100              | Not Null                                       |
| wohnsitzgemeinde        | Wohnsitzgemeinde, bei Wegzug die letzte Wohnsitzgemeinde      | Integer   | 10               | Not Null, Foreign Key (GEMEINDE.bfs_nummer)    |
| wohnsitz_status         | Ob die Person in der Wohnsitzgemeinde wohnt oder weggezogen ist | String  | 20               | Not Null, Values: Wohnhaft, Weggezogen         |
| stichtag                | Stichtag der letzten übernommenen Adressmutation              | Date      | -                | Not Null, Min: 1900-01-01, Max: 2100-12-31     |

#### Constraints

- Die AHV-Nummer besteht aus 13 Ziffern, beginnt mit 756 und hat eine gültige Prüfziffer (EAN-13).

### ADRESSMUTATION

Übernommene Lieferung eines Einwohnerregisters, die die Wohnadresse oder die Wohnsitzgemeinde einer Person ändert.

| Attribute      | Description                                         | Data Type | Length/Precision | Validation Rules                            |
|----------------|-----------------------------------------------------|-----------|------------------|---------------------------------------------|
| id             | Eindeutige Kennung                                  | Long      | 19               | Primary Key, Sequence                       |
| person_id      | Betroffene Person                                   | Long      | 19               | Not Null, Foreign Key (PERSON.id)           |
| gemeinde       | Gemeinde, deren Einwohnerregister geliefert hat     | Integer   | 10               | Not Null, Foreign Key (GEMEINDE.bfs_nummer) |
| mutationsart   | Art der Adressmutation                              | String    | 10               | Not Null, Values: Zuzug, Umzug, Wegzug      |
| stichtag       | Datum, ab dem die Adressmutation gilt               | Date      | -                | Not Null, Min: 1900-01-01, Max: 2100-12-31  |
| strasse        | Strasse der neuen Wohnadresse                       | String    | 100              | Optional                                    |
| hausnummer     | Hausnummer der neuen Wohnadresse                    | String    | 10               | Optional                                    |
| postleitzahl   | Postleitzahl der neuen Wohnadresse                  | Integer   | 10               | Optional, Min: 1000, Max: 9999              |
| ort            | Ort der neuen Wohnadresse                           | String    | 100              | Optional                                    |
| empfangen_am   | Zeitpunkt, zu dem der NAD die Lieferung übernommen hat | DateTime | -               | Not Null                                    |

#### Constraints

- Bei Zuzug und Umzug sind strasse, postleitzahl und ort gesetzt; bei Wegzug sind sie leer.

### BERECHTIGTE_STELLE

Behörde von Bund, Kanton oder Gemeinde, die für bestimmte Zwecke Adressen abfragen darf.

| Attribute | Description                         | Data Type | Length/Precision | Validation Rules                         |
|-----------|-------------------------------------|-----------|------------------|------------------------------------------|
| id        | Eindeutige Kennung                  | Long      | 19               | Primary Key, Sequence                    |
| name      | Name der berechtigten Stelle        | String    | 200              | Not Null, Unique                         |
| ebene     | Staatsebene der berechtigten Stelle | String    | 10               | Not Null, Values: Bund, Kanton, Gemeinde |

### ZWECK

Gesetzlicher Auftrag, für den eine Abfrage zulässig ist.

| Attribute    | Description                                   | Data Type | Length/Precision | Validation Rules      |
|--------------|-----------------------------------------------|-----------|------------------|-----------------------|
| id           | Eindeutige Kennung                            | Long      | 19               | Primary Key, Sequence |
| bezeichnung  | Bezeichnung des Zwecks                        | String    | 200              | Not Null, Unique      |
| grundlage    | Gesetzliche Grundlage des Zwecks              | String    | 200              | Not Null              |

### STELLE_ZWECK

Zuordnung der Zwecke, für die eine berechtigte Stelle abfragen darf.

| Attribute             | Description                | Data Type | Length/Precision | Validation Rules                                  |
|-----------------------|----------------------------|-----------|------------------|---------------------------------------------------|
| berechtigte_stelle_id | Berechtigte Stelle         | Long      | 19               | Primary Key, Foreign Key (BERECHTIGTE_STELLE.id)  |
| zweck_id              | Zulässiger Zweck           | Long      | 19               | Primary Key, Foreign Key (ZWECK.id)               |

### BENUTZER

Angemeldeter Benutzer: Sachbearbeitende einer berechtigten Stelle, Datenschutzverantwortliche des BFS oder Einwohnerregister einer Gemeinde.

| Attribute             | Description                                   | Data Type | Length/Precision | Validation Rules                                       |
|-----------------------|-----------------------------------------------|-----------|------------------|--------------------------------------------------------|
| id                    | Eindeutige Kennung                            | Long      | 19               | Primary Key, Sequence                                  |
| benutzername          | Anmeldename                                   | String    | 50               | Not Null, Unique                                       |
| name                  | Vor- und Nachname                             | String    | 200              | Not Null                                               |
| rolle                 | Rolle im NAD                                  | String    | 30               | Not Null, Values: Sachbearbeitende, Datenschutzverantwortliche, Einwohnerregister |
| berechtigte_stelle_id | Berechtigte Stelle der Sachbearbeitenden      | Long      | 19               | Optional, Foreign Key (BERECHTIGTE_STELLE.id)          |
| bfs_nummer            | Gemeinde des Einwohnerregisters               | Integer   | 10               | Optional, Foreign Key (GEMEINDE.bfs_nummer)            |

#### Constraints

- Eine Sachbearbeitende gehört genau einer berechtigten Stelle an und keiner Gemeinde.
- Ein Einwohnerregister gehört genau einer Gemeinde an und keiner berechtigten Stelle.
- Eine Datenschutzverantwortliche gehört weder einer berechtigten Stelle noch einer Gemeinde an.

### PROTOKOLLEINTRAG

Unveränderbarer Eintrag über eine Abfrage.

| Attribute             | Description                                                  | Data Type | Length/Precision | Validation Rules                                |
|-----------------------|--------------------------------------------------------------|-----------|------------------|-------------------------------------------------|
| id                    | Eindeutige Kennung                                           | Long      | 19               | Primary Key, Sequence                           |
| zeitpunkt             | Zeitpunkt der Abfrage                                        | DateTime  | -                | Not Null                                        |
| benutzer_id           | Sachbearbeitende, die abgefragt hat                          | Long      | 19               | Not Null, Foreign Key (BENUTZER.id)             |
| berechtigte_stelle_id | Berechtigte Stelle der Sachbearbeitenden                     | Long      | 19               | Not Null, Foreign Key (BERECHTIGTE_STELLE.id)   |
| zweck_id              | Angegebener Zweck                                            | Long      | 19               | Not Null, Foreign Key (ZWECK.id)                |
| identifikationsmerkmale | Verwendete Identifikationsmerkmale, wie eingegeben         | String    | 300              | Not Null                                        |
| anzahl_treffer        | Anzahl Treffer der Abfrage                                   | Integer   | 10               | Not Null, Min: 0, Max: 1000000                  |
| person_id             | Gefundene Person, nur bei genau einem Treffer                | Long      | 19               | Optional, Foreign Key (PERSON.id)               |

#### Constraints

- person_id ist genau dann gesetzt, wenn anzahl_treffer 1 ist.
