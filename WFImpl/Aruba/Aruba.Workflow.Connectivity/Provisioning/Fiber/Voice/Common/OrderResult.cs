namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common
{
    public class OrderResult
    {
        public int OrderId { get; }
        public int OrderItemId { get; }

        public OrderResult(int orderId, int orderItemId)
        {
            OrderId = orderId;
            OrderItemId = orderItemId;
        }
    }
}
