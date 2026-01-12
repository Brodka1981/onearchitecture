using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ExternalServices
{
    public enum RiskAssessmentOrderType
    {
        AUTO = 0, ONLINE = 1, OFFLINE = 2
    }

    public enum RiskAssessmentProductType
    {
        Hosting = 1,
        Pec = 2,
        Cloud = 3,
        ServerDedicati = 4,
        AltriProdotti = 5
    }

    public enum RiskAssessmentChannelType
    {
        DIRECT = 0, SALE = 1, RESELLER = 2
    }

    public enum RiskAssessmentServiceType
    {
        Renew = 0, FirstOrder = 1,
    }

    public class RiskAssessmentRequest
    {
        /// <summary>
        /// Company id (tenant identifier)
        /// </summary>
        public int CompanyId { get; set; }
        /// <summary>
        /// Customer client ip address
        /// </summary>
        public string IPAddress { get; set; }
        /// <summary>
        /// Website origin
        /// </summary>
        public string Website { get; set; }
        /// <summary>
        /// Current order
        /// </summary>
        public RiskAssessmentOrder Order { get; set; }
    }

    public class RiskAssessmentOrder
    {
        /// <summary>
        /// Order identifier 
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// Order type: 
        /// AUTO = 0, ONLINE = 1, OFFLINE = 2
        /// </summary>
        public int OrderType { get; set; }

        /// <summary>
        /// Service type: Renew = 0, FirstOrder = 1,
        /// </summary>
        public int ServiceType { get; set; }
        /// <summary>
        /// Product type: 
        /// Hosting = 1,		
        /// Pec = 2,		
        /// Cloud = 3,		
        /// Server Dedicati = 4,
        /// Altri prodotti = 5
        /// </summary>
        public int ProductTypeId { get; set; }
        /// <summary>
        /// Current customer
        /// </summary>
        public RiskAssessmentCustomer Customer { get; set; }
        /// <summary>
        /// Amount of the order
        /// </summary>
        public AmountOfMoney AmountOfMoney { get; set; }
        /// <summary>
        /// Voucher used in current order
        /// </summary>
        public RiskAssessmentVoucherDetails VoucherDetails { get; set; }
        /// <summary>
        /// Cloud additional fields
        /// </summary>
        public RiskAssessmentCloudDetails CloudDetails { get; set; }
        /// <summary>
        /// AllProd additional fields
        /// </summary>
        public RiskAssessmentAllProdDetails AllProdDetails { get; set; }
        /// <summary>
        /// Order creation datetime
        /// </summary>
        public DateTime? CreationDate { get; set; }

        /// <summary>
        /// Dedicated Server additional fields
        /// </summary>
        public RiskAssessmentDedicatedServerDetails DedicatedServerDetails { get; set; }
    }



    public class RiskAssessmentVoucherDetails
    {
        /// <summary>
        /// Amount of the order
        /// </summary>
        public AmountOfMoney AmountOfMoney { get; set; }
    }

    public class AmountOfMoney
    {
        /// <summary>
        /// Non negative amount with 2 decimal places
        /// </summary>
        public decimal Amount { get; set; }
    }

    public class RiskAssessmentCustomer
    {
        /// <summary>
        /// Customer id for current tenant
        /// </summary>
        public string MerchantCustomerId { get; set; }
        /// <summary>
        /// Customer login
        /// </summary>
        public string Login { get; set; }
        /// <summary>
        /// Customer personal informations
        /// </summary>
        public RiskAssessmentPersonalInformation PersonalInformation { get; set; }
        /// <summary>
        /// Customer contact details
        /// </summary>
        public RiskAssessmentContactDetails ContactDetails { get; set; }
        /// <summary>
        /// Customer personal or shipping address
        /// </summary>
        public RiskAssessmentAddress ShippingAddress { get; set; }
        /// <summary>
        /// Customer billing or invoice address
        /// </summary>
        public RiskAssessmentAddress BillingAddress { get; set; }
        /// <summary>
        /// Customer creation datetime
        /// </summary>
        public DateTime CreationDate { get; set; }
    }

    public class RiskAssessmentDedicatedServerDetails
    {
        public List<RiskAssessmentDedicatedServerDetailsAccount> Accounts { get; set; }
        /// <summary>
        /// Canale di vendita: DIRECT = 0, SALE = 1, RESELLER = 2
        /// </summary>
        public int ChannelType { get; set; }
    }

    public class RiskAssessmentCloudDetails
    {
        /// <summary>
        /// Order type: DIRECT = 0, SALE = 1, RESELLER = 2
        /// </summary>
        public int ChannelType { get; set; } // Tipo di cliente Cloud; potrebbe essere rivenditore, commerciale, ecc.  
        public RiskAssessmentCloudDetailsAccount Account { get; set; }
    }

    public class RiskAssessmentAllProdDetails
    {
        public RiskAssessmentAllProdDetailsAccount Account { get; set; }
    }

    public class RiskAssessmentAllProdDetailsAccount
    {
        public DateTime? CreationDate { get; set; }
        public string Name { get; set; }
    }

    public class RiskAssessmentDedicatedServerDetailsAccount
    {
        public DateTime? CreationDate { get; set; }
        public string Name { get; set; }
    }

    public class RiskAssessmentCloudDetailsAccount
    {
        public DateTime? CreationDate { get; set; }
        public string NotificationEmail { get; set; }
        public string CloudMobileNumber { get; set; }
    }

    public class RiskAssessmentAddress
    {
        //public string AdditionalInfo { get; set; }
        //public string City { get; set; }
        /// <summary>
        /// ISO 3166-1 alpha-2 Country Code
        /// </summary>
        public string CountryCode { get; set; }
        //public string HouseNumber { get; set; }
        //public string State { get; set; }
        //public string StateCode { get; set; }
        //public string Street { get; set; }
        //public string Zip { get; set; }
    }

    public class RiskAssessmentContactDetails
    {
        public string EmailAddress { get; set; }
        public string InvoiceEmailAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string MobilePhoneNumber { get; set; }
    }

    public class RiskAssessmentPersonalInformation
    {
        // public string DateOfBirth { get; set; }
        // public string Gender { get; set; }
        public RiskAssessmentPersonalName Name { get; set; }
    }

    public class RiskAssessmentPersonalName
    {
        public string FirstName { get; set; }
        public string Surname { get; set; }
        // public string SurnamePrefix { get; set; }
        // public string Title { get; set; }
    }
}
