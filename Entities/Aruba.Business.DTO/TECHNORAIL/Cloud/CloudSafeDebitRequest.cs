using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class CloudSafeDebitRequest
    {        
        public int UserID { get; set; }
        public decimal Amount { get; set; }
        public int IsRefund { get; set; }
        public string Notes { get; set; }
    }
}
