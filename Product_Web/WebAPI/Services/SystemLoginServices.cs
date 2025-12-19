using Dapper;
using Libs.Constants;
using Libs.Models.Login;
using Libs.Models.SystemPermission;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using WebAPI.Helpers;
using static Libs.Constants.WebApp;

namespace WebAPI.Services;

public class SystemLoginServices
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IConfiguration _configuration;
    private readonly CacheService _cacheService;
    private readonly ApplicationDbContext dbContextProduct;

    public SystemLoginServices(ApplicationDbContext dbContext, IConfiguration config, CacheService cacheService)
    {
        _dbContext = dbContext;
        _configuration = config;
        _cacheService = cacheService;

        dbContextProduct = HD_CoreHelper.CreateDbContext("DefaultConnection");
    }

    public async Task<object> Login(LoginModel data)
    {
        try
        {
            List<string> permissions = new List<string>();
            var userDto = await HD_CoreHelper.FindUserAccountByUserName(data.UserName);
            if (userDto == null)
            {
                throw new HdsException(ErrorMessages.InvalidAccount);
            }
            if (!userDto.IsHdCore)
            {
                var contextProduct = HD_CoreHelper.CreateDbContext("DefaultConnection");
                var efUser = await contextProduct.UserAccounts.Include(u => u.UserGroup)
                    .FirstOrDefaultAsync(a => a.UserName.ToUpper() == data.UserName.ToUpper());
                if (efUser?.UserGroup != null)
                {
                    permissions = await _dbContext.UserGroupPermissions
                        .Where(a => a.UserGroupId == efUser.UserGroupId)
                        .Select(x => $"{x.ScreenCode}.{x.ActionCode}").ToListAsync();
                }
            }
            var hash = EncryptedPassword(data?.Password, userDto.Spice);
            if (!hash.Password.Equals(userDto.Password))
            {
                throw new HdsException(ErrorMessages.InvalidAccount);
            }
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString(CultureInfo.InvariantCulture)),
                new Claim(ClaimTypes.Sid, userDto.UserName),
                new Claim(ClaimTypes.Name, userDto.FullName ?? ""),
                new Claim(ClaimTypes.Email, userDto.Email ?? "")
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var jwtSecurityToken = new JwtSecurityToken(
                _configuration["Jwt:Issuer"],
                _configuration["Jwt:Audience"],
                claims,
                expires: DateTime.UtcNow.AddHours(COOKIE_EXPIRED_HOURS),
                signingCredentials: signIn);
            var token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            _cacheService.Set(data!.UserName, permissions, TimeSpan.FromHours(3));
            return new
            {
                token,
                userInfo = new
                {
                    userDto.IsHdCore,
                    userName = userDto.UserName,
                    fullName = userDto.FullName,
                    email = userDto.Email,
                    groupCode = userDto.GroupCode
                }
            };
        }
        catch (Exception ex)
        {
            throw new HdsException(ErrorMessages.InvalidAccount);
        }
    }

    public async Task<Dictionary<string, string>> GetListUserName()
    {
        // Declare Modal Data
        var modalData = new Dictionary<string, string>();

        var accounts = await _dbContext.UserAccounts.Where(w => w.UserName != null).Select(a =>
                new { UserName = a.UserName.ToUpper(), EmployeeCode = a.UserName, EmployeeName = a.FullName })
            .ToListAsync();
        if (accounts.Count <= 0) return modalData;
        foreach (var account in accounts)
        {
            modalData.Add(account.UserName, $"{account.EmployeeCode} ({account.EmployeeName})");
        }

        return modalData;
    }

    public async Task<Guid> Register(UserModel data)
    {
        var user = await _dbContext.UserAccounts.FirstOrDefaultAsync(a => a.UserName.Equals(data.Username));
        if (user != null)
        {
            throw new HdsException(ErrorMessages.ExistsByName(data.Username));
        }

        var model = new UserAccount();
        model.UserName = data.Username;
        model.FullName = data.FullName;
        model.Email = data.Email;
        var dob = string.IsNullOrEmpty(data.DOB) ? DateTime.Now : Convert.ToDateTime(data.DOB);
        model.Dob = dob;
        model.Address = data.Address;
        var hash = EncryptedPassword(data.Password, string.Empty);
        model.Password = hash.Password;
        model.Spice = hash.Spice;
        await _dbContext.UserAccounts.AddAsync(model);
        await _dbContext.SaveChangesAsync();
        return model.Id;
    }

    public static HashPassword EncryptedPassword(string password, string spice)
    {
        var hash = new HashPassword();
        byte[] salt = null;
        if (string.IsNullOrEmpty(spice))
        {
            salt = new byte[128 / 8];
            RandomNumberGenerator.Create().GetBytes(salt);

            hash.Spice = Convert.ToBase64String(salt);
        }
        else
        {
            salt = Convert.FromBase64String(spice);
        }

        var hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password!,
            salt,
            KeyDerivationPrf.HMACSHA256,
            100000,
            256 / 8));

        hash.Password = hashed;

        return hash;
    }

    public async Task<SystemLoginPermissionModel> GetPermissions(string userName)
    {
        // Declare Modal Data
        var data = new SystemLoginPermissionModel();
        var screenPermissions = new List<SystemPermissionUpsertModel>();

        //var user = await dbContextHd.SystemAccounts
        //               .FirstOrDefaultAsync(a => a.UserName.ToUpper() == userName.ToUpper());
        //if (user != null)
        //{
        //    data.GroupCode = user.UserGroupCode;
        //    data.Screens = screenPermissions;
        //    return data;
        //}

        var account = await _dbContext.UserAccounts.Include(userAccount => userAccount.UserGroup)
            .FirstOrDefaultAsync(g => g.UserName.ToUpper() == userName.ToUpper());

        var screenCodes = _dbContext.UserGroupPermissions.Where(a => a.UserGroupId == account.UserGroupId)
            .Select(p => p.ScreenCode).Distinct().ToList();
        foreach (var screenCode in screenCodes)
        {
            var screenPermission = new SystemPermissionUpsertModel
            {
                ScreenCode = screenCode,
                Actions = await _dbContext.UserGroupPermissions
                    .Where(a => a.ScreenCode == screenCode && a.UserGroupId == account.UserGroupId)
                    .Select(b => b.ActionCode).ToListAsync()
            };
            screenPermissions.Add(screenPermission);
        }

        data.GroupCode = account.UserGroup.GroupCode;
        data.Screens = screenPermissions;
        return data;
    }

}