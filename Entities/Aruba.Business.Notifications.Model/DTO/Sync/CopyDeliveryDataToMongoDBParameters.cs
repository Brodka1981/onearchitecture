namespace Aruba.Business.Notifications.Model.DTO
{
    public class CopyDeliveryDataToMongoDBParameters
    {
        public int NumberOfNotificationEventsToTakePerCycle { get; set; }
        public int TotalNotificationEventsInSnapshot { get; set; }
        public int TotalDeliveryDataInSnapshot { get; set; }
    }
}
