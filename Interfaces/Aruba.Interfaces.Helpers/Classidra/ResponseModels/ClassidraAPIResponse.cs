using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.Classidra.ResponseModels
{
    public class ClassidraAPIResponse
    {
        public bool Success { get; set; }
        public Guid APITransactionID { get; set; }
        public string RequestBody { get; set; }
        public HttpStatusCode? StatusCode { get; set; }
        public string ErrorMessage { get; set; }
        public string ResultMessage { get; set; }

        public ClassidraAPIResponse() { }
    }
}
