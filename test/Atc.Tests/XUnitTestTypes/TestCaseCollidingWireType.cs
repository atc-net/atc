namespace Atc.Tests.XUnitTestTypes;

/// <summary>
/// An enum whose values on the wire collide: two differ only in case, two are the same, and one is another member's
/// name, for tests of how Atc resolves a value on the wire that matches more than one member.
/// </summary>
public enum TestCaseCollidingWireType
{
    None,

    [EnumMember(Value = "active")]
    Active1,

    [EnumMember(Value = "Active")]
    Active2,

    [EnumMember(Value = "paused")]
    Paused1,

    [EnumMember(Value = "paused")]
    Paused2,

    [EnumMember(Value = "Retired")]
    Gone,

    [EnumMember(Value = "retired-member")]
    Retired,
}