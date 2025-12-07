
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TheHRPayAdminPortalService.Interfaces;
using TheHRPayAdminPortalService.Models;


namespace TheHRPayClients.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

   
    public class DcaPayrollSetupController : ControllerBase
    {

        private readonly IDcaPayrollRulesSetup _rulesSetup;


        public DcaPayrollSetupController(IDcaPayrollRulesSetup rulesSetup)
        {
            _rulesSetup = rulesSetup;
        }

        [HttpPost("AddDcaPayrollRules")]
        public async Task<IActionResult> AddDcaPayrollRules([FromBody] List<ClientRulesMapping> clientRulesMapping)
        {
            var response = await _rulesSetup.ClientPayrollRulesMappings(clientRulesMapping);
            return Ok(response);
        }

        [HttpPost("DeleteDcaPayrollRules")]
        public async Task<IActionResult> DeleteDcaPayrollRules([FromBody] int CrId )
        {
            var response = await _rulesSetup.DeleteDcaPayrollRules(CrId);
            return Ok(response);
        }

        [HttpGet("GetPayrollRulesOnClient")]
        public async Task<IActionResult> GetPayrollRulesOnClient([FromBody] string ClientId)
        {
            var response = await _rulesSetup.GetPayrollRulesOnClient(ClientId);
            return Ok(response);
        }

    }
}
