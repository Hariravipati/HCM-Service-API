using Dapper;
using DBHelper.cs.Interfaces;
using Helpers;
using Microsoft.Extensions.Configuration;
using OnBoardingService.Interfaces;
using System.Data;

namespace OnBoardingService.Services
{
    public class ClientOnboardingMasters : IClientOnboardigMasters
    {
        private readonly IDapper _dapper;
        private readonly IDapperTransactionHelper _dapperHelper;
        private readonly string _connectionString;

        public ClientOnboardingMasters(IDapper dapper, IConfiguration configuration, IDapperTransactionHelper dapperHelper)
        {
            _dapper = dapper;
            _dapperHelper = dapperHelper;
            _connectionString = configuration.GetConnectionString("MasterConnection");
        }

        Task<StandardResponse> IClientOnboardigMasters.GetStates()
        {
            try
            {
                var sql = "Select state_id [Id], state_name [Value], state_code from Master_Data_DB..states";
                var data = _dapper.GetAll<dynamic>(_connectionString, sql, null, commandType: CommandType.Text);
                var resp = new StandardResponse()
                {
                    status = data != null && data.Any() ? "200" : "204",
                    data = data
                };
                return Task.FromResult(resp);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new StandardResponse { status = "500", data = ex.Message });
            }
        }

