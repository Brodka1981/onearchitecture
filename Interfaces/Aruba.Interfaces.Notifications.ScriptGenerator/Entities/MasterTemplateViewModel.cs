using System.Collections.Generic;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Entities
{
    public sealed class MasterTemplateViewModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Content { get; set; }
        public string Note { get; set; }
        public IEnumerable<ResourceViewModel> Resources { get; set; }
        public IEnumerable<SnippetViewModel> Snippets { get; set; }

        public override bool Equals(object obj)
        {
            return obj is MasterTemplateViewModel && 
                Name == ((MasterTemplateViewModel)obj).Name;
        }

        public override int GetHashCode()
        {
            return 539060726 + EqualityComparer<string>.Default.GetHashCode(Name);
        }
    }
}
