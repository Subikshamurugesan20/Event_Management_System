namespace EMS.Shared.Common;

public abstract class AppUser
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public abstract string DashboardTitle { get; }
}

public class SystemUser : AppUser
{
    public int ClientId { get; set; }
    public override string DashboardTitle { get { return Role + " Dashboard"; } }
}

public class SessionContext
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime LoginTime { get; set; }
    public int ClientId { get; set; }

    public void Clear()
    {
        UserId = 0;
        Username = string.Empty;
        Role = string.Empty;
        LoginTime = DateTime.MinValue;
        ClientId = 0;
    }
}
