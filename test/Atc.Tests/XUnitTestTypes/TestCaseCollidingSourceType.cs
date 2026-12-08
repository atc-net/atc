namespace Atc.Tests.XUnitTestTypes;

/// <summary>
/// An enum to map onto <see cref="TestCaseCollidingType"/>: <c>OK</c> matches a member exactly, and <c>ok</c> matches
/// both <c>Ok</c> and <c>OK</c> only when case is ignored.
/// </summary>
[SuppressMessage("Naming", "CA1708:Identifiers should differ by more than case", Justification = "Names that differ only in case are the point.")]
[SuppressMessage("StyleCop.CSharp.NamingRules", "SA1300:Element should begin with upper-case letter", Justification = "Names that differ only in case are the point.")]
public enum TestCaseCollidingSourceType
{
    None,

    OK,

    ok,
}