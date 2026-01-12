namespace Aruba.Business.ReadModel
{
    public class FiberServiceActivationInProgressReminderToProcess
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public string WorkOrderCodeOLO { get; set; }
    }
}