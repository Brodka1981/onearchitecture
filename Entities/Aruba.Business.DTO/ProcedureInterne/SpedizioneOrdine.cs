using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ProcedureInterne
{
    public class SpedizioneOrdine
    {
        public int IDSpedizione { get; set; }
        public int IDOrdine { get; set; }
        public string IDMultiOrdine { get; set; }
        public int IDSpedizioneOrdine { get; set; }
        public int IDStato { get; set; }
        public bool Annullato { get; set; }
        public string NumeroSpedizione { get; set; }
        public DateTime DataInserimento { get; set; }
        public DateTime DataAggiornamento { get; set; }
    }
}
