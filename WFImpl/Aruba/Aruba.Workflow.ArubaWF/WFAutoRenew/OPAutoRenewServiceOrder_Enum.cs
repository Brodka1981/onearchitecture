
namespace Aruba.Workflow.ArubaWF.WFAutoRenew
{
    public partial class OPAutoRenewServiceOrder
    {
        public enum TicketStatus
        {
            AutoRenewFailed = 0,
            AutoRenewSuccess = 1,
            AutoRenewSkipped = 2,
            WaitingPaymentFromCBA = 4,
            WaitingNextAutoRenewAttempt = 8,
            AutoRenewOrderFailed = 16,
            ServiceTransfered = 32,
        }
    }
}
