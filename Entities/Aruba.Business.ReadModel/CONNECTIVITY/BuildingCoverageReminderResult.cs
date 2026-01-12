using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class BuildingCoverageReminderResult
    {
        public BuildingCoverageReminderResultNotificationDetail NotificationDetails { get; set; }
        public BuildingCoverageReminderResultAnonymizedDetail AnonymizedDetails { get; set; }
    }

    public class BuildingCoverageReminderResultNotificationDetail
    {
        public int ToProcess { get; set; }
        public int NoCoverage { get; set; }
        public int IncompleteContactData { get; set; }
        public int Sent { get; set; }
        public int Failed { get; set; }
    }

    public class BuildingCoverageReminderResultAnonymizedDetail
    {
        public int ToProcess { get; set; }
        public int Waiting { get; set; }
        public int Anonymized { get; set; }
        public int Failed { get; set; }
    }
}