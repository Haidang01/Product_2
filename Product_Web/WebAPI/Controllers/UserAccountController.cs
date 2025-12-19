using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using Libs.Models.Commons;
using Libs.Models.UserAccount;
using WebAPI.Services;
using HD_Helpers;
using System.Dynamic;
using WebAPI.Configuration.Authorization.Attributes;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAccountController : HdsControllerBase
    {
        private readonly UserAccountServices _service;

        public UserAccountController(ILogger logger, UserAccountServices service)
        {
            _service = service;
        }

        [HttpPost("search")]
        [HasPermission(Screens.UserAccount, Actions.View)]
        public async Task<ActionResult> GetSearch(
            [FromQuery] int pageSize, [FromQuery] int pageIndex,
            [FromBody] Dictionary<string, string> searchCriteria)
        {
            StringHelper.TrimAllString(searchCriteria);
            var result = await _service.GetData(searchCriteria, pageSize, pageIndex);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [HasPermission(Screens.UserAccount, Actions.View)]
        public async Task<ActionResult> GetDetail([FromRoute] Guid id)
        {
            var result = await _service.GetDataById(id);

            return Ok(result);
        }

        [HttpPut]
        [HasPermission(Screens.UserAccount, Actions.Add, Actions.Edit)]
        public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ExpandoObject model)
        {
            StringHelper.TrimAllString(model);
            var result = await _service.Upsert(model);
            return Ok(result);
        }

        [HttpPost("upload-data")]
        [HasPermission(Screens.UserAccount, Actions.UploadData)]
        public async Task<ActionResult<HdsResponse<bool>>> UploadData([FromBody] string base64String)
        {
            var result = await _service.UploadData(base64String);
            return Ok(result);
        }

        [HttpGet("download-template")]
        [HasPermission(Screens.UserAccount, Actions.DownloadTemplate)]
        public async Task<ActionResult> DownloadTemplate()
        {
            var res = await _service.DownloadTemplate();
            return Ok(res);
        }

        [HttpPut("change-password")]
        [HasPermission(Screens.UserAccount, Actions.Edit)]
        public async Task<ActionResult<HdsResponse<bool>>> ChangePassword(
            [FromBody] UserAccountUpdatePasswordModel model)
        {
            var res = await _service.ChangePassword(model);
            return Ok(res);
        }


        [HttpDelete]
        [HasPermission(Screens.UserAccount, Actions.Delete)]
        public async Task<ActionResult<HdsResponse<string>>> Delete([FromBody] List<string> ids)

        {
            await _service.Delete(ids);
            return Deleted();
        }

    }
}