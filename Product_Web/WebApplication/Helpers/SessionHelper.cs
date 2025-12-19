using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using static WebApplication.Helpers.SystemPermission;
using static Libs.Constants.WebApp;
using static Libs.Constants.SCREENS;
using HD_Helpers;
using HD_WebHelper;
using HD_WebHelper.Models;
using Libs.Models.SystemPermission;

namespace WebApplication.Helpers
{
    public class SessionHelper : Controller
    {
        HttpContext _httpContext;
        HttpRequest _httpRequest;
        BaseWebAppServices _service;
        IActionResult _view;
        public SessionHelper(HttpContext httpContext, HttpRequest httpRequest, BaseWebAppServices service, IActionResult view)
        {
            _httpContext = httpContext;
            _httpRequest = httpRequest;
            _service = service;
            _view = view;
        }

        public async Task<IActionResult> ReturnView()
        {
            string cookieName = "";
            string cookieValue = "";
            foreach (var cookie in _httpRequest.Cookies)
            {
                if (cookie.Key.Contains(COOKIE_USER_NAME))
                {
                    cookieName = cookie.Key;
                    cookieValue = cookie.Value;
                }
            }

            if (_httpRequest.Cookies.ContainsKey(cookieName) == false)
            {
                return Redirect(LOGIN_PATH);
            }

            string userName = "";
            try { userName = StringHelper.Decrypt(cookieValue, SECRECT_KEY).ToLower(); }
            catch { return Redirect(LOGIN_PATH); }

            if (DICT_EMPLOYEE_NAME.ContainsKey(userName.ToUpper()) == false) 
            { 
                await LoadUserData(userName);
            }
            else 
            { 
                EMPLOYEE_NAME = DICT_EMPLOYEE_NAME.GetValueOrDefault(userName.ToUpper());
            }

            string sessionGroupName = SessionSystemGroup(userName);
            string sessionPermissionName = SessionSystemPermission(userName);
            string accountGroup = _httpContext.Session.GetString(sessionGroupName);
            string groupPermission = _httpContext.Session.GetString(sessionPermissionName);

            if (accountGroup == null || groupPermission == null)
            {
                var isLoadUserData = await LoadUserData(userName);
                if (isLoadUserData == false) { return Redirect(LOGIN_PATH); }
            }
            else
            {
                SYSTEM_ACCOUNT_GROUP = accountGroup;
                SYSTEM_GROUP_PERMISSIONS = JsonConvert.DeserializeObject<List<SystemPermissionInsertModel>>(groupPermission);
            }

            return _view;
        }

        public string CookieUserName (string userName)
        {
            return $"{COOKIE_USER_NAME}_{userName}".ToUpper();
        }

        public string SessionSystemGroup(string userName)
        {
            return $"{SESSION_SYSTEM_GROUP}_{userName}".ToUpper();
        }

        public string SessionSystemPermission(string userName)
        {
            return $"{SESSION_SYSTEM_PERMISSION}_{userName}".ToUpper();
        }

        public async Task<bool> LoadUserData(string userName)
        {
            try
            {
                //Load user permission
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = $"api/{SystemLogin}/Permissions?userName=" + userName;
                request.IsUseToken = false;

                var responseUserDataString = await _service.SendAsync(request);
                var responseUserData = JsonConvert.DeserializeObject<ServiceResponseModel>(responseUserDataString);
                var accountModel = JsonConvert.DeserializeObject<SystemPermissionAccountModel>(responseUserData.Data?.ToString());

                SYSTEM_ACCOUNT_GROUP = accountModel.GroupCode;
                SYSTEM_GROUP_PERMISSIONS = accountModel.Screens;

                string sessionGroupName = SessionSystemGroup(userName);
                string sessionPermissionName = SessionSystemPermission(userName);

                _httpContext.Session.SetString(sessionGroupName, accountModel.GroupCode);
                _httpContext.Session.SetString(sessionPermissionName, JsonConvert.SerializeObject(accountModel.Screens));

                //Load ListUserName
                ApiRequestModel requestListUserName = new();
                requestListUserName.HttpMethod = HttpMethod.Get;
                requestListUserName.Url = $"api/{SystemLogin}/ListUserName";
                requestListUserName.IsUseToken = false;
                var responseUserNameString = await _service.SendAsync(requestListUserName);
                var responseUsernameData = JsonConvert.DeserializeObject<ServiceResponseModel>(responseUserNameString);
                
                DICT_EMPLOYEE_NAME = JsonConvert.DeserializeObject<Dictionary<string, string>>(responseUsernameData.Data.ToString());
                EMPLOYEE_NAME = DICT_EMPLOYEE_NAME.GetValueOrDefault(userName.ToUpper());

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
