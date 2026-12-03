// ReSharper disable once CheckNamespace
namespace Atc;

/// <summary>
/// The outcome of evaluating a boolean expression with <see cref="Atc.Helpers.BooleanExpressionEvaluator"/>.
/// </summary>
public enum BooleanExpressionResult
{
    /// <summary>
    /// The expression could not be evaluated: it is malformed, nested too deeply, or names an unknown identifier.
    /// </summary>
    Invalid,

    /// <summary>
    /// The expression evaluated to false.
    /// </summary>
    False,

    /// <summary>
    /// The expression evaluated to true.
    /// </summary>
    True,
}