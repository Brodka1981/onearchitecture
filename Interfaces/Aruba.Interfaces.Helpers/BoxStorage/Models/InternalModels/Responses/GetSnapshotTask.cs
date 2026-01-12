using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Responses
{
    internal class GetSnapshotTask
    {
        public int id { get; set; }
        public string dataset { get; set; }
        public bool recursive { get; set; }
        public int lifetime_value { get; set; }
        public string lifetime_unit { get; set; }
        public bool enabled { get; set; }
        public List<object> exclude { get; set; }
        public string naming_schema { get; set; }
        public bool allow_empty { get; set; }
        public SnapshotSchedule schedule { get; set; }
        public bool vmware_sync { get; set; }
        public State state { get; set; }

        public class State
        {
            public string state { get; set; }
            public TaskDatetime datetime { get; set; }
        }

        public class TaskDatetime
        {
            [JsonProperty("$date")]
            public long date { get; set; }
        }
    }
}
