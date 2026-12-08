namespace Atc.Tests.XUnitTestTypes;

/// <summary>
/// An enum whose values on the wire differ from its member names, for tests of mapping by wire value.
/// </summary>
public enum TestWireDeviceStatus
{
    Unknown,

    Online,

    [EnumMember(Value = "in-maintenance")]
    InMaintenance,

    [JsonStringEnumMemberName("out-of-order")]
    OutOfOrder,

    [EnumMember(Value = "decommissioned")]
    [JsonStringEnumMemberName("retired")]
    Retired,

    [EnumMember(Value = "3")]
    Three,
}