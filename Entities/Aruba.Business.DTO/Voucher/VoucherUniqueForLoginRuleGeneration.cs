using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.Voucher
{
    public class VoucherUniqueForLoginRuleGeneration : VoucherGenerationBase
    {
        public List<VoucherUniqueForLoginRule> LoginRules { get; set; }

        public VoucherNotification Notification { get; set; }
    }

    public class VoucherUniqueForLoginRule : VoucherLoginRule
    {
        public string ExternalCode { get; set; }
    }
}

