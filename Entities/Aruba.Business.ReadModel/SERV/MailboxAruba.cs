using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MailboxAruba
    {        
        public int? LoginId { get; set; }
        public int? CustomerId { get; set; }        
        public string Login { get; set; }        
        public string Email { get; set; }        
    }
}
