using System.Collections.Generic;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Entities
{
    public sealed class ParameterViewModel
    {
        public string Name { get; set; }
        public int TypeID { get; set; }
        public bool IsMandatory { get; set; }
        public bool ToObfuscate { get; set; }
        public string Note { get; set; }

        public override bool Equals(object obj)
        {
            return obj is ParameterViewModel &&
                   Name == ((ParameterViewModel)obj).Name;
        }

        public override int GetHashCode()
        {
            return 539060726 + EqualityComparer<string>.Default.GetHashCode(Name);
        }
    }
}
