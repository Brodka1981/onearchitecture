using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ServiceContractNote
    {
        public string Text { get; set; }
        public string Username { get; set; }
        public int? ContractElementID { get; set; }
        public DateTime? InsertedOnUtc { get; set; }

    }
}
