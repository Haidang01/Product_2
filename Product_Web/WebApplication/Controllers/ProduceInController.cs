using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using HD_WebHelper;
using HD_WebHelper.Models;
using System.Net.Http;
using WebApplication.Helpers;
using Microsoft.AspNetCore.Http;
using Libs.Constants;
using Microsoft.Extensions.Logging;
using System;

namespace WebApplication.Controllers
{
    public class ProduceInController : Controller
    {
        private readonly BaseWebAppServices _service;
        protected readonly ILogger _logger;
        public ProduceInController(BaseWebAppServices service, ILogger logger)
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
        public async Task<IActionResult> Search(Dictionary<string, string> model)
        {
           
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/ProduceIn/Search";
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
                request.Url = "api/ProduceIn/Detail?itemId=" + id;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }

            return Ok(response);
        }

        /// <summary>
        /// Insert or update item
        /// </summary>
        /// <param name="model">Object update</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Upsert(Dictionary<string, string> model)
        {
            //if (model["Classification"] != null)
            //{
            //    if (model["Classification"].Equals("Trong kế hoạch"))
            //    {
            //        model["Classification"] = "I";
            //    }
            //    else if (model["Classification"].Equals("Ngoài kế hoạch"))
            //    {
            //        model["Classification"] = "E";
            //    }
            //}
            
            var response = "";
            try
            {
                foreach (var item in WebApi.InputTypeCodeDictionary)
                {
                    if (item.Value == model["Classification"])
                    {
                        model["Classification"] = item.Key;
                    }
                }

                model["QuantityNG"] = model["QuantityNG"] ?? "0";

                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/ProduceIn/Upsert";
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
                request.Url = "api/ProduceIn/delete?itemId=" + id;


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
                request.Url = "api/ProduceIn/UploadData";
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
                request.Url = "api/ProduceIn/DownloadTemplate";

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
