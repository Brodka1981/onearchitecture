using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ServerDedicatiCreateLicenzePlesk
    {
        public string TabServizio { get; set; }
        public int IDServizio { get; set; }
        public int IDOrdine { get; set; }
        public bool InvioEMail { get; set; }
        public string EmailCliente { get; set; }
        public string OperatorAssignment { get; set; }
        public string AssignedTo { get; set; }
        public string IP { get; set; } = string.Empty;

    }
}
