using HD_Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Models.MasterProductProcess;
using WebAPI.Services;
using System.Collections.Generic;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;
using System.Dynamic;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterProductProcessController : HdsControllerBase
    {
        private readonly MasterProductProcessService _service;

        public MasterProductProcessController(MasterProductProcessService service)
        {
            _service = service;
        }

        // [HttpPost("search")]
        // [HasPermission(Screens.MasterProductProcess, Actions.View)]
        // public async Task<ActionResult<HdsResponse<MasterProductProcessSearchDto>>> GetMapStageProductSearch(
        //     [FromQuery] int pageSize, [FromQuery] int pageIndex,
        //     [FromBody] Dictionary<string, string> model)
        // {
        //     StringHelper.TrimAllString(model);
        //     var result = await _service.GetData(model, pageSize, pageIndex);
        //     return Ok(result);
        // }

        // [HttpGet]
        // [HasPermission(Screens.MasterProductProcess, Actions.View)]
        // public async Task<ActionResult<HdsResponse<MasterProductProcessViewModel>>> GetMapStageProductDetail(
        //     [FromQuery] string mode)
        // {
        //     var result = await _service.GetData(mode);
        //     return Ok(result);
        // }
        //public async Task<ActionResult<HdsResponse<MasterProductProcessViewModel>>> GetMapStageProductDetail(
        //    [FromQuery] string mode)
        //{
        //    int id = 0;
        //    var result = await _service.GetDetailData(id);
        //    return Ok(result);
        //}

        [HttpGet("get-data-download")]
        public async Task<ActionResult<HdsResponse<MasterProductProcessViewModel>>> GetDataDownLoad([FromQuery] int id)
        {
            var result = await _service.GetDataDownload(id);
            return Ok(result);
        }

        [HttpGet("getDataEdit")]
        [HasPermission(Screens.MasterProductProcess, Actions.View)]
        public async Task<ActionResult<HdsResponse<List<ProductProcessItemsDto>>>> GetDataEdit(
            [FromQuery] string processCode, string productCode, int numberProcess)
        {
            var result = await _service.GetDataEdit(processCode, productCode, numberProcess);
            return Ok(result);
        }

        // [HttpDelete]
        // [HasPermission(Screens.MasterError, Actions.Delete)]
        // public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<string> ids)
        // {
        //     await _service.Delete(ids);
        //     return Deleted();
        // }


        // [HttpPut]
        // [HasPermission(Screens.MasterProductProcess, Actions.Add, Actions.Edit)]
        // public async Task<ActionResult> UpsertMapStageProduct([FromBody] ExpandoObject model)
        // {
        //     StringHelper.TrimAllString(model);
        //     var result = await _service.Upsert(model);
        //     return Ok(result);
        // }

        // [HttpPost("UploadData")]
        // [HasPermission(Screens.MasterProductProcess, Actions.UploadData)]
        // public async Task<ActionResult<HdsResponse<int>>> UploadData([FromBody] string base64String)
        // {
        //     var result = await _service.UploadData(base64String);
        //     return Ok(result);
        // }
        //
        // [HttpGet("download-template")]
        // [HasPermission(Screens.MasterProductProcess, Actions.DownloadTemplate)]
        // public async Task<ActionResult<HdsResponse<string>>> DownloadTemplate([FromQuery] string processCode,
        //     string productCode, string numberProcess)
        // {
        //     var result = await _service.DownloadTemplate(processCode, productCode, numberProcess);
        //
        //     return Ok(result);
        // }
    }
}