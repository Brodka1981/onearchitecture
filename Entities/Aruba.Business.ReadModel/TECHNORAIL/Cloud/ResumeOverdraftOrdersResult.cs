using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public sealed class ProcessOverdraftOrdersResult
    {
        public bool Success { get; set; }
        public string Logs { get; set; }
    }
}
