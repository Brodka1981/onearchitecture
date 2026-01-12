using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProfileSchedulerResult
    {
        public List<ProfileInfo> ProcessedProfiles { get; set; }

        public ProfileSchedulerResult()
        {
            ProcessedProfiles = new List<ProfileInfo>();
        }

        public class ProfileInfo
        {
            public string ProfileName { get; set; }
            public int SmsMobytId { get; set; }

            public string Error { get; set; }
            public bool Success { get; set; }
        }

        public class ProfileStatusInfo : ProfileInfo
        {
            public bool Enabled { get; set; }
            public bool DeactivationPerformed { get; set; }
        }
    }
}