using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum PleskAutomationProcessStatus : int
    {
        Waiting = 1,
        Running = 2,
        Failed = 3,
        Completed = 4
    }
}
