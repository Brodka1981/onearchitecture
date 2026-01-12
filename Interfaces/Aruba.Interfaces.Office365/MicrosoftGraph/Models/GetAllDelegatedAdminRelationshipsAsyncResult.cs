using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Office365.MicrosoftGraph.Models
{
    public class GetAllDelegatedAdminRelationshipsAsyncResult
    {
        [JsonProperty("@odata.context")]
        public string ODataContext { get; set; }

        [JsonProperty("value")]
        public List<DelegatedAdminRelationship> Value { get; set; }
    }

    public class DelegatedAdminRelationship
    {
        [JsonProperty("@odata.etag")]
        public string ODataETag { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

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

        [JsonProperty("autoExtendDuration")]
        public string AutoExtendDuration { get; set; }

        [JsonProperty("customer")]
        public Customer Customer { get; set; }

        [JsonProperty("accessDetails")]
        public AccessDetails AccessDetails { get; set; }
    }

    public class Customer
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
