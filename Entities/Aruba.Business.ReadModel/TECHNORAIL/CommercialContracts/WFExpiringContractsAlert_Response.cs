using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    

    public class WFExpiringContractsAlert_Response
    {
        public List<WFExpiringContractsAlert_Response_ContractProcessed> ContractsProcessed { get; set; }

        public WFExpiringContractsAlert_Response()
        {
            ContractsProcessed = new List<WFExpiringContractsAlert_Response_ContractProcessed>();
        }
    }

    public class WFExpiringContractsAlert_Response_ContractProcessed
    {
        public string ContractCode { get; set; }
        public bool IsAutoRenew { get; set; }
        public DateTime ExpiringDate { get; set; }
        public bool SentMail { get; set; }
        public bool SentMailToCustomer { get; set; }
        public bool SentMailToSeller { get; set; }
        public bool SentMailToOperators { get; set; }
        public bool NotificationJustSent { get; set; }
        public string Error { get; set; }
    }

}
