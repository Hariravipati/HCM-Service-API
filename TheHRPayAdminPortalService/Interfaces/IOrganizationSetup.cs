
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
using TheHRPayAdminPortalService.Models;

namespace Admin
{
    #region Orgnigation Interfaces
    public interface IOrganizationSetup
    {

        public Task<StandardResponse> CreateOrganization(OrganizationInfo organizationInfo, long LoginId);
        public Task<StandardResponse> UpdateOrganization(OrganizationInfo organizationInfo, long LoginId);
        public Task<StandardResponse> GetOrganizationsByStatus(int isActive);
        public Task<StandardResponse> CreateOrganizationRootUser(OrgRootUser orgRootUser);
        public Task<StandardResponse> UpdateOrganizationRootUser(OrgRootUser orgRootUser);
        public Task<StandardResponse> GetOrgRootUser(long OrgId);
        //public Task<StandardResponse> CreateOrganizationSourceDetails(OrganizationSourceDetails organizationSourceDetails, long LoginId);

        #region Server creation

        Task<StandardResponse> InsertOrganizationSourceDetail(OrganizationSourceDetail detail, string createdBy);

        #endregion end server cretaion
    }

    #endregion

    public class OrganizationSetup : IOrganizationSetup
    {
        private readonly IConnectionStringService _connectionStringService;
        private readonly IDapper _dapper;
        private readonly string _connectionString;
        private readonly ICustomAuthenticationManager Authentication;
        private readonly IConfiguration connection;
        private readonly IDapperTransactionHelper _dapperHelper;

        public OrganizationSetup(IDapper dapper, IConfiguration configuration, IDapperTransactionHelper dapperHelper )
        {
            _dapper = dapper;
            _dapperHelper = dapperHelper;
            _connectionString = configuration.GetConnectionString("MasterConnection");
        }

