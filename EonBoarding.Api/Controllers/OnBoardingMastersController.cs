
using Helpers;
using Microsoft.AspNetCore.Mvc;

namespace EonBoarding.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OnBoardingMastersController : ControllerBase
    {
        private readonly IClientEobMasters _clientEobMasters;

        public OnBoardingMastersController(IClientEobMasters clientEobMasters)
        {
            _clientEobMasters = clientEobMasters;
        }

        private IActionResult MapResponse(StandardResponse resp)
        {
            if (resp == null) return StatusCode(500);

            return resp.status switch
            {
                "200" => Ok(resp.data),
                "204" => NoContent(),
                "201" => BadRequest(resp.data),
                "400" => BadRequest(resp.data),
                "500" => StatusCode(500, resp.data),
                _ => Ok(resp.data)
            };
        }

        [HttpGet("states")]
        public async Task<IActionResult> GetStates()
        {
            var resp = await _clientEobMasters.GetStates();
            return MapResponse(resp);
        }

        [HttpGet("locations")]
        public async Task<IActionResult> GetLocations()
        {
            var resp = await _clientEobMasters.GetLocations();
            return MapResponse(resp);
        }

        [HttpGet("clients")]
        public async Task<IActionResult> GetClients()
        {
            var resp = await _clientEobMasters.GetClients();
            return MapResponse(resp);
        }

        [HttpGet("clients/{clientId:int}/departments")]
        public async Task<IActionResult> GetDepartmentsByClient(int clientId)
        {
            var resp = await _clientEobMasters.GetDepartmentsByClient(clientId);
            return MapResponse(resp);
        }

        [HttpGet("clients/{clientId:int}/departments/{departmentId:int}/subdepartments")]
        public async Task<IActionResult> GetSubDepartments(int clientId, int departmentId)
        {
            var resp = await _clientEobMasters.GetSubDepartments(clientId, departmentId);
            return MapResponse(resp);
        }

        [HttpGet("clients/{clientId:int}/departments/{departmentId:int}/subdepartments/{subDepartmentId:int}/designations")]
        public async Task<IActionResult> GetDesignations(int clientId, int departmentId, int subDepartmentId)
        {
            var resp = await _clientEobMasters.GetDesignations(clientId, departmentId, subDepartmentId);
            return MapResponse(resp);
        }

        [HttpGet("clients/{clientId:int}/documents")]
        public async Task<IActionResult> GetClientDocuments(
            int clientId,
            [FromQuery] int? departmentId = null,
            [FromQuery] int? subDepartmentId = null,
            [FromQuery] int? designationId = null)
        {
            var resp = await _clientEobMasters.GetClientDocuments(clientId, departmentId, subDepartmentId, designationId);
            return MapResponse(resp);
        }

        [HttpGet("role-mappings")]
        public async Task<IActionResult> GetRoleMappings()
        {
            var resp = await _clientEobMasters.GetRoleMappings();
            return MapResponse(resp);
        }

        [HttpGet("designation-job-category-mappings")]
        public async Task<IActionResult> GetDesignationJobCategoryMappings()
        {
            var resp = await _clientEobMasters.GetDesignationJobCategoryMappings();
            return MapResponse(resp);
        }

        [HttpGet("paycodes")]
        public async Task<IActionResult> GetClientPaycodeMappings([FromQuery] string cpmClientId)
        {
            var resp = await _clientEobMasters.GetClientPaycodeMappings(cpmClientId ?? string.Empty);
            return MapResponse(resp);
        }
    }
}
