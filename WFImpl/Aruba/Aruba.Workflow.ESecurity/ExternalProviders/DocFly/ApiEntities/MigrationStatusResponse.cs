using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly.ApiEntities
{
    class MigrationStatusResponse
    {
        public DataMigrationStatus data { get; set; }
        public int errorType { get; set; }
        public string error { get; set; }
        public string status { get; set; }
        public string message { get; set; }
    }

    class DataMigrationStatus
    {
        public long? timestamp { get; set; }
        public string result { get; set; }
    }
}
