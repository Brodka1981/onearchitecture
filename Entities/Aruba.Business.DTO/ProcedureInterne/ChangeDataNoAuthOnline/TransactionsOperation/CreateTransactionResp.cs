using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation
{
    public class CreateTransactionResp
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
        public int TransactionId { get; set; }
        public string RedirectUrl { get; set; }
    }

}
