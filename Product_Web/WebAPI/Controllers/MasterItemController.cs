using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Libs.Models.Commons;
using HD_Helpers;
using WebAPI.Services;
using System.Collections.Generic;
using System.Dynamic;
using WebAPI.Configuration.Authorization.Attributes;
using WebAPI.DataAccess;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterItemController : HdsControllerBase
    {
        private readonly MasterItemService _service;

        public MasterItemController(ILogger logger, MasterItemService service)
        {
            _service = service;
        }

        // [HttpPost("search")]
        // [HasPermission(Screens.MasterItem, Actions.View)]
        // public async Task<ActionResult> GetProductSearch(
        //     [FromQuery] int pageSize, [FromQuery] int pageIndex,
        //     [FromBody] Dictionary<string, string> searchCriteria)
        // {
        //     StringHelper.TrimAllString(searchCriteria);
        //     var result = await _service.GetData(searchCriteria, pageSize, pageIndex);
        //
        //     return Ok(result);
        // }
        //
        // [HttpGet("{id:Guid}")]
        // [HasPermission(Screens.MasterItem, Actions.View)]
        // public ActionResult GetProductDetail(Guid id)
        // {
        //     var result = _service.GetDataById(id);
        //     return Ok(result);
        // }
        //
        // [HttpDelete]
        // [HasPermission(Screens.MasterProductType, Actions.Delete)]
        // public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<string> ids)
        // {
        //     await _service.Delete(ids);
        //     return Deleted();
        // }
        //
        // [HttpPut]
        // [HasPermission(Screens.MasterItem, Actions.Add, Actions.Edit)]
        // public async Task<ActionResult<HdsResponse<int>>> UpsertProduct([FromBody] ExpandoObject model)
        // {
        //     StringHelper.TrimAllString(model);
        //     var result = await _service.Upsert(model);
        //     return Ok(result);
        // }
        //
        // [HttpPost("upload-data")]
        // [HasPermission(Screens.MasterItem, Actions.UploadData)]
        // public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
        // {
        //     var result = await _service.UploadData(base64String);
        //     return Ok(result);
        // }

        //[HttpGet("GetAllItem")]
        //public async Task<ActionResult> GetAllItem()
        //{
        //    ServiceResponseModel res = new();
        //    try
        //    {
        //        res = await _service.GetAllItem();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        res.OnException(devMessage: ex.Message);
        //    }
        //    return Ok(res);
        //}

        //[HttpGet("GetItemByCode")]
        //public async Task<ActionResult> GetItemByCode(string code)
        //{
        //    ServiceResponseModel res = new();
        //    try
        //    {
        //        res = await _service.GetItemByCode(code);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex.Message);
        //        res.OnException(devMessage: ex.Message);
        //    }
        //    return Ok(res);
        //}

        // [HttpGet("download-template")]
        // [HasPermission(Screens.MasterItem, Actions.DownloadTemplate)]
        // public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        // {
        //     var result = await _service.DownloadTemplate();
        //     return Ok(result);
        // }

        [HttpGet("download-template-printlabel")]
        [HasPermission(Screens.MasterItem, Actions.DownloadTemplate)]
        public async Task<ActionResult<HdsResponse<string>>> DownloadTemplatePrintLabel()
        {
            var result = await _service.DownloadTemplatePrintLabel();
            return Ok(result);
        }

        [HttpPost("upload-data-printlabel")]
        [HasPermission(Screens.MasterItem, Actions.Print)]
        public async Task<ActionResult> UploadPrint([FromBody] string base64String)
        {
            var res = await _service.UploadPrintLabel1(base64String);
            return Ok(res);
        }

        [HttpGet("GetAllProduct")]
        [HasPermission(Screens.MasterItem, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<MasterItem>>>> GetAllProduct()
        {
            var res = await _service.GetAllProduct();
            return Ok(res);
        }

        [HttpGet("CheckCardStatus")]
        [HasPermission(Screens.MasterItem, Actions.DownloadTemplate)]
        public async Task<ActionResult<HdsResponse<bool>>> CheckCardStatus([FromQuery] string irfid)
        {
            var result = await _service.CheckCardStatus(irfid);
            return Ok(result);
        }

        [HttpGet("UpdateStatus")]
        [HasPermission(Screens.MasterItem, Actions.DownloadTemplate)]
        public async Task<ActionResult<HdsResponse<bool>>> UpdateStatus([FromQuery] string irfid)
        {
            var result = await _service.UpdateStatus(irfid);
            return Ok(result);
        }

        [HttpGet("PrintItemServerPublic")]
        public async Task<ActionResult<HdsResponse<object>>> PrintItemServerPublic()
        {
            var result = await _service.PrintItemServerPublic();
            return Ok(result);
        }
    }
}