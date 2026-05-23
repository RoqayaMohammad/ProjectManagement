using FluentAssertions;
using Moq;
using ProjectManagement.Application.Common.Exceptions;
using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Features.Auth.Commands;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;
using Xunit;

namespace ProjectManagement.Tests.Unit;

public class RegisterCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IJwtService> _jwtService = new();
    private readonly Mock<IUserRepository> _userRepo = new();

    public RegisterCommandHandlerTests()
    {
        _unitOfWork.Setup(u => u.Users).Returns(_userRepo.Object);
    }

    [Fact]
    public async Task Handle_NewEmail_ReturnsAuthResponse()
    {
        // Arrange
        _userRepo.Setup(r => r.ExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
        _jwtService.Setup(j => j.GenerateToken(It.IsAny<User>())).Returns("fake-jwt-token");

        var handler = new RegisterCommandHandler(_unitOfWork.Object, _jwtService.Object);
        var command = new RegisterCommand("John Doe", "john@example.com", "password123");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be("fake-jwt-token");
        result.Email.Should().Be("john@example.com");
        _userRepo.Verify(r => r.AddAsync(It.IsAny<User>(), default), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ThrowsConflictException()
    {
        // Arrange
        _userRepo.Setup(r => r.ExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(true);

        var handler = new RegisterCommandHandler(_unitOfWork.Object, _jwtService.Object);
        var command = new RegisterCommand("John Doe", "john@example.com", "password123");

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => handler.Handle(command, CancellationToken.None));
    }
}

public class LoginCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IJwtService> _jwtService = new();
    private readonly Mock<IUserRepository> _userRepo = new();

    public LoginCommandHandlerTests()
    {
        _unitOfWork.Setup(u => u.Users).Returns(_userRepo.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsToken()
    {
        // Arrange
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = "John Doe",
            Email = "john@example.com",
            PasswordHash = passwordHash
        };

        _userRepo.Setup(r => r.GetByEmailAsync("john@example.com", default)).ReturnsAsync(user);
        _jwtService.Setup(j => j.GenerateToken(user)).Returns("jwt-token");

        var handler = new LoginCommandHandler(_unitOfWork.Object, _jwtService.Object);
        var command = new LoginCommand("john@example.com", "password123");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Token.Should().Be("jwt-token");
    }

    [Fact]
    public async Task Handle_InvalidPassword_ThrowsUnauthorizedException()
    {
        // Arrange
        var user = new User
        {
            Email = "john@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correctpassword")
        };

        _userRepo.Setup(r => r.GetByEmailAsync("john@example.com", default)).ReturnsAsync(user);

        var handler = new LoginCommandHandler(_unitOfWork.Object, _jwtService.Object);
        var command = new LoginCommand("john@example.com", "wrongpassword");

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(
            () => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_NonExistentUser_ThrowsUnauthorizedException()
    {
        // Arrange
        _userRepo.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), default))
            .ReturnsAsync((User?)null);

        var handler = new LoginCommandHandler(_unitOfWork.Object, _jwtService.Object);
        var command = new LoginCommand("nobody@example.com", "password");

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(
            () => handler.Handle(command, CancellationToken.None));
    }
}
