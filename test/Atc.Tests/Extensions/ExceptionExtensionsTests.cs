// ReSharper disable LocalizableElement
// ReSharper disable NotResolvedInText
namespace Atc.Tests.Extensions;

[SuppressMessage("Usage", "CA2201:Do not raise reserved exception types", Justification = "OK.")]
[SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S3928:Parameter names used into ArgumentException constructors should match an existing one ", Justification = "OK.")]
public class ExceptionExtensionsTests
{
    [Fact]
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    public void GetMessage_ArgumentException()
    {
        const string defaultMessage = "Value does not fall within the expected range.";
        const string defaultMessageWithExceptionName = "Argument: Value does not fall within the expected range.";

        // 1 parameter
        Assert.Equal(
            defaultMessage,
            new ArgumentException().GetMessage());
        Assert.Equal(
            "Test",
            new ArgumentException("Test").GetMessage());
        Assert.Equal(
            defaultMessage,
            new ArgumentException().GetMessage(includeInnerMessage: true));
        Assert.Equal(
            "Test",
            new ArgumentException("Test").GetMessage(includeInnerMessage: true));
        Assert.Equal(
            defaultMessageWithExceptionName,
            new ArgumentException().GetMessage(includeInnerMessage: true, includeExceptionName: true));
        Assert.Equal(
            "Argument: Test",
            new ArgumentException("Test").GetMessage(includeInnerMessage: true, includeExceptionName: true));

        // 2 parameter
        Assert.Equal(
            "Test",
            new ArgumentException("Test", new ArgumentException()).GetMessage());
        Assert.Equal(
            "Test",
            new ArgumentException("Test", new ArgumentException("Test2")).GetMessage());
        Assert.Equal(
            "Test # " + defaultMessage,
            new ArgumentException("Test", new ArgumentException()).GetMessage(includeInnerMessage: true));
        Assert.Equal(
            "Test # Test2",
            new ArgumentException("Test", new ArgumentException("Test2")).GetMessage(includeInnerMessage: true));
        Assert.Equal(
            "Argument: Test # " + defaultMessageWithExceptionName,
            new ArgumentException("Test", new ArgumentException()).GetMessage(includeInnerMessage: true, includeExceptionName: true));
        Assert.Equal(
            "Argument: Test # Argument: Test2",
            new ArgumentException("Test", new ArgumentException("Test2")).GetMessage(includeInnerMessage: true, includeExceptionName: true));

        // 3 parameter
        Assert.Equal(
            "Test (Parameter 'paramName')",
            new ArgumentException("Test", "paramName", new ArgumentException()).GetMessage());
        Assert.Equal(
            "Test (Parameter 'paramName')",
            new ArgumentException("Test", "paramName", new ArgumentException("Test2")).GetMessage());
        Assert.Equal(
            "Test (Parameter 'paramName') # " + defaultMessage,
            new ArgumentException("Test", "paramName", new ArgumentException()).GetMessage(includeInnerMessage: true));
        Assert.Equal(
            "Test (Parameter 'paramName') # Test2",
            new ArgumentException("Test", "paramName", new ArgumentException("Test2")).GetMessage(includeInnerMessage: true));
        Assert.Equal(
            "Argument: Test (Parameter 'paramName') # " + defaultMessageWithExceptionName,
            new ArgumentException("Test", "paramName", new ArgumentException()).GetMessage(includeInnerMessage: true, includeExceptionName: true));
        Assert.Equal(
            "Argument: Test (Parameter 'paramName') # Argument: Test2",
            new ArgumentException("Test", "paramName", new ArgumentException("Test2")).GetMessage(includeInnerMessage: true, includeExceptionName: true));
    }

    [Theory]
    [InlineData("mySuper", "myArray", "myArg", "mySuper")]
    public void GetMessage(
        string expected,
        string message1,
        string message2,
        string message3)
    {
        // Arrange
        var exception1 = new ArrayTypeMismatchException(message1);
        var exception2 = new ArgumentException(message2, exception1);
        var input = new Exception(message3, exception2);

        // Act
        var actual = input.GetMessage();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("mySuper", "myArray", "myArg", "mySuper", false)]
    [InlineData("mySuper # myArg # myArray", "myArray", "myArg", "mySuper", true)]
    public void GetMessage_IncludeInnerMessage(
        string expected,
        string message1,
        string message2,
        string message3,
        bool includeInnerMessage)
    {
        // Arrange
        var exception1 = new ArrayTypeMismatchException(message1);
        var exception2 = new ArgumentException(message2, exception1);
        var input = new Exception(message3, exception2);

        // Act
        var actual = input.GetMessage(includeInnerMessage);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("mySuper", "myArray", "myArg", "mySuper", false, false)]
    [InlineData("mySuper # myArg # myArray", "myArray", "myArg", "mySuper", true, false)]
    [InlineData("Exception: mySuper", "myArray", "myArg", "mySuper", false, true)]
    [InlineData("Exception: mySuper # Argument: myArg # ArrayTypeMismatch: myArray", "myArray", "myArg", "mySuper", true, true)]
    public void GetMessage_IncludeInnerMessage_IncludeExceptionName(
        string expected,
        string message1,
        string message2,
        string message3,
        bool includeInnerMessage,
        bool includeExceptionName)
    {
        // Arrange
        var exception1 = new ArrayTypeMismatchException(message1);
        var exception2 = new ArgumentException(message2, exception1);
        var input = new Exception(message3, exception2);

        // Act
        var actual = input.GetMessage(includeInnerMessage, includeExceptionName);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("myArray", "myArray", "myArg", "mySuper")]
    public void GetLastInnerMessage(
        string expected,
        string message1,
        string message2,
        string message3)
    {
        // Arrange
        var exception1 = new ArrayTypeMismatchException(message1);
        var exception2 = new ArgumentException(message2, exception1);
        var input = new Exception(message3, exception2);

        // Act
        var actual = input.GetLastInnerMessage();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("myArray", "myArray", "myArg", "mySuper", false)]
    [InlineData("ArrayTypeMismatch: myArray", "myArray", "myArg", "mySuper", true)]
    public void GetLastInnerMessage_IncludeExceptionName(
        string expected,
        string message1,
        string message2,
        string message3,
        bool includeExceptionName)
    {
        // Arrange
        var exception1 = new ArrayTypeMismatchException(message1);
        var exception2 = new ArgumentException(message2, exception1);
        var input = new Exception(message3, exception2);

        // Act
        var actual = input.GetLastInnerMessage(includeExceptionName);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("mySuper#myArg#myArray#", "myArray", "myArg", "mySuper")]
    public void Flatten(
        string expected,
        string message1,
        string message2,
        string message3)
    {
        // Arrange
        expected = expected.Replace("#", Environment.NewLine, StringComparison.Ordinal);
        var exception1 = new ArrayTypeMismatchException(message1);
        var exception2 = new ArgumentException(message2, exception1);
        var input = new Exception(message3, exception2);

        // Act
        var actual = input.Flatten();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Hallo#mySuper#myArg#myArray#", "Hallo", "myArray", "myArg", "mySuper")]
    public void Flatten_Message(
        string expected,
        string message0,
        string message1,
        string message2,
        string message3)
    {
        // Arrange
        expected = expected.Replace("#", Environment.NewLine, StringComparison.Ordinal);
        var exception1 = new ArrayTypeMismatchException(message1);
        var exception2 = new ArgumentException(message2, exception1);
        var input = new Exception(message3, exception2);

        // Act
        var actual = input.Flatten(message0);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Hallo#mySuper#myArg#myArray#", "Hallo", "myArray", "myArg", "mySuper", false)]
    [InlineData("Hallo#mySuper#myArg#myArray#", "Hallo", "myArray", "myArg", "mySuper", true)]
    public void Flatten_Message_IncludeStackTrace(
        string expected,
        string message0,
        string message1,
        string message2,
        string message3,
        bool includeStackTrace)
    {
        // Arrange
        expected = expected.Replace("#", Environment.NewLine, StringComparison.Ordinal);
        var exception1 = new ArrayTypeMismatchException(message1);
        var exception2 = new ArgumentException(message2, exception1);
        var input = new Exception(message3, exception2);

        // Act
        var actual = input.Flatten(message0, includeStackTrace);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(
        @"<System.Exception>
  <Message>mySuper</Message>
  <System.ArgumentException>
    <Message>myArg</Message>
    <System.ArrayTypeMismatchException>
      <Message>myArray</Message>
    </System.ArrayTypeMismatchException>
  </System.ArgumentException>
</System.Exception>",
        "myArray",
        "myArg",
        "mySuper")]
    public void ToXml(
        string expected,
        string message1,
        string message2,
        string message3)
    {
        // Arrange
        var exception1 = new ArrayTypeMismatchException(message1);
        var exception2 = new ArgumentException(message2, exception1);
        var input = new Exception(message3, exception2);

        // Act
        var actual = input.ToXml();

        // Assert
        Assert.Equal(expected.EnsureEnvironmentNewLines(), actual.ToStringNormalized());
    }

    [Fact]
    public void FindInnerException_FindsTheExceptionItself()
    {
        // Arrange
        var exception = new InvalidOperationException("outer");

        // Act
        var actual = exception.FindInnerException<InvalidOperationException>();

        // Assert
        Assert.Same(exception, actual);
    }

    [Fact]
    public void FindInnerException_FindsANestedException()
    {
        // Arrange
        var socketException = new System.Net.Sockets.SocketException();
        var exception = new InvalidOperationException("outer", new IOException("middle", socketException));

        // Act
        var actual = exception.FindInnerException<System.Net.Sockets.SocketException>();

        // Assert
        Assert.Same(socketException, actual);
    }

    [Fact]
    public void FindInnerException_SearchesAllInnerExceptionsOfAnAggregate()
    {
        // Arrange
        var timeoutException = new TimeoutException("second");
        var exception = new AggregateException(new InvalidOperationException("first"), timeoutException);

        // Act
        var actual = exception.FindInnerException<TimeoutException>();

        // Assert
        Assert.Same(timeoutException, actual);
    }

    [Fact]
    public void FindInnerException_NoMatch_ReturnsNull()
    {
        // Arrange
        var exception = new InvalidOperationException("outer", new ArgumentException("inner"));

        // Act & Assert
        Assert.Null(exception.FindInnerException<TimeoutException>());
    }

    [Fact]
    public void HasInnerException()
    {
        // Arrange
        var exception = new InvalidOperationException("outer", new ArgumentNullException("inner"));

        // Act & Assert
        Assert.True(exception.HasInnerException<ArgumentException>());
        Assert.False(exception.HasInnerException<TimeoutException>());
    }

    [Theory]
    [MemberData(nameof(TransientNetworkErrors))]
    public void IsTransientNetworkError(
        bool expected,
        Exception exception)
    {
        // Act
        var actual = exception.IsTransientNetworkError();

        // Assert
        Assert.Equal(expected, actual);
    }

    public static TheoryData<bool, Exception> TransientNetworkErrors()
        => new()
        {
            { true, new System.Net.Sockets.SocketException() },
            { true, new TimeoutException() },
            { true, new IOException("The connection was reset.", new System.Net.Sockets.SocketException()) },
            { true, new HttpRequestException("Connection failed.", new IOException("The connection was reset.")) },
            { true, new HttpRequestException(HttpRequestError.ConnectionError, "Connection refused.") },
            { true, new HttpRequestException(HttpRequestError.NameResolutionError, "No such host.") },
            { true, new HttpIOException(HttpRequestError.ResponseEnded, "The response ended prematurely.") },
            { true, new HttpRequestException("Bad gateway.", null, HttpStatusCode.BadGateway) },
            { false, new IOException("There is not enough space on the disk.") },
            { false, new EndOfStreamException() },
            { false, new HttpRequestException("Response status code does not indicate success.") },
            { false, new HttpRequestException("Unauthorized.", null, HttpStatusCode.Unauthorized) },
            { false, new HttpRequestException("The SSL connection could not be established.", new System.Security.Authentication.AuthenticationException("The remote certificate is invalid.")) },
            { false, new HttpRequestException(HttpRequestError.SecureConnectionError, "The SSL connection could not be established.") },
            { false, new HttpIOException(HttpRequestError.InvalidResponse, "Invalid response.") },
            { true, new HttpRequestException("Unavailable.", null, HttpStatusCode.ServiceUnavailable) },
            { true, new TaskCanceledException("Timed out.", new TimeoutException()) },
            { true, new InvalidOperationException("outer", new HttpRequestException("inner", new System.Net.Sockets.SocketException())) },
            { false, new HttpRequestException("Not found.", null, HttpStatusCode.NotFound) },
            { false, new FileNotFoundException() },
            { false, new DirectoryNotFoundException() },
            { false, new TaskCanceledException() },
            { false, new InvalidOperationException() },
        };
}