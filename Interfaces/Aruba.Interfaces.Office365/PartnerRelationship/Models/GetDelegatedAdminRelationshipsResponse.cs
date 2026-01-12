using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Office365.PartnerRelationship.Models
{
    public class GetDelegatedAdminRelationshipsResponse
    {
        [JsonProperty("@odata.count")]
        public long? Count { get; set; }

        [JsonProperty("value")]
        public List<Relationship> Value { get; set; } 

        public class Relationship
        {
            [JsonProperty("@odata.etag")]
            public string OdataEtag { get; set; }

            [JsonProperty("id")]
            public string Id { get; set; }

            [JsonProperty("versionStamp")]
            public string VersionStamp { get; set; }

            [JsonProperty("customerDelegatedAdminRelationshipId")]
            public string CustomerDelegatedAdminRelationshipId { get; set; }

            [JsonProperty("displayName")]
            public string DisplayName { get; set; }

            [JsonProperty("duration")]
            public string Duration { get; set; }

            [JsonProperty("status")]
            public string Status { get; set; }

            [JsonProperty("createdDateTime")]
            public DateTime? CreatedDateTime { get; set; }

            [JsonProperty("activatedDateTime")]
            public DateTime? ActivatedDateTime { get; set; }

            [JsonProperty("lastModifiedDateTime")]
            public DateTime? LastModifiedDateTime { get; set; }

            [JsonProperty("endDateTime")]
            public DateTime? EndDateTime { get; set; }

            [JsonProperty("createdBy")]
            public string CreatedBy { get; set; }

            [JsonProperty("isPartnerConsentPending")]
            public bool? IsPartnerConsentPending { get; set; }

            [JsonProperty("indirectProviderTenantId")]
            public string IndirectProviderTenantId { get; set; }

            [JsonProperty("autoExtendDuration")]
            public string AutoExtendDuration { get; set; }

            [JsonProperty("partner")]
            public PartnerInfo Partner { get; set; }

            [JsonProperty("customer")]
            public CustomerInfo Customer { get; set; }

            [JsonProperty("accessDetails")]
            public AccessDetails AccessDetails { get; set; }
        }

        public class PartnerInfo
        {
            [JsonProperty("tenantId")]
            public string TenantId { get; set; }
        }

        public class CustomerInfo
        {
            [JsonProperty("tenantId")]
            public string TenantId { get; set; }

            [JsonProperty("displayName")]
            public string DisplayName { get; set; }
        }

        public class AccessDetails
        {
            [JsonProperty("unifiedRoles")]
            public List<UnifiedRole> UnifiedRoles { get; set; }
        }

        public class UnifiedRole
        {
            [JsonProperty("roleDefinitionId")]
            public string RoleDefinitionId { get; set; }
        }
    }
}
