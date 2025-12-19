using HD_Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Libs.Models.Login;
using WebAPI.Services;
using Libs.Models.Commons;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SystemLoginController : HdsControllerBase
{
    private readonly SystemLoginServices _service;


    public SystemLoginController(SystemLoginServices service)
    {
        _service = service;
    }

    /// <summary>
    /// Đăng nhập vào hệ thống.
    /// </summary>
    [HttpPost("signin")]
    public async Task<ActionResult<HdsResponse<object>>> Login([FromBody] LoginModel req)
    {
        StringHelper.TrimAllString(req);
        var result = await _service.Login(req);
        return Ok(result);
    }

    /// <summary>
    /// Lấy danh sách tên người dùng.
    /// </summary>
    [HttpGet("list-user-names")]
    public async Task<ActionResult<HdsResponse<Dictionary<string, string>>>> ListUserName()
    {
        var result = await _service.GetListUserName();
        return Ok(result);
    }

    /// <summary>
    /// Đăng ký tài khoản mới.
    /// </summary>
    [HttpPost("signup")]
    public async Task<ActionResult<HdsResponse<int>>> Register([FromBody] UserModel req)
    {
        StringHelper.TrimAllString(req);
        var result = await _service.Register(req);
        return Created(result);
    }

    /// <summary>
    /// Lấy thông tin quyền của người dùng.
    /// </summary>
    [HttpGet("permissions")]
    public async Task<ActionResult<HdsResponse<SystemLoginPermissionModel>>> Permissions([FromQuery] string userName)
    {
        var result = await _service.GetPermissions(userName);
        return Ok(result);
    }
}