using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class RequestChangeDataNoAuth
    {
        public Guid RequestId { get; set; }
        public string PracticeId { get; set; }
        public RequestChangeDataNoAuthType RequestType { get; set; }
        public DateTime? DateIns { get; set; }
        public int? WorkingTimeMinutes { get; set; }
        public string VatNumber { get; set; }
        public string FiscalCode { get; set; }
        public string BusinessName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public RequestChangeDataNoAuthUserType? UserType { get; set; }
        public string MobilePhoneNumber { get; set; }
        public string PEC { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public RequestChangeDataNoAuthState State { get; set; }
        public bool? EscalationFlag { get; set; }
        public DateTime? OperatorModDate { get; set; }
        public string OperatorMod { get; set; }
        public string OperatorModCompany { get; set; }
        public List<RequestChangeDataNoAuthCustomer> Customers { get; set; }
        public List<RequestChangeDataNoAuthNote> Notes { get; set; }  
        public string OTPDisplaySerialNumber { get; set; }

    }
}
