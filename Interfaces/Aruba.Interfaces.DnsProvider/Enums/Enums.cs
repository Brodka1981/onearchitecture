using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DnsProvider.Enums
{
    public enum RecordStatuses
    {
        Ready,
        Updating,
        NotEqual,
        Propagating
    }
}
