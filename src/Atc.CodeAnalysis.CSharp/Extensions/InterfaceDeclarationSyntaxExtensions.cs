// ReSharper disable once CheckNamespace
namespace Microsoft.CodeAnalysis.CSharp.Syntax;

/// <summary>
/// Extension methods for <see cref="InterfaceDeclarationSyntax"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
[SuppressMessage(
    "Usage",
    "CA2208:Instantiate argument exceptions correctly",
    Justification = "False positive on C# 14 extension blocks; the receiver is a parameter of the generated method.")]
public static class InterfaceDeclarationSyntaxExtensions
{
    /// <param name="interfaceDeclaration">The interface declaration to modify.</param>
    extension(InterfaceDeclarationSyntax interfaceDeclaration)
    {
        /// <summary>
        /// Adds a <see cref="SuppressMessageAttribute"/> to the interface declaration.
        /// </summary>
        /// <param name="suppressMessage">The suppress message attribute to add.</param>
        /// <returns>A new <see cref="InterfaceDeclarationSyntax"/> with the attribute added.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="interfaceDeclaration"/> or <paramref name="suppressMessage"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the justification in <paramref name="suppressMessage"/> is invalid.</exception>
        public InterfaceDeclarationSyntax AddSuppressMessageAttribute(
            SuppressMessageAttribute suppressMessage)
        {
            if (interfaceDeclaration is null)
            {
                throw new ArgumentNullException(nameof(interfaceDeclaration));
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

            return interfaceDeclaration
                .AddAttributeLists(SyntaxAttributeListFactory.Create(nameof(SuppressMessageAttribute), attributeArgumentList));
        }

        /// <summary>
        /// Adds a <see cref="GeneratedCodeAttribute"/> to the interface declaration.
        /// </summary>
        /// <param name="toolName">The name of the code generation tool.</param>
        /// <param name="version">The version of the code generation tool.</param>
        /// <returns>A new <see cref="InterfaceDeclarationSyntax"/> with the attribute added.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="interfaceDeclaration"/>, <paramref name="toolName"/>, or <paramref name="version"/> is null.</exception>
        public InterfaceDeclarationSyntax AddGeneratedCodeAttribute(
            string toolName,
            string version)
        {
            if (interfaceDeclaration is null)
            {
                throw new ArgumentNullException(nameof(interfaceDeclaration));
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

            return interfaceDeclaration
                .AddAttributeLists(SyntaxAttributeListFactory.Create(nameof(GeneratedCodeAttribute), attributeArgumentList));
        }
    }
}