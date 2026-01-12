namespace Aruba.Business.ReadModel.Enums
{
    public enum VDSOpenStackServerStatus
    {
        None = 0,
        Creating = 1,
        Stopped = 2,
        Running = 3,
        Archived = 4,
        Deleted = 5,

        CreatingJobRunning = 101,
        StoppingJobRunning = 102,
        StartingJobRunning = 103,
        ArchivingJobRunning = 104,
        DeletingJobRunning = 105,
    }
}
