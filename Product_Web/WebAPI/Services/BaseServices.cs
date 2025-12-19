using HD_WebHelper;
using Libs.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using Libs.Models.Login;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using WebAPI.Helpers;

namespace WebAPI.Services
{
    public class BaseServices
    {
        private readonly IHttpContextAccessor _accesor;
        protected readonly string _userName;
        protected readonly UserAccountDto _account;

        public BaseServices(IHttpContextAccessor accesor, IConfiguration config)
        {
            _accesor = accesor;
            try
            {
                _userName = GetLoginUserName();
                _account = HD_CoreHelper.FindUserAccountByUserName(_userName).Result;
            }
            catch (Exception ex)
            {
                throw new HdsException(ErrorMessages.Unauthorized);
            }
        }

        private TokenInfo GetTokenInfo()
        {
            // Get the Authorization header
            var authorizationHeader = _accesor.HttpContext?.Request.Headers["Authorization"].ToString();

            // Check if the Authorization header is present
            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
            {
                throw new HdsException(ErrorMessages.Unauthorized);
            }

            // Remove the "Bearer " prefix and get the token
            var token = authorizationHeader.Replace("Bearer ", string.Empty);

            try
            {
                var jwtToken = new JwtSecurityTokenHandler().ReadToken(token) as JwtSecurityToken;
                if (jwtToken == null)
                {
                    throw new HdsException(ErrorMessages.Unauthorized);
                }

                // Decode the JWT token and extract claims
                var claims = (new JwtSecurityTokenHandler().ReadToken(token) as JwtSecurityToken)?.Claims;

                var userNameClaim = claims?.FirstOrDefault(c =>
                    c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/sid");

                if (userNameClaim == null)
                {
                    throw new UnauthorizedAccessException("User name claim is missing from the token.");
                }

                // Return the token info
                return new TokenInfo
                {
                    UserName = userNameClaim.Value
                };
            }
            catch (Exception ex)
            {
                throw new HdsException(ErrorMessages.Unauthorized);
            }
        }

        public string GetLoginUserName() => GetTokenInfo().UserName;
        
    }
}