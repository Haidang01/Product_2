using HD_WebHelper;
using HD_WebHelper.Models;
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
    public class MasterProduceTimeController : Controller
    {
        private readonly BaseWebAppServices _service;
        protected readonly ILogger _logger;
        public MasterProduceTimeController(BaseWebAppServices service, ILogger logger)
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
                request.Url = "api/MasterProduceTime/search";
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
        public async Task<IActionResult> GetModalData(int id)
        {
            
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = $"api/MasterProduceTime/modal-data?id={id}";


                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Upsert(Dictionary<string, string> model)
        {
            

            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/MasterProduceTime/upsert";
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
        public async Task<IActionResult> Delete(int id)
        {
            
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = $"api/MasterProduceTime/delete?id={id}";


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
                request.Url = "api/MasterProduceTime/UploadData";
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
                request.Url = "api/MasterProduceTime/DownloadTemplate";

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
