using System;

namespace Aruba.Business.DTO
{
    public class SetFlexibleContractRequest
    {
        public const string ChangeType_Created = "created";
        public const string ChangeType_Updated = "updated";
        public const string ChangeType_Disabled = "disabled";
        public const string ChangeType_TakeOver = "take-over";
        public const string ChangeType_DurationExtension = "duration-extension";

        public Ref @ref { get; set; }
        public string xCorrelationId { get; set; }
        public string contractVersion { get; set; }
        public string changeType { get; set; }
        public BusinessPartner businessPartner { get; set; }
        public string contractCode { get; set; }
        public DateTime? placedOn { get; set; }
        public DateTime? startsOn  { get; set; }
        public DateTime? expiresOn { get; set; }
        public Pricing pricing { get; set; }
        public TechContacts techContacts { get; set; }
        public int? monthsContractDuration { get; set; }
        public string priceListType { get; set; }
        public bool hideContractInCustomerArea { get; set; }

        #region Inner classes

        public class Ref
        {
            /// <summary>
            /// FlexibleContractID
            /// </summary>
            public string id { get; set; }
        }

        public class TechContacts
        {
            public string email { get; set; }
            public string phoneNo { get; set; }
        }

        public class Pricing
        {
            public decimal commitment { get; set; }
            public Rates rates { get; set; }
            public string paymentTerms { get; set; }
        }

        public class Rates
        {
            public string period { get; set; }

            public int ParsePeriod()
            {
                // Formato: PxxM dove xx è numero di mesi
                if (string.IsNullOrEmpty(period))
                    return 0;

                var numberString = period.Trim('P', 'M');
                return int.Parse(numberString);
            }
        }

        public class BusinessPartner
        {
            public RefBusinessPartner @ref { get; set; } 
        }

        public class RefBusinessPartner
        {
            public CommercialContract commercialContract { get; set; }
        }

        public class CommercialContract
        {
            public string login { get; set; }
            public string id { get; set; }
            public string aru { get; set; }
        }

        public bool IsInsert()
        {
            return changeType == ChangeType_Created;
        }

        public bool IsUpdate()
        {
            return changeType == ChangeType_Updated;
        }
        #endregion
    }
}
