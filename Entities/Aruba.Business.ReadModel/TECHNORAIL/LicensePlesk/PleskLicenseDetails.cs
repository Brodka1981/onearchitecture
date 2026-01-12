using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PleskLicenseDetails
    {
        public int IDLicenza { get; set; }
        public string CodiceLicenza { get; set; }
        public DateTime DataInizioLicenza { get; set; }
        public DateTime? DataScadenzaLicenza { get; set; }
        public DateTime? DataCessazioneLicenza { get; set; }
        public string CodiceAttivazione { get; set; } = string.Empty;
        public int? IDLicenzaMadre { get; set; }
        public string NomeTabServizio { get; set; }
        public int? ServiceID { get; set; }
        public DateTime? DataAssegnazione { get; set; }
        public string OperatoreAssegnazione { get; set; }
        public DateTime? DataRevoca { get; set; }
        public string OperatoreRevoca { get; set; } = string.Empty;
        public string AssignedTo { get; set; }
        public string IPServer { get; set; } = string.Empty;
        public string DescrizioneLicenza { get; set; }
        public string DescrizioneCategoria { get; set; }
        public bool IsLease { get; set; }
    }
}
