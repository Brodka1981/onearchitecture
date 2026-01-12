using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public sealed class ActivateFlexibleContractsResult
    {
        public bool Success { get; set; }
        public List<string> ProcessedLogins { get; set; }
    }
}
