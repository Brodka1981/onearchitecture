using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class ModifiedOrderStatus
    {
        public string OrderCode { get; set; }
        public OrderStatus OrderStatusID { get; set; }        
    }
}