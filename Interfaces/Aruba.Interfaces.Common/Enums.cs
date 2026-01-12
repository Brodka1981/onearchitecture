using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Common
{
    public enum enCompatibilityLevel
    {
        Undefined = 0,
        NewArch = 1,
        OldArch = 2
    }

    public enum SubjectType
    {
        Undefined = 0,
        Platform = 1,
        Company = 2,
        Customer = 4
    }
}
