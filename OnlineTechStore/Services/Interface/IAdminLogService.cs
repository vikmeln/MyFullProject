namespace OnlineTechStore.Services.Interface
{
    public interface IAdminLogService
    {
        Task LogAsync(string adminUserId, string action, string entityName, int? entityId, string details);
    }
}
