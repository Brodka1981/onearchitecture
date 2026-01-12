using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Enums
{
    public enum CustomerDocumentRejectionReason
    {
        Unreadable = 1,
        PartiallyScanned = 2,
        Inconsistent = 3,
        Incongruent = 4,
        Expired = 5,
        MISEIncomplete = 6,
        MISEIncorrect = 7,
        MISEUnreadable = 8,
        MISENotAllFieldsFilled = 9,
        MISEAtecoInvalid = 10,
        MISEBandInvalid = 11,
        MISEMunicipalityNotAllowed = 12,
        MISEVoucherNotAssignable = 13
    }
}
