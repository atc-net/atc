namespace Atc.Tests.Extensions;

public class StringHasIsExtensionsTests
{
    [Theory]
    [InlineData(false, "John Doe")]
    [InlineData(true, "<b>John Doe</b>")]
    [InlineData(true, "John Doe<hr />")]
    [InlineData(true, "John Doe<div class='asd'>Cow<div>")]
    public void HasHtmlTags(
        bool expected,
        string input)
        => Assert.Equal(expected, input.HasHtmlTags());

    [Theory]
    [InlineData(true, "John Doe", "John Doe")]
    [InlineData(false, "John Doe", "John DOE")]
    public void IsEqual(
        bool expected,
        string inputA,
        string inputB)
        => Assert.Equal(expected, inputA.IsEqual(inputB));

    [Theory]
    [InlineData(false, "John Doe", "John DOE", StringComparison.Ordinal)]
    [InlineData(true, "John Doe", "John DOE", StringComparison.OrdinalIgnoreCase)]
    [InlineData(false, "Strasse", "Straße", StringComparison.OrdinalIgnoreCase)]
    public void IsEqual_StringComparison(
        bool expected,
        string inputA,
        string inputB,
        StringComparison comparison)
        => Assert.Equal(expected, inputA.IsEqual(inputB, comparison));

    [Theory]
    [InlineData(false, "", null, StringComparison.Ordinal, false)]
    [InlineData(true, "", null, StringComparison.Ordinal, true)]
    public void IsEqual_StringComparison_TreatNullAsEmpty(
        bool expected,
        string inputA,
        string inputB,
        StringComparison comparison,
        bool treatNullAsEmpty)
        => Assert.Equal(expected, inputA.IsEqual(inputB, comparison, treatNullAsEmpty));

    [Theory]
    [InlineData(false, "übersetzer", "ubersetzer", StringComparison.Ordinal, false, false)]
    [InlineData(true, "übersetzer", "ubersetzer", StringComparison.Ordinal, false, true)]
    public void IsEqual_StringComparison_TreatNullAsEmpty_UseNormalizeAccents(
        bool expected,
        string inputA,
        string inputB,
        StringComparison comparison,
        bool treatNullAsEmpty,
        bool useNormalizeAccents)
        => Assert.Equal(expected, inputA.IsEqual(inputB, comparison, treatNullAsEmpty, useNormalizeAccents));

    [Theory]
    [InlineData(true, "true")]
    [InlineData(true, "1")]
    [InlineData(true, "yes")]
    [InlineData(false, "false")]
    [InlineData(false, "0")]
    [InlineData(false, "no")]
    public void IsTrue(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsTrue());

    [Theory]
    [InlineData(false, "true")]
    [InlineData(false, "1")]
    [InlineData(false, "yes")]
    [InlineData(true, "false")]
    [InlineData(true, "0")]
    [InlineData(true, "no")]
    public void IsFalse(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsFalse());

    [Theory]
    [InlineData(true, "abc")]
    [InlineData(false, "123")]
    [InlineData(false, "abc123")]
    [InlineData(false, "abc123!#")]
    public void IsAlphaOnly(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsAlphaOnly());

    [Theory]
    [InlineData(true, "abc")]
    [InlineData(true, "123")]
    [InlineData(true, "abc123")]
    [InlineData(false, "abc123!#")]
    public void IsAlphaNumericOnly(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsAlphaNumericOnly());

    [Theory]
    [InlineData(true, "03-24-2000")]
    [InlineData(false, "24-03-2000")]
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "OK.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "OK.")]
    public void IsDate(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsDate());

    [Theory]
    [InlineData(false, "03-24-2000")]
    [InlineData(true, "24-03-2000")]
    public void IsDate_DanishCultureCulture(
        bool expected,
        string input)
    {
        var danishCultureInfo = GlobalizationConstants.DanishCultureInfo;
        Assert.Equal(expected, input.IsDate(danishCultureInfo));
    }

    [Theory]
    [InlineData(false, "abc")]
    [InlineData(true, "123")]
    [InlineData(false, "abc123")]
    [InlineData(false, "abc123!#")]
    public void IsDigitOnly(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsDigitOnly());

    [Theory]
    [InlineData(false, "abc")]
    [InlineData(true, "{}")]
    public void IsFormatJson(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsFormatJson());

    [Theory]
    [InlineData(false, "abc")]
    [InlineData(true, "<root>abc</root>")]
    public void IsFormatXml(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsFormatXml());

