using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using HD_WebHelper;
using System.Net.Http;
using HD_WebHelper.Models;
using WebApplication.Helpers;
using Libs.Constants;
using Microsoft.Extensions.Logging;
using System;

namespace WebApplication.Controllers
{
    public class PurchaseInDetailQAController : Controller
    {
        private readonly BaseWebAppServices _service;
        protected readonly ILogger _logger;
        public PurchaseInDetailQAController(BaseWebAppServices service, ILogger logger)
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
                request.Url = "api/PurchaseInDetailQA/Search";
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
        /// Lấy thông tin chi tiết của bản ghi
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
                request.Url = "api/PurchaseInDetailQA/Detail?itemId=" + id;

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

                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/PurchaseInDetailQA/upsert";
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
                request.Url = "api/PurchaseInDetailQA/delete?itemId=" + id;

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
