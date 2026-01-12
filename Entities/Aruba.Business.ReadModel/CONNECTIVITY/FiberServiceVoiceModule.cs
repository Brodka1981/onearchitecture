using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceVoiceModule
    {
        public int ModuleId { get; set; }
        public int FileId { get; set; }
        public CustomerDocumentFileType FileType { get; set; }
        public CustomerDocumentFileStatus FileStatus { get; set; }
        public string RejectionReason { get; set; }
        public string MessageNetDocumentId { get; set; }
        public bool IsReplaced { get; set; }
        public string SourceFileName { get; set; }
        public DateTime? CreatedOnUtc { get; set; }
    }
}
