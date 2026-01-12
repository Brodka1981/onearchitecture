using System;

namespace Aruba.Business.ReadModel.ProcedureInterne
{
    public class FilterSpedizioniOrdini
    {
        public int? IDSpedizioni { get; set; }
        public int? IDSpedizioniOrdini { get; set; }
        public int? IDOrdine { get; set; }
        public string IDMultiOrdine { get; set; }
        public int? IDStato { get; set; }
        public bool? Annullato { get; set; }
        public string Operatore { get; set; }
        public string NumeroSpedizione { get; set; }
        public DateTime? DataInserimentoStart { get; set; }
        public DateTime? DataAggiornamentoStart { get; set; }
        public DateTime? DataGenerazioneStart { get; set; }
        public DateTime? DataElaborazioneStart { get; set; }
        public DateTime? DataInserimentoFinish { get; set; }
        public DateTime? DataAggiornamentoFinish { get; set; }
        public DateTime? DataGenerazioneFinish { get; set; }
        public DateTime? DataElaborazioneFinish { get; set; }

    }
}
