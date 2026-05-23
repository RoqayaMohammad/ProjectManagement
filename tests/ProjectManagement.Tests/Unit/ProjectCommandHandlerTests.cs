using FluentAssertions;
using Moq;
using ProjectManagement.Application.Common.Exceptions;
using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Features.Projects.Commands;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Interfaces;
using Xunit;

namespace ProjectManagement.Tests.Unit;

public class CreateProjectCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();
    private readonly Mock<IProjectRepository> _projectRepo = new();

    public CreateProjectCommandHandlerTests()
    {
        _unitOfWork.Setup(u => u.Projects).Returns(_projectRepo.Object);
        _currentUser.Setup(c => c.UserId).Returns(Guid.NewGuid());
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesProject()
    {
        // Arrange
        var handler = new CreateProjectCommandHandler(_unitOfWork.Object, _currentUser.Object);
        var command = new CreateProjectCommand("Test Project", "Description");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Test Project");
        result.Description.Should().Be("Description");
        _projectRepo.Verify(r => r.AddAsync(It.IsAny<Project>(), default), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }
}

public class DeleteProjectCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();
    private readonly Mock<IProjectRepository> _projectRepo = new();
    private readonly Guid _userId = Guid.NewGuid();

    public DeleteProjectCommandHandlerTests()
    {
        _unitOfWork.Setup(u => u.Projects).Returns(_projectRepo.Object);
        _currentUser.Setup(c => c.UserId).Returns(_userId);
    }

    [Fact]
    public async Task Handle_OwnProject_DeletesSuccessfully()
    {
        // Arrange
        var project = new Project { Id = Guid.NewGuid(), OwnerId = _userId };
        _projectRepo.Setup(r => r.GetByIdAsync(project.Id, default)).ReturnsAsync(project);

        var handler = new DeleteProjectCommandHandler(_unitOfWork.Object, _currentUser.Object);

        // Act
        await handler.Handle(new DeleteProjectCommand(project.Id), CancellationToken.None);

        // Assert
        _projectRepo.Verify(r => r.DeleteAsync(project, default), Times.Once);
    }

    [Fact]
    public async Task Handle_OtherUsersProject_ThrowsUnauthorizedException()
    {
        // Arrange
        var project = new Project { Id = Guid.NewGuid(), OwnerId = Guid.NewGuid() }; // different owner
        _projectRepo.Setup(r => r.GetByIdAsync(project.Id, default)).ReturnsAsync(project);

        var handler = new DeleteProjectCommandHandler(_unitOfWork.Object, _currentUser.Object);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(
            () => handler.Handle(new DeleteProjectCommand(project.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_NonExistentProject_ThrowsNotFoundException()
    {
        // Arrange
        _projectRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Project?)null);

        var handler = new DeleteProjectCommandHandler(_unitOfWork.Object, _currentUser.Object);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new DeleteProjectCommand(Guid.NewGuid()), CancellationToken.None));
    }
}
