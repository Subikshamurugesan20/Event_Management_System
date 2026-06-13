using System;
using System.Collections.Generic;
namespace EMS.Features.Authentication.Records;
public record LoginResult(bool IsSuccess, 
    string Message, 
    string Role, 
    int UserId,
    int ClientId, 
    string Username);
