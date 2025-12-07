using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TheHRPayAuthenticationService.Interfaces;
using TheHRPayAuthenticationService.Models;

namespace TheHRPayAuthentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class RoleAuthentication : ControllerBase
    {

        private readonly IRoleAuthentication _RoleAuthentication;
        public RoleAuthentication(IRoleAuthentication RoleAuthentication)
        {
            this._RoleAuthentication = RoleAuthentication;
        }

      
        [HttpPost("AdminLogin")]
        [AllowAnonymous]
        public async Task<IActionResult> AdminLogin(AdminloginModel adminlogin)
        {
            try
            {
                var response = await _RoleAuthentication.AdminLogin(adminlogin);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("InsertAdminUser")]
        public async Task<IActionResult> InsertAdminUser(AdminUserModel AdminUserModel)
        {
            try
            {
                var response = await _RoleAuthentication.InsertAdminUser(AdminUserModel);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }



        [HttpPost("UsersLogin")]
        public async Task<IActionResult> Users()
        {
            try
            {
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
