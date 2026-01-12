using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class StorageObjectResponse
    {
        public string objectId { get; set; }
        public string contextCode { get; set; }
        public int totalParts { get; set; }
        public int partNumber { get; set; }
        public string completeFileName { get; set; }
        public string encryptionMode { get; set; }
        public string timeToLiveMode { get; set; }
        public DateTime timeToLiveUntilUtc { get; set; }
        public AccessList[] accessList { get; set; }
        public List<PartsOfFile> parts { get; set; }
    }

}
