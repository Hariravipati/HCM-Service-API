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
    public class ClientController : ControllerBase
    {
        private readonly IClientSetup _clientService;

        public ClientController(IClientSetup clientService)
        {
            _clientService = clientService;
        }

        // Create a new company
        [HttpPost("CreateClient")]
        public async Task<IActionResult> CreateClient([FromBody] ClientDetailsRequest createClientRequest)
        {
            var response = await _clientService.CreateClient(createClientRequest);
            return Ok(response);
        }

        [HttpPost("UpdateClient")]
        public async Task<IActionResult> UpdateClient([FromBody] UpdateClientRequest updateClientRequest)
        {
            var response = await _clientService.UpdateClients(updateClientRequest);
            return Ok(response);
        }

        [HttpPost("AddClientAddress")]
        public async Task<IActionResult> AddClientAddress([FromBody] List<ClientAddressRequest> clientAddress)
        {
            try
            {
                return Ok(await _clientService.AddClientAddress(clientAddress));
            }
            catch (Exception ex)
            {
                return Ok();

            }
        }
        [HttpPost("GetClientDetails")]
        public async Task<IActionResult> GetClientDetailsById([FromBody] long ClientId)
        {
            var response = await _clientService.GetClientDetails(ClientId);
            return Ok(response);
        }


    }
}
