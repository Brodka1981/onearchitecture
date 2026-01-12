namespace Aruba.Business.ReadModel.Enums
{
    public enum FiberXboxGamePassVoucherProcessingStatus
    {
        ToGenerate = 1,
        Generating = 2,
        GenerationFailed = 3,
        Generated = 4,
        ToReverse = 5,
        Reversing = 6,
        ReversalFailed = 7,
        Reversed = 8,
        Completed = 9,
        Aborted = 10
    }
}