        #region Orgnigation Creation
        public async Task<StandardResponse> CreateOrganization(OrganizationInfo organizationInfo, long LoginId)
        {
            StandardResponse result = new StandardResponse();


            var validations = Orgfieldvalidation(organizationInfo);
            validations.AddRange(OrgfieldDuplicatevalidation(organizationInfo));

            if (validations.Count > 0)
            {
                result.status = "400";
                result.data = validations;
            }
            else
            {
                _dapperHelper.Execute(_connectionString, (connectionTran, transaction) =>
                {
                    try
                    {

                        var parameters = new DynamicParameters();
                        parameters.Add("@OrgName", organizationInfo.OrgName, DbType.String);
                        parameters.Add("@OrgShortName", organizationInfo.OrgShortName, DbType.String);
                        parameters.Add("@OrgContactNo", organizationInfo.OrgContactNo, DbType.String);
                        parameters.Add("@OrgEmailID", organizationInfo.OrgEmailID, DbType.String);
                        parameters.Add("@IsActive", organizationInfo.IsActive, DbType.Boolean);
                        parameters.Add("@CreatedDateUTC", DateTime.UtcNow, DbType.DateTime);
                        parameters.Add("@CreatedBy", LoginId, DbType.Int64);

                        string spInsert = @" declare @max int= (select isnull(max(OrgID),0) from OrganizationInfo)
                                    DBCC CHECKIDENT ('OrganizationInfo', RESEED, @max);
                                    INSERT INTO OrganizationInfo 
                                    (OrgName, OrgShortName, OrgContactNo, OrgEmailID, IsActive, CreatedDateUTC, CreatedBy) 
                                    VALUES (@OrgName, @OrgShortName, @OrgContactNo, @OrgEmailID, @IsActive, GetDate(), @CreatedBy);
                                    SELECT CAST(SCOPE_IDENTITY() as bigint);";

                        var newOrgId = connectionTran.ExecuteScalar<long>(spInsert, parameters, transaction);

                        if (newOrgId != 0)
                        {


                            OrganizationStage inputOrgId = new OrganizationStage
                            {
                                OrgId = newOrgId,
                                PendingWith = "Sent for infra"
                            };
                            var parameters3 = new DynamicParameters();
                            parameters3.Add("@OrgID", inputOrgId.OrgId, DbType.Int64);

                            string checkQuery = "SELECT COUNT(1) FROM OrganizationStage WHERE OrgID = @OrgID";
                            var recordExists = connectionTran.ExecuteScalar<long>(checkQuery, parameters3, transaction);
                            if (recordExists == 0)
                            {
                                var parameters2 = new DynamicParameters();
                                parameters2.Add("@OrgID", inputOrgId.OrgId, DbType.Int64);
                                parameters2.Add("@IsServerAssigned", inputOrgId.IsServerAssigned, DbType.Boolean);
                                parameters2.Add("@IsDatabaseCreated", inputOrgId.IsDatabaseCreated, DbType.Boolean);
                                parameters2.Add("@IsScriptGenerated", inputOrgId.IsScriptGenerated, DbType.Boolean);
                                parameters2.Add("@IsMasterDataInserted", inputOrgId.IsMasterDataInserted, DbType.Boolean);
                                parameters2.Add("@IsOrgRootUserCreated", inputOrgId.IsOrgRootUserCreated, DbType.Boolean);
                                parameters2.Add("@IsSupportTagged", inputOrgId.IsSupportTagged, DbType.Boolean);

                                parameters2.Add("@PendingWith", inputOrgId.PendingWith, DbType.String);
                                string insertOrgInfo = @"INSERT INTO OrganizationStage 
                                (
                                    OrgID,
                                    IsServerAssigned,
                                    IsDatabaseCreated,
                                    IsScriptGenerated,
                                    IsMasterDataInserted,
                                    IsOrgRootUserCreated,
                                    IsSupportTagged,
                                    CompltedDate,
                                    PendingWith
                                ) 
                                VALUES 
                                (   @OrgID,          
                                    @IsServerAssigned, 
                                    @IsDatabaseCreated, 
                                    @IsScriptGenerated, 
                                    @IsMasterDataInserted, 
                                    @IsOrgRootUserCreated, 
                                    @IsSupportTagged, 
                                    Convert(date,Getdate()), 
                                    @PendingWith     
                                );SELECT CAST(SCOPE_IDENTITY() as bigint);
                                                                        ";

                                var record = connectionTran.ExecuteScalar<long>(insertOrgInfo, parameters2, transaction);
                                result.status = "200";
                                result.data = record;
                            }
                            _dapperHelper.Commit();
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }

                });
            }
            return result;

        }
        public async Task<StandardResponse> UpdateOrganization(OrganizationInfo organizationInfo, long LoginId)
        {
            StandardResponse result = new StandardResponse();

            try
            {
                var fieldValidation = Orgfieldvalidation(organizationInfo);
                fieldValidation.AddRange(OrgfieldDuplicatevalidation(organizationInfo));

                if (fieldValidation.Count > 0)
                {
                    result.status = "400";
                    result.data = fieldValidation;
                    return result;
                }

                var parameters = new DynamicParameters();
                parameters.Add("@OrgID", organizationInfo.OrgID, DbType.Int64);
                parameters.Add("@OrgContactNo", organizationInfo.OrgContactNo, DbType.String);
                parameters.Add("@OrgEmailID", organizationInfo.OrgEmailID, DbType.String);
                parameters.Add("@IsActive", organizationInfo.IsActive, DbType.Boolean);

                string spUpdate = @" UPDATE OrganizationInfo SET OrgContactNo = @OrgContactNo, OrgEmailID = @OrgEmailID, IsActive = @IsActive WHERE OrgID = @OrgID";
                int rowsAffected = await Task.FromResult(_dapper.Insert<int>(_connectionString, spUpdate, parameters, CommandType.Text));
                result.status = "200";
                result.data = "Organization updated successfully.";

            }
            catch (Exception ex)
            {
                result.status = "500";
                result.data = ex.Message;
                throw;
            }
            return result;
        }
        public async Task<StandardResponse> GetOrganizationsByStatus(int isActive)
        {
            StandardResponse result = new StandardResponse();

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@IsActive", isActive, DbType.Int32);

                string spSelect = @"SELECT OrgID, OrgName, OrgShortName, OrgContactNo, OrgEmailID, IsActive, CreatedDateUTC, CreatedBy, ModifyedDateUTC, ModifyedBy
                                    FROM OrganizationInfo
                                    WHERE  @IsActive=2 or IsActive = @IsActive";

                var organizations = Task.FromResult(_dapper.GetAll<OrganizationInfo>(_connectionString, spSelect, parameters, CommandType.Text)).Result;

                if (organizations != null && organizations.Any())
                {
                    result.status = "200";
                    result.data = organizations;
                }
                else
                {
                    result.status = "404";
                    result.data = "No organizations found with the specified status.";
                }
            }
            catch (Exception ex)
            {
                result.status = "500";
                result.data = ex.Message;
                // Optionally log the exception here
                throw;
            }

            return result;
        }


