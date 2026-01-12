using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Office365.MicrosoftGraph.Models
{
    public class PostAccessAssignmentAsyncResponseList
    {
        [JsonProperty("value")]
        public List<PostAccessAssignmentAsyncResponse> Value { get; set; }
        public class PostAccessAssignmentAsyncResponse
        {
            [JsonProperty("@odata.etag")]
            public string ETag { get; set; }

            public string Id { get; set; }
            public string Status { get; set; }
            public DateTime CreatedDateTime { get; set; }
            public DateTime LastModifiedDateTime { get; set; }

            public AccessContainer AccessContainer { get; set; }
            public AccessDetails AccessDetails { get; set; }
        }
        public class AccessContainer
        {
            [JsonProperty("accessContainerId")]
            public string Id { get; set; }

            [JsonProperty("accessContainerType")]
            public string Type { get; set; }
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
