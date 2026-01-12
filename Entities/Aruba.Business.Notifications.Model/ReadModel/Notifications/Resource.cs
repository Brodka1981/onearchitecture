using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class Resource
    {
        public int ResourceID { get; set; }
        public string ResourceName { get; set; }
        public string ResourceUrl { get; set; }
        public List<ActiveRelease> ActiveReleases { get; set; }
    }
}
