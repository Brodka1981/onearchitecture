namespace Aruba.Business.Infrastructure.Model.DTO.Notification
{
    public class TakeDeliveryDataSnapshotParameters
    {
        public int TimeOutForFailedDataInMinutes { get; set; }

        public int ItemsPerPage { get; set; }
    }
}
