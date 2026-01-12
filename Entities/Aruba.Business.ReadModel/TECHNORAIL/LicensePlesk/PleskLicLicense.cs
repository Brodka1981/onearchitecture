using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PleskLicLicense
    {

        public int IdLicenza { get; set; }
        public int IdTipoLicenza { get; set; }
        public string CodiceLicenza { get; set; }
        public DateTime? DataInizioLicenza { get; set; }
        public DateTime? DataScadenzaLicenza { get; set; }
        public DateTime? DataRichiestaCessazione { get; set; }
        public DateTime? DataCessazioneLicenza { get; set; }
        public string CodiceAttivazione { get; set; }
        public string ChiaveLicenza { get; set; }
    }
}
