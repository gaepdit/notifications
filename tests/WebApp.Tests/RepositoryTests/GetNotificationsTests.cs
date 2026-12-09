using Microsoft.EntityFrameworkCore;
using WebApp.Database;
using WebApp.DataModels;

namespace WebApp.Tests.RepositoryTests;

[TestFixture]
public class GetNotificationsTests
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
    public async Task GetCurrentNotifications()
    {
        // Arrange
        var expected = TestData.TestData.NotificationSeedItems.Where(e =>
            e.Active && e.DisplayStart < DateTime.Now && DateTime.Now < e.DisplayEnd);

        // Act
        var results = await _dbContext.GetCurrentNotificationsAsync();

        // Assert
        results.Should().BeEquivalentTo(expected);
    }

    [Test]
    public async Task GetFutureNotifications()
    {
        // Arrange
        var expected = TestData.TestData.NotificationSeedItems.Where(e =>
            e.Active && DateTime.Now < e.DisplayEnd);

        // Act
        var results = await _dbContext.GetCurrentAndFutureNotificationsAsync();

        // Assert
        results.Should().BeEquivalentTo(expected);
    }
}
