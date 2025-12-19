using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using HD_WebHelper;
using HD_WebHelper.Models;
using WebApplication.Helpers;
using Serilog.Core;
using System;

namespace WebApplication.Controllers
{
    public class SystemConfigController : Controller
    {
        private readonly BaseWebAppServices _service;
        protected readonly ILogger _logger;
        public SystemConfigController(BaseWebAppServices service, ILogger logger)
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
                request.Url = "api/SystemConfig/Search";
                request.Data = searchData;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }

            return Ok(response);
        }

        public async Task<IActionResult> ModalData(int id)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = "api/SystemConfig/ModalData?id=" + id;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Upsert(Dictionary<string, string> data)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/SystemConfig/Upsert";
                request.Data = data;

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
                request.Url = "api/SystemConfig/Delete?id=" + id;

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
