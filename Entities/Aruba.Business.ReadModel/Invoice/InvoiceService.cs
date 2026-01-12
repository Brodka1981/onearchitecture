using Aruba.Business.ReadModel.enums;
using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.INVOICE
{
    public class InvoiceService
    {
        public int IDInvoiceData { get; set; }
        public int IDService { get; set; }
        public InvoiceServiceType IDServiceType { get; set; }
        public string ServiceDescription { get; set; }
        public string ClientIP { get; set; }
        public string AppName { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime? UpdatedOnUtc { get; set; }
        public DateTime? DeletedOnUtc { get; set; }
    }
}