        internal List<ErrorClass> Orgfieldvalidation(OrganizationInfo organizationInfo)
        {
            List<ErrorClass> errors = new List<ErrorClass>();
            var regx = new Dictionary<string, string> {
                    { "OrgName", @"^[A-Za-z0-9\s\-,.&']{1,255}$" }, // Allow alphanumeric, spaces, and basic symbols, max 255 chars
                    { "OrgShortName", @"^[A-Za-z0-9\s\-,.&']{0,255}$" }, // Optional, similar rules, max 255 chars
                    { "OrgContactNo", @"^\+?[0-9\s\-()]{7,20}$" }, // Phone number with optional country code, 7-11 chars
                    { "OrgEmailID", @"^[^\s@]+@[^\s@]+\.[^\s@]+$" }, // Basic email validation
                    { "IsActive", @"^[0-2][0-9]*$"  }, // Boolean or null
                    { "CreatedBy", @"^[1-9][0-9]*$" }, // Positive integer
                    };
            if (Regex.IsMatch(organizationInfo.OrgName ?? string.Empty, regx["OrgName"]) == false)
                errors.Add(new ErrorClass { Code = "1", InternalMessage = "OrgName", UserMessage = "Org Name should be  : Allow alphanumeric, spaces, and basic symbols, max 255 chars" });
            if (Regex.IsMatch(organizationInfo.OrgShortName ?? string.Empty, regx["OrgShortName"]) == false)
                errors.Add(new ErrorClass { Code = "2", InternalMessage = "OrgShortName", UserMessage = "Optional, similar rules, max 255 chars should be  : Allow Alphabates" });
            if (Regex.IsMatch(organizationInfo.OrgContactNo ?? string.Empty, regx["OrgContactNo"]) == false)
                errors.Add(new ErrorClass { Code = "3", InternalMessage = "OrgContactNo", UserMessage = "Phone number 7-20 chars" });
            if (Regex.IsMatch(organizationInfo.OrgEmailID ?? string.Empty, regx["OrgEmailID"]) == false)
                errors.Add(new ErrorClass { Code = "4", InternalMessage = "OrgEmailID", UserMessage = "Invalid Email Id" });
            if (Regex.IsMatch(organizationInfo.OrgName ?? string.Empty, regx["OrgName"]) == false)
                errors.Add(new ErrorClass { Code = "5", InternalMessage = "OrgName", UserMessage = " " });

            return errors;

        }
        internal List<ErrorClass> OrgfieldDuplicatevalidation(OrganizationInfo organizationInfo)
        {

            List<ErrorClass> errors = new List<ErrorClass>();
            var parameters = new DynamicParameters();
            parameters.Add("@OrgID", organizationInfo.OrgID, DbType.Int32);

            string spSelect = @"SELECT OrgID, OrgName, OrgShortName, OrgContactNo, OrgEmailID, IsActive, CreatedDateUTC, CreatedBy, ModifyedDateUTC, ModifyedBy
                                    FROM OrganizationInfo
                                    WHERE  OrgID != @OrgID";
            var organizations = Task.FromResult(_dapper.GetAll<OrganizationInfo>(_connectionString, spSelect, parameters, CommandType.Text)).Result;
            if (organizations.Count > 0)
            {
                var shortNameDuplicate = organizations.Where(e => e.OrgShortName == organizationInfo.OrgShortName).Select(f => new ErrorClass() { Code = "400", InternalMessage = "ShortName Is Already Exists", UserMessage = "ShortName Is Already Exists" }).FirstOrDefault();
                if (shortNameDuplicate != null)
                    errors.Add(shortNameDuplicate);

                var OrgContactNoDuplicate = organizations.Where(e => e.OrgContactNo == organizationInfo.OrgContactNo).Select(f => new ErrorClass() { Code = "400", InternalMessage = "OrgContactNo Is Already Exists", UserMessage = "OrgContactNo Is Already Exists" }).FirstOrDefault();
                if (OrgContactNoDuplicate != null)
                    errors.Add(OrgContactNoDuplicate);

                var OOrgEmailIDDuplicate = organizations.Where(e => e.OrgEmailID == organizationInfo.OrgEmailID).Select(f => new ErrorClass() { Code = "400", InternalMessage = "OrgEmailID Is Already Exists", UserMessage = "OrgEmailID Is Already Exists" }).FirstOrDefault();
                if (OOrgEmailIDDuplicate != null)
                    errors.Add(OOrgEmailIDDuplicate);

            }
            return errors;
        }


