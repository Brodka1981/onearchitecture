using Aruba.Business.ReadModel.TECHNORAIL.Services;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetSmsServicesToRenew
    {
        public GetSmsServicesToRenew()
        {
            SmsServicesToRenew = new List<SmsAutoRenewService>();
            RenewItemErrors = new List<ServiceRenewItemMessage>();
            RenewItemMessages = new List<ServiceRenewItemMessage>();
            SmsServiceGetSmsAutoRenewByCreditList = new List<string>();
            smsExcludedSmsServicesToRenew = new List<ExcludedSmsServicesToRenew>();
        }

        public ServiceAutoRenewConfig ServiceAutoRenewConfig { get; set; }
        public List<SmsAutoRenewService> SmsServicesToRenew { get; set; }
        public List<ServiceRenewItemMessage> RenewItemErrors { get; set; }
        public List<ServiceRenewItemMessage> RenewItemMessages { get; set; }

        public List<string> SmsServiceGetSmsAutoRenewByCreditList { get; set; }

        public List<ExcludedSmsServicesToRenew> smsExcludedSmsServicesToRenew { get; set; }
    }

    public class ExcludedSmsServicesToRenew
    {
        public ExcludedSmsServicesToRenew(string usernameMobyt, string excludeReason)
        {
            UsernameMobyt = usernameMobyt;
            ExcludeReason = excludeReason;
        }

        public string UsernameMobyt { get; set; }
        public string ExcludeReason { get; set; }
    }
}
