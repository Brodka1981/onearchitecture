using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDomainsAlignResponse
    {
        public List<DomainAlignResponse> Domains { get; set; }
        public int ErrorsCount { get; set; }
    }

    public class DomainAlignResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
