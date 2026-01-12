using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CodiciMigrazioneConnettivita
    {
        public int IdOrdine { get; set; }
        public string CodiceMigrazione { get; set; }
        public DateTime? DataInserimento { get; set; }
        public string CodiceMigrazioneFonia { get; set; }
        public string MeseRifTraffico { get; set; }
        public int? NumeroChiamate { get; set; }
        public string DurataTotale { get; set; }
        public string DurataMedia { get; set; }
        public bool Elaborata { get; set; }
        public DateTime? DataUltimaElaborazione { get; set; }
        public int? NumeroTentativiElaborazioni { get; set; }
    }
}
