namespace Aruba.Business.ReadModel
{
    public class FiberServicePendingDismission
    {
        public int ServiceId { get; set; }
        public string OFResourceId { get; set; }
        public bool IsAutoSuspensionRequested { get; set; }
        public bool IsAutoDeactivationRequested { get; set; }
        public bool IsDeactivationPending { get; set; }
    }
}