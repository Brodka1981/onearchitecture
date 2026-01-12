using System;
using System.ComponentModel;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    public enum DocFly3UserType
    {
        NONE = 0,
        [Description("Persona fisica")]
        PRIVATE_PERSON = 1,
        [Description("Pubblica amministrazione")]
        PA = 2,
        [Description("Libero professionista")]
        FREELANCE = 3,
        [Description("Azienda")]
        COMPANY = 4,
        [Description("Ditta individuale")]
        INDIVIDUAL_COMPANY = 5,
        [Description("No profit")]
        NO_PROFIT = 6,
        [Description("Altro")]
        OTHER = 7
    }

    public enum UserStatus
    {
        [Description("Non attivo")]
        INACTIVE = 0,
        [Description("Attivo")]
        ACTIVE = 1,
        [Description("Sospeso")]
        SUSPENDED = 2,
        [Description("Bloccato")]
        LOCKED = 3,  
        [Description("Bloccato e sospeso")]
        LOCKED_SUSPENDED = 4, 
        [Description("Inutilizzato")]
        UNUSED = 5, 
    }


    public class Owner
    {
        public DocFly3UserType? type { get; set; }
        public string userId { get; set; }
        public string userStatus { get; set; }
        public string username { get; set; }
        public string name { get; set; }
        public string surname { get; set; }
        public string email { get; set; }
        public string pec { get; set; }
        public string phone { get; set; }
        public string migrationOrigin { get; set; }
        public string businessTaxCode { get; set; }
        public string businessName { get; set; }
        public string taxCode { get; set; }
        public string vatNumber { get; set; }
        public string cap { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string district { get; set; }
        public string country { get; set; }
        public bool? strongAuthRequested { get; set; }
        public string[] strongAuthAvailable { get; set; }
    }

    public class User
    {
        public string userId { get; set; }
        public string username { get; set; }
    }

    public class ArchiveRequest
    {
        public string id { get; set; }
        public string name { get; set; }
        public string taxCode { get; set; }
        public string vatNumber { get; set; }
        public string type { get; set; }
        public string cap { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string district { get; set; }
        public string country { get; set; }
        public Responsible archiveResp { get; set; }
    }


    public class ArchiveResponse
    {
        public string archiveId { get; set; }
        public string archiveType { get; set; }
        public string businessName { get; set; }
        public DateTime? createdDate { get; set; }
        public int? usedDocClassNumber { get; set; }
        public DateTime? lastRecalcDate { get; set; }
        public int? quota { get; set; }
        public string status { get; set; }
        public string taxCode { get; set; }
        public long? usedQuota { get; set; }
        public string vatNumber { get; set; }
        public string username { get; set; }
        public string userId { get; set; }
    }

    public class Responsible
    {
        public string id { get; set; }
        public string name { get; set; }
        public string surname { get; set; }
        public string email { get; set; }
        public string pec { get; set; }
        public string taxCode { get; set; }
    }

    public class Reseller
    {
        public string code { get; set; }
        public string name { get; set; }
        public string peo { get; set; }
        public string pec { get; set; }
        public string channel { get; set; }
    }

    public class ServiceRequest
    {
        public DateTime? expiryDate { get; set; }
        public int? quota { get; set; }
        public int? users { get; set; }
        public int? totalArchiveNumber { get; set; }
        public int? autoUpgradeQuota { get; set; }
        public Reseller reseller { get; set; }
        public int? managedContracts { get; set; }
        public int? docclasses { get; set; }
    }

    public class ServiceResponse
    {
        public string id { get; set; }
        public DateTime? expiryDate { get; set; }
        public int? quota { get; set; }
        public long? usedQuota { get; set; }
        public int? users { get; set; }
        public int? usedUsers { get; set; }
        public int? totalArchiveNumber { get; set; }
        public int? usedArchives { get; set; }
        public int? docclasses { get; set; }
    }

    public class PlusOffer
    {
        public string name { get; set; }
        public int? uploadNumber { get; set; }
        public int? exhibitionNumber { get; set; }
        public int? avaiableUploadNumber { get; set; }
        public int? avaiableExhibitionNumber { get; set; }
    }
}
