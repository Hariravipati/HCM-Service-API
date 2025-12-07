using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Authentication;
using Dapper;
using DBHelper.cs.Interfaces;
using Helpers;
using Microsoft.Extensions.Configuration;
using TheHRPayAdminPortalService.Interfaces;
using TheHRPayAdminPortalService.Models;

namespace TheHRPayAdminPortalService.Implementations
{
    public class ClientSetup : IClientSetup
    {

        private readonly IConnectionStringService _connectionStringService;
        private readonly IDapper _dapper;
        private readonly string _connectionString;
        private readonly ICustomAuthenticationManager Authentication;
        private readonly IConfiguration connection;
        private readonly IDapperTransactionHelper _dapperHelper;
        public ClientSetup(IDapper dapper, IConfiguration configuration, IDapperTransactionHelper dapperHelper)
        {
            _dapper = dapper;
            _dapperHelper = dapperHelper;
            _connectionString = configuration.GetConnectionString("MasterConnection");

        }


        #region ClientAdd
        public Task<StandardResponse> CreateClient(ClientDetailsRequest clientRequest)
        {

            try
            {
                var ErrorDetails = ValidateClientBasicinfo(clientRequest);
                if (ErrorDetails.Count == 0)
                {
                    using (SqlConnection con = new SqlConnection(_connectionString))
                    {
                        ClientMaster clientMaster = new ClientMaster()
                        {

                            clientName = clientRequest.ClientName,
                            clientShortName = clientRequest.ClientShortName,
                            officialEmailId = clientRequest.OfficialEmailId,
                            officeNumber = clientRequest.OfficeNumber,
                            mobileNumber = clientRequest.MobileNumber,
                            contractFrom = clientRequest.ContractFrom,
                            contractTo = clientRequest.ContractTo,
                            panNumber = clientRequest.PanNumber,
                            tanNumber = clientRequest.TanNumber,
                            gstNumber = clientRequest.GstNumber,
                            country = clientRequest.Country,
                            stateCode = clientRequest.StateCode,
                            addess = clientRequest.Addess,
                            minWageACT = clientRequest.MinWageACT,
                            industroyType = clientRequest.IndustroyType,
                            isSez = clientRequest.IsSez,
                            createdBy = "",
                            createdDate = DateTime.Now,
                            version = 1
                        };
                        var sqlInsertQuery = $"INSERT INTO [dbo].[ClientMaster]  ([ClientName] ,[ClientShortName] ,[OfficialEmailId] ,[OfficeNumber] ,[MobileNumber],[ContractFrom] ,[ContractTo],[PanNumber],[TanNumber],[GstNumber],[Country],[StateCode],[Addess],[MinWageACT],[IndustroyType],[IsSez],[CreatedBy],[CreatedDate],[Version]) OUTPUT INSERTED.ClientId  Values " +
                                             $" (@clientName,@clientShortName ,@officialEmailId,@officeNumber,@mobileNumber,@contractFrom,@contractTo,@panNumber,@tanNumber,@gstNumber,@country,@stateCode,@addess,@minWageACT,@industroyType,@isSez,@createdBy,@createdDate,@version)";
                        var clientid = con.QuerySingle<int>(sqlInsertQuery, clientMaster, null, 30, commandType: CommandType.Text);

                        StandardResponse standardResponse = new StandardResponse()
                        {
                            status = "200",
                            data = new CreateClientReponce() { ClientId = clientid, ClientName = clientMaster.clientName }
                        };
                        return Task.FromResult(standardResponse);
                    }
                }
                else
                {
                    StandardResponse standardResponse = new StandardResponse()
                    {
                        status = "201",
                        data = ErrorDetails
                    };
                    return Task.FromResult(standardResponse);
                }
            }
            catch (Exception ex)
            {
                StandardResponse standardResponse = new StandardResponse()
                {
                    status = "500",
                    data = new Helpers.ErrorClass() { Code = "500", InternalMessage = ex.Message.ToString(), UserMessage = "Failed to create Client! Please Contact Support Team" }
                };
                return Task.FromResult(standardResponse);
            }
        }
        public async Task<StandardResponse> UpdateClient(UpdateClientRequest updateclientRequest)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    var tran = conn.BeginTransaction();
                    var sqlInsertVersionQuery = $" Insert into [dbo].[ClientMasterVersion]  ([ClientId],[ClientName] ,[ClientShortName] ,[OfficialEmailId] ,[OfficeNumber] ,[MobileNumber],[ContractFrom] ,[ContractTo],[PanNumber],[TanNumber],[GstNumber],[Country],[StateCode],[Addess],[MinWageACT],[IndustroyType],[IsSez],[CreatedBy],[CreatedDate],[Version]) OUTPUT INSERTED.ClientId " +
                    $" Select  ClientId,[ClientName] ,[ClientShortName] ,[OfficialEmailId] ,[OfficeNumber] ,[MobileNumber],[ContractFrom] ,[ContractTo]," +
                    $"[PanNumber],[TanNumber],[GstNumber],[Country],[StateCode],[Addess],[MinWageACT],[IndustroyType],[IsSez],[CreatedBy],[CreatedDate],[Version] " +
                    $"From [dbo].[ClientMaster] with (Nolock) where ClientId ={updateclientRequest.ClientID}";
                    var version = await conn.QuerySingleAsync<int>(sqlInsertVersionQuery, null, tran, null, commandType: CommandType.Text);
                    var sqlUpdateQuery = $" Update ClientMaster set  " +
                                         $"[ClientName] = @clientName ," +
                                         $"[ClientShortName]=@clientShortName," +
                                         $"[OfficialEmailId]=@officialEmailId ," +
                                         $"[OfficeNumber] =@officeNumber ," +
                                         $"[MobileNumber]=@mobileNumber," +
                                         $"[ContractFrom]=@contractFrom ," +
                                         $"[ContractTo]=@contractTo," +
                                         $"[PanNumber]=@panNumber," +
                                         $"[TanNumber]=@tanNumber," +
                                         $"[GstNumber]=@gstNumber," +
                                         $"[Country]=@country," +
                                         $"[StateCode]=@stateCode," +
                                         $"[Addess]=@addess," +
                                         $"[MinWageACT]=@minWageACT," +
                                         $"[IndustroyType]=@industroyType," +
                                         $"[IsSez]=@isSez," +
                                         $"[Version]=@version where ClientId = {updateclientRequest.ClientID}  ";

