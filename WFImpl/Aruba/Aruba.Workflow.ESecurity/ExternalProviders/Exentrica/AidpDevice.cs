using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.Exentrica
{
    public class AidpDevice
    {
        public int              DurationInYears { get; internal set; }
        public AidpDeviceType   Type { get; internal set; }
    }
}
