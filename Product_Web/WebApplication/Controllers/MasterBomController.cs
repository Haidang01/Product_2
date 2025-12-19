using HD_WebHelper;
using HD_WebHelper.Models;
using Libs.Models.MasterBom;
using Libs.Models.MasterProductProcess;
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
    public class MasterBomController : Controller
    {
        private readonly BaseWebAppServices _service;
        protected readonly ILogger _logger;
        public MasterBomController(BaseWebAppServices service, ILogger logger)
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
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/MasterBom/search";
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
                request.Url = $"api/MasterBom/detail?itemId={id}";

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
            
            return Ok(response);
        }
        public async Task<IActionResult> DetailUpdate(string parentCode)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = $"api/MasterBom/UpdateDetail?parentCode={parentCode}";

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
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/MasterBom/upsert";
                request.Data = model;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }

            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> UpsertBomTable([FromBody] MasterBomUpsertTreeModel model)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/MasterBom/upsertBomTable";
                request.Data = model;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }

            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateBomTable([FromBody] MasterBomUpsertTreeModel model)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/MasterBom/updateBomTable";
                request.Data = model;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }

            return Ok(response);
        }

        
        [HttpGet]
        public async Task<IActionResult> GetBom(string productParentId)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = $"api/MasterBom/GetBom?productParentId={productParentId}";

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
                request.Url = $"api/MasterBom/delete?itemId={id}";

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
                request.Url = "api/MasterBom/UploadData";
                request.Data = file.ConvertToBase64String();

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
