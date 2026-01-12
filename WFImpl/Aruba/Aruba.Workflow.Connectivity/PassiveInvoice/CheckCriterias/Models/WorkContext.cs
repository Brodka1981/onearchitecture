using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Models
{
    public class WorkContext
    {
        public DELIVERY_ModelInterface DeliveryModelInterface { get; }
        public DELIVERY_ReadModelInterface DeliveryReadModelInterface { get; }

        public WorkContext(DELIVERY_ModelInterface deliveryModelInterface, DELIVERY_ReadModelInterface deliveryReadModelInterface)
        {
            DeliveryModelInterface = deliveryModelInterface;
            DeliveryReadModelInterface = deliveryReadModelInterface;
        }

        public WorkContext(UserContext userContext)
        {
            DeliveryModelInterface = new DELIVERY_ModelInterface(userContext);
            DeliveryReadModelInterface = new DELIVERY_ReadModelInterface(userContext);
        }
    }
}
