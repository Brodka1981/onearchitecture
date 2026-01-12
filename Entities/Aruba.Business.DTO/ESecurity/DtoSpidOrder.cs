using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ESecurity
{
    public class DtoSpidOrder
    {
        public string Ordine { get; set; }
        public string Convenzione { get; set; }
        public decimal Totale { get; set; }
        public DateTime? DataOrdine { get; set; }
        public bool Annullato { get; set; }
        public bool Rinnovo { get; set; }
        public bool Pagato { get; set; }

    }
}
