using System;
using System.Collections.Generic;
namespace EMS.Features.Authentication.Models;

public class LoginSession
{
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime LoginTime { get; set; }
}
