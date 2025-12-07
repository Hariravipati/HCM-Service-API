using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheHRPayAdminPortalService.Models
{
    public class AdminRole
    {
        public int AdminRoleId { get; set; }
        public string Rolename { get; set; }
        public string RoleDescription { get; set; }
        public bool? IsActive { get; set; }
    }

    public class AddressTypeMaster
    {
        public int addid { get; set; }
        public string addType { get; set; }
        public string addName { get; set; }
        public char status { get; set; }
    }

    public class StateMaster
    {
        public int id { get; set; }
        public int contryCode { get; set; }
        public int stateCode { get; set; }
        public string startShortName { get; set; }
        public string stateName { get; set; }
        public char status { get; set; }
    }
    public class RuleCategoryMaster
    {
        public int ruleId { get; set; }
        public string ruleName { get; set; }
        public char status { get; set; }
    }
    public class RuleTypeMaster
    {
        public char typeId { get; set; }
        public string name { get; set; }
        public char status { get; set; }
    }
}


