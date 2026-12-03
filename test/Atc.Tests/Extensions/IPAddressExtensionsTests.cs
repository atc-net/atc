namespace Atc.Tests.Extensions;

public class IPAddressExtensionsTests
{
    [Theory]
    [InlineData(true, "10.1.2.3")]
    [InlineData(true, "172.16.0.1")]
    [InlineData(true, "172.31.255.255")]
    [InlineData(true, "192.168.1.1")]
    [InlineData(true, "fd12:3456::1")]
    [InlineData(true, "::ffff:192.168.1.1")]
    [InlineData(false, "172.32.0.1")]
    [InlineData(false, "8.8.8.8")]
    [InlineData(false, "127.0.0.1")]
    [InlineData(false, "2001:4860:4860::8888")]
    [InlineData(false, "fe80::1")]
    public void IsPrivate(
        bool expected,
        string address)
    {
        // Act
        var actual = IPAddress.Parse(address).IsPrivate();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, "8.8.8.8")]
    [InlineData(true, "2001:4860:4860::8888")]
    [InlineData(true, "::ffff:8.8.8.8")]
    [InlineData(false, "0.0.0.0")]
    [InlineData(false, "::")]
    [InlineData(false, "127.0.0.1")]
    [InlineData(false, "::1")]
    [InlineData(false, "10.0.0.1")]
    [InlineData(false, "169.254.10.10")]
    [InlineData(false, "100.64.0.1")]
    [InlineData(true, "100.128.0.1")]
    [InlineData(false, "fe80::1")]
    [InlineData(false, "fc00::1")]
    [InlineData(false, "0.1.2.3")]
    [InlineData(false, "224.0.0.1")]
    [InlineData(false, "239.255.255.250")]
    [InlineData(false, "240.0.0.1")]
    [InlineData(false, "255.255.255.255")]
    [InlineData(false, "::ffff:255.255.255.255")]
    [InlineData(false, "ff02::1")]
    [InlineData(false, "fec0::1")]
    [InlineData(true, "223.255.255.254")]
    public void IsRemoteAddress(
        bool expected,
        string address)
    {
        // Act
        var actual = IPAddress.Parse(address).IsRemoteAddress();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void NullAddress_Throws()
    {
        // Arrange
        IPAddress? none = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => none!.IsPrivate());
        Assert.Throws<ArgumentNullException>(() => none!.IsRemoteAddress());
    }
}