using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class UnsubscribeInfo
    {
        public bool IsValid { get; set; }
        public string ErrorCode { get; set; }

        public int IdAnagrafica { get; set; }
        public string Email { get; set; }
    }
}
