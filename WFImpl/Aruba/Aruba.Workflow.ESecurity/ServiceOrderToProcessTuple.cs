using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ESecurity
{
    public sealed class ServiceOrderToProcessTuple
    {
        readonly DELIVERY_ModelInterface _deliveryModelInterface;

        public ServiceOrderToProcess ServiceOrder { get; private set; }
        public DeliveryServiceOrder Order { get; private set; }
        public bool Success { get; private set; }
        public string ErrorMessage { get; private set; }

        public ServiceOrderToProcessTuple(ServiceOrderToProcess serviceOrder, 
            DeliveryServiceOrder order,
            DELIVERY_ModelInterface deliveryModelInterface,
            bool success,
            string errorMessage)
        {
            ServiceOrder = serviceOrder;
            Order = order;
            _deliveryModelInterface = deliveryModelInterface;
            Success = success;
            ErrorMessage = errorMessage;
        }

        public void MarkServiceOrderAsProcessed()
        {
            _deliveryModelInterface.MarkServiceOrderAsProcessed(ServiceOrder.ServiceId, ServiceOrder.OrderId);
        }

        public void ResetServiceOrder(string errorMessage = null)
        {
            _deliveryModelInterface.ResetServiceOrderToProcess(ServiceOrder.ServiceId, ServiceOrder.OrderId, errorMessage);
        }
    }
}
