
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Helpers;
using Microsoft.Extensions.Configuration;
using System.Data;
using Dapper;
using System.Text.Json;
using TheHRPayAdminPortalService.Models;

namespace TheHRPayAdminPortalService.Interfaces
{
    public interface IDcaPayrollRulesSetup
    {
        Task<StandardResponse> ClientPayrollRulesMappings(List<ClientRulesMapping> clientRulesMapping );
        Task<StandardResponse> DeleteDcaPayrollRules(int CrId );
        Task<StandardResponse> GetPayrollRulesOnClient(string ClientId );
    }

}
