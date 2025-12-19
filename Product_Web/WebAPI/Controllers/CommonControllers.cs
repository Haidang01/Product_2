using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebAPI.Services;
using Libs.Models.Commons;
using System;
using WebAPI.DataAccess;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommonControllers : ControllerBase
    {
        private readonly CommonServices _commonService;

        public CommonControllers(CommonServices commonService)
        {
            _commonService = commonService;
        }

        [HttpPost("search")]
        public async Task<IActionResult> GetData(
            [FromBody] ScreenRequest.GetDataRequest request,
            [FromQuery] int pageSize, [FromQuery] int pageIndex)
        {
            var result = await _commonService.GetData(request.ScreenCode, request.DictionaryData, pageSize, pageIndex);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetDetail([FromQuery] string screenCode, [FromRoute] Guid id)
        {
            var result = await _commonService.GetDataById(screenCode, id);
            return Ok(result);
        }

        [HttpPut("upsert")]
        public async Task<IActionResult> Upsert([FromBody] ScreenRequest.UpsertRequest request)
        {
            await _commonService.Upsert(request.ScreenCode, request.Data);
            return Ok();
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromBody] ScreenRequest.DeleteRequest request)
        {
            await _commonService.Delete(request.ScreenCode, request.Ids);
            return Ok();
        }

        [HttpGet("download-template")]
        public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate(string screenCode)
        {
            var res = await _commonService.DownloadTemplate(screenCode);
            return Ok(res);
        }

        [HttpPost("upload-data")]
        public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] ScreenRequest.UploadRequest request)
        {
            var result = await _commonService.UploadData(request.ScreenCode, request.Base64String);
            return Ok(result);
        }
    }
}