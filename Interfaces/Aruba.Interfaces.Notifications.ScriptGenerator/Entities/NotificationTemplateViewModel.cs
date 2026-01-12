using System.Collections.Generic;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Entities
{
    public sealed class NotificationTemplateViewModel
    {
        public MasterTemplateViewModel MasterTemplate { get; set; }
        public int LanguageID { get; set; }
        public int ChannelID { get; set; }
        public int FormatID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Note { get; set; }
        public string MasterTemplateName => MasterTemplate?.Name;
        public IEnumerable<AttachmentViewModel> Attachments { get; set; }
        public IEnumerable<ParameterViewModel> UsedParameters { get; set; }
        public IEnumerable<ResourceViewModel> UsedResources { get; set; }
        public IEnumerable<SnippetViewModel> UsedSnippets { get; set; }
    }
}
