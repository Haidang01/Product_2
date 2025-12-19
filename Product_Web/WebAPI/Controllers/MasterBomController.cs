using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Libs.Models.Commons;
using HD_Helpers;
using WebAPI.Services;
using System.Collections.Generic;
using Libs.Models.MasterBom;
using System;
using static Libs.Constants.ConstantSystemPermission;
using WebAPI.Configuration.Authorization.Attributes;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterBomController : HdsControllerBase
    {
        private readonly MasterBomService _service;

        public MasterBomController(MasterBomService service)
        {
            _service = service;
        }

        [HttpPost("search")]
        [HasPermission(Screens.MasterBom, Actions.View)]
        //public async Task<ActionResult<HdsResponse<List<MasterBomTreeModel>>>> GetSearchData(
        //    [FromBody] Dictionary<string, string> dto)
        //{
        //    StringHelper.TrimAllString(dto);
        //    var result = await _service.GetData(dto);
        //    return Ok(result);
        //}
        public async Task<ActionResult> GetSearchData(
            [FromQuery] int pageSize, [FromQuery] int pageIndex,
            [FromBody] Dictionary<string, string> searchCriteria)
        {
            StringHelper.TrimAllString(searchCriteria);
            var result = await _service.GetData1(searchCriteria, 10, 0);
            return Ok(result);
        }

        [HttpDelete("RemoveVersionBom")]
        [HasPermission(Screens.MasterBom, Actions.Delete)]
        public async Task<ActionResult<HdsResponse<string>>> RemoveVersionBom(string productParentCode,DateTime startDate)
        {
            await _service.RemoveVersion(productParentCode,startDate);
            return Deleted();
        }
        
        [HttpGet("{id:Guid}")]
        [HasPermission(Screens.MasterBom, Actions.View)]
        public async Task<ActionResult<HdsResponse<MasterBomModel>>> GetBomDetail(Guid id)
        {
            var result = await _service.GetDataById1(id);
            return Ok(result);
        }
        
        [HttpGet("update-detail")]
        [HasPermission(Screens.MasterBom, Actions.UpdateData)]
        public async Task<ActionResult<HdsResponse<MasterBomTreeUpdateModel>>> GetBomUpdateDetail(string parentCode)
        {
            var res = await _service.GetDataByProduct1(parentCode);
            return Ok(res);
        }
        
        // [HttpPost("upsert")]
        // [HasPermission(Screens.MasterBom, Actions.UpdateData)]
        // public async Task<ActionResult> UpsertBom([FromBody] MasterBomUpsertModel model)
        // {
        //     ServiceResponseModel res = new();
        //     try
        //     {
        //         StringHelper.TrimAllString(model);
        //         res = await _service.Upsert(model);
        //     }
        //     catch (Exception ex)
        //     {
        //         res.OnException(devMessage: ex.Message);
        //     }
        //
        //     return Ok(res);
        // }
        //
        [HttpPut]
        [HasPermission(Screens.MasterBom, Actions.Add, Actions.Edit)]
        public async Task<ActionResult<HdsResponse<int>>> UpsertBomTable([FromBody] MasterBomUpsertTreeModel model)
        {
            StringHelper.TrimAllString(model);
            var result = await _service.UpsertBomTable2(model);
            return Ok(result);
        }
        
        //[HttpPut]
        [HasPermission(Screens.MasterBom, Actions.Add, Actions.Edit)]
        //public async Task<ActionResult<HdsResponse<int>>> UpsertProduct([FromBody] ExpandoObject model)
        //{
        //    StringHelper.TrimAllString(model);
        //    var result = await _service.Upsert1(model);
        //    return Ok(result);
        //}
        
        
        [HttpGet("download-template")]
        [HasPermission(Screens.MasterBom, Actions.DownloadTemplate)]
        public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate()
        {
            var result = await _service.DownloadTemplate();
        
            return Ok(result);
        }
        // [HttpGet("get-classification")]
        // [HasPermission(Screens.MasterBom, Actions.DownloadTemplate)]
        // public async Task<ActionResult<HdsResponse<string>>> GetClassificationByProductCode(string productCode)
        // {
        //     var result = await _service.GetClassificationByProductCode(productCode);
        //
        //     return Ok(result);
        // }
        //
        //     [HttpPost("updateBomTable")]
        //     public async Task<ActionResult> UpdateBomTable([FromBody] MasterBomUpsertTreeModel model)
        //     {
        //         ServiceResponseModel res = new();
        //         try
        //         {
        //             StringHelper.TrimAllString(model);
        //             res = await _service.UpsertBomTable2(model);
        //         }
        //         catch (Exception ex)
        //         {
        //             _logger.LogError(ex.Message);
        //             res.OnException(devMessage: ex.Message);
        //         }
        //
        //         return Ok(res);
        //     }
        //
        //
        // [HttpPost("upload-data")]
        // [HasPermission(Screens.MasterBom, Actions.UploadData)]
        // public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
        // {
        //     var result = await _service.UploadData1(base64String);
        //     return Ok(result);
        // }
    }
}