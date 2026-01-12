using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.Enums
{
    public enum CustomerDocumentValidationStatus
    {
        Incomplete = 1,
        Waiting = 2,
        Valid = 3,
        Invalid = 4,
        //Deprecated
        Archived = 5,
        Deleted = 6,
        Cancelled = 7
    }
}
