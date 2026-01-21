using Application.Abstractions.Services;
using Application.Authentication.Commands.VerifyPhone;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Authentication.Commands;

public class VerifyPhoneCommandHandlerTests
{
    private readonly Mock<ISmsVerificationService> _smsVerificationServiceMock;
    private readonly VerifyPhoneCommandHandler _handler;

    public VerifyPhoneCommandHandlerTests()
    {
        _smsVerificationServiceMock = new Mock<ISmsVerificationService>();
        _handler = new VerifyPhoneCommandHandler(_smsVerificationServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCode_ReturnsTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new VerifyPhoneCommand(userId, "123456");

        _smsVerificationServiceMock.Setup(x => x.ValidateVerificationCodeAsync(
            userId,
            command.Code,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        _smsVerificationServiceMock.Verify(x => x.ValidateVerificationCodeAsync(
            userId,
            command.Code,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidCode_ThrowsException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new VerifyPhoneCommand(userId, "999999");

        _smsVerificationServiceMock.Setup(x => x.ValidateVerificationCodeAsync(
            userId,
            command.Code,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(
            () => _handler.Handle(command, CancellationToken.None));

        exception.Message.Should().Contain("Invalid or expired");
    }
}
