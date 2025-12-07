
using Authentication;
using Dapper;
using DBHelper.cs.Interfaces;
using Helpers;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TheHRPayAdminPortalService.Interfaces;
using TheHRPayAdminPortalService.Models;

namespace TheHRPayAdminPortalService.Implementations
{
    public class MasterData : IMasterData
    {

        private readonly IConnectionStringService _connectionStringService;
        private readonly IDapper _dapper;
        private readonly string _connectionString;
        private readonly ICustomAuthenticationManager Authentication;
        private readonly IConfiguration connection;
        private readonly IDapperTransactionHelper _dapperHelper;

        public MasterData(IDapper dapper, IConfiguration configuration, IDapperTransactionHelper dapperHelper)
        {
            _dapper = dapper;
            _dapperHelper = dapperHelper;
            _connectionString = configuration.GetConnectionString("MasterConnection");
        }


        public async Task<StandardResponse> GetAdminRoles()
        {
            StandardResponse standardResponse = new StandardResponse();
            try
            {
                string sql = "SELECT AdminRoleId, Rolename, RoleDescription, IsActive FROM dbo.AdminRoles with (Nolock)";

                var adminRoles = Task.FromResult(_dapper.GetAll<AdminRole>(_connectionString,sql,null,CommandType.Text)).Result;
                if (adminRoles != null && adminRoles.Any())
                {
                    standardResponse.status = "200";
                    standardResponse.data = adminRoles;
                }
                else
                {
                    standardResponse.status = "404";
                    standardResponse.status = "No organizations found with the specified status.";
                }

                return standardResponse;
            }
            catch (Exception ex) {

                standardResponse.status = "500";
                standardResponse.data = new ErrorClass() {Code = "500",InternalMessage=ex.Message,UserMessage="Failed to get roles" };

                return standardResponse;
            }
          
        }


        public Task<StandardResponse> GetAddressTypes( )
        {
            try
            {
                var sqlAddressTypes = $"Select addid,addType,addName,status From AddressTypeMaster where Status='A'";
                var addressTypeMaster = _dapper.GetAll<AddressTypeMaster>(_connectionString, sqlAddressTypes, null, commandType: CommandType.Text);

                StandardResponse standardResponse = new StandardResponse()
                {
                    status = "200",
                    data = addressTypeMaster
                };
                return Task.FromResult(standardResponse);
            }
            catch (Exception ex)
            {
                StandardResponse standardResponse = new StandardResponse()
                {
                    status = "500",
                    data = new ErrorClass() { Code = "500", InternalMessage = ex.Message.ToString(), UserMessage = "Failed to create Client! Please Contact Support Team" }
                };
                return Task.FromResult(standardResponse);
            }
        }

        public Task<StandardResponse> GetStates( )
        {
            try
            {
                var sqlStates = $"Select id,contryCode,stateCode,startShortName,stateName,status From StateMaster with (Nolock)";
                var sStateMaster = _dapper.GetAll<StateMaster>(_connectionString, sqlStates, null, commandType: CommandType.Text);

                StandardResponse standardResponse = new StandardResponse()
                {
                    status = "200",
                    data = sStateMaster
                };
                return Task.FromResult(standardResponse);
            }
            catch (Exception ex)
            {
                StandardResponse standardResponse = new StandardResponse()
                {
                    status = "500",
                    data = new ErrorClass() { Code = "500", InternalMessage = ex.Message.ToString(), UserMessage = "Failed to create Client! Please Contact Support Team" }
                };
                return Task.FromResult(standardResponse);
            }
        }

        public Task<StandardResponse> RuleCategoryMaster( )
        {
            try
            {
                var sqlRuleCategory = $"Select ruleId,ruleName,status From RuleCategoryMaster with (Nolock)";
                var sStateMaster = _dapper.GetAll<RuleCategoryMaster>(_connectionString, sqlRuleCategory, null, commandType: CommandType.Text);

                StandardResponse standardResponse = new StandardResponse()
                {
                    status = "200",
                    data = sStateMaster
                };
                return Task.FromResult(standardResponse);
            }
            catch (Exception ex)
            {
                StandardResponse standardResponse = new StandardResponse()
                {
                    status = "500",
                    data = new ErrorClass() { Code = "500", InternalMessage = ex.Message.ToString(), UserMessage = "Failed to create Client! Please Contact Support Team" }
                };
                return Task.FromResult(standardResponse);
            }
        }

        public Task<StandardResponse> RuleTyepMaster()
        {
            throw new NotImplementedException();
        }
    }
}
