using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PaymentFile
    {
        public int PaymentFileID { get; set; }
        public string CompanyCode { get; set; }
        public int PaymentFileTypeID { get; set; }
        public string Filename { get; set; }
        public long? Size { get; set; }
    }
}
