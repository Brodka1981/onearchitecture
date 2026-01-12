using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ComplianceAGICOM
    {
        public string CodiceFiscale { get; set; }
        public string DescrizioneUtente { get; set; }
        public string Nome { get; set; }
        public string CognomeRs { get; set; }
        public string Sesso { get; set; }
        public DateTime? DataNascita { get; set; }
        public string ComuneNascita { get; set; }
        public string ProvinciaNascita { get; set; }
        public string ComuneAnagrafica { get; set; }
        public string ProvinciaAnagrafica { get; set; }
        public string IDRisorsa { get; set; }
        public DateTime? DataAttivazione { get; set; }
        public string IndirizzoAttivazione { get; set; }
        public string CodiceCatastale { get; set; }
        public int? AnnoFatturazione { get; set; }
        public decimal? FatturatoSenzaIva { get; set; }
        public SubjectLegalType? IDTipoUtente {get; set;}
    }
}
