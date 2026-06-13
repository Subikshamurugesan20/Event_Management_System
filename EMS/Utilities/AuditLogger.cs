using EMS.Features.AuditLogs.Services;
using EMS.Infrastructure.Database;

namespace EMS.Utilities;

public static class AuditLogger
{
    public static void Log(string user, string action)
    {
        DataStore.AuditLogs.Add(new AuditLogEntry { LogId = DataStore.AuditLogs.Count + 1, User = user, Action = action, DateTime = DateTime.Now });
    }
}
