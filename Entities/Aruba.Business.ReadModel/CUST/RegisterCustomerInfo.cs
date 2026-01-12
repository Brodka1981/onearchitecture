using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class RegisterCustomerInfo
    {
        public CustomerInfo CustomerInfo { get; set; }
        public int FreeOrderId { get; set; }
        public SecureString CryptedPassword { get; set; }
        public int IdLogin { get; set; }
    }
}
