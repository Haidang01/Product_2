using HD_WebHelper;
using HD_WebHelper.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using WebApplication.Helpers;

namespace WebApplication.Controllers
{
    public class MasterItemController : Controller
    {
        private readonly BaseWebAppServices _service;
        protected readonly ILogger _logger;
        public MasterItemController(BaseWebAppServices service, ILogger logger)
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
        /// Tìm kiếm
        /// </summary>
        /// <param name="data">Điều kiện tìm kiếm</param>
        /// <returns>Danh sách kết quả thỏa mãn điều kiện tìm kiếm</returns>
        [HttpPost]
        public async Task<IActionResult> Search(Dictionary<string, string> model)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/MasterItem/search";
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
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = $"api/MasterItem/detail?itemId={id}";

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
            
            return Ok(response);
        }

        /// <summary>
        /// Insert or Update item
        /// </summary>
        /// <param name="model">Object update</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Upsert(Dictionary<string, string> model)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/MasterItem/upsert";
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
                request.Url = $"api/MasterItem/delete?itemId={id}";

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
                request.Url = "api/MasterItem/UploadData";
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
                request.Url = "api/MasterItem/DownloadTemplate";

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
