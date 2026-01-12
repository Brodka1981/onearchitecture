using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class AutomaticRenewalDetail
    {
        public AutomaticRenewalDetail()
        {
            this.AutomaticRenewal = new AutomaticRenewal();
            this.AutomaticRenewalDetailLog = new List<AutomaticRenewalDetailLog>();
            this.AutomaticRenewalDetailStateHistory = new List<AutomaticRenewalDetailStateHistory>();
        }

        public AutomaticRenewal AutomaticRenewal { get; set; }
        public List<AutomaticRenewalDetailLog> AutomaticRenewalDetailLog { get; set; }
        public List<AutomaticRenewalDetailStateHistory> AutomaticRenewalDetailStateHistory { get; set; }
    }

    public class AutomaticRenewalDetailLog
    {
        public string Action { get; set; }
        public string AutomaticRenewOrderID { get; set; }
        public string IpAddressClient { get; set; }
        public string IpAddressReferrerSoftware { get; set; }
        public string IpAddressSoftware { get; set; }
        public string LogText { get; set; }
        public string Software { get; set; }
        public string Type { get; set; }
        public string UserLogin { get; set; }
        public DateTime InsertDate { get; set; }
        public int IDServizioAddebitoAutomatico { get; set; }
    }

    public class AutomaticRenewalDetailStateHistory
    {
        public int IDServizioAddebitoAutomatico { get; set; }
        public string UserLogin { get; set; }
        public DateTime LastStateFromDate { get; set; }
        public DateTime InsertDate { get; set; }
        public DateTime CurrentStateToDate { get; set; }
        public int LastState { get; set; }

        public string ClientIpAddress { get; set; }
        public int DeviceType { get; set; }
        public int DeviceID { get; set; }        
        public int CurrentState { get; set; }
    }
}