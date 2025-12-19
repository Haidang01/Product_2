using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace WebAPI.Configuration.Authorization;

public class PermissionRequirement : IAuthorizationRequirement
{
    public List<string> Permissions { get; }

    public PermissionRequirement(IEnumerable<string> permissions)
    {
        Permissions = permissions.ToList();
    }
}