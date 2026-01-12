using System.Collections.Generic;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Entities
{
    public sealed class ResourceViewModel
    {
        public string Name { get; set; }
        public string Url { get; set; }

        public override bool Equals(object obj)
        {
            return obj is ResourceViewModel &&
                   Name == ((ResourceViewModel)obj).Name;
        }

        public override int GetHashCode()
        {
            return 539060726 + EqualityComparer<string>.Default.GetHashCode(Name);
        }
    }
}
