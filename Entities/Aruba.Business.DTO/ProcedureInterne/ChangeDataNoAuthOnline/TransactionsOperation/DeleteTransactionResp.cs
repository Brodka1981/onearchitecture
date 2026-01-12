using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation
{
    public class DeleteTransactionResp
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
        public HttpStatusCode StatusCode { get; set; }
    }
}
