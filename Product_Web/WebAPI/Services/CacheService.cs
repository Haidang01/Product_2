#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Libs.Models.Login;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebAPI.DataAccess;

namespace WebAPI.Services;

public class CacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly ApplicationDbContext _dbContext;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(1);

    public CacheService(IMemoryCache memoryCache, ApplicationDbContext dbContext)
    {
        _memoryCache = memoryCache;
        _dbContext = dbContext;
    }

    private async Task<List<string>> GetOrUpdatePermissions(UserAccountDto account)
    {
        if (_memoryCache.TryGetValue(account.UserName, out List<string> permissions))
            return permissions!;

        permissions = await _dbContext.UserGroupPermissions
            .Where(a => a.UserGroup.GroupCode == account.GroupCode)
            .Select(x => $"{x.ScreenCode}.{x.ActionCode}")
            .ToListAsync();

        Set(account.UserName!, permissions, CacheDuration);
        return permissions;
    }

    public async Task UpdatePermissions(VwUserAccount account)
    {
        var permissions = await _dbContext.UserGroupPermissions
            .Where(x => x.UserGroup.GroupCode == account.UserGroupCode)
            .Select(x => $"{x.ScreenCode}.{x.ActionCode}")
            .ToListAsync();

        _memoryCache.Set(account.UserName!, permissions, CacheDuration);
    }

    public async Task<bool> HasPermission(UserAccountDto account, List<string> permissions)
    {
        var userPermissions = await GetOrUpdatePermissions(account);

        return permissions.Any(p => userPermissions.Contains(p));
    }


    public void Set<T>(string key, T value, TimeSpan duration)
    {
        _memoryCache.Set(key, value, duration);
    }

    public T? Get<T>(string key)
    {
        _memoryCache.TryGetValue(key, out T value);
        return value;
    }

    public void Remove(string key)
    {
        _memoryCache.Remove(key);
    }
}