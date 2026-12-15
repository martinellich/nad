# Mockup: Maske «Adresse abfragen» (UC-002)

Skizze der UX-Spezialistin. Verhalten, Regeln und Meldungen stehen im Use Case; die Skizze zeigt nur Anordnung und
Beschriftung.

```text
+--------------------------------------------------------------------------------+
| NAD  Nationaler Adressdienst          Steueramt Kanton Bern · S. Keller  [Abmelden] |
+--------------------------------------------------------------------------------+
| Adresse abfragen                                                               |
|                                                                                |
|  Zweck *            [ Steuerveranlagung (StHG)                        v ]      |
|                                                                                |
|  (o) AHV-Nummer    ( ) Name, Vorname und Geburtsdatum                          |
|                                                                                |
|  AHV-Nummer *       [ 756.____.____.__ ]                                       |
|                                                                                |
|                                             [ Abfragen ]                      |
+--------------------------------------------------------------------------------+
| Ergebnis                                                                       |
|  +--------------------------------------------------------------------------+  |
|  | Muster Anna, geboren 12.03.1985                                          |  |
|  | Bahnhofstrasse 12, 3000 Bern                                             |  |
|  | Wohnsitzgemeinde: Bern (351) · Stichtag 01.10.2026                       |  |
|  +--------------------------------------------------------------------------+  |
|                                                                                |
|  Diese Abfrage wurde protokolliert.                                            |
+--------------------------------------------------------------------------------+
```

## Hinweise der UX

- Die Wahl zwischen AHV-Nummer und Name, Vorname, Geburtsdatum blendet die jeweils anderen Felder aus.
- Die AHV-Nummer wird beim Tippen mit Punkten formatiert.
- Fehler stehen direkt beim Feld, nicht in einem Dialog.
- Der Hinweis «Diese Abfrage wurde protokolliert.» steht bei jedem Ergebnis, auch bei «Keine Person gefunden».
- Bei «Weggezogen» ist die Adresse grau und mit «letzte bekannte Adresse» beschriftet.
