using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.Enums
{
    public static class ChangeDataNoAuthOnlineIdsStatus
    {

        public const string Active = "Active";
        public const string LegalPersonCheckKO = "LegalPersonCheckKO";
        public const string PreflightLegalPersonCheckKO = "PreflightLegalPersonCheckKO";
        public const string WaitingLegalPersonManualUpload = "WaitingLegalPersonManualUpload";
        public const string WaitingDVO = "WaitingDVO";
        public const string Completed = "Completed";
        public const string Canceled = "Canceled";
        public const string Expired = "Expired";
    }
}
