using System;

namespace Aruba.Business.ReadModel.ProcedureInterne
{
    public class SpedizioniOrdiniDetail
    {
        public int IdSpedizioniOrdini { get; set; }
        public bool? Annullato { get; set; }
        public int IdSpedizioni { get; set; }
        public int IdOrdine { get; set; }
        public string IdMultiOrdine { get; set; }
        public int IdStato { get; set; }
        public string DescrizioneStato { get; set; }
        public string NumeroSpedizione { get; set; }
        public string Note { get; set; }
        public string Operatore { get; set; }
        public DateTime DataInserimento { get; set; }
        public DateTime? DataAggiornamento { get; set; }
        public DateTime DataGenerazione { get; set; }
        public DateTime? DataElaborazione { get; set; }
    }
}
