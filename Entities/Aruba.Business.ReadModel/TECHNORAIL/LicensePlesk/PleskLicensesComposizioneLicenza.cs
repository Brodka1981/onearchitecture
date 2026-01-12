using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PleskLicensesComposizioneLicenza
    {
        public int IDOrdine { get; set; }
        public int? IDAnagrafica { get; set; }
        public int? IDArticoloOrdine { get; set; }
        public DateTime? DataOrdine { get; set; }
        public DateTime? DataAttivazione { get; set; }
        public DateTime? DataScadenza { get; set; }
        public int IDItems { get; set; }
        public int? IDArticolo { get; set; }
        public int? IDCollegamento { get; set; }
        public string NomeTabCollegamento { get; set; }
        public DateTime? DataEvasione { get; set; }
        public int Quantita { get; set; }
        public bool FlagEvaso { get; set; }
        public bool FlagDisdetto { get; set; }
        public int? IDTipoLicenza { get; set; }
        public bool InUsoServerDedicati { get; set; }
        public string DescrizioneLicenza { get; set; }
        public int IDCategoriaLicenza { get; set; }
        public bool IsLease { get; set; }
        public int? IDCategoria { get; set; }
        public int? IDSottocategoria { get; set; }
        public string DescrizioneArt { get; set; }
        public string DescrizioneFullArt { get; set; }
    }
}
