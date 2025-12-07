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
    public interface IMasterData
    {
        public Task<StandardResponse> GetAdminRoles();
        public Task<StandardResponse> GetAddressTypes();
        public Task<StandardResponse> GetStates();
        public Task<StandardResponse> RuleCategoryMaster();
        public Task<StandardResponse> RuleTyepMaster();

    }
}
