
using System.ComponentModel;

namespace Aruba.Business.DTO.Enums
{
    public enum NV3NotificationType
    {
        [Description("SendVoucher")]
        SendVoucher,

        [Description("CreditLimitAlert")]
        CreditLimitAlert,

        [Description("CreditLimitExausted")]
        CloudCreditLimitExausted,

        [Description("UserActivation")]
        CloudUserActivation,

        [Description("SmsActivationCodes")]
        SmsActivationCodes,

        [Description("CreditLimitAlertAutorecharge")]
        CreditLimitAlertAutorecharge
    }
}