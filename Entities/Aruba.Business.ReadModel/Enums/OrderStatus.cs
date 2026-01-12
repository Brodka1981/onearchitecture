
namespace Aruba.Business.ReadModel.Enums
{
    public enum OrderStatus
    {
        Inserted = 1,

        ToBeProcessed = 2,

        Processing = 3,

        Processed = 4,

        Cancelled = 5,

        Postponed = 6,
        //SDD payment
        SddInProgress = 7,
        SddRejected = 8,
    }
}
