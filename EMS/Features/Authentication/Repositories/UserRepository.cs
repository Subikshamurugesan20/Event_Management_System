//using EMS.Infrastructure.Database;
//using EMS.Infrastructure.StoredProcedures;
//using EMS.Shared.Common;

//namespace EMS.Features.Authentication.Repositories;

//public class UserRepository
//{
//    private readonly UserStoredProcedureRepository _storedProcedures = new UserStoredProcedureRepository();

//    public async Task<SystemUser?> FindLoginAsync(string usernameOrEmail, string password)
//    {
//        try
//        {
//            return await _storedProcedures.LoginAsync(usernameOrEmail, password);
//        }
//        catch
//        {
//            return FindLoginFromMemory(usernameOrEmail, password);
//        }
//    }

//    public SystemUser? FindLogin(string usernameOrEmail, string password)
//    {
//        return FindLoginAsync(usernameOrEmail, password).GetAwaiter().GetResult();
//    }

//    public async Task<int> AddAsync(SystemUser user)
//    {
//        try
//        {
//            return await _storedProcedures.InsertUserAsync(user);
//        }
//        catch
//        {
//            DataStore.Users.Add(user);
//            return 1;
//        }
//    }

//    public void Add(SystemUser user)
//    {
//        AddAsync(user).GetAwaiter().GetResult();
//    }

//    private static SystemUser? FindLoginFromMemory(string usernameOrEmail, string password)
//    {
//        for (int i = 0; i < DataStore.Users.Count; i++)
//        {
//            SystemUser user = DataStore.Users[i];
//            if ((user.Username.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase) ||
//                 user.Email.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase)) &&
//                user.Password == password)
//            {
//                return user;
//            }
//        }
//        return null;
//    }
//}


using System;
using System.Collections.Generic;
using EMS.Infrastructure.Database;
using EMS.Infrastructure.StoredProcedures;
using EMS.Shared.Common;

namespace EMS.Features.Authentication.Repositories;

public class UserRepository
{
    private readonly UserStoredProcedureRepository _storedProcedures =
        new UserStoredProcedureRepository();

    public async Task<SystemUser?> FindLoginAsync(string usernameOrEmail, string password)
    {
        try
        {
            return await _storedProcedures.LoginAsync(usernameOrEmail, password);
        }
        catch
        {
            return FindLoginFromMemory(usernameOrEmail, password);
        }
    }

    public SystemUser? FindLogin(string usernameOrEmail, string password)
    {
        return FindLoginAsync(usernameOrEmail, password)
            .GetAwaiter()
            .GetResult();
    }

    public async Task<int> AddAsync(SystemUser user)
    {
        try
        {
            return await _storedProcedures.InsertUserAsync(user);
        }
        catch
        {
            DataStore.Users.Add(user);
            return 1;
        }
    }

    public void Add(SystemUser user)
    {
        AddAsync(user).GetAwaiter().GetResult();
    }

    private static SystemUser? FindLoginFromMemory(string usernameOrEmail, string password)
    {
        return DataStore.Users.FirstOrDefault(x =>
            (x.Username.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase)
             || x.Email.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase))
            && x.Password == password);
    }
}
