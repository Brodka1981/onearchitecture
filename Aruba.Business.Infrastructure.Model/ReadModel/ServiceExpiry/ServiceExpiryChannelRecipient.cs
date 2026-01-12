namespace Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry
{
    public class ServiceExpiryChannelRecipient
    {
        public string ChannelType { get; set; }
        public string ProductCode { get; set; }
        public RecipientCode RecipientCode { get; set; }
        public int Index { get; set; }
    }

    public enum RecipientCode
    {
        AccountCell = 1,
        AccountPhone,
        OwnerCell,
        OwnerPhone,
        InvoicingCell,
        InvoicingPhone,
        AccountEmail,
        OwnerEmail,
        InvoicingEmail
    }
}
