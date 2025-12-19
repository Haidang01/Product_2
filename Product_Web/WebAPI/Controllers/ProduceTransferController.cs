// using HD_Helpers;
// using Libs.Models.Commons;
// using Libs.Models.ProduceTransfer;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;
// using System;
// using System.Collections.Generic;
// using System.Dynamic;
// using System.Threading.Tasks;
// using WebAPI.Configuration.Authorization.Attributes;
// using WebAPI.Services;
// using static Libs.Constants.ConstantSystemPermission;
//
//
// namespace WebAPI.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class ProduceTransferController : HdsControllerBase
//     {
//         private readonly ProduceTransferServices _service;
//
//         public ProduceTransferController(ILogger logger, ProduceTransferServices service)
//         {
//             _service = service;
//         }
//
//         [HttpPost("search")]
//         [HasPermission(Screens.ProduceTransfer, Actions.View)]
//         public async Task<ActionResult<HdsResponse<List<ProduceTransfersSearchDto>>>> GetSearchData(
//             [FromQuery] int pageSize, [FromQuery] int pageIndex,
//             [FromBody] Dictionary<string, string> model)
//         {
//             var result = await _service.GetData(model, pageSize, pageIndex);
//             return Ok(result);
//         }
//
//         //[HttpGet("lotNo")]
//         //public async Task<ActionResult> GetModalData([FromQuery] string productCode, string warehouseCode)
//         //{
//         //    ServiceResponseModel res = new();
//         //    try
//         //    {
//         //        res = await _service.GetDataLotNo(productCode, warehouseCode);
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        _logger.LogError(ex.Message);
//         //        res.OnException(devMessage: ex.Message);
//         //    }
//         //    return Ok(res);
//         //}
//         /// <summary>
//         /// Chi tiet
//         /// </summary>
//         /// <param name="itemId"></param>
//         /// <returns></returns>
//         [HttpGet("{id:int}")]
//         [HasPermission(Screens.ProduceTransfer, Actions.View)]
//         public async Task<ActionResult<HdsResponse<ProduceTranserViewModel>>> GetModalData(int id)
//         {
//             var result = await _service.GetModalData(id);
//             return Ok(result);
//         }
//
//         /// <summary>
//         /// Insert or Update
//         /// </summary>
//         /// <param name="model"></param>
//         /// <returns></returns>
//         [HttpPut]
//         [HasPermission(Screens.ProduceTransfer, Actions.Add, Actions.Edit)]
//         //public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ProduceTranserUpsertModel model)
//         //{
//         //    StringHelper.TrimAllString(model);
//         //    var result = await _service.Upsert(model);
//         //    return Ok(result);
//         //}
//         public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ExpandoObject model)
//         {
//             StringHelper.TrimAllString(model);
//             var result = await _service.Upsert(model);
//             return Ok(result);
//         }
//
//         /// <summary>
//         /// Xoa
//         /// </summary>
//         /// <param name="itemId"></param>
//         /// <returns></returns>
//         [HttpDelete("{id:int}")]
//         [HasPermission(Screens.ProduceTransfer, Actions.Delete)]
//         public async Task<ActionResult<HdsResponse<string>>> Delete(int Id)
//         {
//             await _service.Delete(Id);
//             return Deleted();
//         }
//         //[HttpGet("GetListItemTransfer")]
//         //public async Task<ActionResult> GetListItemTransfer(string wo)
//         //{
//         //    ServiceResponseModel res = new ServiceResponseModel();
//         //    try
//         //    {
//         //        res = await _service.GetListItemTransfer(wo);
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        res.OnException(devMessage: ex.Message);
//         //    }
//         //    return Ok(res);
//         //}
//
//         //[HttpPost("SaveProduceTransfer")]
//         //public async Task<ActionResult> SaveProduceTransfer([FromBody] List<ProduceTransferHTModel> obj)
//         //{
//         //    ServiceResponseModel res = new ServiceResponseModel();
//         //    try
//         //    {
//         //        StringHelper.TrimAllString(obj);
//         //        res = await _service.SaveProduceTransfer(obj);
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //        res.OnException(devMessage: ex.Message);
//         //    }
//         //    return Ok(res);
//         //}
//     }
// }