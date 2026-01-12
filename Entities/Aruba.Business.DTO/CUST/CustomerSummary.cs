using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CustomerSummary
    {
        public int CustomerID { get; set; }
    }

    public class CustomerTitolareDataRequest
    {
        private string fiscalCode;
        private string vatNumber;
        public string FiscalCode
        {
            get { return fiscalCode.ToUpperInvariantSmart(); }
            set { fiscalCode = value; }
        }
        public string VatNumber
        {
            get { return vatNumber.ToUpperInvariantSmart(); }
            set { vatNumber = value; }
        }
    }
}
