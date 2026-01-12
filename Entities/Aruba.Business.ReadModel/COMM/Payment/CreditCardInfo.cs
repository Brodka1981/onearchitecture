using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel
{
    public class CreditCardInfo
    {
        public int ID { get; set; }
        public bool IsDefault { get; set; }
        public string Description { get; set; }
        public string TokenMasked { get; set; }
        public DateTime TokenExpiryDate { get; set; }
    }
}
