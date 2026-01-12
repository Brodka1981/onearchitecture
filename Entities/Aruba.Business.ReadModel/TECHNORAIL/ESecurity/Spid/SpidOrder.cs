using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SpidOrder
    {
        public int IDOrdine { get; set; }
        public string IdMultiOrdine { get; set; }
        public Nullable<decimal> IDArticolo_Ordine { get; set; }
        public Nullable<System.DateTime> DataOrdine { get; set; }
        public Nullable<System.DateTime> DataScadenzaOrdine { get; set; }
        public Nullable<bool> Annullato { get; set; }
        public Nullable<int> ServiceID { get; set; }
        public string NomeTabCollegamento { get; set; }
        public int IDItems { get; set; }
        public Nullable<int> IDArticolo_Items { get; set; }
        public string DescrizioneArt_Items { get; set; }
        public Nullable<int> IDAreaVendita { get; set; }
        public Nullable<decimal> Costo { get; set; }
        public int Quantita { get; set; }
        public int Durata { get; set; }
        public bool FlagEvaso { get; set; }
        public Nullable<System.DateTime> DataEvasione { get; set; }
        public Nullable<System.DateTime> DataInizioCompetenza { get; set; }
        public Nullable<System.DateTime> DataFineCompetenza { get; set; }
        public int Rinnovo { get; set; }
        public Nullable<int> IDPagamento { get; set; }
        public Nullable<int> IDTipoPagamenti { get; set; }
        public Nullable<int> IDTipoConversione { get; set; }
        public Nullable<int> IDTipoVendita { get; set; }
        public string Nome { get; set; }
        public string CognomeRs { get; set; }
        public int IDAnagrafica { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public Nullable<int> IDTipoUtenteAnagrafica { get; set; }
        public string Indirizzo { get; set; }
        public string Cap { get; set; }
        public string Comune { get; set; }
        public string Pr { get; set; }
        public string Stato { get; set; }
        public string Email { get; set; }
        public string Tel { get; set; }
        public string Fax { get; set; }
        public string Cell { get; set; }
    }
}
