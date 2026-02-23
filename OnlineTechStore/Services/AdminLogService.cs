using OnlineTechStore.Models;
using OnlineTechStore.Services.Interface;

namespace OnlineTechStore.Services
{
    public class AdminLogService : IAdminLogService
    {
        private readonly AuthDbContext _context;
        public AdminLogService(AuthDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(string adminUserId, string action, string entityName, int? entityId, string details)
        {
            var log = new AdminActionLog
            {
                AdminUserId = adminUserId,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                Details = details
            };
            _context.AdminActionLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}
