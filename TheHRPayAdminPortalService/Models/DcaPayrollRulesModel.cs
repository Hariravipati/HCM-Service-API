using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheHRPayAdminPortalService.Models
{

    public class ClientRulesMapping
    {
        public string clientId { get; set; }
        public int catigoryId { get; set; }
        public string ruletypeId { get; set; }
        public float value { get; set; }
        public object slabs { get; set; }
        public string effectiveFrom { get; set; }
        public string endDate { get; set; }
        public int version { get; set; }
        public string createdBy { get; set; }
        public DateTime createdDate { get; set; }
        public string modifiedBy { get; set; }
        public DateTime modifiedDate { get; set; }
    }
    public class RuleSlabs
    {
        public int slabId { get; set; }
        public int fromSlab { get; set; }
        public int toSlab { get; set; }
        public float amount { get; set; }
    }


    //public class R
}
