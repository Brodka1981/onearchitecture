namespace Aruba.Business.ReadModel
{
    public class CompanyPaymentType
    {
        public int PaymentTypeID { get; set; }
        public string PaymentTypeCode { get; set; }
        public string PaymentTypeSubCode { get; set; }
        public string Description { get; set; }

        public string CompanyCode { get; set; }
       
        public bool RequiresRedirect { get; set; }
        public bool IsSynchronous { get; set; }
        public bool IsPublic { get; set; }
        public bool IsTokenizable { get; set; } //TODO: rename istokinized ??

        public string PaymentCoordinates { get; set; }
        
        public int? RelativeIndex { get; set; }
    }
}
