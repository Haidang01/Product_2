using HD_WebHelper;
using HD_WebHelper.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using static Libs.Constants.WebApp;
using Libs.Models.Login;
using HD_Helpers;
using Microsoft.AspNetCore.Http;
using System;
using WebApplication.Helpers;
using Microsoft.Extensions.Logging;

namespace WebApplication.Controllers
{
    public class SystemLoginController : Controller
    {
        private readonly BaseWebAppServices _service;
        protected readonly ILogger _logger;
        public SystemLoginController(BaseWebAppServices service, ILogger logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            await HttpContext.SignOutAsync(scheme: PROJECT_NAME);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginModel model)
        {
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/SystemLogin/SignIn";
                request.Data = model;
                request.IsUseToken = false;

                var response = await _service.SendAsync(request);
                var apiResponseData = JsonConvert.DeserializeObject<ServiceResponseModel>(response);
                if (apiResponseData == null || apiResponseData.ResponseCode != 200)
                {
                    ViewBag.Message = apiResponseData?.Message;
                    return View();
                }

                List<Claim> claims = new List<Claim> { new Claim(ClaimTypes.Name, "Cookie authentication"), new Claim(ClaimTypes.Email, apiResponseData.Data.ToString()) };
                ClaimsIdentity identity = new ClaimsIdentity(claims, "cookie");
                ClaimsPrincipal principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(scheme: PROJECT_NAME, principal: principal, properties: new AuthenticationProperties
                {
                    //ExpiresUtc = DateTime.Now.AddMinutes(10)
                });

                string userName = model?.UserName;
                string encryptedValue = StringHelper.Encrypt(userName, SECRECT_KEY);
                var cookieOptions = new CookieOptions { Expires = DateTime.Now.AddHours(COOKIE_EXPIRED_HOURS) };

                var sessionHelper = new SessionHelper(HttpContext, Request, _service, View());
                var cookieName = sessionHelper.CookieUserName(userName);

                Response.Cookies.Append(cookieName, encryptedValue, cookieOptions);

                await sessionHelper.LoadUserData(userName);

            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
            return Redirect("/");
        }

        public async Task<IActionResult> Logout()
        {
            try
            {
                await HttpContext.SignOutAsync(scheme: PROJECT_NAME);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
            
            return RedirectToAction("Index");
        }

    }
}
