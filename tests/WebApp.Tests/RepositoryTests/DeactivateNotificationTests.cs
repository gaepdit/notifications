using Microsoft.EntityFrameworkCore;
using WebApp.Database;
using WebApp.DataModels;

namespace WebApp.Tests.RepositoryTests;

[TestFixture]
public class DeactivateNotificationTests
{
    private AppDbContext _dbContext;

    [SetUp]
    public async Task Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "RepositoryTest")
            .UseAsyncSeeding((context, _, _) => TestData.TestData.SeedDataAsync(context))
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
        var create = new CreateNotificationDto
        {
            Message = "Test message",
            DisplayStart = DateTime.Now.AddDays(-1),
            DisplayEnd = DateTime.Now.AddDays(1),
        };
        var (newNotification, _) = await _dbContext.AddNotification(create);
        var request = new DeactivateNotificationDto { Id = newNotification!.Id };

        // Act
        var result = await _dbContext.DeactivateNotification(request);

        // Assert
        using var scope = new AssertionScope();

        result.Notification.Should().Be(newNotification with { Active = false });
        result.Errors.Should().BeEmpty();
    }

    [Test]
    public async Task MissingId_ReturnsNotFound()
    {
        // Arrange
        var request = new DeactivateNotificationDto { Id = Guid.NewGuid() };

        // Act
        var (notification, errors) = await _dbContext.DeactivateNotification(request);

        // Assert
        using var scope = new AssertionScope();
        notification.Should().BeNull();
        errors.Should().NotBeEmpty();
    }

    [Test]
    public async Task InactiveNotification_ReturnsBadRequest()
    {
        // Arrange
        var request = new DeactivateNotificationDto { Id = TestData.TestData.InactiveNotificationId };

        // Act
        var (notification, errors) = await _dbContext.DeactivateNotification(request);

        // Assert
        using var scope = new AssertionScope();
        notification.Should().BeNull();
        errors.Should().NotBeEmpty();
    }

    [Test]
    public async Task ExpiredNotification_ReturnsBadRequest()
    {
        // Arrange
        var request = new DeactivateNotificationDto { Id = TestData.TestData.ExpiredNotificationId };

        // Act
        var (notification, errors) = await _dbContext.DeactivateNotification(request);

        // Assert
        using var scope = new AssertionScope();
        notification.Should().BeNull();
        errors.Should().NotBeEmpty();
    }
}
