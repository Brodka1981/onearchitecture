namespace Aruba.Business.Notifications.Model.DeliveryProvider
{
    public enum DeliveryProviderTypes
    {
        SMTP = 1,
        ArubaSMS = 2,
        Push = 3
    }

    public enum DeliveryChannels
    {
        Email = 1,
        SMS = 2,
        Push = 3
    }


    public enum DeliveryStatuses
    {
        Queued = 1,
        Delivering = 2,
        Delivered = 3,
        Failed = 4
    }
}
