using System.Collections.Generic;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Entities
{
    public sealed class SnippetViewModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Content { get; set; }
        public string Note { get; set; }
        public int Parameters { get; set; }

        public override bool Equals(object obj)
        {
            return obj is SnippetViewModel &&
                   Name == ((SnippetViewModel)obj).Name;
        }

        public override int GetHashCode()
        {
            return 539060726 + EqualityComparer<string>.Default.GetHashCode(Name);
        }
    }
}
