using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace KrnlAI.VisualStudio.Extensibility.Tests;

public sealed class ToolWindowLocalizationTests
{
    private static string CommunityRoot =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    private static string ExtensionRoot =>
        Path.Combine(CommunityRoot, "src", "KrnlAI.VisualStudio.Extensibility");

    [Fact]
    public void ToolWindows_ShouldUseLocalizedTitlesFromStringResources()
    {
        var resourcesPath = Path.Combine(ExtensionRoot, "string-resources.json");
        File.Exists(resourcesPath).Should().BeTrue();

        using var resources = JsonDocument.Parse(File.ReadAllText(resourcesPath));
        var keys = resources.RootElement.EnumerateObject()
            .Select(property => property.Name)
            .ToHashSet(StringComparer.Ordinal);

        var toolWindowFiles = Directory.GetFiles(
            Path.Combine(ExtensionRoot, "ToolWindows"), "*ToolWindow.cs");
        toolWindowFiles.Should().NotBeEmpty();

        foreach (var file in toolWindowFiles)
        {
            var match = Regex.Match(File.ReadAllText(file), "Title\\s*=\\s*\"%([^\"]+)%\"");
            match.Success.Should().BeTrue(
                $"{Path.GetFileName(file)} must use a string-resources title instead of a literal");
            keys.Should().Contain(match.Groups[1].Value,
                $"{Path.GetFileName(file)} title key must exist in string-resources.json");
        }
    }
}
