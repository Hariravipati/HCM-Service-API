using Dapper;
using DBHelper.cs.Interfaces;
using Helpers;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheHRPayAuthenticationService.Models;

namespace TheHRPayAuthenticationService.Interfaces
{
    public interface ITheHRPayRoles
    {
        Task<StandardResponse> GetAllAdminRoles();
        Task<StandardResponse> GetAllOrgRoles(string org); // TODO : once created organization db and tables
    }

    public class TheHRPayRoles: ITheHRPayRoles
    {
        private readonly IConnectionStringService _connectionStringService;
        private readonly IDapper _dapper;
        private readonly string _connectionString;
        public TheHRPayRoles(IDapper dapper, IConnectionStringService connectionStringService, IConfiguration config)
        {
            _connectionStringService = connectionStringService;
            _dapper = dapper;
            _connectionString = config.GetConnectionString("MasterConnection");
        }


        public async Task<StandardResponse> GetAllAdminRoles()
        {
            StandardResponse result = new StandardResponse();
            ErrorClass errorClass = new ErrorClass();

            try
            {
                string sqlQuery = @"SELECT 
                    AdminRoleId,
                    Rolename,
                    RoleDescription,
                    IsActive FROM [dbo].[AdminRoles]";
                var parameters = new DynamicParameters(); 
                var roles = _dapper.GetAll<AdminRoleResponse>(
                    Connectionstring: _connectionString,
                    sp: sqlQuery,
                    parms: parameters,
                    commandType: CommandType.Text
                );

                if (roles != null && roles.Any())
                {
                    result.status = "200";
                    result.data = roles; 
                }
                else
                {
                    result.status = "404"; 
                    errorClass.UserMessage = "No admin roles found.";
                    errorClass.Code = "404";
                    errorClass.InternalMessage = "No records exist in AdminRoles table.";

                    result.data = errorClass;
                }
            }
            catch (Exception ex)
            {
                result.status = "500";
                errorClass.UserMessage = "Error retrieving admin roles. Please contact support";
                errorClass.Code = "500";
                errorClass.InternalMessage = $"Error retrieving admin roles: {ex.Message}";

                result.data = errorClass;
            }

            return await Task.FromResult(result);
        }
       

        public Task<StandardResponse> GetAllOrgRoles(string org)
        {
            throw new NotImplementedException();
        }
    }
}
