using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceVoiceSummaryResponse
    {
        public bool Enabled { get; set; }
        public bool InternationalCallsFeatureEnabled { get; set; }
        public FiberServiceVoiceSummary VoiceService { get; set; }

        public bool IsCustomerBusiness { get; set; }
    }

    public class FiberServiceVoiceSummary
    {
        public int VoiceId { get; set; }
        public ServiceStatuses Status { get; set; }
        public string PhoneNumber { get; set; }
        public string MigrationCodeRecipient { get; set; }
        public string MigrationCodeDonating { get; set; }
        public string Uri { get; set; }
        public SecureString Password { get; set; }
        public double PhoneCredit { get; set; }
        public string ClientId { get; set; }
        public bool IsNumberPortability { get; set; }
        public bool IsFiberServiceMigration { get; set; }

        public string RealmUrl { get; set; }
        public IList<string> SipProxyUrls { get; set; }
        public TypologyRequestedFrom RequestedFrom { get; set; }
        public int ProfileId { get; set; }

        public FiberServiceVoiceProvisioningStatus? ProvisioningStatus  { get; set; }
        public List<FiberServiceVoiceModuleSummary> Modules { get; set; }
        public FiberServiceVoiceNumberPortabilitySummary NumberPortability { get; set; }
        public int? ServiceCustomerDocumentId { get; set; }

        public ServiceStatuses? MultiChannelStatus { get; set; }
    }

    public class FiberServiceVoiceModuleSummary : CustomerDocumentFile
    {
        public int ModuleId { get; set; }
        public bool IsReplaced { get; set; }
        public string MessageNetDocumentId { get; set; }
        public string RejectionReasonMessage { get; set; }
    }

    public class FiberServiceVoiceNumberPortabilitySummary
    {
        public string Id { get; set; }
        public string Status { get; set; }
        public string Reason { get; set; }
    }
}
