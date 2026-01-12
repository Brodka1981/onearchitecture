using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CustomerDocumentValidationStatus
    { 
        //Internal status used for upload all parts of documents (metadata/files) after all it changing to Waiting
        Incomplete = 1,
        Waiting = 2,
        Valid = 3,
        Invalid = 4,
        //Deprecated
        Archived = 5,
        //Internal status used for incomplete documents (Incomplete)
        Deleted = 6,
        Cancelled = 7
    }
}
