using System;

namespace Aruba.Business.ReadModel
{
    public class ExpiringContract
    {
        public int ContractID { get; set; }
        public string CustomerCode { get; set; }
        public string Description { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
    }
}