using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation
{
    public class ResponseChangePEC_Dossier
    {
        public string PEC { get; set; }
        public string NewEmail { get; set; }
        public string OldEmail { get; set; }
        public bool EmailChanged { get; set; }
        public string NewMobile { get; set; }
        public string OldMobile { get; set; }
        public bool MobileChanged { get; set; }
        public bool StatusChanged { get; set; }
        public string OtpSerialNumber { get; set; }
        public bool OtpChanged { get; set; }
        public List<CambioDatiPecError> ErrMsgs { get; set; }
    }
}
