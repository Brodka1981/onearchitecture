using Aruba.Workflow.Connectivity.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.PacPal
{
    public static class PacPalOrderFactory
    {
        public static DTO.ArubaOrderItem CreatePacPalOrderItemDto(this FiberOrderFactory orderFactory, int orderId, int serviceId, ReadModel.FiberServiceTypeInfo fiberType)
            => orderFactory.CreateOrderItemDto(orderId, serviceId, fiberType.Code, price: 0, duration: 1, quantity: 1, isRenew: false);

        public static DTO.ArubaOrderItem CreatePacPalOrderItemDto(this FiberOrderFactory orderFactory, ReadModel.FiberService service)
            => orderFactory.CreateOrderItemDto(service.OrderID.Value, service.ServiceID, service.FiberServiceTypeCode, price: 0, duration: 1, quantity: 1, isRenew: false);
    }
}