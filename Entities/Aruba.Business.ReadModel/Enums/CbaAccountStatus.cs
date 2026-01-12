using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CbaAccountStatus
    {
        Valid = 0,
        InvaliduserType = 4003,
        LoginNotExists = 2012,
        LoginDisabled = 2013,
        AccountDisabled = 4001
    }
}
