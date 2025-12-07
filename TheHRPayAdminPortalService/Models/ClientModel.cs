using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheHRPayAdminPortalService.Models
{
    #region TableClasses
    public class ClientMaster
    {
        public long clientId { get; set; }
        public string clientName { get; set; }
        public string clientShortName { get; set; }
        public string officialEmailId { get; set; }
        public string officeNumber { get; set; }
        public string mobileNumber { get; set; }
        public DateTime contractFrom { get; set; }
        public DateTime contractTo { get; set; }
        public string panNumber { get; set; }
        public string tanNumber { get; set; }
        public string gstNumber { get; set; }
        public int country { get; set; }
        public string stateCode { get; set; }
        public string addess { get; set; }
        public int minWageACT { get; set; }
        public int industroyType { get; set; }
        public int isSez { get; set; }
        public string createdBy { get; set; }
        public DateTime createdDate { get; set; }
        public int version { get; set; }
        public string modifiedby { get; set; }
        public DateTime modifiedDate { get; set; }
    }
    public class ClientAddress
    {
        public long clientId { get; set; }
        public int addID { get; set; }
        public int addressType { get; set; }
        public int state { get; set; }
        public string address { get; set; }
        public int pinCode { get; set; }
        public DateTime effectiveFrom { get; set; }
        public DateTime effectiveTo { get; set; }
        public string createdBy { get; set; }
        public DateTime createdDate { get; set; }
        public int version { get; set; }
        public string modifiedby { get; set; }
        public DateTime modifiedDate { get; set; }
        public string status { get; set; }
    }
    public class clientContactDetails
    {

    }

    #endregion


    #region Api Request,Responce,ErrorClass 


    public class  ClientDetailsRequest
    {
        public string ClientName { get; set; }
        public string ClientShortName { get; set; }
        public string OfficialEmailId { get; set; }
        public string OfficeNumber { get; set; }
        public string MobileNumber { get; set; }
        public DateTime ContractFrom { get; set; }
        public DateTime ContractTo { get; set; }
        public string PanNumber { get; set; }
        public string TanNumber { get; set; }
        public string GstNumber { get; set; }
        public int Country { get; set; }
        public string StateCode { get; set; }
        public string Addess { get; set; }
        public int MinWageACT { get; set; }
        public int IndustroyType { get; set; }
        public int IsSez { get; set; }
    }

    public class ClientAddressRequest
    {
        public long clientId { get; set; }
        public int addID { get; set; }
        public int addressType { get; set; }
        public int state { get; set; }
        public string address { get; set; }
        public int pinCode { get; set; }
        public string effectiveFrom { get; set; }
        public string effectiveTo { get; set; }
        public string status { get; set; }

    }

    public class  UpdateClientRequest
    {
        public int ClientID { get; set; }
        public ClientDetailsRequest clientRequest { get; set; }
}
    public class CreateClientReponce
    {
        public long ClientId { get; set; }
        public string ClientName { get; set; }
    }
    

    public class ClientDetails
    {
        public ClientMaster ClientMaster { get; set; }
        public List<ClientAddress> ClientAddress { get; set; }
    }
   
    #endregion

}