    [Theory]
    [InlineData(false, "abc")]
    [InlineData(true, "77C01D96-EED4-491D-9A2A-D3A4067A55EC")]
    [InlineData(true, "{77C01D96-EED4-491D-9A2A-D3A4067A55EC}")]
    public void IsGuid(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsGuid());

    [Theory]
    [InlineData(false, "abc")]
    [InlineData(true, "77C01D96-EED4-491D-9A2A-D3A4067A55EC")]
    [InlineData(true, "{77C01D96-EED4-491D-9A2A-D3A4067A55EC}")]
    public void IsGuid_Out(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsGuid(out _));

    [Theory]
    [InlineData(false, "Hest gris")]
    [InlineData(true, "Hest")]
    [InlineData(false, "123")]
    [InlineData(false, "123 hest")]
    [InlineData(false, "hest 123")]
    [InlineData(true, "Hest123")]
    [InlineData(false, "123Hest")]
    [InlineData(true, "Hest_123")]
    [InlineData(false, "123_Hest")]
    public void IsKey(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsKey());

    [Theory]
    [InlineData(false, "")]
    [InlineData(false, "1")]
    [InlineData(true, "12")]
    [InlineData(false, "123")]
    [InlineData(true, "1234")]
    [InlineData(false, "12345")]
    public void IsLengthEven(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsLengthEven());

    [Theory]
    [InlineData(false, "abc")]
    [InlineData(true, "123")]
    [InlineData(false, "abc123")]
    [InlineData(false, "abc123!#")]
    public void IsNumericOnly(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsNumericOnly());

    [Theory]
    [InlineData(true, "Hest gris")]
    [InlineData(false, "Hest")]
    [InlineData(false, "123")]
    [InlineData(true, "123 hest")]
    [InlineData(true, "hest 123")]
    public void IsSentence(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsSentence());

    [Theory]
    [InlineData(true, "Hest {0}, {1}")]
    [InlineData(false, "Hest {0, {1}")]
    [InlineData(false, "Hest {a}, {1}")]
    [InlineData(true, "Hest {0}, {0}")]
    [InlineData(false, "Hest {{0}, {0}")]
    [InlineData(false, "Hest {0{0}}, {0}")]
    [InlineData(false, "Hest {{0}0}, {0}")]
    public void IsStringFormatParametersBalanced(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsStringFormatParametersBalanced());

    [Theory]
    [InlineData(true, "Hest {0}, {1}", false)]
    [InlineData(false, "Hest {0, {1}", false)]
    [InlineData(true, "Hest {a}, {1}", false)]
    [InlineData(true, "Hest {0}, {0}", false)]
    [InlineData(false, "Hest {{0}, {0}", false)]
    [InlineData(false, "Hest {0{0}}, {0}", false)]
    [InlineData(false, "Hest {{0}0}, {0}", false)]
    public void IsStringFormatParametersBalanced_IsNumeric(
        bool expected,
        string input,
        bool isNumeric)
        => Assert.Equal(expected, input.IsStringFormatParametersBalanced(isNumeric));

    [Theory]
    [InlineData(false, "Hest gris")]
    [InlineData(true, "Hest")]
    [InlineData(false, "123")]
    [InlineData(false, "123 hest")]
    [InlineData(false, "hest 123")]
    [InlineData(false, "Hest123")]
    [InlineData(false, "123Hest")]
    [InlineData(false, "Hest_123")]
    [InlineData(false, "123_Hest")]
    public void IsWord(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsWord());

    [Theory]
    [InlineData(false, "")]
    [InlineData(false, "1")]
    [InlineData(true, "hest")]
    [InlineData(false, "Hest")]
    public void IsFirstCharacterLowerCase(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsFirstCharacterLowerCase());

    [Theory]
    [InlineData(false, "")]
    [InlineData(false, "1")]
    [InlineData(false, "hest")]
    [InlineData(true, "Hest")]
    public void IsFirstCharacterUpperCase(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsFirstCharacterUpperCase());

    [Theory]
    [MemberData(nameof(TestMemberDataForExtensionsString.IsCasingStyleValidData), MemberType = typeof(TestMemberDataForExtensionsString))]
    public void IsCasingStyleValid(
        bool expected,
        string input,
        CasingStyle casingStyle)
        => Assert.Equal(expected, input.IsCasingStyleValid(casingStyle));

    [Theory]
    [InlineData(false, "Hest")]
    [InlineData(false, "2675972")]
    [InlineData(true, "26759722")]
    public void IsCompanyCvrNumber(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsCompanyCvrNumber());

