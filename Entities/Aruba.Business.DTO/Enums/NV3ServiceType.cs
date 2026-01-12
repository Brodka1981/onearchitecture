using System.ComponentModel;

namespace Aruba.Business.DTO.Enums
{
    public enum NV3ServiceType
    {
        [Description("CLOUD")]
        Cloud,

        [Description("Account")]
        Account,

        [Description("SMS")]
        Sms,
    }

}