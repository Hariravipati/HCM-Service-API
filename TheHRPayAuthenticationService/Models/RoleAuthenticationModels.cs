using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheHRPayAuthenticationService.Models
{
    public class AdminloginModel
    {
        public string Identifier { get; set; }  
        public string Password { get; set; }    
    }

    public class UserloginModel
    {
        public string OrgId { get; set; }
        public string Identifier { get; set; }  
        public string Password { get; set; }     
    }

    public class UserLoginResponse
    {
        public string Rolename { get; set; }           // The name of the role associated with the user
        public string AdminloginID { get; set; }       // The login ID of the admin user
        public int AdminRoleId { get; set; }           // The role ID of the admin user
        public string AdminMobileNo { get; set; }      // The mobile number of the admin user
        public string AdminEmailId { get; set; }       // The email ID of the admin user
        public int AdminUserId { get; set; }           // The user's ID
        public string AdminUserName { get; set; }      // The name of the admin user
        public string OrgId { get; set; }
        public string PrfixValue { get; set; }
        public string token { get; set; }
    }

    public class AdminUserModel
    {
        public int AdminRoleId { get; set; }         // Foreign key linking to the AdminRole
        public string AdminUserName { get; set; }    // Name of the admin user
        public string AdminEmailId { get; set; }     // Email ID of the admin user
        public string AdminMobileNo { get; set; }     // Mobile number of the admin user
        public bool IsActive { get; set; }            // Status indicating if the admin user is active
    }
}
