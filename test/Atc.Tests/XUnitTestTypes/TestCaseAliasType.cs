namespace Atc.Tests.XUnitTestTypes;

/// <summary>
/// An enum with two names for one value that differ only in case, so a name that matches both is no ambiguity.
/// </summary>
[SuppressMessage("Naming", "CA1708:Identifiers should differ by more than case", Justification = "Names that differ only in case are the point.")]
[SuppressMessage("Design", "CA1069:Enums values should not be duplicated", Justification = "Aliases are the point.")]
public enum TestCaseAliasType
{
    None,

    Ok = 1,

    OK = 1,
}