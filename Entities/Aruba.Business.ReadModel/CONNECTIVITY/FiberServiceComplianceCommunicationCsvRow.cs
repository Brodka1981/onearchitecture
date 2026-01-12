using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceComplianceCommunicationCsvRow
    {
        public int? IdOrdine { get; set; }
        public int IdServizio { get; set; }
        public string TipoServizio { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string DataInvio { get; set; }
        public string InvioEseguito { get; set; }
    }
}
