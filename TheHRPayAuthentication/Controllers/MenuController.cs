using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TheHRPayAuthenticationService.Interfaces;
using TheHRPayAuthenticationService.Models;

namespace TheHRPayAuthentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class MenuController : ControllerBase
    {
        private readonly IMenu _menu;
        public MenuController(IMenu menu)
        {
            this._menu = menu;
        }

        [HttpPost("InsertAdminMenuItem")]
        [AllowAnonymous]
        public async Task<IActionResult> InsertAdminMenuItem(MenuItem menuItem)
        {
            try
            {
                var response = await _menu.InsertAdminMenuItem(menuItem);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("GetAdminMenu")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAdminMenu()
        {
            try
            {
                var response = await _menu.GetAdminMenu();
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
