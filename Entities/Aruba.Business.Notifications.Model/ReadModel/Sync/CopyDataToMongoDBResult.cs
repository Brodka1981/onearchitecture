namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class CopyDataToMongoDBResult
    {
        public int TotalNotificationEventsCopiedToMongoDB { get; set; }
        public int TotalDeliveryDataCopiedToMongoDB { get; set; }
    }
}
