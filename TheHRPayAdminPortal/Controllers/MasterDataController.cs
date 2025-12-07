using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TheHRPayAdminPortalService.Interfaces;

namespace TheHRPayClients.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterDataController : ControllerBase
    {
        public readonly IMasterData _masterData;

        public MasterDataController(IMasterData masterData)
        {
            _masterData= masterData;
        }

        [HttpGet("AddressTypes")]
        public async Task<IActionResult> AddressTypes()
        {
            var response = await _masterData.GetAddressTypes();
            return Ok(response);
        }

        [HttpGet("States")]
        public async Task<IActionResult> States()
        {
            var response = await _masterData.GetStates();
            return Ok(response);
        }
        [HttpGet("RuleCategoryMaster")]
        public async Task<IActionResult> RuleCategoryMaster()
        {
            var response = await _masterData.RuleCategoryMaster();
            return Ok(response);
        }
        [HttpGet("RuleTyepMaster")]
        public async Task<IActionResult> RuleTyepMaster()
        {
            var response = await _masterData.RuleTyepMaster();
            return Ok(response);
        }
       

    }
}
