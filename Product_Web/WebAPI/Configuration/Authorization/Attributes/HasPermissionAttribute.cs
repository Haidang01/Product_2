using System;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace WebAPI.Configuration.Authorization.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permission, params string[] actions)
    {
        Policy = string.Join(";", actions.Select(action => $"{permission}.{action}"));
    }
}