using System.Globalization;

namespace Aruba.Interfaces.Office365.Models
{
    public class ProvisioningData
    {
        public int ServiceID { get; set; }
        /// <summary>
        /// String, since it might hold MultiOrder Id
        /// </summary>
        public string ArubaOrderId { get; set; }
        public string ArubaLoginId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string AddressLine1 { get; set; }
        public string City { get; set; }
        /// <summary>
        /// Might be useful: https://github.com/RobThree/NISOCountries
        /// </summary>
        public string Country2LetterIsoCode { get; set; }
        public CultureInfo CultureInfo { get; set; }
        public string PhoneNumber { get; set; }
        public string ZipCode { get; set; }
        public string PartnerCenterCustomerPrimaryDomainName { get; set; }
        public int Office365PurchasedLicenses { get; set; }
        public string Office365OfferId { get; set; }
        public string Office365OfferName { get; set; }
        public string PartnerCenterCustomerId { get; set; }
        public string Office365DomainName { get; set; }
        public string Office365DomainNameVerificationLabel { get; set; }
        public bool Office365DomainNameVerified { get; set; }
        public string CustomerAdminPartnerCenterCustomerUserId { get; set; }
        public string CustomerAdminUserName { get; set; }
        public string CustomerAdminUserPassword { get; set; }
        public string ArubaAdminPartnerCenterCustomerUserId { get; set; }
        public string ArubaAdminUserName { get; set; }
        public string ArubaAdminUserPassword { get; set; }
        public int ArubaDeliveryClassOfServiceId { get; set; }
        public string SubscriptionId { get; set; }
        public int DomainConfigurationTypeID { get; set; }

        public string Office365ProductTitle { get; set; }
        public string Office365CatalogItemId { get; set; }
        public string Office365OrderId { get; set; }
        public string Office365RefreshTokenGraph { get; set; }
        public int? Office365InternalCerberoTenantID { get; set; }
        public string CustomerFiscalCode { get; set; }
        public string CustomerVatNo { get; set; }
    }
}