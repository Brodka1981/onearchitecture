using System.Collections.Generic;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Entities
{
    public sealed class ServiceTypeViewModel
    {
        public string Code { get; set; }
        public string Description { get; set; }

        public override bool Equals(object obj)
        {
            return obj is ServiceTypeViewModel &&
                   Code == ((ServiceTypeViewModel)obj).Code;
        }

        public override int GetHashCode()
        {
            return -434485196 + EqualityComparer<string>.Default.GetHashCode(Code);
        }
    }
}
