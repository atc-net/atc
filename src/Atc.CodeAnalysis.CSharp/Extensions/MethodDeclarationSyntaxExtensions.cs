// ReSharper disable once CheckNamespace
namespace Microsoft.CodeAnalysis.CSharp.Syntax;

/// <summary>
/// Extension methods for <see cref="MethodDeclarationSyntax"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
[SuppressMessage(
    "Usage",
    "CA2208:Instantiate argument exceptions correctly",
    Justification = "False positive on C# 14 extension blocks; the receiver is a parameter of the generated method.")]
public static class MethodDeclarationSyntaxExtensions
{
    /// <param name="methodDeclaration">The method declaration to modify.</param>
    extension(MethodDeclarationSyntax methodDeclaration)
    {
        /// <summary>
        /// Adds a <see cref="SuppressMessageAttribute"/> to the method declaration.
        /// </summary>
        /// <param name="suppressMessage">The suppress message attribute to add.</param>
        /// <returns>A new <see cref="MethodDeclarationSyntax"/> with the attribute added.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="methodDeclaration"/> or <paramref name="suppressMessage"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the justification in <paramref name="suppressMessage"/> is invalid.</exception>
        public MethodDeclarationSyntax AddSuppressMessageAttribute(
            SuppressMessageAttribute suppressMessage)
        {
            if (methodDeclaration is null)
            {
                throw new ArgumentNullException(nameof(methodDeclaration));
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

            return methodDeclaration
                .AddAttributeLists(SyntaxAttributeListFactory.Create(nameof(SuppressMessageAttribute), attributeArgumentList));
        }
    }
}