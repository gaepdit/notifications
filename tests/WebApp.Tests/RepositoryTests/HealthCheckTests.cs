using Microsoft.EntityFrameworkCore;
using WebApp.Database;
using WebApp.DataModels;

namespace WebApp.Tests.RepositoryTests;

[TestFixture]
public class HealthCheckTests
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
    public async Task DbAvailable_IfAvailable()
    {
        // Act
        var results = await _dbContext.DbAvailable();

        // Assert
        results.Should().BeTrue();
    }
}
