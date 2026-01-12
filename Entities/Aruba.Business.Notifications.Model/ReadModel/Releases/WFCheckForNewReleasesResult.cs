using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public sealed class WFCheckForNewReleasesResult
    {
        public bool Success { get; set; }
        public List<string> Releases { get; set; }
    }
}
