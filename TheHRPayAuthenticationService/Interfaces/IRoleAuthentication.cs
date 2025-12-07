using Authentication;
using Dapper;
using DBHelper.cs.Interfaces;
using Helpers;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheHRPayAuthenticationService.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace TheHRPayAuthenticationService.Interfaces
{
    public  interface  IRoleAuthentication
    {
        Task<StandardResponse> AdminLogin(AdminloginModel adminlogin);
        Task<StandardResponse> InsertAdminUser(AdminUserModel adminUser);
        Task<StandardResponse> OrgUserlogin(UserloginModel userlogin); // TODO : once created organization db and tables then develop
    }

    public class RoleAuthentication : IRoleAuthentication
    {
        private readonly IConnectionStringService _connectionStringService;
        private readonly IDapper _dapper;
        private readonly string _connectionString;
        private readonly ICustomAuthenticationManager Authentication;
        public RoleAuthentication(IDapper dapper, IConnectionStringService connectionStringService, IConfiguration config,
            ICustomAuthenticationManager _Authentication)
        {
            _connectionStringService = connectionStringService;
            _dapper = dapper;
            this.Authentication = _Authentication;
            _connectionString = config.GetConnectionString("MasterConnection");
        }
        public async Task<StandardResponse> AdminLogin(AdminloginModel adminlogin)
        {
            StandardResponse result = new StandardResponse();
            ErrorClass errorClass = new ErrorClass();

            try
            {
                string sqlQuery = @"
                    SELECT 
                        R.Rolename,
                        u.AdminloginID,
                        u.AdminRoleId,
                        u.AdminMobileNo,
                        u.AdminEmailId,
                        u.AdminUserId,
                        u.AdminUserName 
                    FROM 
                        AdminUsers u
                    INNER JOIN 
                        AdminRoles R ON R.AdminRoleId = u.AdminRoleId
                    WHERE 
                        u.IsActive = 1 
                        AND (u.AdminEmailId = @Identifier  OR u.AdminloginID = @Identifier  OR Cast(u.AdminMobileNo as varchar(100)) = @Identifier) 
                        AND u.AdminPassword = @Password";

                var parameters = new DynamicParameters();
                parameters.Add("@Identifier", adminlogin.Identifier);
                parameters.Add("@Password", adminlogin.Password); // Ensure proper security for passwords

                var user = await Task.FromResult(_dapper.Get<UserLoginResponse>(_connectionString, sqlQuery, parameters, CommandType.Text));

                if (user != null)
                {
                    result.status = "200";
                    user.OrgId = "ALL";
                    user.PrfixValue = "DEFAULT";
                    user.token = Authentication.Authentication(user.AdminUserId.ToString(), "ALL");


                    result.data = user; // Return user details including role
                }
                else
                {
                    result.status = "401"; // Unauthorized
                    errorClass.UserMessage = "Invalid login credentials.";
                    errorClass.Code = "401";
                    errorClass.InternalMessage = "Invalid login credentials.";

                    result.data = errorClass;
                }
            }
            catch (Exception ex)
            {
                result.status = "500";
                errorClass.UserMessage = "Error during login Please contact suport";
                errorClass.Code = "500";
                errorClass.InternalMessage = $"Error during login: {ex.Message}";

                result.data = errorClass;
                result.data = $"Error during login: {ex.Message}";

            }

            return result;
        }

        public Task<StandardResponse> OrgUserlogin(UserloginModel userlogin)
        {
            throw new NotImplementedException();
        }

        public async Task<StandardResponse> InsertAdminUser(AdminUserModel adminUser)
        {
            StandardResponse result = new StandardResponse();
            ErrorClass errorClass = new ErrorClass();

            try
            {
                // Check for existing email
                string checkEmailQuery = @"SELECT COUNT(1) FROM AdminUsers WHERE AdminEmailId = @AdminEmailId";
                var parameters1 = new DynamicParameters();
                parameters1.Add("@AdminEmailId", adminUser.AdminEmailId);
                var emailCount = await Task.FromResult(_dapper.Get<int>(_connectionString, checkEmailQuery, parameters1, CommandType.Text));

                if (emailCount > 0)
                {
                    result.status = "400";
                    errorClass.UserMessage = "Email already exists.";
                    errorClass.Code = "400";
                    errorClass.InternalMessage = "Duplicate email entry detected.";
                    result.data = errorClass;
                    return result;
                }

                // Check for existing mobile number
                string checkMobileQuery = @"SELECT COUNT(1) FROM AdminUsers WHERE AdminMobileNo = @AdminMobileNo";
                var parameters2 = new DynamicParameters();
                parameters2.Add("@AdminMobileNo", adminUser.AdminMobileNo);
                var mobileCount = await Task.FromResult(_dapper.Get<int>(_connectionString, checkMobileQuery, parameters2, CommandType.Text));

                if (mobileCount > 0)
                {
                    result.status = "400";
                    errorClass.UserMessage = "Mobile number already exists.";
                    errorClass.Code = "400";
                    errorClass.InternalMessage = "Duplicate mobile number entry detected.";
                    result.data = errorClass;
                    return result;
                }

                string sqlQuery = @"
                        INSERT INTO AdminUsers (AdminRoleId, AdminUserName, AdminEmailId, AdminMobileNo, IsActive) 
                        VALUES (@AdminRoleId, @AdminUserName, @AdminEmailId, @AdminMobileNo, @IsActive);
                    ";

                var parameters = new DynamicParameters();
                parameters.Add("@AdminRoleId", adminUser.AdminRoleId);
                parameters.Add("@AdminUserName", adminUser.AdminUserName);
                parameters.Add("@AdminEmailId", adminUser.AdminEmailId);
                parameters.Add("@AdminMobileNo", adminUser.AdminMobileNo);
                parameters.Add("@IsActive", adminUser.IsActive);
                var rowsAffected =await Task.FromResult(_dapper.Execute(_connectionString, sqlQuery, parameters, CommandType.Text));
                

                if (rowsAffected > 0)
                {
                    result.status = "200"; // Success
                    result.data = "Admin user created successfully.";
                }
                else
                {
                    result.status = "400"; // Bad Request
                    errorClass.UserMessage = "Failed to create admin user.";
                    errorClass.Code = "400";
                    errorClass.InternalMessage = "No rows affected.";

                    result.data = errorClass;
                }
            }
            catch (Exception ex)
            {
                result.status = "500"; // Server Error
                errorClass.UserMessage = "Error during user creation. Please contact support.";
                errorClass.Code = "500";
                errorClass.InternalMessage = $"Error during user creation: {ex.Message}";

                result.data = errorClass;
            }

            return result;
        }
    }
}
