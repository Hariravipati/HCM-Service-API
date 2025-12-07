using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TheHRPayAuthenticationService.Interfaces;

namespace TheHRPayAuthentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RolesController : ControllerBase
    {

        private readonly ITheHRPayRoles _ITheHRPayRoles;

        public RolesController(ITheHRPayRoles TheHRPayRoles)
        {
            _ITheHRPayRoles = TheHRPayRoles;
        }

        [HttpGet("GetAllAdminRoles")]
        public async Task<IActionResult> GetAllAdminRoles()
        {
            try
            {
                var data = await _ITheHRPayRoles.GetAllAdminRoles();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("GetClientUsersRoles")]
        public async Task<IActionResult> GetClientUsersRoles()
        {
            try
            {
                return Ok("TODO:");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    }
}
