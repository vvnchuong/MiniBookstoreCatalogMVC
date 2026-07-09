using Microsoft.EntityFrameworkCore;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.Models;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Services;

public interface IAuditLogService
{
    Task LogAsync(string action, string entityName, string? entityId, string result, string? note = null);
    Task<List<AuditLogListItemViewModel>> SearchAsync(string? userName, string? action, string? result, DateTime? fromDate, DateTime? toDate);
    Task<SecurityDashboardViewModel> GetSecurityStatsAsync();
}

public class AuditLogService : IAuditLogService
{
    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditLogService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task LogAsync(string action, string entityName, string? entityId, string result, string? note = null)
    {
        var http = _httpContextAccessor.HttpContext;

        var log = new AuditLog
        {
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            UserName = http?.User?.Identity?.Name ?? "Anonymous",
            IpAddress = http?.Connection?.RemoteIpAddress?.ToString(),
            Result = result,
            Note = note,
            CreatedAt = DateTime.Now
        };

        _context.AuditLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    public async Task<List<AuditLogListItemViewModel>> SearchAsync(
        string? userName, string? action, string? result, DateTime? fromDate, DateTime? toDate)
    {
        var query = _context.AuditLogs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(userName))
            query = query.Where(a => a.UserName != null && a.UserName.Contains(userName));
        if (!string.IsNullOrWhiteSpace(action))
            query = query.Where(a => a.Action.Contains(action));
        if (!string.IsNullOrWhiteSpace(result))
            query = query.Where(a => a.Result == result);
        if (fromDate.HasValue)
            query = query.Where(a => a.CreatedAt >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(a => a.CreatedAt <= toDate.Value);

        return await query.OrderByDescending(a => a.CreatedAt).Take(200)
            .Select(a => new AuditLogListItemViewModel
            {
                Id = a.Id, Action = a.Action, EntityName = a.EntityName, EntityId = a.EntityId,
                UserName = a.UserName, IpAddress = a.IpAddress, Result = a.Result,
                Note = a.Note, CreatedAt = a.CreatedAt
            }).ToListAsync();
    }

    public async Task<SecurityDashboardViewModel> GetSecurityStatsAsync()
    {
        var today = DateTime.Today;
        return new SecurityDashboardViewModel
        {
            AccessDeniedToday = await _context.AuditLogs.CountAsync(a => a.Action == "AccessDenied" && a.CreatedAt >= today),
            SensitiveActionsToday = await _context.AuditLogs.CountAsync(a => a.CreatedAt >= today &&
                (a.Action == "CreateBook" || a.Action == "EditBook" || a.Action == "SoftDeleteBook" || a.Action == "RestoreBook")),
            RejectedUploadsToday = await _context.AuditLogs.CountAsync(a => a.Action.Contains("UploadBookImage") &&
                a.Result == "Failed" && a.CreatedAt >= today)
        };
    }
}
