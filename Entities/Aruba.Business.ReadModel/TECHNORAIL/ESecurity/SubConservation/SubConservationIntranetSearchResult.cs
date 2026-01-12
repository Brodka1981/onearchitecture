using System;

namespace Aruba.Business.ReadModel
{
    public class SubConservationIntranetSearchResult
    {
        public int? IDOrdine { get; set; }
        public int? IDArticolo_Ordine { get; set; }
        public DateTime? DataOrdine { get; set; }
        public DateTime? DataScadenzaOrdine { get; set; }
        public bool? Annullato { get; set; }
        public int? ServiceID { get; set; }
        public int? ServiceStatusID { get; set; }
        public string NomeTabCollegamento { get; set; }
        public int? IDArticolo_Items { get; set; }
        public string DescrizioneArt { get; set; }
        public int? IDAreaVendita { get; set; }
        public decimal? Costo { get; set; }
        public int? Durata { get; set; }
        public int? Quantita { get; set; }
        public bool? FlagEvaso { get; set; }
        public DateTime? DataEvasione { get; set; }
        public int? Rinnovo { get; set; }
        public int? IDPagamento { get; set; }
        public DateTime? DataPagamento { get; set; }
        public int? IDTipoPagamenti { get; set; }
        public int? IDTipoConversione { get; set; }
        public int? IDTipoVendita { get; set; }
        public string Nome { get; set; }
        public string CognomeRs { get; set; }
        public int? IDAnagrafica { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public int? IDTipoUtenteAnagrafica { get; set; }
        public string DescrizioneUtente { get; set; }
        public string Indirizzo { get; set; }
        public string Cap { get; set; }
        public string Comune { get; set; }
        public string Pr { get; set; }
        public string Stato { get; set; }
        public string Email { get; set; }
        public int? LoginID { get; set; }
        public string Login { get; set; }
        public string Tel { get; set; }
        public string Fax { get; set; }
        public string Cell { get; set; }
        public int TotaleEstrazione { get; set; }
        public int TotaleEstrazioneSenzaLimiti { get; set; }
    }
}
