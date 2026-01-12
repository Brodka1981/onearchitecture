using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDocumentResult
    {
        public int? CurrentPage { get; set; }
        public int TotRec { get; set; }
        public List<CustomerDocumentInternal> CustomerDocumentList { get; set; }

        public CustomerDocumentResult()
        {
            CurrentPage = 0;
            CustomerDocumentList = new List<ReadModel.CustomerDocumentInternal>();
            TotRec = 0;
        }
    }
}
