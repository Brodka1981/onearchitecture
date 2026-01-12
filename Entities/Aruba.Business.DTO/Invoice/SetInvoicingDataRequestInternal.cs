using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SetInvoicingDataRequestInternal
    {
        public InvoiceData InvoiceData { get; set; }
        public int IDInvoiceDataPrevious { get; set; }
        public List<InvoiceDataService> Services { get; set; }
        public List<int> Orders { get; set; }
        public string Operator { get; set; }
        public string ClientIP { get; set; }
        public string AppName { get; set; }
        public string CorrelationID { get; set; }
        public bool KeepOldInvoiceIdentity { get; set; }
    }        

    
}
