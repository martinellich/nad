using System.Reflection;
using System.Text.RegularExpressions;

using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace Nad.Tests.Architecture;

/// <summary>Die Architekturregeln aus AGENTS.md, als Test geprüft.</summary>
public sealed class ArchitekturTest
{
    private static readonly System.Reflection.Assembly Web = typeof(Nad.Web.Data.NadDbContext).Assembly;
    private static readonly ArchUnitNET.Domain.Architecture Architektur = new ArchLoader().LoadAssemblies(Web).Build();
    private static readonly string Wurzel = FindeWurzel();

    private static string[] Slices() => Web.GetTypes()
        .Select(t => t.Namespace)
        .Where(n => n is not null && n.StartsWith("Nad.Web.Features.UC"))
        .Select(n => n!)
        .Distinct()
        .ToArray();

    [Fact]
    public void EinSliceGreiftNichtAufEinenAnderenSliceZu()
    {
        var slices = Slices();
        Assert.NotEmpty(slices);
        foreach (var slice in slices)
        foreach (var andere in slices.Where(s => s != slice))
        {
            Types().That().ResideInNamespace(slice)
                .Should().NotDependOnAny(Types().That().ResideInNamespace(andere))
                .Because($"{slice} ist ein Vertical Slice")
                .Check(Architektur);
        }
    }

    [Fact]
    public void RazorKomponentenGreifenNichtDirektAufDenDbContextZu()
    {
        Classes().That().AreAssignableTo(typeof(ComponentBase))
            .Should().NotDependOnAny(Types().That().AreAssignableTo(typeof(DbContext)))
            .AndShould().NotDependOnAny(Types().That().HaveFullNameContaining("IDbContextFactory"))
            .Because("Komponenten greifen nur über Handler auf Daten zu")
            .Check(Architektur);
    }

    [Fact]
    public void JederTestTraegtUseCaseOderTestCase()
    {
        var ohne = typeof(ArchitekturTest).Assembly.GetTypes()
            .Where(t => t.Namespace?.StartsWith("Nad.Tests.Architecture") != true)
            .SelectMany(t => t.GetMethods())
            .Where(m => m.GetCustomAttributes().Any(a => a is FactAttribute))
            .Where(m => m.GetCustomAttribute<UseCaseAttribute>() is null
                        && m.GetCustomAttributes().All(a => a.GetType().Name != "TestCaseAttribute"))
            .Select(m => $"{m.DeclaringType!.Name}.{m.Name}")
            .ToList();

        Assert.Empty(ohne);
    }

    /// <summary>
    /// Jede Geschäftsregel eines umgesetzten Use Case (Status Genehmigt oder später) hat im Code mindestens einen
    /// Marker «// UC-XXX BR-YYY:», und jeder Marker nennt eine Regel, die es in der Spezifikation gibt.
    /// </summary>
    [Fact]
    public void JedeGeschaeftsregelHatEinenMarkerImCode()
    {
        var umgesetzt = new[] { "Genehmigt", "Implementiert", "Getestet", "Abgeschlossen" };
        var regeln = new HashSet<string>();
        foreach (var datei in Directory.GetFiles(Path.Combine(Wurzel, "docs", "use_cases"), "UC-*.md"))
        {
            var text = File.ReadAllText(datei);
            var status = Regex.Match(text, @"\*\*Status:\*\*\s*(\w+)").Groups[1].Value;
            if (!umgesetzt.Contains(status)) continue;
            var uc = Regex.Match(Path.GetFileName(datei), @"^UC-\d{3}").Value;
            foreach (Match br in Regex.Matches(text, @"^###\s+(BR-\d{3})", RegexOptions.Multiline))
                regeln.Add($"{uc} {br.Groups[1].Value}");
        }
        Assert.NotEmpty(regeln);

        var marker = Directory.GetFiles(Path.Combine(Wurzel, "src"), "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".cs") || f.EndsWith(".razor"))
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .SelectMany(f => Regex.Matches(File.ReadAllText(f), @"//\s*(UC-\d{3}) (BR-\d{3}):").Select(m => $"{m.Groups[1].Value} {m.Groups[2].Value}"))
            .ToHashSet();

        Assert.Empty(regeln.Except(marker).Order());
        Assert.Empty(marker.Where(m => !regeln.Contains(m) && Umgesetzt(m)).Order());

        bool Umgesetzt(string m) => regeln.Any(r => r.StartsWith(m[..6]));
    }

    private static string FindeWurzel()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "AGENTS.md"))) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("AGENTS.md nicht gefunden");
    }
}
