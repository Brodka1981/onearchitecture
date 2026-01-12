using System;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.TECHNORAIL.Sms;

namespace Aruba.Business.ReadModel
{
    public class CustomerSmsProfile
    {
        public DateTime? ExpirationDate { get; set; }
        public string MailDiRegistrazione { get; set; }
        public int IDSmsProfile { get; set; }
        public SmsProfileType ProfileType { get; set; }
        public SmsProviderType ProviderType { get; set; }        
        public string SmsProfileName { get; set; }
        public SmsProfileStatus Status { get; set; }
        public OrderInfo UnpaidOrder { get; set; }
        public Dictionary<SmsCreditType, int?> RemainingSms { get; set; }
        public bool isPersonaFisica { get; set; }

        public List<Aliases> AliasesAssociated { get; set; }


    }
}
