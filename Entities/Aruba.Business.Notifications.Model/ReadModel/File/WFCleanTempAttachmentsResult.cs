using System;
using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class WFCleanTempAttachmentsResult
    {
        public List<string> DeletedFiles { get; set; }
        public Dictionary<string, Exception> SkippedFiles { get; set; }

        public WFCleanTempAttachmentsResult()
        {
            DeletedFiles = new List<string>();
            SkippedFiles = new Dictionary<string, Exception>();
        }
    }
}
