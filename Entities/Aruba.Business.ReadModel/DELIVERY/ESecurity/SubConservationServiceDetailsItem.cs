using System;

namespace Aruba.Business.ReadModel
{
    public class SubConservationServiceDetailsItem
    {
        public int ServiceID { get; set; }
        public int ServiceStatusID { get; set; }
        public int CompanyID { get; set; }
        /// <summary>
        /// ID Anagrafica
        /// </summary>
        public int CustomerID { get; set; }
        public string PrimaryDomainName { get; set; }
        public int NumberOfSeats { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<DateTime> ProvisionedOnUtc { get; set; }
        public string ProvisionedBy { get; set; }
        public int Duration { get; set; }
        public int? LoginID { get; set; }
        public string StatusName { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public DateTime? SuspendedOnUtc { get; set; }
        public DateTime? DeactivatedOnUtc { get; set; }
        public int? ClassOfServiceId { get; set; }
        public string ClassOfServiceName { get; set; }
	    public int? TechnorailArticleId { get; set; }
        public string ProductCode { get; set; }
        public string UserNameMicrosoft { get; set; }
        public int? OrderID { get; set; }
        public int FirstOrderDuration { get; set; }
        public int DaysToExpire { get; set; }
        
        public string Note { get; set; }
    }
}