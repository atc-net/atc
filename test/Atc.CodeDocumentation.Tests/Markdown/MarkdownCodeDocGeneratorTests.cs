namespace Atc.CodeDocumentation.Tests.Markdown;

public class MarkdownCodeDocGeneratorTests
{
    [Fact]
    public void Run_ExtensionBlockMember_UsesItsOwnDocumentation()
    {
        var sections = GenerateDescribeSections();

        var collection = Assert.Single(sections, x => x.Contains("IEnumerable", StringComparison.Ordinal));
        Assert.Contains("Collection overload summary.", collection, StringComparison.Ordinal);
        Assert.Contains("`factor`", collection, StringComparison.Ordinal);
        Assert.Contains("The collection result.", collection, StringComparison.Ordinal);
        Assert.DoesNotContain("Single value overload summary.", collection, StringComparison.Ordinal);
    }

    [Fact]
    public void Run_Overloads_EachUseTheirOwnDocumentation()
    {
        var sections = GenerateDescribeSections();

        var single = Assert.Single(sections, x => x.Contains("Describe(this int value)", StringComparison.Ordinal));
        Assert.Contains("Single value overload summary.", single, StringComparison.Ordinal);
        Assert.DoesNotContain("Collection overload summary.", single, StringComparison.Ordinal);
    }

    private static string[] GenerateDescribeSections()
    {
        var outputPath = new DirectoryInfo(Path.Combine(Path.GetTempPath(), "atc-codedoc-tests", Guid.NewGuid().ToString("N")));
        try
        {
            MarkdownCodeDocGenerator.Run(typeof(MarkdownCodeDocGeneratorTests).Assembly, outputPath, runOnNonWindows: true);

            var markdown = File.ReadAllText(Path.Combine(outputPath.FullName, "Atc.CodeDocumentation.Tests.XUnitTestTypes.md"));
            return markdown
                .Split(["#### "], StringSplitOptions.None)
                .Where(x => x.StartsWith("Describe", StringComparison.Ordinal))
                .ToArray();
        }
        finally
        {
            if (outputPath.Exists)
            {
                outputPath.Delete(recursive: true);
            }
        }
    }
}