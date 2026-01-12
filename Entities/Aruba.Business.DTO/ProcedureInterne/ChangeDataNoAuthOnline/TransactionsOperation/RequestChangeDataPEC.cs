using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation
{
    public class RequestChangeDataPEC
    {
        public string username { get; set; }
        public string mail { get; set; }
        public string mailStatus { get; set; }
        public DateTime? otpMailSentTs { get; set; }
        public string mobile { get; set; }
        public string mobileStatus { get; set; }
        public DateTime? otpMobileSentTs { get; set; }
    }
}
