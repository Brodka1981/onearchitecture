using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CustomerDocumentLogEventTypes
    {
        InsertDocument = 1,
        UploadAttachment = 2,
        ViewedDocument = 3,
        ViewedAttachment = 4,
        ChangedValidationStatus = 5,
        ChangedFileStatus = 6,
        ChangedConservationStatus = 7,
        UpdateDocument = 8,
        ChangedMISEStatus = 9
    }
}
