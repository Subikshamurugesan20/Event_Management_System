using System;
using System.Collections.Generic;
using EMS.Features.Client.DTOs;
using EMS.Infrastructure.Database;
using EMS.Infrastructure.StoredProcedures;

namespace EMS.Features.Client.Repositories;

public class ClientRepository
{
    private readonly ClientStoredProcedureRepository _storedProcedures = new ClientStoredProcedureRepository();

    public async Task<int> AddAsync(ClientProfile client)
    {
        //Console.WriteLine("Inserted");
        return await _storedProcedures.InsertClientAsync(client);
    }
    public int Add(ClientProfile client)
    {
        return AddAsync(client).GetAwaiter().GetResult();
    }

    public async Task<List<ClientProfile>> GetAllAsync()
    {
        return await _storedProcedures.GetAllClientsAsync();
    }

    public List<ClientProfile> GetAll()
    {
        return GetAllAsync().GetAwaiter().GetResult();
    }

    public ClientProfile? GetByUsername(string username)
    {
        try
        {
            var list = GetAll();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Username.Equals(
                        username,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return list[i];
                }
            }
        }
        catch
        {
            // Fallback to DataStore
        }
        for (int i = 0; i < DataStore.Clients.Count; i++)
        {
            Console.WriteLine(DataStore.Clients[i].Username);

            if (DataStore.Clients[i].Username.Equals(
                    username,
                    StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("FOUND IN DATASTORE");
                return DataStore.Clients[i];
            }
        }

        Console.WriteLine("NO MATCH FOUND");
        Console.ReadKey();

        return null;
    }
}

//    public int Add(ClientProfile client)
//    {
//        return AddAsync(client).GetAwaiter().GetResult();
//    }
//    public List<ClientProfile> GetAll()
//    {
//        return GetAllAsync().GetAwaiter().GetResult();
//    }
//}



//using EMS.Features.Client.DTOs;
//using EMS.Infrastructure.StoredProcedures;

//namespace EMS.Features.Client.Repositories;

//public class ClientRepository
//{
//    private readonly ClientStoredProcedureRepository _storedProcedures =
//        new ClientStoredProcedureRepository();

//    public async Task<int> AddAsync(ClientProfile client)
//    {
//        return await _storedProcedures.InsertClientAsync(client);
//    }

//    public int Add(ClientProfile client)
//    {
//        return AddAsync(client).GetAwaiter().GetResult();
//    }

//    public async Task<List<ClientProfile>> GetAllAsync()
//    {
//        return await _storedProcedures.GetAllClientsAsync();
//    }

//    public List<ClientProfile> GetAll()
//    {
//        return GetAllAsync().GetAwaiter().GetResult();
//    }
//}
