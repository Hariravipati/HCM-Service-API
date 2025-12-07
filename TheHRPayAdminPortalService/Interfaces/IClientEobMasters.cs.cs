using Helpers;
using System;
using System.Threading.Tasks;
using TheHRPayAdminPortalService.Models;

namespace TheEobService.Interfaces
{
    internal interface IClientEobMasters
    {
        public Task<StandardResponse> GetStates();
        public Task<StandardResponse> GetLocations();
        public Task<StandardResponse> GetClients();

        // Client document setup lookups
        public Task<StandardResponse> GetDepartmentsByClient(int clientId);
        public Task<StandardResponse> GetSubDepartments(int clientId, int departmentId);
        public Task<StandardResponse> GetDesignations(int clientId, int departmentId, int subDepartmentId);

        // Documents for client with optional department/sub-department/designation (OR IS NULL semantics)
        public Task<StandardResponse> GetClientDocuments(int clientId, int? departmentId = null, int? subDepartmentId = null, int? designationId = null);

        // Role mappings and job-category mappings
        public Task<StandardResponse> GetRoleMappings();
        public Task<StandardResponse> GetDesignationJobCategoryMappings();

        // Client paycode mappings (cpm_clientid is varchar in DB)
        public Task<StandardResponse> GetClientPaycodeMappings(string cpmClientId);
    }
}
