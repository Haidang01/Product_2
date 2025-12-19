using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net.Http;
using HD_WebHelper;
using HD_WebHelper.Models;
using WebApplication.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using Libs.Models.PurchaseOrder;
using Libs.Models.ProduceInstruction;

namespace WebApplication.Controllers
{
    /// <summary>
    /// Phát hành phiếu
    /// </summary>
    //[Authorize]
    public class ProduceCommandController : Controller
    {
        private readonly BaseWebAppServices _service;
        protected readonly ILogger _logger;
        public ProduceCommandController(BaseWebAppServices service, ILogger logger)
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
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Search(Dictionary<string, string> model)
        {
           
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = "api/ProduceCommand/Search";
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
                request.Url = "api/ProduceCommand/Detail?itemId=" + id;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }

            return Ok(response);
        }
        
        /// <summary>
        /// Load lại Mã nhánh khi thay đổi đơn hàng
        /// </summary>
        /// <param name="SoNo"></param>
        /// <returns></returns>
        public async Task<IActionResult> GetBranchCodeList(string SoNo)
        {
            
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = "api/ProduceCommand/branch-code-list?so=" + SoNo;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }

            return Ok(response);
        }

        /// <summary>
        /// Tạo chuyển kho theo chỉ thị
        /// </summary>
        /// <param name="selectDate">Chọn ngày phát hành</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CreateProduceTransfer(string selectDate)
        {
            
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Get;
                request.Url = "api/ProduceCommand/create-produce-transfer?selectDate=" + selectDate;

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }

            return Ok(response);
        }

        /// <summary>
        /// Thêm mới/Chỉnh sửa dữ liệu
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
                request.Url = "api/ProduceCommand/Upsert";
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
        /// Xóa dữ liệu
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
                request.Url = "api/ProduceCommand/delete?itemId=" + id;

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
                request.Url = "api/ProduceCommand/UploadData";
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
                request.Url = "api/ProduceCommand/DownloadTemplate";

                response = await _service.SendAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(message: ex.Message);
            }
            return Ok(response);
        }


        [HttpPost]
        public async Task<IActionResult> ExportData([FromBody] List<ProduceInstructionSearchModel> data)
        {
            var response = "";
            try
            {
                ApiRequestModel request = new();
                request.HttpMethod = HttpMethod.Post;
                request.Url = $"api/ProduceCommand/ExportData";
                request.Data = data;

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
