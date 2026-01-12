using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class AdslActiveDetails
    {
        public string DescrizioneArt { get; set; }
        public int IDAdsl { get; set; }
        public string Login { get; set; }
        public string DistrettoLinea { get; set; }
        public string NumeroLinea { get; set; }
        public bool? FlagSenzaFonia { get; set; }
        public DateTime? DataScadenza { get; set; }
        public string Email { get; set; }
        public int? IDOrdine { get; set; }
        public int? IDAnagrafica { get; set; }
        public decimal? CostoServizio { get; set; }
        public decimal? CostoAttivazione { get; set; }
        public int? DurataOrdine { get; set; }
    }
}
