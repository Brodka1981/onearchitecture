using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDomainsResponse
    {
        public bool HasPec { get; set; }
        public bool? ConsentForPublishing { get; set; }
        public bool? Reject { get; set; }
        public bool TransferBlock { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }

    }
}