                    var clientRequest = updateclientRequest.clientRequest;
                    ClientMaster clientMaster = new ClientMaster()
                    {

                        clientName = clientRequest.ClientName,
                        clientShortName = clientRequest.ClientShortName,
                        officialEmailId = clientRequest.OfficialEmailId,
                        officeNumber = clientRequest.OfficeNumber,
                        mobileNumber = clientRequest.MobileNumber,
                        contractFrom = clientRequest.ContractFrom,
                        contractTo = clientRequest.ContractTo,
                        panNumber = clientRequest.PanNumber,
                        tanNumber = clientRequest.TanNumber,
                        gstNumber = clientRequest.GstNumber,
                        country = clientRequest.Country,
                        stateCode = clientRequest.StateCode,
                        addess = clientRequest.Addess,
                        minWageACT = clientRequest.MinWageACT,
                        industroyType = clientRequest.IndustroyType,
                        isSez = clientRequest.IsSez,
                        createdBy = "",
                        createdDate = DateTime.Now,
                        version = version + 1
                    };
                    await conn.QueryAsync(sqlUpdateQuery, clientMaster, tran, null, commandType: CommandType.Text);
                    StandardResponse standardResponse = new StandardResponse()
                    {
                        status = "200",
                        data = new CreateClientReponce() { ClientId = updateclientRequest.ClientID, ClientName = clientMaster.clientName }
                    };
                    return standardResponse;
                }
            }
            catch (Exception ex)
            {
                StandardResponse standardResponse = new StandardResponse()
                {
                    status = "500",
                    data = new ErrorClass() { Code = "500", InternalMessage = ex.Message.ToString(), UserMessage = "Failed to create Client! Please Contact Support Team" }
                };
                return standardResponse;
            }
        }


        internal List<ErrorClass> ValidateClientBasicinfo(ClientDetailsRequest createClientRequest)
        {


            List<ErrorClass> errorClasses = new List<ErrorClass>();
            return errorClasses;
        }

        #endregion

        #region ClientAddress
        public Task<StandardResponse> AddClientAddress(List<ClientAddressRequest> clientAddress)
        {
            try
            {
                var ErrorDetails = ValidateClienAddress(clientAddress);
                if (ErrorDetails.Count == 0)
                {
                    using (SqlConnection con = new SqlConnection(_connectionString))
                    {
                        con.Open();

                        foreach (var address in clientAddress)
                        {
                            var sqlPrevAddress = $"Select * From ClientAddress with (Nolock) where ClientId={address.clientId} and addressType = {address.addressType} and  convert(date, effectiveFrom) =  convert(date, '{address.effectiveFrom}' ) ";
                            var PrevAddress = _dapper.Get<ClientAddress>(_connectionString, sqlPrevAddress, null, commandType: CommandType.Text);


                            DynamicParameters dynamicParameters = new DynamicParameters();
                            dynamicParameters.Add("ClientId", address.clientId);
                            dynamicParameters.Add("addressType", address.addressType);
                            dynamicParameters.Add("effectiveFrom", Convert.ToDateTime(address.effectiveFrom));
                            dynamicParameters.Add("EffectiveTo", Convert.ToDateTime(address.effectiveTo));
                            dynamicParameters.Add("address", address.address);
                            dynamicParameters.Add("pinCode", address.pinCode);
                            dynamicParameters.Add("state", address.state);
                            dynamicParameters.Add("Status", address.state);

                            //Update
                            if (PrevAddress != null)
                            {
                                dynamicParameters.Add("modifiedby", "M");
                                dynamicParameters.Add("modifiedDate", DateTime.Now);
                                dynamicParameters.Add("version", PrevAddress.version + 1);
                                var sqlupdateAddress = $"Update ClientAddress set address=@address,pinCode=@pinCode,state=@state ,version=@version,modifiedby=@modifiedby,modifiedDate=@modifiedDate where   ClientId={address.clientId} and addressType = {address.addressType} and convert(date,  effectiveFrom) = convert(date,'{address.effectiveFrom}') ";
                                _dapper.Update<int>(_connectionString, sqlupdateAddress, dynamicParameters, commandType: CommandType.Text);
                            }
                            else
                            {
                                dynamicParameters.Add("createdBy", "M");
                                dynamicParameters.Add("createdDate", DateTime.Now);
                                dynamicParameters.Add("version", 1);

                                var sqlInsertAddress = $"Insert into ClientAddress (ClientId,AddressType,State,Address,PinCode,EffectiveFrom,EffectiveTo,CreatedBy,CreatedDate,version,Status) values (@ClientId,@AddressType,@State,@Address,@PinCode,@EffectiveFrom,@EffectiveTo,@CreatedBy,@CreatedDate,@version,@Status)";
                                _dapper.Insert<int>(_connectionString, sqlInsertAddress, dynamicParameters, commandType: CommandType.Text);
                            }
                        }
                        var sqlpostupdateAddress = $"Select ClientId,AddressType,State,Address,PinCode, Convert(date,EffectiveFrom)EffectiveFrom, Convert(date,EffectiveTo)EffectiveTo,CreatedBy,Convert(date,CreatedDate),version,Status ,modifiedby,modifiedDate From ClientAddress with (Nolock) where ClientId={clientAddress[0].clientId} ";
                        var clientAddressPostupdate = _dapper.GetAll<ClientAddress>(_connectionString, sqlpostupdateAddress, null, commandType: CommandType.Text);

                        StandardResponse standardResponse = new StandardResponse()
                        {
                            status = "200",
                            data = clientAddressPostupdate
                        };
                        return Task.FromResult(standardResponse);
                    }
                }
                else
                {
                    StandardResponse standardResponse = new StandardResponse()
                    {
                        status = "201",
                        data = ErrorDetails
                    };
                    return Task.FromResult(standardResponse);
                }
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



        internal List<ErrorClass> ValidateClienAddress(List<ClientAddressRequest> clientAddress)
        {
            List<ErrorClass> errorClasses = new List<ErrorClass>();
            return errorClasses;
        }
        #endregion

        #region GetClient
        public Task<StandardResponse> GetClientDetails(long clientId)
        {
            try
            {
                StandardResponse standardResponse = new StandardResponse();

                var sqlClientQuery = $"Select * From   [dbo].[ClientMaster]  with (Nolock) where clientId = {clientId}";
                var clientMaster = _dapper.Get<ClientMaster>(_connectionString, sqlClientQuery, null, commandType: CommandType.Text);

                var sqlClientAddessQuery = $"Select * From   [dbo].[ClientAddress]  with (Nolock) where ClientId = {clientId}";
                var ClientAddress = _dapper.GetAll<ClientAddress>(_connectionString, sqlClientAddessQuery, null, commandType: CommandType.Text);

                if (clientMaster != null)
                {
                    ClientDetails clientDetails = new ClientDetails()
                    {
                        ClientMaster = clientMaster,
                        ClientAddress = ClientAddress
                    };

                    standardResponse.status = "200";
                    standardResponse.data = clientDetails;
                    return Task.FromResult(standardResponse);
                }
                {
                    standardResponse.status = "204";
                    return Task.FromResult(standardResponse);
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Task<StandardResponse> UpdateClients(UpdateClientRequest clientRequest)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
