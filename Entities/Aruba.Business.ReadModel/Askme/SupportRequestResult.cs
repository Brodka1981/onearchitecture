using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SupportRequestResult
    {
        /// <summary>
        /// Gets or sets current page number
        /// </summary>
        public int? CurrentPage { get; set; }
        /// <summary>
        /// Total number of records
        /// </summary>
        public int TotRec { get; set; }
        /// <summary>
        /// List of invoices
        /// </summary>
        public List<SupportRequest> SupportRequestList { get; set; }
    }
}
