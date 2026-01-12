using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO.ProcedureInterne
{
    public class Spedizione
    {
        public int IDSpedizione { get; set; }
        public string Operatore { get; set; }
        public string Note { get; set; }
        public DateTime DataElaborazione { get; set; }
        public DateTime DataGenerazione { get; set; }
        public List<SpedizioneOrdine> SpedizioniOrdini { get; set; }

        public Spedizione()
        {
            SpedizioniOrdini = new List<SpedizioneOrdine>();
        }
    }

}


