using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Requests
{
    internal class RestoreSnapshot
    {
        [JsonProperty(PropertyName = "id")]
        public string SnapshotID { get; set; }

        [JsonProperty(PropertyName = "options")]
        public RestoreSnapshotOptions Options { get; set; }

        public RestoreSnapshot()
        {
            Options = new RestoreSnapshotOptions();
        }

        public RestoreSnapshot(string snapshotID)
        {
            this.SnapshotID = snapshotID;
            Options = new RestoreSnapshotOptions();
        }

        public class RestoreSnapshotOptions
        {
            [JsonProperty(PropertyName = "recursive")]
            public bool Recursive { get; set; }

            [JsonProperty(PropertyName = "force")]
            public bool Force { get; set; }

            [JsonProperty(PropertyName = "recursive_clones")]
            public bool RecursiveClones { get; set; }

            [JsonProperty(PropertyName = "recursive_rollback")]
            public bool RecursiveRollback { get; set; }

            public RestoreSnapshotOptions()
            {
                Recursive = true;
                RecursiveClones = false;
                RecursiveRollback = false;
                Force = false;
            }
        }
    }
}
