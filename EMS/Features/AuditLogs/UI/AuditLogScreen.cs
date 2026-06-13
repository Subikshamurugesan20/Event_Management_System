using System;
using System.Collections.Generic;
using EMS.Infrastructure.Database;
using EMS.Utilities;

namespace EMS.Features.AuditLogs.UI;

public class AuditLogScreen
{
    public void Show()
    {
        List<string[]> rows = new List<string[]>();
        for (int i = 0; i < DataStore.AuditLogs.Count; i++) rows.Add(new[] 
        { 
            DataStore.AuditLogs[i].LogId.ToString(), 
            DataStore.AuditLogs[i].User,
            DataStore.AuditLogs[i].Action,
            DataStore.AuditLogs[i].DateTime.ToString("dd-MM-yyyy hh:mm tt") });
        ConsoleScreen.Table("Audit Logs", new[] { "Log ID", "User", "Action", "Date & Time" }, rows);
    }
}
