using System;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WebAPI.DataAccess;
using WebAPI.Services;
using WebAPI.Helpers;

namespace WebAPI.Configuration.Authorization;

public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly CacheService _cacheService;
    public PermissionHandler(IHttpContextAccessor httpContextAccessor, CacheService cacheService)
    {
        _httpContextAccessor = httpContextAccessor;
        _cacheService = cacheService;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var authHeader = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
        {
            context.Fail();
            return;
        }

        var tokenString = authHeader.Replace("Bearer ", string.Empty);
        var tokenHandler = new JwtSecurityTokenHandler();

        if (tokenHandler.ReadToken(tokenString) is not JwtSecurityToken token)
        {
            context.Fail();
            return;
        }

        var claims = token.Claims;
        var sidClaim =
            claims.FirstOrDefault(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/sid");
        if (sidClaim == null)
        {
            context.Fail();
            return;
        }

        var currentUserName = sidClaim.Value;
        var account = await HD_CoreHelper.FindUserAccountByUserName(currentUserName);

        if (account is null)
        {
            context.Fail();
            return;
        }

        if (account.IsHdCore)
        {
            context.Succeed(requirement);
            return;
        }

        if (context.User.Identity is { IsAuthenticated: true })
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail();
        }
    }

}