using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    
    public enum RequestChangeDataNoAuthState
    {
        Draft = 0,
        New = 1,
        InProgress = 2,
        Accepted = 3,
        ManuallyAccepted = 4,
        Rejected = 5
    }

}