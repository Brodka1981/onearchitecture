using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class InfoObjectMetadata
    {
        public Metadata metadata { get; set; }
        public Status status { get; set; }
        public CustomMetadata customMetadata { get; set; }

    }
    public class Metadata
    {
        public string objectId { get; set; }
        public int totalParts { get; set; }
        public string completeFileName { get; set; }
        public string encryptionMode { get; set; }
        public string timeToLiveMode { get; set;}
        public DateTime timeToLiveModeUtc { get;}
        public AccessList accessList { get; set; }



    }
    public class Status
    {
        public string overallStatus { get; set; }
        public PartMap partMap { get; set; }
    }
    public class PartMap
    {
        public int partNumber { get; set; }
        public string status { get; set; }
        public long inputSize { get; set; }

    }
}