        #region Orgnigation StagesSetup
        internal int CreateGlobalConfigInfo(GlobleConfigInfo configInfo)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@Name", configInfo.Name, DbType.String);
            parameters.Add("@Value", configInfo.Value, DbType.String);
            parameters.Add("@IsActive", configInfo.IsActive, DbType.Boolean);

            string spInsert = @"
            INSERT INTO GlobleConfigInfo (Name, [value], IsActive)
            VALUES (@Name, @Value, @IsActive); 
            SELECT CAST(SCOPE_IDENTITY() AS int);";

            return _dapper.Insert<int>(_connectionString, spInsert, parameters, CommandType.Text);

        }
        public int UpsertOrganizationStage(OrganizationStage organizationStage)
        {

            try
            {

                var parameters = new DynamicParameters();
                parameters.Add("@OrgID", organizationStage.OrgId, DbType.Int64);
                parameters.Add("@IsServerAssigned", organizationStage.IsServerAssigned, DbType.Boolean);
                parameters.Add("@IsDatabaseCreated", organizationStage.IsDatabaseCreated, DbType.Boolean);
                parameters.Add("@IsScriptGenerated", organizationStage.IsScriptGenerated, DbType.Boolean);
                parameters.Add("@IsMasterDataInserted", organizationStage.IsMasterDataInserted, DbType.Boolean);
                parameters.Add("@IsOrgRootUserCreated", organizationStage.IsOrgRootUserCreated, DbType.Boolean);
                parameters.Add("@IsSupportTagged", organizationStage.IsSupportTagged, DbType.Boolean);
                parameters.Add("@CompletedDate", organizationStage.CompltedDate, DbType.Date);
                parameters.Add("@PendingWith", organizationStage.PendingWith, DbType.String);


                // Check if a record with the given OrgID already exists
                string checkQuery = $"SELECT COUNT(1) FROM OrganizationStage WHERE OrgID = {organizationStage.OrgId}";
                var recordExists = _dapper.Get<OrganizationStage>(_connectionString, checkQuery, null, commandType: CommandType.Text);

                if (recordExists != null)
                {
                    // Update existing record
                    string updateQuery = @" UPDATE OrganizationStage SET IsServerAssigned = @IsServerAssigned, IsDtabaeCreated = @IsDatabaseCreated, IsScriptGenrated = @IsScriptGenerated,
                                                IsMasterDataInserted = @IsMasterDataInserted, IsOrgRootUserCreated = @IsOrgRootUserCreated,  IsSuportTaggeed = @IsSupportTagged, CompltedDate = @CompletedDate, PendingWith = @PendingWith  WHERE OrgID = @OrgID";
                    return _dapper.Update<int>(_connectionString, checkQuery, parameters, commandType: CommandType.Text);
                }
                else
                {
                    // Insert new record
                    string insertQuery = @"  INSERT INTO OrganizationStage (OrgID, IsServerAssigned, IsDtabaeCreated, IsScriptGenrated, IsMasterDataInserted, 
                     IsOrgRootUserCreated, IsSuportTaggeed, CompltedDate, PendingWith) VALUES  (@OrgID, @IsServerAssigned, @IsDatabaseCreated, @IsScriptGenerated, @IsMasterDataInserted, 
                     @IsOrgRootUserCreated, @IsSupportTagged, @CompletedDate, @PendingWith); ";
                    return _dapper.Update<int>(_connectionString, checkQuery, parameters, commandType: CommandType.Text);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Faild while updating orgnigation stage :{ex.Message}");
            }
        }
        #endregion

         
        #endregion

