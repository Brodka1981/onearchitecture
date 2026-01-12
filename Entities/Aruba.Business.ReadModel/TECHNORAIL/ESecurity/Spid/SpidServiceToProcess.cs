using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SpidServiceToProcess
    {
        public int IDOrdine { get; set; }
        public string IdMultiOrdine { get; set; }
        public Nullable<decimal> IDArticolo_Ordine { get; set; }
        public Nullable<System.DateTime> DataOrdine { get; set; }
        public Nullable<int> ServiceID { get; set; }
        public Nullable<int> IDArticolo_Items { get; set; }
        public string DescrizioneArt_Items { get; set; }
        public Nullable<int> IDAreaVendita { get; set; }
        public int Quantita { get; set; }
        public int Durata { get; set; }
        public bool FlagEvaso { get; set; }
        public Nullable<System.DateTime> DataEvasione { get; set; }
        public int Rinnovo { get; set; }
        public Nullable<int> IDPagamento { get; set; }
        public Nullable<int> IDTipoPagamenti { get; set; }
        public Nullable<int> IDTipoConversione { get; set; }
        public Nullable<int> IDTipoVendita { get; set; }
    }
}
