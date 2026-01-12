using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CustomerDocumentMISEStatus
    {        
        MissingDocument = 1,
        WaitingForInspection = 2,
        DocumentsUploaded = 3,
        Rejected = 4,
        Approved = 5,
        WaitingForLastDocuments = 6,
        ProcessCompleted = 7,
        ProcessingLastDocuments = 8,
        VoucherSuspended = 9
    }
}
