using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PaymentFileType
    {
        public int? PaymentFileTypeID { get; set; }
        public string Description { get; set; }
        public string Extension { get; set; }
        public long? MaxSize { get; set; }
        public string ImportPaymentProviderType { get; set; }
    }
}
