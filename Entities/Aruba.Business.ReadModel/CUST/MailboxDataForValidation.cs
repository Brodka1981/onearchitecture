namespace Aruba.Business.ReadModel
{
    public class MailboxDataForValidation
    {
        public int? ArticleID { get; set; }
        public int? PaymentID { get; set; }
        public int? PaymentIDFromItems { get; set; }
        public bool? RenewOrder { get; set; }
        public bool? HasLinkedServices { get; set; }
        public bool? EmailExists { get; set; }
        public bool? IsFreeInternatValidOrder { get; set; }
    }
}
