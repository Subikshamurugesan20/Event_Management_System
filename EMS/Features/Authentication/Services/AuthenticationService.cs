using System;
using System.Collections.Generic;
using EMS.Features.Authentication.DTOs;
using EMS.Features.Authentication.Records;
using EMS.Features.Authentication.Repositories;
using EMS.Features.Client.DTOs;
using EMS.Infrastructure.Database;
using EMS.Shared.Common;
using EMS.Features.Client.Repositories;

namespace EMS.Features.Authentication.Services;

public class AuthenticationService
{
    private readonly UserRepository _users = new UserRepository();

    public LoginResult Login(LoginDto dto)
    {
        SystemUser? user = _users.FindLogin(dto.UsernameOrEmail, dto.Password);
        if (user == null) return new LoginResult(false, "Invalid username or password.", string.Empty, 0, 0, string.Empty);
        return new LoginResult(true, "Login Successful.", user.Role, user.UserId, user.ClientId, user.Username);
    }

    //public void Register(RegisterClientDto dto)
    //{
    //    int id = DataStore.Clients.Count + 1;
    //    ClientProfile client = new ClientProfile { ClientId = id, Name = dto.Name, CompanyName = dto.Name + " Pvt Ltd", Email = dto.Email, Mobile = dto.Mobile, City = "Chennai", Username = dto.Username };
    //    ClientRepository clients = new ClientRepository();
    //    clients.Add(client);
    //    _users.Add(new SystemUser { UserId = DataStore.Users.Count + 1, ClientId = id, Name = dto.Name, Username = dto.Username, Email = dto.Email, Mobile = dto.Mobile, Password = dto.Password, Role = "Client" });
    //}


    public void Register(RegisterClientDto dto)
    {
        int id = DataStore.Clients.Count + 1;

        ClientProfile client = new ClientProfile
        {
            ClientId   = id,
            Name       = dto.Name,
            CompanyName = dto.CompanyName,
            Email      = dto.Email,
            Mobile     = dto.Mobile,
            City       = dto.City,
            Username   = dto.Username,
            Password   = dto.Password
        };

        ClientRepository clients = new ClientRepository();
        clients.Add(client);

        _users.Add(new SystemUser
        {
            UserId   = DataStore.Users.Count + 1,
            ClientId = id,
            Name     = dto.Name,
            Username = dto.Username,
            Email    = dto.Email,
            Mobile   = dto.Mobile,
            Password = dto.Password,
            Role     = "Client"
        });
    }
}
