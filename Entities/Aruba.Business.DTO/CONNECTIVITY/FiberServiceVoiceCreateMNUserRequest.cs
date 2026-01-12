using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class FiberServiceVoiceCreateMNUserRequest
    {
        public int ServiceId { get; set; }
        public string OperatorName { get; set; }

        public SecureString DocumentNumber { get; set; }
        public DateTime DocumentIssueDate { get; set; }
        public DateTime DocumentExpiringDate { get; set; }
        public List<FiberServiceVoiceCreateMNUserAttachment> DocumentAttachments { get; set; }
    }

    public class FiberServiceVoiceCreateMNUserAttachment
    {
        public string FileName { get; set; }
        public SecureBinary Content { get; set; }
    }
}
