using Aruba.Business.ReadModel.TECHNORAIL.Services;

namespace Aruba.Workflow.Services.Payment
{
    public class SetQueueCbaAutoPayResult
    {
        public BaseServiceRenewItem RenewItem { get; set; }

        public ServiceRenewItemError Error { get; set; }

    }
}
