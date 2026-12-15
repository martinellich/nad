using Nad.Web.Domain;

namespace Nad.Web.Data;

public class Gemeinde
{
    public int BfsNummer { get; set; }
    public required string Name { get; set; }
    public required string Kanton { get; set; }
}

public class Person
{
    public long Id { get; set; }
    public required string AhvNummer { get; set; }
    public required string Name { get; set; }
    public required string Vorname { get; set; }
    public DateOnly Geburtsdatum { get; set; }
    public required string Strasse { get; set; }
    public string? Hausnummer { get; set; }
    public int Postleitzahl { get; set; }
    public required string Ort { get; set; }
    public int Wohnsitzgemeinde { get; set; }
    public Gemeinde WohnsitzgemeindeRef { get; set; } = null!;
    public Wohnsitzstatus WohnsitzStatus { get; set; }
    public DateOnly Stichtag { get; set; }
}

public class Adressmutation
{
    public long Id { get; set; }
    public long PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public int Gemeinde { get; set; }
    public Mutationsart Mutationsart { get; set; }
    public DateOnly Stichtag { get; set; }
    public string? Strasse { get; set; }
    public string? Hausnummer { get; set; }
    public int? Postleitzahl { get; set; }
    public string? Ort { get; set; }
    public DateTimeOffset EmpfangenAm { get; set; }
}

public class BerechtigteStelle
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public Ebene Ebene { get; set; }
    public List<Zweck> Zwecke { get; set; } = [];
}

public class Zweck
{
    public long Id { get; set; }
    public required string Bezeichnung { get; set; }
    public required string Grundlage { get; set; }
    public List<BerechtigteStelle> Stellen { get; set; } = [];
}

public class Benutzer
{
    public long Id { get; set; }
    public required string Benutzername { get; set; }
    public required string Name { get; set; }
    public Rolle Rolle { get; set; }
    public long? BerechtigteStelleId { get; set; }
    public BerechtigteStelle? BerechtigteStelle { get; set; }
    public int? BfsNummer { get; set; }
}

public class Protokolleintrag
{
    public long Id { get; set; }
    public DateTimeOffset Zeitpunkt { get; set; }
    public long BenutzerId { get; set; }
    public Benutzer Benutzer { get; set; } = null!;
    public long BerechtigteStelleId { get; set; }
    public BerechtigteStelle BerechtigteStelle { get; set; } = null!;
    public long ZweckId { get; set; }
    public Zweck Zweck { get; set; } = null!;
    public required string Identifikationsmerkmale { get; set; }
    public int AnzahlTreffer { get; set; }
    public long? PersonId { get; set; }
    public Person? Person { get; set; }
}
