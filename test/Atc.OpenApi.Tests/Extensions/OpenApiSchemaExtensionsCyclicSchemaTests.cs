namespace Atc.OpenApi.Tests.Extensions;

/// <summary>
/// Schemas that reference each other (A -> B -> A) are common in real documents. These tests make sure the recursive
/// schema checks finish instead of overflowing the stack (which would kill the process).
/// </summary>
public class OpenApiSchemaExtensionsCyclicSchemaTests
{
    private const string MutualReferenceYaml = """
        openapi: 3.0.1
        info:
          title: Cyclic
          version: '1'
        paths: {}
        components:
          schemas:
            Customer:
              type: object
              properties:
                name:
                  type: string
                primaryOrder:
                  $ref: '#/components/schemas/Order'
            Order:
              type: object
              properties:
                id:
                  type: integer
                customer:
                  $ref: '#/components/schemas/Customer'
        """;

    private const string MutualReferenceWithUuidYaml = """
        openapi: 3.0.1
        info:
          title: Cyclic
          version: '1'
        paths: {}
        components:
          schemas:
            Customer:
              type: object
              properties:
                primaryOrder:
                  $ref: '#/components/schemas/Order'
            Order:
              type: object
              properties:
                id:
                  type: string
                  format: uuid
                customer:
                  $ref: '#/components/schemas/Customer'
        """;

    private const string OneOfCycleYaml = """
        openapi: 3.0.1
        info:
          title: Cyclic
          version: '1'
        paths: {}
        components:
          schemas:
            Pet:
              oneOf:
                - $ref: '#/components/schemas/Cat'
            Cat:
              type: object
              properties:
                name:
                  type: string
                sibling:
                  $ref: '#/components/schemas/Pet'
        """;

    private const string SelfReferencingArrayYaml = """
        openapi: 3.0.1
        info:
          title: Cyclic
          version: '1'
        paths: {}
        components:
          schemas:
            Tree:
              type: array
              items:
                $ref: '#/components/schemas/Tree'
        """;

    private static IDictionary<string, OpenApiSchema> ReadSchemas(string yaml)
        => new Microsoft.OpenApi.Readers.OpenApiStringReader()
            .Read(yaml, out _)
            .Components
            .Schemas;

    [Fact]
    public void HasModelNameOrAnyPropertiesWithModelName_MutualReference_NotFound()
    {
        // Arrange
        var schemas = ReadSchemas(MutualReferenceYaml);
        var customer = schemas["Customer"];

        // Act
        var actual = customer.HasModelNameOrAnyPropertiesWithModelName("Unknown");

        // Assert
        Assert.False(actual);
    }

    [Fact]
    public void HasModelNameOrAnyPropertiesWithModelName_MutualReference_Found()
    {
        // Arrange
        var schemas = ReadSchemas(MutualReferenceYaml);
        var customer = schemas["Customer"];

        // Act
        var actual = customer.HasModelNameOrAnyPropertiesWithModelName("Order");

        // Assert
        Assert.True(actual);
    }

    [Fact]
    public void HasAnyPropertiesFormatTypeFromSystemNamespace_MutualReference_NotFound()
    {
        // Arrange
        var schemas = ReadSchemas(MutualReferenceYaml);
        var customer = schemas["Customer"];

        // Act
        var actual = customer.HasAnyPropertiesFormatTypeFromSystemNamespace(schemas);

        // Assert
        Assert.False(actual);
    }

    [Fact]
    public void HasAnyPropertiesFormatTypeFromSystemNamespace_MutualReference_FoundInReferencedSchema()
    {
        // Arrange
        var schemas = ReadSchemas(MutualReferenceWithUuidYaml);
        var customer = schemas["Customer"];

        // Act
        var actual = customer.HasAnyPropertiesFormatTypeFromSystemNamespace(schemas);

        // Assert
        Assert.True(actual);
    }

    [Fact]
    public void HasAnyPropertiesFormatTypeFromSystemCollectionGenericNamespace_MutualReference_NotFound()
    {
        // Arrange
        var schemas = ReadSchemas(MutualReferenceYaml);
        var customer = schemas["Customer"];

        // Act
        var actual = customer.HasAnyPropertiesFormatTypeFromSystemCollectionGenericNamespace(schemas);

        // Assert
        Assert.False(actual);
    }

    [Fact]
    public void HasDataTypeFromSystemCollectionGenericNamespace_OneOfCycle_NotFound()
    {
        // Arrange
        var schemas = ReadSchemas(OneOfCycleYaml);
        var pet = schemas["Pet"];

        // Act
        var actual = pet.HasDataTypeFromSystemCollectionGenericNamespace(schemas);

        // Assert
        Assert.False(actual);
    }

    [Fact]
    public void HasFormatTypeFromSystemNamespace_SelfReferencingArray_NotFound()
    {
        // Arrange
        var schemas = ReadSchemas(SelfReferencingArrayYaml);
        var tree = schemas["Tree"];

        // Act
        var actual = tree.HasFormatTypeFromSystemNamespace();

        // Assert
        Assert.False(actual);
    }
}