        public Task<StandardResponse> GetLocations(int clientId)
        {
            try
            {
                var sql = "Select location_id [Id], location_master_name [Value] From Master_Data_DB..locations_master";
                var data = _dapper.GetAll<dynamic>(_connectionString, sql, null, commandType: CommandType.Text);
                var resp = new StandardResponse()
                {
                    status = data != null && data.Any() ? "200" : "204",
                    data = data
                };
                return Task.FromResult(resp);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new StandardResponse { status = "500", data = ex.Message });
            }
        }

        public Task<StandardResponse> GetClients()
        {
            try
            {
                var sql = @"
                            SELECT 
                                ClientId,
                                ClientCode,
                                ClientName,
                                ClientShortName,
                                BussinessType,
                                Country,
                                StateCode
                            FROM dbo.ClientMaster
                            ORDER BY ClientName";
                var data = _dapper.GetAll<dynamic>(_connectionString, sql, null, commandType: CommandType.Text);
                var resp = new StandardResponse()
                {
                    status = data != null && data.Any() ? "200" : "204",
                    data = data
                };
                return Task.FromResult(resp);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new StandardResponse { status = "500", data = ex.Message });
            }
        }

        public Task<StandardResponse> GetDepartmentsByClient(int clientId)
        {
            try
            {
                var sql = @"
                            SELECT DISTINCT 
                                d.DepartmentId [Id],
                                d.DepartmentName [Value]
                            FROM dbo.ClientDocumentSetup cds
                            INNER JOIN dbo.DepartmentMaster d ON cds.DepartmentId = d.DepartmentId
                            WHERE cds.ClientId = @ClientId
                              AND cds.Status = 1
                            ORDER BY d.DepartmentName";
                var param = new DynamicParameters();
                param.Add("ClientId", clientId, DbType.Int32);
                var data = _dapper.GetAll<dynamic>(_connectionString, sql, param, commandType: CommandType.Text);
                var resp = new StandardResponse()
                {
                    status = data != null && data.Any() ? "200" : "204",
                    data = data
                };
                return Task.FromResult(resp);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new StandardResponse { status = "500", data = ex.Message });
            }
        }

        public Task<StandardResponse> GetSubDepartments(int clientId, int departmentId)
        {
            try
            {
                var sql = @"
                            SELECT DISTINCT 
                                sd.SubDepartmentId [Id],
                                sd.SubDepartmentName [Value]
                            FROM dbo.ClientDocumentSetup cds
                            INNER JOIN dbo.SubDepartmentMaster sd ON cds.SubDepartmentId = sd.SubDepartmentId
                            WHERE cds.ClientId = @ClientId
                              AND cds.DepartmentId = @DepartmentId
                              AND cds.Status = 1
                            ORDER BY sd.SubDepartmentName";
                                            var param = new DynamicParameters();
                param.Add("ClientId", clientId, DbType.Int32);
                param.Add("DepartmentId", departmentId, DbType.Int32);
                var data = _dapper.GetAll<dynamic>(_connectionString, sql, param, commandType: CommandType.Text);
                var resp = new StandardResponse()
                {
                    status = data != null && data.Any() ? "200" : "204",
                    data = data
                };
                return Task.FromResult(resp);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new StandardResponse { status = "500", data = ex.Message });
            }
        }

        public Task<StandardResponse> GetDesignations(int clientId, int departmentId, int subDepartmentId)
        {
            try
            {
                var sql = @"
                            SELECT DISTINCT 
                                ds.DesignationId [Id],
                                ds.DesignationName [Value]
                            FROM dbo.ClientDocumentSetup cds
                            INNER JOIN dbo.DesignationMaster ds ON cds.DesignationId = ds.DesignationId
                            WHERE cds.ClientId = @ClientId
                              AND cds.DepartmentId = @DepartmentId
                              AND cds.SubDepartmentId = @SubDepartmentId
                              AND cds.Status = 1
                            ORDER BY ds.DesignationName";
                var param = new DynamicParameters();
                param.Add("ClientId", clientId, DbType.Int32);
                param.Add("DepartmentId", departmentId, DbType.Int32);
                param.Add("SubDepartmentId", subDepartmentId, DbType.Int32);
                var data = _dapper.GetAll<dynamic>(_connectionString, sql, param, commandType: CommandType.Text);
                var resp = new StandardResponse()
                {
                    status = data != null && data.Any() ? "200" : "204",
                    data = data
                };
                return Task.FromResult(resp);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new StandardResponse { status = "500", data = ex.Message });
            }
        }

        public Task<StandardResponse> GetClientDocuments(int clientId, int? departmentId = null, int? subDepartmentId = null, int? designationId = null)
        {
            try
            {
                var sql = @"
                            SELECT 
                                dm.DocumentId  [Id],
                                dm.DocumentCode [Code],
                                dm.DocumentName [Value],
                                CASE cds.IsMandatory WHEN 1 THEN 'Mandatory' ELSE 'Optional' END AS RequirementType,
                                cds.EffectiveFrom,
                                cds.EffectiveTo
                            FROM dbo.ClientDocumentSetup cds
                            INNER JOIN dbo.DocumentMaster dm ON cds.DocumentId = dm.DocumentId
                            WHERE cds.ClientId = @ClientId
                              AND (cds.DepartmentId = @DepartmentId OR cds.DepartmentId IS NULL)
                              AND (cds.SubDepartmentId = @SubDepartmentId OR cds.SubDepartmentId IS NULL)
                              AND (cds.DesignationId = @DesignationId OR cds.DesignationId IS NULL)
                              AND cds.Status = 1
                            ORDER BY 
                                CASE 
                                    WHEN cds.DesignationId IS NOT NULL THEN 1
                                    WHEN cds.SubDepartmentId IS NOT NULL THEN 2
                                    WHEN cds.DepartmentId IS NOT NULL THEN 3
                                    ELSE 4
                                END";
                var param = new DynamicParameters();
                param.Add("ClientId", clientId, DbType.Int32);
                // pass nulls as null (Dapper will map to DBNull)
                param.Add("DepartmentId", departmentId, DbType.Int32);
                param.Add("SubDepartmentId", subDepartmentId, DbType.Int32);
                param.Add("DesignationId", designationId, DbType.Int32);

                var data = _dapper.GetAll<dynamic>(_connectionString, sql, param, commandType: CommandType.Text);
                var resp = new StandardResponse()
                {
                    status = data != null && data.Any() ? "200" : "204",
                    data = data
                };
                return Task.FromResult(resp);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new StandardResponse { status = "500", data = ex.Message });
            }
        }

        public Task<StandardResponse> GetRoleMappings()
        {
            try
            {
                var sql = "select * From [dbo].[Role_Mapping]";
                var data = _dapper.GetAll<dynamic>(_connectionString, sql, null, commandType: CommandType.Text);
                var resp = new StandardResponse()
                {
                    status = data != null && data.Any() ? "200" : "204",
                    data = data
                };
                return Task.FromResult(resp);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new StandardResponse { status = "500", data = ex.Message });
            }
        }

        public Task<StandardResponse> GetDesignationJobCategoryMappings()
        {
            try
            {
                var sql = @"
                            SELECT 
                                d.DesignationName,
                                jc.name AS JobCategory,
                                cm.ClientName,
                                djcm.status,
                                djcm.remarks,
                                djcm.created_date
                            FROM dbo.Designation_Job_Category_Mapping djcm
                            INNER JOIN dbo.DesignationMaster d ON djcm.designation_id = d.DesignationId
                            INNER JOIN Master_Data_DB.dbo.job_category jc ON djcm.job_category_id = jc.job_category_id
                            LEFT JOIN dbo.ClientMaster cm ON djcm.client_id = cm.ClientId
                            WHERE djcm.status = 'Active'
                            ORDER BY jc.name, d.DesignationName";
                var data = _dapper.GetAll<dynamic>(_connectionString, sql, null, commandType: CommandType.Text);
                var resp = new StandardResponse()
                {
                    status = data != null && data.Any() ? "200" : "204",
                    data = data
                };
                return Task.FromResult(resp);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new StandardResponse { status = "500", data = ex.Message });
            }
        }

        public Task<StandardResponse> GetClientPaycodeMappings(string cpmClientId)
        {
            try
            {
                var sql = "select cpm_clientid, cpm_paycode, 0 from client_paycode_mapping with (Nolock) where cpm_clientid = @CpmClientId";
                var param = new DynamicParameters();
                param.Add("CpmClientId", cpmClientId ?? string.Empty, DbType.String);
                var data = _dapper.GetAll<dynamic>(_connectionString, sql, param, commandType: CommandType.Text);
                var resp = new StandardResponse()
                {
                    status = data != null && data.Any() ? "200" : "204",
                    data = data
                };
                return Task.FromResult(resp);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new StandardResponse { status = "500", data = ex.Message });
            }
        }

      
    }
}
