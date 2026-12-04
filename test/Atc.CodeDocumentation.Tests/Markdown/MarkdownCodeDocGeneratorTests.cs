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
    public void Run_ExtensionBlockMember_DocumentsItsOwnReceiver()
    {
        var sections = GenerateSections();

        var describe = Assert.Single(sections, x => x.StartsWith("Describe", StringComparison.Ordinal) && x.Contains("IEnumerable", StringComparison.Ordinal));
        Assert.Contains("`values`&nbsp;&nbsp;-&nbsp;&nbsp;The fixture values.", describe, StringComparison.Ordinal);
        Assert.DoesNotContain("`numbers`", describe, StringComparison.Ordinal);
        Assert.True(
            describe.IndexOf("`values`", StringComparison.Ordinal) < describe.IndexOf("`factor`", StringComparison.Ordinal),
            "The receiver should be listed before the other parameters.");

        var countAll = Assert.Single(sections, x => x.StartsWith("CountAll", StringComparison.Ordinal));
        Assert.Contains("`numbers`&nbsp;&nbsp;-&nbsp;&nbsp;The fixture numbers.", countAll, StringComparison.Ordinal);
        Assert.DoesNotContain("`values`", countAll, StringComparison.Ordinal);
    }

    [Fact]
    public void Run_DuplicateParamTags_UsesTheFirst()
    {
        var sections = GenerateSections();

        var measure = Assert.Single(sections, x => x.StartsWith("Measure", StringComparison.Ordinal));
        Assert.Contains("The first text description.", measure, StringComparison.Ordinal);
        Assert.DoesNotContain("The second text description.", measure, StringComparison.Ordinal);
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
        => GenerateSections()
            .Where(x => x.StartsWith("Describe", StringComparison.Ordinal))
            .ToArray();

    private static string[] GenerateSections()
    {
        var outputPath = new DirectoryInfo(Path.Combine(Path.GetTempPath(), "atc-codedoc-tests", Guid.NewGuid().ToString("N")));

        try
        {
            MarkdownCodeDocGenerator.Run(typeof(MarkdownCodeDocGeneratorTests).Assembly, outputPath, runOnNonWindows: true);

            var markdown = File.ReadAllText(Path.Combine(outputPath.FullName, "Atc.CodeDocumentation.Tests.XUnitTestTypes.md"));
            return markdown.Split(["#### "], StringSplitOptions.None);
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