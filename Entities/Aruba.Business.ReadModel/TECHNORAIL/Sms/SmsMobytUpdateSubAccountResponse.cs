using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SmsMobytUpdateSubAccountResponse
    {
        public bool HasError { get; set; }
        public List<string> Errors { get; set; }
        public int AccountsUpdated { get; set; }

        public SmsMobytUpdateSubAccountResponse()
        {
            Errors = new List<string>();
            AccountsUpdated = 0;
        }
    }
}
