using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers
{
    public class StandardResponse
    {
        public string status { get; set; } // 200 // else Error Object needs to be reffred 
        public object data { get; set; }
    }

    public class ErrorClass
    {
        public string UserMessage { get; set; }
        public string InternalMessage { get; set; }
        public string Code { get; set; }
    }
}
