using Microsoft.EntityFrameworkCore;
using OnlineTechStore.Services;

namespace OnlineTechStore.Tests.Services
{
    public class AdminLogServiceTests
    {
        private AuthDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AuthDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AuthDbContext(options);
        }

        [Fact]
        public async Task LogAsync_ShouldCreateLogRecord()
        {
            var context = GetDbContext();
            var service = new AdminLogService(context);
            await service.LogAsync(
                adminUserId: "admin1",
                action: "CreateProduct",
                entityName: "Product",
                entityId: 5,
                details: "Создан товар iPhone"
            );
            var log = await context.AdminActionLogs.FirstOrDefaultAsync();
            Assert.NotNull(log);
            Assert.Equal("admin1", log.AdminUserId);
            Assert.Equal("CreateProduct", log.Action);
            Assert.Equal("Product", log.EntityName);
            Assert.Equal(5, log.EntityId);
            Assert.Equal("Создан товар iPhone", log.Details);
        }
    }
}