        #region begine server creation
        public async Task<StandardResponse> InsertOrganizationSourceDetail(OrganizationSourceDetail detail, string createdBy)
        {
            try
            {
                StandardResponse result = new StandardResponse();

                using (var transactionHelper = new DapperTransactionHelper())
                {
                    await transactionHelper.Execute(_connectionString, async (connection, transaction) =>
                    {
                        // Insert into OrganizationSourceDetailes
                        var insertSql = @"
                INSERT INTO OrganizationSourceDetailes (OrgID, AppWhiteListedURL, ServerId, IsActive, CreatedDateUTC, CreatedBy) 
                VALUES (@OrgID, @AppWhiteListedURL, @ServerId, @IsActive, @CreatedDateUTC, @CreatedBy);
                SELECT CAST(SCOPE_IDENTITY() as bigint);";

                        detail.CreatedDateUTC = DateTime.UtcNow;
                        detail.CreatedBy = createdBy;

                        detail.AppConfigID = await connection.ExecuteScalarAsync<long>(insertSql, detail, transaction);

                        // Fetching OrgShortName from OrganizationInfo
                        var organizationInfo = await connection.QueryFirstOrDefaultAsync<OrganizationInfo>(
                            "SELECT OrgShortName FROM OrganizationInfo WHERE OrgID = @OrgID",
                            new { detail.OrgID },
                            transaction);

                        // Fetching Server Info
                        var serverInfo = await connection.QueryFirstOrDefaultAsync<ServerInfo>(
                            "SELECT PreFixValue, ServerIp FROM ServerInfo WHERE ServerId = @ServerId",
                            new { detail.ServerId },
                            transaction);

                        // Create Database Name
                        string databaseName = $"{serverInfo.PreFixValue}_{organizationInfo.OrgShortName}";


                        string connectionStringForNewDB = $"Data Source={serverInfo.ServerIp};Initial Catalog=master;User Id=sa;Password=Sqlserver123$;";

                        // Check if the database already exists
                        using (var dbConnection = new SqlConnection(connectionStringForNewDB))
                        {
                            await dbConnection.OpenAsync();

                            var dbExists = await dbConnection.QueryFirstOrDefaultAsync<int>(
                                "SELECT COUNT(*) FROM sys.databases WHERE name = @DatabaseName",
                                new { DatabaseName = databaseName });

                            if (dbExists == 0)
                            {
                                // Create the new database if it does not exist
                                await dbConnection.ExecuteAsync($"CREATE DATABASE [{databaseName}]", transaction);
                            }
                        }

                        connectionStringForNewDB = $"Data Source={serverInfo.ServerIp};Initial Catalog={databaseName};User Id=sa;Password=Sqlserver123$;";
                        // Check if the name already exists in GlobleConfigInfo
                        var existingConfig = await connection.QueryFirstOrDefaultAsync<GlobleConfigInfo>(
                            "SELECT * FROM GlobleConfigInfo WHERE Name = @Name",
                            new { Name = databaseName },
                            transaction);

                        if (existingConfig != null)
                        {
                            // If exists, update the existing record
                            var updateSql = "UPDATE GlobleConfigInfo SET value = @Value, IsActive = @IsActive WHERE ConfigID = @ConfigID";
                            await connection.ExecuteAsync(updateSql, new { Value = connectionStringForNewDB, IsActive = true, ConfigID = existingConfig.ConfigID }, transaction);
                        }
                        else
                        {
                            // If not exists, insert a new record
                            var configInsertSql = "INSERT INTO GlobleConfigInfo (Name, value, IsActive) VALUES (@Name, @Value, @IsActive)";
                            await connection.ExecuteAsync(configInsertSql, new { Name = databaseName, Value = connectionStringForNewDB, IsActive = true }, transaction);
                        }

                        var updateStageflags = "update OrganizationStage set IsServerAssigned=1 , IsDatabaseCreated=1 where    OrgID=@OrgID";
                        await connection.ExecuteAsync(updateStageflags, new { OrgID = detail.OrgID }, transaction);


                        transactionHelper.Commit();
                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        #endregion end server creation

        #region Org Root
        public async Task<StandardResponse> CreateOrganizationRootUser(OrgRootUser orgRootUser)
        {
            try
            {
                StandardResponse result = new StandardResponse();
                var parameters = new DynamicParameters();
                parameters.Add("@RtOrgId", orgRootUser.RtOrgId, DbType.Int64);
                parameters.Add("@RtUserid", orgRootUser.RtUserid, DbType.Int64);
                parameters.Add("@RtUserName", orgRootUser.RtUserName, DbType.String);
                parameters.Add("@RtRoleId", orgRootUser.RtRoleId, DbType.Int64);
                parameters.Add("@RtEmailId", orgRootUser.RtEmailId, DbType.String);
                parameters.Add("@RtMobileNo", orgRootUser.RtMobileNo, DbType.Int64);
                parameters.Add("@RtloginID", orgRootUser.RtloginID, DbType.String);
                parameters.Add("@RtPassword", orgRootUser.RtPassword, DbType.String);
                parameters.Add("@RtIsActive", orgRootUser.RtIsActive, DbType.Boolean);
                using (var transactionHelper = new DapperTransactionHelper())
                {

                    var OrgRootUserInsertquery = @" INSERT INTO OrgRootUser (  RtOrgId, RtRoleId, RtUserName, RtEmailId,RtMobileNo, RtloginID, RtPassword, RtIsActive
                                    )
                                    VALUES
                                    (
                                        @RtOrgId, @RtRoleId, @RtUserName, @RtEmailId, 
                                        @RtMobileNo, @RtloginID, @RtPassword, @RtIsActive
                                    );
                                    SELECT CAST(SCOPE_IDENTITY() as INT);";

                    long rootUsrId = _dapper.Insert<long>(_connectionString, OrgRootUserInsertquery, parameters, commandType: CommandType.Text);

                    if (rootUsrId > 0)
                    {
                        var query = $" UPDATE OrganizationStage" +
                                       $" SET IsOrgRootUserCreated = 1 WHERE OrgId ={orgRootUser.RtOrgId}";

                        _dapper.Update<int>(_connectionString, query, null, commandType: CommandType.Text);
                        result.status = "200";
                        result.data = $"Root User Has Been Created  UsrId : {rootUsrId} ";

                    }
                    else
                    {
                        result.status = "201";
                        result.data = new ErrorClass() { Code = "422", InternalMessage = "OrgRootUser Data not Inserted", UserMessage = "Failed To create a root user !Please Try Again" };
                    }



                }
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<StandardResponse> GetOrgRootUser(long RootUserid)
        {
            StandardResponse result = new StandardResponse();
            try
            {
                var query = $"Select * From OrgRootUser where {RootUserid} =0 or   RtUserid={RootUserid}";
                List<OrgRootUser> orgresult = _dapper.GetAll<OrgRootUser>(_connectionString, query, null, commandType: CommandType.Text);
                if (orgresult.Count > 0)
                {
                    result.status = "200";
                    result.data = orgresult;
                }
                else
                {
                    result.status = "204";
                    result.data = new ErrorClass() { Code = "204", InternalMessage = "No Root User's Found", UserMessage = "No Root User's Found" };
                }
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message, ex);
            }
            return result;
        }

        public async Task<StandardResponse> UpdateOrganizationRootUser(OrgRootUser orgRootUser)
        {
            StandardResponse result = new StandardResponse();
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@RtOrgId", orgRootUser.RtOrgId, DbType.Int64);
                parameters.Add("@RtUserid", orgRootUser.RtUserid, DbType.Int64);
                parameters.Add("@RtUserName", orgRootUser.RtUserName, DbType.String);
                parameters.Add("@RtRoleId", orgRootUser.RtRoleId, DbType.Int64);
                parameters.Add("@RtEmailId", orgRootUser.RtEmailId, DbType.String);
                parameters.Add("@RtMobileNo", orgRootUser.RtMobileNo, DbType.Int64);
                parameters.Add("@RtloginID", orgRootUser.RtloginID, DbType.String);
                parameters.Add("@RtPassword", orgRootUser.RtPassword, DbType.String);
                parameters.Add("@RtIsActive", orgRootUser.RtIsActive, DbType.Boolean);
                var query = @" UPDATE OrgRootUser
                                SET 
                                    RtUserName = @RtUserName,
                                    RtEmailId = @RtEmailId,
                                    RtMobileNo = @RtMobileNo,
                                    RtloginID = @RtloginID,
                                    RtPassword = @RtPassword,
                                    RtIsActive = @RtIsActive
                                WHERE RtUserid = @RtUserid";
                int Updateresult = _dapper.Execute(_connectionString, query, parameters, commandType: CommandType.Text);
                if (Updateresult > 0)
                {
                    result.status = "200";
                    result.data = "Success";
                }
                else
                {
                    result.status = "204";
                    result.data = new ErrorClass() { Code = "204", InternalMessage = "No Root User's Found", UserMessage = "No Root User's Found To Update" };
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
            return result;
        }
        #endregion
    }

}