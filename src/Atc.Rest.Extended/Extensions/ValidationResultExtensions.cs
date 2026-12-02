// ReSharper disable once CheckNamespace
namespace FluentValidation.Results;

/// <summary>
/// Extension methods for <see cref="ValidationResult"/> to convert to ASP.NET Core model state.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
internal static class ValidationResultExtensions
{
    /// <param name="validationResult">The validation result to convert.</param>
    extension(ValidationResult validationResult)
    {
        /// <summary>
        /// Converts a FluentValidation <see cref="ValidationResult"/> to an ASP.NET Core <see cref="ModelStateDictionary"/>.
        /// </summary>
        /// <returns>A <see cref="ModelStateDictionary"/> containing the validation errors.</returns>
        public ModelStateDictionary ToModelState()
        {
            var modelState = new ModelStateDictionary();
            validationResult.AddToModelState(modelState, string.Empty);
            return modelState;
        }
    }
}