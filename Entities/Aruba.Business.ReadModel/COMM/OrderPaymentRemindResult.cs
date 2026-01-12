using System;

namespace Aruba.Business.ReadModel
{
    public class OrderPaymentRemindResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public string CustomerCode { get; set; }
    }
}