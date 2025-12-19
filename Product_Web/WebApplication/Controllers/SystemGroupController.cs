using HD_WebHelper;
using HD_WebHelper.Models;
using Libs.Models.SystemPermission;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Serilog.Core;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using WebApplication.Helpers;

namespace WebApplication.Controllers
{
    public class SystemGroupController : Controller
    {
        private readonly BaseWebAppServices _service;
		protected readonly ILogger _logger;
		public SystemGroupController(BaseWebAppServices service, ILogger logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var sesionHelper = new SessionHelper(HttpContext, Request, _service, View());
            return await sesionHelper.ReturnView();
        }

        [HttpPost]
        public async Task<IActionResult> Search(Dictionary<string, string> searchData)
        {
			var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/SystemGroup/Search";
                request.Data = searchData;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
			return Ok(response);
		}

        public async Task<IActionResult> ModalGroup(int id)
        {
			var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = "api/SystemGroup/ModalGroup?id=" + id;

                 response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
			return Ok(response);
		}

        public async Task<IActionResult> ModalPermission(int id)
        {
			var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = $"api/SystemGroup/ModalPermission?id={id}";

                response = await _service.SendAsync(request);

            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
			return Ok(response);
		}

        [HttpPost]
        public async Task<IActionResult> UpsertGroup(Dictionary<string, string> data)
        {
			var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/SystemGroup/UpsertGroup";
                request.Data = data;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
			return Ok(response);
		}

        [HttpPost]
        public async Task<IActionResult> UpsertPermission([FromBody] List<SystemPermissionUpsertModel> data)
        {
			var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/SystemGroup/UpsertPermission";
                request.Data = data;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
			return Ok(response);
		}

        public async Task<IActionResult> UploadData(IFormFile file)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/SystemGroup/UploadData";
                request.Data = file.ConvertToBase64String();

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }

            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
			var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = "api/SystemGroup/Delete?ids=" + id;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
			return Ok(response);
		}

        [HttpGet]
        public async Task<IActionResult> DownloadTemplate()
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = "api/SystemGroup/DownloadTemplate";

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
            return Ok(response);
        }
    }
}
