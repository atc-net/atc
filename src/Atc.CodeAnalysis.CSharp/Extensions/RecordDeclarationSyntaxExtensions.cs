// ReSharper disable once CheckNamespace
namespace Microsoft.CodeAnalysis.CSharp.Syntax;

/// <summary>
/// Extension methods for <see cref="RecordDeclarationSyntax"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
[SuppressMessage(
    "Usage",
    "CA2208:Instantiate argument exceptions correctly",
    Justification = "False positive on C# 14 extension blocks; the receiver is a parameter of the generated method.")]
public static class RecordDeclarationSyntaxExtensions
{
    /// <param name="recordDeclaration">The record declaration to modify.</param>
    extension(RecordDeclarationSyntax recordDeclaration)
    {
        /// <summary>
        /// Adds a <see cref="SuppressMessageAttribute"/> to the record declaration.
        /// </summary>
        /// <param name="suppressMessage">The suppress message attribute to add.</param>
        /// <returns>A new <see cref="RecordDeclarationSyntax"/> with the attribute added.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="recordDeclaration"/> or <paramref name="suppressMessage"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the justification in <paramref name="suppressMessage"/> is invalid.</exception>
        public RecordDeclarationSyntax AddSuppressMessageAttribute(
            SuppressMessageAttribute suppressMessage)
        {
            if (recordDeclaration is null)
            {
                throw new ArgumentNullException(nameof(recordDeclaration));
            }

            if (suppressMessage is null)
            {
                throw new ArgumentNullException(nameof(suppressMessage));
            }

            if (string.IsNullOrEmpty(suppressMessage.Justification))
            {
                throw new ArgumentException("Justification is invalid.", nameof(suppressMessage));
            }

            var attributeArgumentList = SyntaxFactory.AttributeArgumentList(
                SyntaxFactory.SeparatedList<AttributeArgumentSyntax>(
                    SyntaxFactory.NodeOrTokenList(
                        SyntaxFactory.AttributeArgument(SyntaxLiteralExpressionFactory.Create(suppressMessage.Category)),
                        SyntaxTokenFactory.Comma(),
                        SyntaxFactory.AttributeArgument(SyntaxLiteralExpressionFactory.Create(suppressMessage.CheckId)),
                        SyntaxTokenFactory.Comma(),
                        SyntaxFactory
                            .AttributeArgument(SyntaxLiteralExpressionFactory.Create(suppressMessage.Justification!))
                            .WithNameEquals(
                            SyntaxNameEqualsFactory
                                .Create(nameof(SuppressMessageAttribute.Justification))
                                .WithEqualsToken(SyntaxTokenFactory.Equals())))));

            return recordDeclaration
                .AddAttributeLists(SyntaxAttributeListFactory.Create(nameof(SuppressMessageAttribute), attributeArgumentList));
        }

        /// <summary>
        /// Adds a <see cref="GeneratedCodeAttribute"/> to the record declaration.
        /// </summary>
        /// <param name="toolName">The name of the code generation tool.</param>
        /// <param name="version">The version of the code generation tool.</param>
        /// <returns>A new <see cref="RecordDeclarationSyntax"/> with the attribute added.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="recordDeclaration"/>, <paramref name="toolName"/>, or <paramref name="version"/> is null.</exception>
        public RecordDeclarationSyntax AddGeneratedCodeAttribute(
            string toolName,
            string version)
        {
            if (recordDeclaration is null)
            {
                throw new ArgumentNullException(nameof(recordDeclaration));
            }

            if (toolName is null)
            {
                throw new ArgumentNullException(nameof(toolName));
            }

            if (version is null)
            {
                throw new ArgumentNullException(nameof(version));
            }

            var attributeArgumentList = SyntaxFactory.AttributeArgumentList(
                SyntaxFactory.SeparatedList<AttributeArgumentSyntax>(SyntaxFactory.NodeOrTokenList(
                    SyntaxFactory.AttributeArgument(SyntaxLiteralExpressionFactory.Create(toolName)),
                    SyntaxTokenFactory.Comma(),
                    SyntaxFactory.AttributeArgument(SyntaxLiteralExpressionFactory.Create(version)))));

            return recordDeclaration
                .AddAttributeLists(SyntaxAttributeListFactory.Create(nameof(GeneratedCodeAttribute), attributeArgumentList));
        }
    }
}