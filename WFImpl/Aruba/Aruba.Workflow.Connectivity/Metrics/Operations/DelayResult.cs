namespace Aruba.Workflow.Connectivity.Metrics.Operations
{
    public class DelayResult
    {
        public int? TotalWorkingDays { get; }
        public int? DelayDays { get; }

        public static DelayResult Empty => new DelayResult();

        public DelayResult(int totalWorkingDays, int delayDays)
        {
            TotalWorkingDays = totalWorkingDays;
            DelayDays = delayDays >= 0 ? delayDays : 0;
        }

        private DelayResult()
        {
            TotalWorkingDays = null;
            DelayDays = null;
        }

        public bool IsEmpty => !TotalWorkingDays.HasValue && !DelayDays.HasValue;

        public bool? IsWithinSla => DelayDays.HasValue ? DelayDays == 0 : (bool?)null;
    }
}
