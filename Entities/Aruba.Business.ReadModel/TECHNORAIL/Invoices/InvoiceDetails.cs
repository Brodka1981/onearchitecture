using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class InvoiceDetails
    {
        public DateTime? DocumentDate { get; set; }
        public DateTime? LastRequestDate { get; set; }
        public int NumberDownloads { get; set; }
        public string DocumentNumber { get; set; }
        public int DocumentId { get; set; }
        public decimal Amount { get; set; }
    }
}
