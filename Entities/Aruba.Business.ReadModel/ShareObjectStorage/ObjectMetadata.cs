using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ObjectMetadata
    {
        public int totalParts { get; set; }
        public int partNumber { get; set; }
        public string completeFileName { get; set; }
        public string checksumSha256 { get; set; }
        public string encryptionMode { get; set; }
        public string customEncryptionKey { get; set; }
        public string contextCode { get; set; }
        public string timeToLiveMode { get; set; }
        public DateTime? timeToLiveUntilUtc { get; set; }
        public IList<AccessList> accessList { get; set; }
    }
}
