using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Helpers;
using TheHRPayAdminPortalService.Models;
namespace TheHRPayAdminPortalService.Interfaces
{
    public interface IClientSetup
    {

        Task<StandardResponse> CreateClient(ClientDetailsRequest clientRequest );
        Task<StandardResponse> AddClientAddress(List<ClientAddressRequest> clientAddress );
        Task<StandardResponse> GetClientDetails(long clientId);
        Task<StandardResponse> UpdateClients(UpdateClientRequest clientRequest);
    }


}
