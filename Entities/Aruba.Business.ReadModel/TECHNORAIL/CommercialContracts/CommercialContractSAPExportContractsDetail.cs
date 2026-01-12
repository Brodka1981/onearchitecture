using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractSAPExportContractsDetail
    {
        public int IDDetail { get; set; }
        public int? IDExport { get; set; }
        public DateTime DataInizio { get; set; }
        public bool? IsToPrepare { get; set; }
        public bool? IsToExport { get; set; }
        public int IDStatoOperazione { get; set; }
        public string StatoOperazione { get; set; }
        public DateTime? DataOperazione { get; set; }
        public string ErroreOperazione { get; set; }
    }
}
