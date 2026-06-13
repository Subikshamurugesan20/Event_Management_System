using System;
using System.Collections.Generic;
namespace EMS.Features.Authentication.DTOs;
public class LoginDto 
{
    public string UsernameOrEmail { get; set; } = string.Empty; 
    public string Password { get; set; } = string.Empty; }
public class RegisterClientDto 
{ 
    public string Name        { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Email       { get; set; } = string.Empty; 
    public string Mobile      { get; set; } = string.Empty;
    public string City        { get; set; } = string.Empty;
    public string Username    { get; set; } = string.Empty;
    public string Password    { get; set; } = string.Empty;
}
