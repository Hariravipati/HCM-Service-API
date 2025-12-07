using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheHRPayAuthenticationService.Models
{
    public class AdminRoleResponse
    {
        public int AdminRoleId { get; set; }
        public string Rolename { get; set; }
        public string RoleDescription { get; set; }
        public bool IsActive { get; set; }
    }
}
