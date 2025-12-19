using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using HD_WebHelper.Models;
using HD_WebHelper;
using System.Net.Http;
using Libs.Models.StockWithdrawal;
using WebApplication.Helpers;
using Microsoft.Extensions.Logging;
using System;

namespace WebApplication.Controllers
{
    public class StockWithdrawalController : Controller
    {
        private readonly BaseWebAppServices _service;
        protected readonly ILogger _logger;
        public StockWithdrawalController(BaseWebAppServices service, ILogger logger)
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
                request.Url = "api/StockWithdrawal/Search";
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
        /// lấy danh sách nhập thực tế sản xuất
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetManufacturingDetail(int id)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = "api/StockWithdrawal/GetManufacturingDetail?itemId=" + id;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }

            return Ok(response);
        }

        /// <summary>
        /// lấy bom
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetBom(string wo, string productCode)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = $"api/StockWithdrawal/GetBom?wo={wo}&productCode={productCode}";

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }

            return Ok(response);
        }

        /// <summary>
        /// Insert or Update
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Upsert([FromBody] List<StockWithdrawalUpsertModel> model)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/StockWithdrawal/Upsert";
                request.Data = model;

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
