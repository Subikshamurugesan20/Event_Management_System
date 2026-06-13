using System;
using System.Collections.Generic;
namespace EMS.Features.Client.DTOs;

public class ClientProfile
{
    public int ClientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string City { get; set; } = "Chennai";
    public string Username { get; set; } = string.Empty;
    public String Password { get; set; } = string.Empty;
}