    [Theory]
    [InlineData(false, "Hest")]
    [InlineData(false, "101342617")]
    [InlineData(true, "1013426178")]
    public void IsCompanyPNumber(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsCompanyPNumber());

    [Theory]
    [InlineData(false, "Hest")]
    [InlineData(false, "240300-7260")]
    [InlineData(true, "240300-7261")]
    [InlineData(true, "2403007261")]
    [InlineData(true, "240300/7261")]
    [InlineData(true, "240300.7261")]
    [InlineData(true, "240300:7261")]
    [InlineData(true, "240300 7261")]
    public void IsPersonCprNumber(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsPersonCprNumber());

    [Theory]
    [InlineData(false, "Hest")]
    [InlineData(false, "Hest@gris")]
    [InlineData(true, "Hest@gris.dk")]
    [InlineData(true, "user@example.photography")]
    [InlineData(true, "user@example.international")]
    [InlineData(false, "user@example.aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
    public void IsEmailAddress(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsEmailAddress());

    [Theory]
    [InlineData(true, "http://dr.dk")]
    [InlineData(true, "https://dr.dk")]
    [InlineData(true, "ftp://dr.dk")]
    [InlineData(true, "file://c:/temp/file.txt")]
    [InlineData(true, "opc.tcp://milo.digitalpetri.com:62541/milo")]
    [InlineData(true, "http://192.168.1.1:8080")]
    [InlineData(true, "https://[::1]")]
    [InlineData(false, "httpx://dr.dk")]
    [InlineData(false, "not-a-uri")]
    [InlineData(false, "http://1231.0.0.1:8080")]
    [InlineData(false, "opc.tcp://999.999.999.999:4840")]
    [InlineData(true, "http://dr.dk:65535")]
    [InlineData(false, "http://dr.dk:65536")]
    public void IsUri(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsUri());

    [Theory]
    [InlineData(true, "http://dr.dk")]
    [InlineData(true, "https://dr.dk")]
    [InlineData(true, "http://192.168.1.1:8080")]
    [InlineData(true, "https://[::1]")]
    [InlineData(false, "ftp://dr.dk")]
    [InlineData(false, "opc.tcp://milo.digitalpetri.com:62541/milo")]
    [InlineData(false, "not-a-uri")]
    [InlineData(false, "http://999.999.999.999:8080")]
    [InlineData(false, "https://1231.0.0.1")]
    [InlineData(false, "https://dr.dk:65536")]
    public void IsUriHttpOrHttps(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsUriHttpOrHttps());

    [Theory]
    [InlineData(true, "opc.tcp://milo.digitalpetri.com:62541/milo")]
    [InlineData(true, "opc.tcp://192.168.1.1:4840")]
    [InlineData(true, "opc.tcp://[::1]:4840")]
    [InlineData(false, "http://dr.dk")]
    [InlineData(false, "https://dr.dk")]
    [InlineData(false, "not-a-uri")]
    [InlineData(false, "opc.tcp://1231.0.0.1:4840")]
    [InlineData(false, "opc.tcp://999.999.999.999:4840")]
    [InlineData(false, "opc.tcp://192.168.1.1:65536")]
    public void IsUriOpcTcp(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsUriOpcTcp());

    [Theory]
    [InlineData(true, "localhost")]
    [InlineData(true, "server01")]
    [InlineData(true, "dr.dk")]
    [InlineData(true, "opcua.demo-this.com")]
    [InlineData(true, "example.com.")]
    [InlineData(true, "a.b.c.d.e.f")]
    [InlineData(true, "xn--mnchen-3ya.de")]
    [InlineData(true, "host123")]
    [InlineData(false, "")]
    [InlineData(false, " ")]
    [InlineData(false, "-leadinghyphen.com")]
    [InlineData(false, "trailinghyphen-.com")]
    [InlineData(false, "under_score.com")]
    [InlineData(false, "double..dot.com")]
    [InlineData(false, "space in.host")]
    [InlineData(false, "münchen.de")]
    [InlineData(false, "192.168.0.27")]
    [InlineData(false, "1.2.3.4")]
    [InlineData(false, "123")]
    [InlineData(false, "example.123")]
    public void IsHostName(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsHostName());

    [Theory]
    [InlineData(true, "192.168.0.27")]
    [InlineData(true, "0.0.0.0")]
    [InlineData(true, "255.255.255.255")]
    [InlineData(true, "10.0.0.1")]
    [InlineData(true, "192.168.0.0")]
    [InlineData(false, "1")]
    [InlineData(false, "256.0.0.1")]
    [InlineData(false, "192.168.0.027")]
    [InlineData(false, "192.168.00.27")]
    [InlineData(false, "01.2.3.4")]
    [InlineData(false, "0xC0.168.0.27")]
    [InlineData(false, "192.168.0.0x1b")]
    [InlineData(false, "192.168.0.27 ")]
    [InlineData(false, "192.168.0.")]
    [InlineData(false, "1.2.3.4.5")]
    [InlineData(false, "::1")]
    [InlineData(false, "opcua.demo-this.com")]
    [InlineData(false, "")]
    public void IsIPv4Address(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsIPv4Address());

    [Theory]
    [InlineData(true, "::1")]
    [InlineData(true, "2001:db8::ff00:42:8329")]
    [InlineData(true, "fe80::1")]
    [InlineData(true, "::")]
    [InlineData(true, "1:2:3:4:5:6:7:8")]
    [InlineData(true, "fe80::1%eth0")]
    [InlineData(true, "fe80::1%1")]
    [InlineData(true, "::ffff:192.168.0.27")]
    [InlineData(false, "192.168.0.27")]
    [InlineData(false, "[::1]")]
    [InlineData(false, "[::1]:80")]
    [InlineData(false, "fe80::1%")]
    [InlineData(false, "::ffff:192.168.0.027")]
    [InlineData(false, "1::2::3")]
    [InlineData(false, "1:2:3:4:5:6:7")]
    [InlineData(false, "::1/64")]
    [InlineData(false, " ::1")]
    [InlineData(false, "opcua.demo-this.com")]
    [InlineData(false, "")]
    public void IsIPv6Address(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsIPv6Address());

    [Theory]
    [InlineData(true, "192.168.0.27")]
    [InlineData(true, "::1")]
    [InlineData(true, "2001:db8::ff00:42:8329")]
    [InlineData(false, "opcua.demo-this.com")]
    [InlineData(false, "256.0.0.1")]
    [InlineData(false, "192.168.0.027")]
    [InlineData(false, "[::1]:80")]
    [InlineData(false, "")]
    public void IsIPAddress(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsIPAddress());

    [Theory]
    [InlineData(true, "1")]
    [InlineData(true, "80")]
    [InlineData(true, "443")]
    [InlineData(true, "8080")]
    [InlineData(true, "65535")]
    [InlineData(false, "0")]
    [InlineData(false, "65536")]
    [InlineData(false, "")]
    [InlineData(false, "abc")]
    [InlineData(false, "-1")]
    [InlineData(false, "8080.5")]
    public void IsPort(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsPort());

    [Theory]
    [InlineData(true, "AA:BB:CC:DD:EE:FF")]
    [InlineData(true, "aa:bb:cc:dd:ee:ff")]
    [InlineData(true, "AA-BB-CC-DD-EE-FF")]
    [InlineData(true, "aa-bb-cc-dd-ee-ff")]
    [InlineData(true, "AABB.CCDD.EEFF")]
    [InlineData(true, "aabb.ccdd.eeff")]
    [InlineData(true, "AABBCCDDEEFF")]
    [InlineData(true, "aabbccddeeff")]
    [InlineData(false, "AA:BB:CC:DD:EE")]
    [InlineData(false, "AA:BB:CC:DD:EE:FF:00")]
    [InlineData(false, "GG:BB:CC:DD:EE:FF")]
    [InlineData(false, "AA BB CC DD EE FF")]
    [InlineData(false, "")]
    public void IsMacAddress(
        bool expected,
        string input)
        => Assert.Equal(expected, input.IsMacAddress());

    [Theory]
    [InlineData(true, "example.com")]
    [InlineData(true, "8.8.8.8")]
    [InlineData(true, "[2001:4860:4860::8888]")]
    [InlineData(false, "localhost")]
    [InlineData(false, "LOCALHOST.")]
    [InlineData(false, "api.localhost")]
    [InlineData(false, "127.0.0.1")]
    [InlineData(false, "[::1]")]
    [InlineData(false, "192.168.0.27")]
    [InlineData(false, "not a host")]
    [InlineData(false, "")]
    [InlineData(false, null)]
    public void IsRemoteHost(
        bool expected,
        string? input)
    {
        // Act
        var actual = input!.IsRemoteHost();

        // Assert
        Assert.Equal(expected, actual);
    }
}