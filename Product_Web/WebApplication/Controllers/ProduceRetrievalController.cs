using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Globalization;
using System;
using Libs.Models.ProduceRetrieval;
using System.Threading.Tasks;
using WebApplication.Helpers;
using HD_WebHelper;
using HD_WebHelper.Models;
using System.Net.Http;
using Microsoft.Extensions.Logging;

namespace WebApplication.Controllers
{
    public class ProduceRetrievalController : Controller
    {
        private readonly BaseWebAppServices _service;
        protected readonly ILogger _logger;
        public ProduceRetrievalController(BaseWebAppServices service, ILogger logger)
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
        public async Task<IActionResult> Search(Dictionary<string, string> data)
        {
            
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/ProduceRetrieval/Search";
                request.Data = data;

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
        public IActionResult Delete(int id)
        {
            return Ok(false);
        }
    }
}
