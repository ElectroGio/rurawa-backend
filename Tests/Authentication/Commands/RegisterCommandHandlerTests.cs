using Application.Abstractions.Services;
using Application.Authentication.Commands.Register;
using Domain.Abstractions;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Moq;
using Xunit;

namespace Tests.Authentication.Commands;

public class RegisterCommandHandlerTests
{
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<ICompanyRepository> _companyRepositoryMock;
    private readonly Mock<ISmsVerificationService> _smsVerificationServiceMock;
    private readonly RegisterCommandHandler _handler;

    public RegisterCommandHandlerTests()
    {
        var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            userStoreMock.Object, null, null, null, null, null, null, null, null);

        _jwtServiceMock = new Mock<IJwtService>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _companyRepositoryMock = new Mock<ICompanyRepository>();
        _smsVerificationServiceMock = new Mock<ISmsVerificationService>();

        _handler = new RegisterCommandHandler(
            _userManagerMock.Object,
            _jwtServiceMock.Object,
            _userRepositoryMock.Object,
            _companyRepositoryMock.Object,
            _smsVerificationServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidRequest_ReturnsAuthResponse()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var command = new RegisterCommand(
            "test@example.com",
            "Password123!",
            "John",
            "Doe",
            "12345678",
            "+1",
            "1234567890",
            companyId);

        var company = new Company("Test Company", "123456789", "IT", "Software", "10-50");

        _companyRepositoryMock.Setup(x => x.GetByIdAsync(companyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(company);

        _userManagerMock.Setup(x => x.FindByEmailAsync(command.Email))
            .ReturnsAsync((ApplicationUser?)null);

        _userRepositoryMock.Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), command.Password))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), "User"))
            .ReturnsAsync(IdentityResult.Success);

        _smsVerificationServiceMock.Setup(x => x.SendVerificationCodeAsync(
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync("123456");

        _userManagerMock.Setup(x => x.UpdateAsync(It.IsAny<ApplicationUser>()))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(x => x.GetRolesAsync(It.IsAny<ApplicationUser>()))
            .ReturnsAsync(new List<string> { "User" });

        _jwtServiceMock.Setup(x => x.GenerateAccessToken(
            It.IsAny<Guid>(),
            It.IsAny<string>(),
            It.IsAny<IEnumerable<string>>(),
            It.IsAny<IDictionary<string, string>>()))
            .Returns("access_token");

        _jwtServiceMock.Setup(x => x.GenerateRefreshToken())
            .Returns("refresh_token");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().Be("access_token");
        result.RefreshToken.Should().Be("refresh_token");
        result.Email.Should().Be(command.Email);
        result.Roles.Should().Contain("User");
        result.IsPhoneVerified.Should().BeFalse();

        _userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
        _smsVerificationServiceMock.Verify(x => x.SendVerificationCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CompanyNotFound_ThrowsException()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var command = new RegisterCommand(
            "test@example.com",
            "Password123!",
            "John",
            "Doe",
            "12345678",
            "+1",
            "1234567890",
            companyId);

        _companyRepositoryMock.Setup(x => x.GetByIdAsync(companyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Company?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(
            () => _handler.Handle(command, CancellationToken.None));

        exception.Message.Should().Contain("Company not found");
    }

    [Fact]
    public async Task Handle_EmailAlreadyExists_ThrowsException()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var command = new RegisterCommand(
            "test@example.com",
            "Password123!",
            "John",
            "Doe",
            "12345678",
            "+1",
            "1234567890",
            companyId);

        var company = new Company("Test Company", "123456789", "IT", "Software", "10-50");

        _companyRepositoryMock.Setup(x => x.GetByIdAsync(companyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(company);

        var existingUser = new ApplicationUser { Email = command.Email };
        _userManagerMock.Setup(x => x.FindByEmailAsync(command.Email))
            .ReturnsAsync(existingUser);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(
            () => _handler.Handle(command, CancellationToken.None));

        exception.Message.Should().Contain("already exists");
    }
}
