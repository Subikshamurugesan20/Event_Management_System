using System;
using System.Collections.Generic;
namespace EMS.Features.AuditLogs.Services;
public class AuditLogEntry 
{ 
    public int LogId { get; set; } public string User { get; set; } = string.Empty; 
    public string Action { get; set; } = string.Empty; 
    public DateTime DateTime { get; set; } 
}
