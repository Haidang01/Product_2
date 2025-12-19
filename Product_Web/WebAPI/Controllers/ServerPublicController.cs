using HD_Helpers;
using Libs.Models.Commons;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Dynamic;
using System.Threading.Tasks;
using WebAPI.Configuration.Authorization.Attributes;
using WebAPI.Services;
using static Libs.Constants.ConstantSystemPermission;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServerPublicController : HdsControllerBase
    {
        private readonly ServerPublicService _serviceServerPublic;

        public ServerPublicController(ServerPublicService serviceServerPublic)
        {
            _serviceServerPublic = serviceServerPublic;
        }

        [HttpPost("upload-data-printlabel")]
        public async Task<ActionResult> UploadPrint([FromBody] string base64String)
        {
            var res = await _serviceServerPublic.UploadPrintLabel1(base64String);
            return Ok(res);
        }

        [HttpPut]
        public async Task<ActionResult<HdsResponse<int>>> Upsert([FromBody] ExpandoObject data)
        {
            StringHelper.TrimAllString(data);
            var result = await _serviceServerPublic.Upsert1(data);
            return Ok(result);
        }


    }
}
