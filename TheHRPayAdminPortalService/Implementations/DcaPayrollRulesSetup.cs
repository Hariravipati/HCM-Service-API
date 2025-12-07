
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
using Authentication;
using DBHelper.cs.Interfaces;
using TheHRPayAdminPortalService.Interfaces;

namespace TheHRPayAdminPortalService.Implementations
{
  

    public class DcaPayrollRulesSetup : IDcaPayrollRulesSetup
    {
        private readonly IConnectionStringService _connectionStringService;
        private readonly IDapper _dapper;
        private readonly string _connectionString;
        private readonly ICustomAuthenticationManager Authentication;
        private readonly IConfiguration connection;
        private readonly IDapperTransactionHelper _dapperHelper;
        public DcaPayrollRulesSetup(IDapper dapper, IConfiguration configuration, IDapperTransactionHelper dapperHelper)

        {
            _dapper = dapper;
            _dapperHelper = dapperHelper;
            _connectionString = configuration.GetConnectionString("MasterConnection");
        }

        public Task<StandardResponse> ClientPayrollRulesMappings(List<ClientRulesMapping> clientRulesMapping)
        {
            try
            {

                StandardResponse standardResponse = new StandardResponse();
                var erros = ClientRulesValidations(clientRulesMapping);
                if (erros != null && erros.Count == 0)
                {
                    foreach (var clientrules in clientRulesMapping)
                    {

                        string sqlPrevRule = $"Select* From ClientRuleMapping where clientId ={clientrules.clientId} and TypeId = '{clientrules.ruletypeId}' and CategoryId = {clientrules.catigoryId}";
                        var PrevRules = _dapper.Get<ClientRulesMapping>(_connectionString, sqlPrevRule, null, commandType: CommandType.Text);

                        DynamicParameters dynamicParameters = new DynamicParameters();
                        dynamicParameters.Add("@clientId", clientrules.clientId);
                        dynamicParameters.Add("@categoryId", clientrules.catigoryId);
                        dynamicParameters.Add("@typeId", clientrules.ruletypeId);
                        dynamicParameters.Add("@value", clientrules.value);
                        dynamicParameters.Add("@slab", clientrules.ruletypeId=="S" ? JsonSerializer.Serialize(clientrules.slabs) : "" );
                        dynamicParameters.Add("@effectiveFrom", clientrules.effectiveFrom);
                        dynamicParameters.Add("@endDate", clientrules.endDate);


                        if (PrevRules != null)
                        {
                            var sqlInsertVersion = $"Insert into ClientRuleMappingVersion Select * From ClientRuleMapping with (Nolock) where   clientId = {clientrules.clientId} and TypeId = '{clientrules.ruletypeId}' and CategoryId = {clientrules.catigoryId} ";
                            _dapper.Insert<int>(_connectionString, sqlInsertVersion, null, CommandType.Text);
                            dynamicParameters.Add("@verson", clientrules.version + 1);
                            dynamicParameters.Add("@ModifirdBy", "M");
                            dynamicParameters.Add("@ModifirdDate", DateTime.Now);

                            var sqlupdateClientRules = $" UPDATE[dbo].[ClientRuleMapping] SET [clientId]=@clientId,[CategoryId]=@CategoryId,[TypeId]=@TypeId,[Value]=@Value,[Slab]=@Slab,[EffectiveFrom]=@EffectiveFrom,[EndDate]=@EndDate,[Verson]=@Verson,[ModifirdBy]=@ModifirdBy , [ModifirdDate]=@ModifirdDate" +
                                $" where clientId = '{clientrules.clientId}' and TypeId = '{clientrules.ruletypeId}' and CategoryId = {clientrules.catigoryId}";
                            _dapper.Update<int>(_connectionString, sqlupdateClientRules, dynamicParameters, commandType: CommandType.Text);
                        }

                        else
                        {
                            dynamicParameters.Add("@verson", 1);
                            dynamicParameters.Add("@createdBy", "C");
                            dynamicParameters.Add("@createdDate", DateTime.Now);
                            var sqlcleirntrulesinsert = $"INSERT INTO [dbo].[ClientRuleMapping]([clientId],[CategoryId],[TypeId],[Value],[Slab],[EffectiveFrom],[EndDate] ,[Verson] ,[CreatedBy],[CreatedDate] )" +
                                                        $"VALUES (@clientId,@categoryId,@typeId,@value,@slab,@effectiveFrom,@endDate,@verson,@createdBy,@createdDate)";
                            _dapper.Insert<int>(_connectionString, sqlcleirntrulesinsert, dynamicParameters, commandType: CommandType.Text);

                        }
                    }
                    string sqlclientRules = $"Select* From ClientRuleMapping where clientId = {clientRulesMapping[0].clientId}";
                    var clientRules = _dapper.Get<ClientRulesMapping>(_connectionString, sqlclientRules, null, commandType: CommandType.Text);

                    standardResponse = new StandardResponse()
                    {
                        status = "200",
                        data = clientRules
                    };
                }
                else
                {
                    standardResponse.status = "202";
                    standardResponse.data = erros;
                }

                return Task.FromResult(standardResponse);

            }
            catch (Exception ex)
            {
                return logError(ex, "Failed to Add PayroleRules! Please Contact Support Team");
            }
        }

