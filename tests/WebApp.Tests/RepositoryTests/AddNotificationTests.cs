using Microsoft.EntityFrameworkCore;
using WebApp.Database;
using WebApp.DataModels;

namespace WebApp.Tests.RepositoryTests;

[TestFixture]
public class AddNotificationTests
{
    private AppDbContext _dbContext;

    [SetUp]
    public async Task Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "RepositoryTest")
            .Options;

        _dbContext = new AppDbContext(options);
        await _dbContext.Database.EnsureCreatedAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        await _dbContext.Database.EnsureDeletedAsync();
        await _dbContext.DisposeAsync();
    }

    [Test]
    public async Task HappyPath_ReturnsSuccess()
    {
        // Arrange
        var resource = new CreateNotificationDto
        {
            Message = "Test message",
            DisplayStart = DateTime.Now.AddDays(-1),
            DisplayEnd = DateTime.Now.AddDays(1),
        };

        // Act
        var (notification, errors) = await _dbContext.AddNotification(resource);

        // Assert
        using var scope = new AssertionScope();

        notification.Should().NotBeNull();
        errors.Should().BeEmpty();

        notification.Should().BeOfType<Notification>();
        notification.Should().NotBeNull();
        notification.Message.Should().Be(resource.Message);

        var current = await _dbContext.GetCurrentNotificationsAsync();
        current.Should().Contain(notification);
    }

    [Test]
    public async Task EmptyMessage_ReturnsBadRequest()
    {
        // Arrange
        var resource = new CreateNotificationDto
        {
            Message = "",
            DisplayStart = DateTime.Now.AddDays(-1),
            DisplayEnd = DateTime.Now.AddDays(1),
        };

        // Act
        var (notification, errors) = await _dbContext.AddNotification(resource);

        // Assert
        using var scope = new AssertionScope();
        notification.Should().BeNull();
        errors.Should().NotBeEmpty();
    }

    [Test]
    public async Task InvalidDates_ReturnsBadRequest()
    {
        // Arrange
        var resource = new CreateNotificationDto
        {
            Message = "Test message",
            DisplayStart = DateTime.Now.AddDays(1),
            DisplayEnd = DateTime.Now.AddDays(-1),
        };

        // Act
        var (notification, errors) = await _dbContext.AddNotification(resource);

        // Assert
        using var scope = new AssertionScope();
        notification.Should().BeNull();
        errors.Should().NotBeEmpty();
    }

    [Test]
    public async Task EndDateInPast_ReturnsBadRequest()
    {
        // Arrange
        var resource = new CreateNotificationDto
        {
            Message = "Test message",
            DisplayStart = DateTime.Now.AddDays(-2),
            DisplayEnd = DateTime.Now.AddDays(-1),
        };

        // Act
        var (notification, errors) = await _dbContext.AddNotification(resource);

        // Assert
        using var scope = new AssertionScope();
        notification.Should().BeNull();
        errors.Should().NotBeEmpty();
    }
}
