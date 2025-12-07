using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnBoardingService.Interfaces;

namespace OnBoarding_Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OnBoardingMastersController : ControllerBase
    {
        private readonly IClientOnboardigMasters _clientOnboardigMasters;
        public OnBoardingMastersController(IClientOnboardigMasters clientOnboardigMasters)
        {
            _clientOnboardigMasters = clientOnboardigMasters;
        }

        [HttpGet("GetStates")]
        public async Task<IActionResult> GetStates()
        {
       
            var result = await _clientOnboardigMasters.GetStates();
            return Ok(result);
        }

        [HttpGet("GetLocations/{clientId}")]
        public async Task<IActionResult> GetLocations(int clientId)
        {
            var result = await _clientOnboardigMasters.GetLocations(clientId);
            return Ok(result);

        }

        [HttpGet("GetClients")]
        public async Task<IActionResult> GetClients()
        {
            var result = await _clientOnboardigMasters.GetClients();
            return Ok(result);

        }

        [HttpGet("GetDepartmentsByClient/{clientId}")]
        public async Task<IActionResult> GetDepartmentsByClient(int clientId)
        {
            var result = await _clientOnboardigMasters.GetDepartmentsByClient(clientId);
            return Ok(result);
        }

        [HttpGet("GetSubDepartments/{clientId}/{departmentId}")]
        public async Task<IActionResult> GetSubDepartments(int clientId, int departmentId)
        {
            var result = await _clientOnboardigMasters.GetSubDepartments(clientId, departmentId);
            return Ok(result);
        }


        [HttpGet("GetDesignations/{clientId}/{departmentId}/{subDepartmentId}")]
        public async Task<IActionResult> GetDesignations(int clientId, int departmentId, int subDepartmentId)
        {
            var result = await _clientOnboardigMasters.GetDesignations(clientId, departmentId, subDepartmentId);
            return Ok(result);
        }


        [HttpGet("GetClientDocuments/{clientId}")]
        public async Task<IActionResult> GetClientDocuments(int clientId, [FromQuery] int? departmentId = null, [FromQuery] int? subDepartmentId = null, [FromQuery] int? designationId = null)
        {
            var result = await _clientOnboardigMasters.GetClientDocuments(clientId, departmentId, subDepartmentId, designationId);
            return Ok(result);
        }

        [HttpGet("GetRoleMappings")]
        public async Task<IActionResult> GetRoleMappings()
        {
            var result = await _clientOnboardigMasters.GetRoleMappings();
            return Ok(result);
        }

        [HttpGet("GetDesignationJobCategoryMappings")]
        public async Task<IActionResult> GetDesignationJobCategoryMappings()
        {
            var result = await _clientOnboardigMasters.GetDesignationJobCategoryMappings();
            return Ok(result);

        }

        [HttpGet("GetClientPaycodeMappings/{cpmClientId}")]
        public async Task<IActionResult> GetClientPaycodeMappings(string cpmClientId)
        {
            var result = await _clientOnboardigMasters.GetClientPaycodeMappings(cpmClientId);
            return Ok(result);
        }
    }
 }
