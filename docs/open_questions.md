# Offene Fragen

Fragen zur Spezifikation, die eine Person beantworten muss. Die Antwort gehört in die Spezifikation, nicht in den Code.

## OQ-001: Welche Merkmale enthält der Datenbestand einer Person?

**Element:** Glossary: Person  
**Raised by:** /requirements, 2026-12-15  
**Blocking:** No  
**Status:** Open  
**Assumed:** AHV-Nummer, Name, Vorname, Geburtsdatum, Wohnadresse, Wohnsitzgemeinde mit BFS-Gemeindenummer, Stichtag der letzten Adressmutation. Keine Zustelladresse.  

Die Vision nennt mögliche Merkmale (Name, Geburtsdatum, AHV-Nummer, Wohnadresse, Zustelladresse, Zuzugs- und
Wegzugsdatum), der Datenbestand ist aber im ADG und in der Verordnung festgelegt. Offen ist vor allem, ob eine
Zustelladresse geführt wird und ob die AHV-Nummer für die Suche verwendet werden darf.

## OQ-002: Mit welchen Merkmalen sucht eine berechtigte Stelle eine Person?

**Element:** FR-003  
**Raised by:** /requirements, 2026-12-15  
**Blocking:** No  
**Status:** Open  
**Assumed:** Entweder mit der AHV-Nummer oder mit Name, Vorname und Geburtsdatum.  

Lesarten: (a) nur AHV-Nummer; (b) AHV-Nummer oder Name, Vorname und Geburtsdatum; (c) zusätzlich unscharfe Suche
nach Namensvarianten.

## OQ-003: Was zeigt der NAD, wenn eine Abfrage mehrere Treffer ergibt?

**Element:** FR-004  
**Raised by:** /requirements, 2026-12-15  
**Blocking:** No  
**Status:** Open  
**Assumed:** Bei mehr als einem Treffer zeigt der NAD keine Adresse, sondern nur die Anzahl Treffer und verlangt weitere Identifikationsmerkmale (Datenminimierung).  

Lesarten: (a) keine Adresse, Anzahl Treffer und Aufforderung zur Präzisierung; (b) Liste der Treffer mit Adresse;
(c) Liste mit Teildaten (Jahrgang, Wohnsitzgemeinde) zur Auswahl.

## OQ-004: Wie oft und auf welchem Weg liefern die Einwohnerregister Adressmutationen?

**Element:** FR-001  
**Raised by:** /requirements, 2026-12-15  
**Blocking:** No  
**Status:** Open  
**Assumed:** Jede Adressmutation wird einzeln und zeitnah über eine Schnittstelle geliefert; in der Produktion vermutlich über sedex.  

Die Vision nennt sedex als Beispiel. Offen sind Häufigkeit (einzeln, täglich, Vollabgleich), Format (eCH-Standard)
und Transportweg.

## OQ-005: Welche berechtigten Stellen gibt es, und wie wird eine Berechtigung erteilt?

**Element:** FR-008  
**Raised by:** /requirements, 2026-12-15  
**Blocking:** No  
**Status:** Open  
**Assumed:** Für die Demo sind drei berechtigte Stellen mit ihren zulässigen Zwecken fest erfasst.  

Die Verwaltung der berechtigten Stellen ist zurückgestellt. Offen ist, wer eine Berechtigung erteilt und wie ein
zulässiger Zweck einer Stelle zugeordnet wird.

## OQ-006: Wie lange werden Adressen und Protokolleinträge aufbewahrt?

**Element:** C-004  
**Raised by:** /requirements, 2026-12-15  
**Blocking:** No  
**Status:** Open  

Die Vision verlangt eine befristete Aufbewahrung, nennt aber keine Frist. Ohne Frist kann FR-012 nicht spezifiziert
werden.

## OQ-007: Welche weiteren Datenquellen dienen der Qualitätssicherung?

**Element:** FR-011  
**Raised by:** /requirements, 2026-12-15  
**Blocking:** No  
**Status:** Open  

Das ADG erlaubt die Qualitätssicherung mit weiteren Datenquellen. Welche das sind, ist offen.

## OQ-008: Wie wird das Auskunftsrecht der betroffenen Person umgesetzt?

**Element:** FR-013  
**Raised by:** /requirements, 2026-12-15  
**Blocking:** No  
**Status:** Open  

Offen ist, ob eine Person Auskunft über die Abfragen zu ihrer Adresse erhält und auf welchem Weg.

## OQ-009: Wer erfasst Gemeinden und Benutzer, und gibt es kantonale Einwohnerregister?

**Element:** UC-001  
**Raised by:** /use-case-spec, 2026-12-15  
**Blocking:** No  
**Status:** Open  
**Assumed:** Die Gemeinden kommen aus dem amtlichen Gemeindeverzeichnis des BFS, die Benutzer werden als Stammdaten eingespielt; jedes Einwohnerregister liefert für genau eine Gemeinde.  

Kein Use Case erfasst Gemeinden, Einwohnerregister, Sachbearbeitende oder Datenschutzverantwortliche. Offen ist auch,
ob ein kantonales Register für mehrere Gemeinden liefert; dann müsste ein Einwohnerregister mehreren Gemeinden
zugeordnet sein (UC-001 BR-003).
