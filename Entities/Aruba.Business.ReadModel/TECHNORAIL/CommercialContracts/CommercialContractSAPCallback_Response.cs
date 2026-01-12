using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
   public class CommercialContractSAPCallback_Response
    {
        public bool Success { get; set; }
        public string ResultCode { get; set; }
        public string ResultMessage { get; set; }
        public DedicatedServerContract_Response DedicatedServerResponse { get; set; }

        /*
         * /api/v1/dedicatedservercontract/result
         * 
         * Tutto ok: status code 200 senza body
         * Errore di validazione: status code 400 con quel body di esempio
         * Errore non gestito: status code 500
         */
        public class DedicatedServerContract_Response
        {
            public string title { get; set; }
            public int status { get; set; }
            public string detail { get; set; }
            public Dictionary<string, object> errors { get; set; }

        }


    }
}
