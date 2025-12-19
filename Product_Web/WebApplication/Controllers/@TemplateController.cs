using HD_WebHelper;
using HD_WebHelper.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace WebApplication.Controllers
{
    //Controller
    public class TemplateController : Controller
    {
        private readonly BaseWebAppServices _service;

        //Controller Init
        public TemplateController(BaseWebAppServices service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Search(Dictionary<string, string> data)
        {
            ApiRequestModel request = new();
            request.HttpMethod = HttpMethod.Post;
            //API URL Search
            request.Url = "api/{controller}/Search";
            request.Data = data;

            var response = await _service.SendAsync(request);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetModalData(int id)
        {
            ApiRequestModel request = new();
            request.HttpMethod = HttpMethod.Get;
            //API URL GetModalData
            request.Url = "api/{controller}/GetModalData?id" + id;

            var response = await _service.SendAsync(request);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Upsert(Dictionary<string, string> model)
        {
            ApiRequestModel request = new();
            request.HttpMethod = HttpMethod.Post;
            //API URL Upsert
            request.Url = "api/{controller}/Upsert";
            request.Data = model;

            var response = await _service.SendAsync(request);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            ApiRequestModel request = new();
            request.HttpMethod = HttpMethod.Get;
            //API URL Delete
            request.Url = "api/{controller}/Delete?id=" + id;

            var response = await _service.SendAsync(request);
            return Ok(response);
        }
    }
}
