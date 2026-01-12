namespace Aruba.Business.ReadModel.Enums
{
    public enum VDSOpenStackJobStatus
    {
        NotFound = 0,
        Waiting = 1,
        Running = 2,
        Pause = 3,
        Error = 4,
        Completed = 5,
        ReadyForCommit = 6,
    }
}
