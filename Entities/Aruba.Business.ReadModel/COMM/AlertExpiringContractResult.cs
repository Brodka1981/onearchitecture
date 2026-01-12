using System;

namespace Aruba.Business.ReadModel
{
    public class AlertExpiringContractResult
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }

        public string CustomerCode { get; set; }
    }
}