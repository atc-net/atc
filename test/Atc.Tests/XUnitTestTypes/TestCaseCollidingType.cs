namespace Atc.Tests.XUnitTestTypes;

/// <summary>
/// An enum whose member names differ only in case, for tests of how Atc resolves a name that matches both.
/// </summary>
[SuppressMessage("Naming", "CA1708:Identifiers should differ by more than case", Justification = "Names that differ only in case are the point.")]
public enum TestCaseCollidingType
{
    None,

    Ok,

    OK,
}