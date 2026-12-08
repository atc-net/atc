namespace Atc.XUnit.Tests;

public class CodeComplianceTestHelperTests
{
    [Fact]
    public void CollectExportedMethodsWithMissingTestsFromAssembly_AbstractSyntaxTree_RecognizesValueTypeCalls()
    {
        // Arrange: scan only the sample type; its tests live in ComplianceSampleVectorTests
        var assembly = typeof(ComplianceSampleVector).Assembly;
        var excludeTypes = assembly
            .GetExportedTypes()
            .Where(x => !x.Equals(typeof(ComplianceSampleVector)))
            .ToList();

        // Act
        var actual = CodeComplianceTestHelper.CollectExportedMethodsWithMissingTestsFromAssembly(
            DecompilerType.AbstractSyntaxTree,
            assembly,
            assembly,
            excludeTypes);

        // Assert
        Assert.Empty(actual.Select(x => x.ToString()));
    }

    [Fact]
    public void CollectExportedMethodsWithMissingTestsFromAssembly_AbstractSyntaxTree_RecognizesExtensionCallsWithOutArguments()
    {
        // Arrange: scan only the sample extensions; their tests live in ComplianceSampleVectorExtensionsTests
        var assembly = typeof(ComplianceSampleVectorExtensions).Assembly;
        var excludeTypes = assembly
            .GetExportedTypes()
            .Where(x => !x.Equals(typeof(ComplianceSampleVectorExtensions)))
            .ToList();

        // Act
        var actual = CodeComplianceTestHelper.CollectExportedMethodsWithMissingTestsFromAssembly(
            DecompilerType.AbstractSyntaxTree,
            assembly,
            assembly,
            excludeTypes);

        // Assert
        Assert.Empty(actual.Select(x => x.ToString()));
    }

    [Fact]
    public void CollectExportedMethodsWithMissingTestsFromAssembly_AbstractSyntaxTree_CanRunInParallel()
    {
        // Arrange: the decompiler for an assembly is cached and shared, so parallel scans must not interfere
        var assembly = typeof(ComplianceSampleVector).Assembly;
        var excludeTypes = assembly
            .GetExportedTypes()
            .Where(x => !x.Equals(typeof(ComplianceSampleVector)))
            .ToList();

        // Act
        var results = Enumerable
            .Range(0, 8)
            .AsParallel()
            .WithDegreeOfParallelism(8)
            .Select(_ => CodeComplianceTestHelper.CollectExportedMethodsWithMissingTestsFromAssembly(
                DecompilerType.AbstractSyntaxTree,
                assembly,
                assembly,
                excludeTypes))
            .ToList();

        // Assert
        Assert.All(results, x => Assert.Empty(x));
    }
}