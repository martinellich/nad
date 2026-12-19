namespace Nad.Tests;

/// <summary>Ein Test, der einen Testfall (TC-XXX) aus docs/test_cases automatisiert.</summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class TestCaseAttribute(string id) : Attribute
{
    public string Id { get; } = id;
}
