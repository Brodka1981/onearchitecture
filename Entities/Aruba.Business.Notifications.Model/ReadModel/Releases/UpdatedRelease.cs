using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public sealed class UpdatedRelease
    {
        public string ReleaseName { get; set; }
        public string CreatedBy { get; set; }

        public override bool Equals(object obj)
        {
            return obj is UpdatedRelease &&
                   ReleaseName == ((UpdatedRelease)obj).ReleaseName;
        }

        public override int GetHashCode()
        {
            return -1704943835 + EqualityComparer<string>.Default.GetHashCode(ReleaseName);
        }
    }
}
