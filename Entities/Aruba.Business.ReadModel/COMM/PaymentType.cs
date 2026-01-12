namespace Aruba.Business.ReadModel
{
    public class PaymentType
    {
        public int PaymentTypeID { get; set; }
        public string PaymentTypeCode { get; set; }
        public string Description { get; set; }
        public bool RequiresRedirect { get; set; }
        public bool IsSynchronous { get; set; }
    }
 
}
