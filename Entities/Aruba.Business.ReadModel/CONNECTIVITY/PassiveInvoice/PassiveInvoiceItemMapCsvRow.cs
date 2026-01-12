using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceItemMapCsvRow
    {
        public int Id { get; set; }
        public int IdDett { get; set; }
        public string CodVoceSpesa { get; set; }
        public string TipSpesa { get; set; }
        public decimal? ImpVoceSpesa { get; set; }
        public string StatoRicon { get; set; }
        public int? CodErrRicon { get; set; }
        public string DescErrRicon { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string Risorsa { get; set; }
        public string CompDa { get; set; }
        public string CompA { get; set; }
        public int Quantita { get; set; }
        public decimal ImpUnitario { get; set; }
        public decimal ImpComplessivo { get; set; }
        public decimal? ImpUnitarioAtteso { get; set; }
        public decimal? ImpComplessivoAtteso { get; set; }
        public string Esclusioni { get; set; }
    }
}
