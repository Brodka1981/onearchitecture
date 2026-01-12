namespace Aruba.Business.DTO
{
    public class CommercialContractOrderPayment
    {
        public int OrderId { get; set; }
        public int? PaymentTypeId { get; set; }
        public bool IsAnticipated { get; set; }
        public decimal TotalPrice { get; set; }
    }
}