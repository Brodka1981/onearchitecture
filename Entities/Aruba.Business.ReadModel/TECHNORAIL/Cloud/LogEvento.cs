using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class LogEvento
    {
        public int? UserID { get; set; }
        public int IDCloudComputing { get; set; }
        public string TipoUtente { get; set; }
        public int IDOrdine { get; set; }
        public DateTime? DataEvasione { get; set; }
        public DateTime? DataEvento { get; set; }
        public string TipoEvento { get; set; }
        public string NomeEvento { get; set; }
        public bool? SuccessoOperazione { get; set; }
        public bool? SuccessoNotifica { get; set; }
        public decimal? CreditoExtra { get; set; }
        public decimal? CostoArticolo { get; set; }
    }
}
