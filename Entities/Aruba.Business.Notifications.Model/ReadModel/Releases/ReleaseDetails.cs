using System;
using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class ReleaseDetails : Release
    {
        public List<ReleaseNotification> Notifications { get; set; }
    }
}
