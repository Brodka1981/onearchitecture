using System;

namespace Aruba.Business.ReadModel
{
    public class SpidStatisticheResult
    {
        //SWMP-2979 traccia modifica USP_SPID_STATISTICHE
        public bool? FlagEvaso { get; set; }
        public int? IdArticoloItem { get; set; }
        public bool? Payed { get; set; }
        public DateTime? DataOrdine { get; set; }
        public bool? Annullato { get; set; }
        public int? IdTipoVendita { get; set; }
        public int? IdTipoUtenteAnagrafica { get; set; }
        public string CodiceConvenzione { get; set; }
        public string TipologiaOrdini { get; set; }
        public int? IdTipoIdentita { get; set; }
        public string DescrizioneArt { get; set; }
        public int? GroupedCount { get; set; }
      
    }
}