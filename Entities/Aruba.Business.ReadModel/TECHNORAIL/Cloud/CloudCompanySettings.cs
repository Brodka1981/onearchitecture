namespace Aruba.Business.ReadModel
{
    /// <summary>
    /// It's a company setting like currency, min recharge value and other settings.
    /// </summary>
    public class CloudCompanySettings
    {
        public int CompanyID { get; set; }
        public string CurrencyEUR { get; set; }
        public int ResellerPricelistIDCurrencyEUR { get; set; }
        public decimal RechargeMinAmountEUR { get; set; }
        public decimal RechargeFirstMinAmountEUR { get; set; }
        public int CouponUserProfileTrialProfileID { get; set; }
        public string CompanyPrefixCode { get; set; }
        public string CreditThresholdEmailSenderName { get; set; }
        public string CreditThresholdSmsSenderName { get; set; }
        public decimal SmsCreditThresholdEUR { get; set; }
        public string CompanyCartUrl { get; set; }
        public string CompanyCustomerAreaUrl { get; set; }
        public string CompanyTechpanelUrl { get; set; }
        public decimal TellAFriendShareCouponAmountEUR { get; set; }
        public decimal TellAFriendRechargeCouponAmountEUR { get; set; }
        public int TellAFriendMinDaysFromLastShare { get; set; }
        public string CouponEmailSenderName { get; set; }
        public string CouponSmsSenderName { get; set; }
        public bool CheckVATNumber { get; set; }
        public string CustomerCareEmailAddress { get; set; }
        public string AuthenticationWsAdminUsername { get; set; }
        public string CompanyEmailSignature { get; set; }
        public string CompanyMainWebSite { get; set; }
        public decimal? TryAndBuyCouponDefaultAmount { get; set; }
        public string CompanyDefaultLanguage { get; set; }
    }
}
