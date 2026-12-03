namespace Atc.Tests.Helpers;

public class HmacSignatureHelperTests
{
    // RFC 4231, test case 2.
    private const string Key = "Jefe";
    private const string Payload = "what do ya want for nothing?";
    private const string Sha256Signature = "5bdcc146bf60754e6a042426089575c75a003f089d2739839dec58b964ec3843";

    [Theory]
    [InlineData(HmacAlgorithm.Sha256, Sha256Signature)]
    [InlineData(HmacAlgorithm.Sha384, "af45d2e376484031617f78d2b58a6b1b9c7ef464f5a01b47e42ec3736322445e8e2240ca5e69e2c78b3239ecfab21649")]
    [InlineData(HmacAlgorithm.Sha512, "164b7a7bfcf819e2e395fbe73b56e0a387bd64222e831fd610270cd7ea2505549758bf75c05a994a6d034f65f8f0e6fdcaeab1a34d4a6b4b636e070a38bce737")]
    [InlineData(HmacAlgorithm.Sha1, "effcdf6ae5eb2fa2d27416d5f184df9c259a7c79")]
    public void ComputeHexSignature_MatchesTheRfcTestVectors(
        HmacAlgorithm algorithm,
        string expected)
    {
        // Act
        var fromText = HmacSignatureHelper.ComputeHexSignature(algorithm, Payload, Key);
        var fromBytes = HmacSignatureHelper.ComputeHexSignature(algorithm, Encoding.UTF8.GetBytes(Payload), Encoding.UTF8.GetBytes(Key));

        // Assert
        Assert.Equal(expected, fromText);
        Assert.Equal(expected, fromBytes);
    }

    [Theory]
    [InlineData(true, Sha256Signature, null)]
    [InlineData(true, "5BDCC146BF60754E6A042426089575C75A003F089D2739839DEC58B964EC3843", null)]
    [InlineData(true, "sha256=" + Sha256Signature, "sha256=")]
    [InlineData(true, "SHA256=" + Sha256Signature + " ", "sha256=")]
    [InlineData(false, Sha256Signature, "sha256=")]
    [InlineData(false, "sha256=" + Sha256Signature, null)]
    [InlineData(false, "5bdcc146bf60754e6a042426089575c75a003f089d2739839dec58b964ec3844", null)]
    [InlineData(false, "5bdcc146", null)]
    [InlineData(false, "zz", null)]
    [InlineData(false, "abc", null)]
    [InlineData(false, "", null)]
    [InlineData(false, null, null)]
    public void IsValidHexSignature(
        bool expected,
        string? signature,
        string? prefix)
    {
        // Act
        var fromText = HmacSignatureHelper.IsValidHexSignature(HmacAlgorithm.Sha256, signature, Payload, Key, prefix);
        var fromBytes = HmacSignatureHelper.IsValidHexSignature(HmacAlgorithm.Sha256, signature, Encoding.UTF8.GetBytes(Payload), Encoding.UTF8.GetBytes(Key), prefix);

        // Assert
        Assert.Equal(expected, fromText);
        Assert.Equal(expected, fromBytes);
    }

    [Fact]
    public void IsValidHexSignature_ChangedPayload_IsFalse()
    {
        // Act & Assert
        Assert.False(HmacSignatureHelper.IsValidHexSignature(HmacAlgorithm.Sha256, Sha256Signature, Payload + " ", Key));
    }

    [Fact]
    public void InvalidArguments_Throw()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => HmacSignatureHelper.ComputeHexSignature(HmacAlgorithm.Sha256, (string)null!, Key));
        Assert.Throws<ArgumentNullException>(() => HmacSignatureHelper.ComputeHexSignature(HmacAlgorithm.Sha256, Payload, (string)null!));
        Assert.Throws<ArgumentNullException>(() => HmacSignatureHelper.IsValidHexSignature(HmacAlgorithm.Sha256, "aa", (byte[])null!, [1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => HmacSignatureHelper.ComputeHexSignature((HmacAlgorithm)99, Payload, Key));
    }

    [Fact]
    public void ByteOverloads_WithTypedArguments()
    {
        // Arrange
        var algorithm = HmacAlgorithm.Sha256;
        byte[] payload = Encoding.UTF8.GetBytes(Payload);
        byte[] key = Encoding.UTF8.GetBytes(Key);
        string? signature = "sha256=" + Sha256Signature;
        string? prefix = "sha256=";

        // Act
        var computed = HmacSignatureHelper.ComputeHexSignature(algorithm, payload, key);
        var isValid = HmacSignatureHelper.IsValidHexSignature(algorithm, signature, payload, key, prefix);

        // Assert
        Assert.Equal(Sha256Signature, computed);
        Assert.True(isValid);
    }
}