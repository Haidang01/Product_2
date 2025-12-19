using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using HD_WebHelper;
using HD_WebHelper.Models;
using System.Net.Http;
using WebApplication.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using System;
using Microsoft.Extensions.Logging;

namespace WebApplication.Controllers
{
    public class MasterCustomerVendorController : Controller
    {
        private readonly BaseWebAppServices _service;
        protected readonly ILogger _logger;
        public MasterCustomerVendorController(BaseWebAppServices service, ILogger logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var sesionHelper = new SessionHelper(HttpContext, Request, _service, View());
            return await sesionHelper.ReturnView();
        }

        /// <summary>
        /// Search item
        /// </summary>
        /// <param name="data">Object search</param>
        /// <returns>List object details</returns>
        [HttpPost]
        public async Task<IActionResult> Search(Dictionary<string, string> model)
        {
            var response = " ";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/MasterCustomerVendor/search";
                request.Data = model;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
            
            return Ok(response);
        }

        /// <summary>
        /// Get item detail
        /// </summary>
        /// <param name="id">item id</param>
        /// <returns>Object detail</returns>
        public async Task<IActionResult> Detail(int id)
        {
            var response = " ";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = $"api/MasterCustomerVendor/detail?itemId={id}";

                 response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
            
            return Ok(response);
        }

        /// <summary>
        /// Insert/Update item
        /// </summary>
        /// <param name="model">Object update</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Upsert(Dictionary<string, string> model)
        {
            var response = " ";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/MasterCustomerVendor/upsert";
                request.Data = model;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
            
            return Ok(response);
        }

        /// <summary>
        /// Delete item
        /// </summary>
        /// <param name="id">item id</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = $"api/MasterCustomerVendor/delete?itemId={id}";

                 response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
            
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> UploadData(IFormFile file)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/MasterCustomerVendor/UploadData";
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
        public async Task<IActionResult> DownloadTemplate()
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = "api/MasterCustomerVendor/DownloadTemplate";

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
