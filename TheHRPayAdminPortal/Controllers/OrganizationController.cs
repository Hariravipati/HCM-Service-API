using Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TheHRPayAdminPortalService.Models;

namespace TheHrAdmin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrganizationController : ControllerBase
    {
        private readonly IOrganizationSetup _organizationSetup;
        public OrganizationController(IOrganizationSetup organizationSetup)
        {
            this._organizationSetup = organizationSetup;
        }


        [HttpPost("CreateOrganization")]
        public async Task<IActionResult> CreateOrganization([FromBody] OrganizationInfo organizationSetup)
        {
            var response = await this._organizationSetup.CreateOrganization(organizationSetup, 1);
            return Ok(response);
        }


        [HttpGet("GetOrganizationsByStatus")]
        public async Task<IActionResult> GetOrganizationsByStatus(int Status)
        {
            var response = await this._organizationSetup.GetOrganizationsByStatus(Status);
            return Ok(response);
        }

        [HttpPost("UpdateOrganization")]
        public async Task<IActionResult> UpdateOrganization([FromBody] OrganizationInfo organizationSetup)
        {
            var response = await this._organizationSetup.UpdateOrganization(organizationSetup, 1);
            return Ok(response);
        }

        [HttpPost("CreateOrganizationSourceDetails")]
        public async Task<IActionResult> CreateOrganizationSourceDetails([FromBody] OrganizationSourceDetail organizationSourceDetails)
        {
            var userIdClaim = User.FindFirst("x-user-id");
            string Shortname = User.FindFirst("x-company-id").Value;
            var response = await this._organizationSetup.InsertOrganizationSourceDetail(organizationSourceDetails, userIdClaim.Value);
            return Ok(response);
        }

        [HttpPost("CreateOrgRootUser")]
        public async Task<IActionResult> CreateOrganizationRootUser([FromBody] OrgRootUser orgRootUser)
        {
            var response = await this._organizationSetup.CreateOrganizationRootUser(orgRootUser);
            return Ok(response);
        }


        [HttpPost("UpdateOrgRootUser")]
        public async Task<IActionResult> UpdateOrganizationRootUser([FromBody] OrgRootUser orgRootUser)
        {
            var response = await this._organizationSetup.UpdateOrganizationRootUser(orgRootUser);
            return Ok(response);
        }

        [HttpPost("GetOrgRootUser")]
        public async Task<IActionResult> CreateOrganizationRootUser(long RootUserid)
        {
            var response = await this._organizationSetup.GetOrgRootUser(RootUserid);
            return Ok(response);
        }
    }
}