        public Task<StandardResponse> DeleteDcaPayrollRules(int CrId)
        {
            try
            {
                StandardResponse standardResponse = new StandardResponse();
                var erros = ClientRulesRemoveValidations(CrId);
                if (erros != null && erros.Count == 0)
                {
                    var sqlDelete = $"Delete ClientRuleMapping where CrmId={CrId}";
                    _dapper.Execute(_connectionString, sqlDelete, null, commandType: CommandType.Text);
                }
                else
                {
                    standardResponse.status = "202";
                    standardResponse.data = erros;
                }
                return Task.FromResult(standardResponse);
            }
            catch (Exception ex)
            {
                return logError(ex, "Failed to Add PayroleRules! Please Contact Support Team");
            }
        }


        public Task<StandardResponse> GetPayrollRulesOnClient(string ClientId)
        {
            try
            {
                StandardResponse standardResponse = new StandardResponse();
                string sqlClientRule = $"Select CrmId,clientId,CategoryId,TypeId,Value,Slab,Convert(date,EffectiveFrom) EffectiveFrom,Convert(date,EndDate) EndDate,Verson,CreatedBy,Convert(date,CreatedDate) CreatedDate,ModifirdBy,ModifirdDate\r\n From ClientRuleMapping where clientId = {ClientId}";
                var ClientRules = _dapper.GetAll<ClientRulesMapping>(_connectionString, sqlClientRule, null, commandType: CommandType.Text);

                if (ClientRules.Count > 0)
                {
                    standardResponse.status = "200";
                    standardResponse.data = ClientRules;
                }
                else
                {
                    standardResponse.status = "204";

                }

                return Task.FromResult(standardResponse);
            }
            catch (Exception ex)
            {
                return logError(ex, "Failed to Gst PayroleRules! Please Contact Support Team");
            }
        }

        internal Task<StandardResponse> logError(Exception ex, string userMessage)
        {
            StandardResponse standardResponse = new StandardResponse()
            {
                status = "500",
                data = new ErrorClass() { Code = "500", InternalMessage = ex.Message.ToString(), UserMessage = "Failed to create Client! Please Contact Support Team" }
            };
            return Task.FromResult(standardResponse);
        }


        internal List<ErrorClass> ClientRulesValidations(List<ClientRulesMapping> clientRulesMappings)
        {
            return new List<ErrorClass>();
        }

        internal List<ErrorClass> ClientRulesRemoveValidations(int clientid)
        {
            return new List<ErrorClass>();
        }
       
    }
}
