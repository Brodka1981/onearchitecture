namespace Aruba.Business.DTO
{
    public class CreateOffice365Service
    {
        public string CompanyCode { get; set; }
        public int CustomerID { get; set; }
        public int? ArticleID { get; set; }
        public int Office365ServiceStatusID { get; set; }
        public string EmailAddress { get; set; }
        public int OrderID { get; set; }
        public int UserID { get; set; }

        public string Username { get; set; }
        public string UserNameMicrosoft { get; set; }
        public string PrimaryDomainName { get; set; }
        public string PartnerCenterCustomerId { get; set; }
        public string CustomerAdminUserName { get; set; }

        public int? Quantity { get; set; }
        public int? Duration { get; set; }

        public int? DomainConfigurationTypeID { get; set; }
        public int? CorrelationServiceID { get; set; }
    }
}
