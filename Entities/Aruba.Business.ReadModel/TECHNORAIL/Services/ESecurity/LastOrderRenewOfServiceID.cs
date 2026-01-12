namespace Aruba.Business.ReadModel
{
    public class LastOrderRenewOfServiceID
    {
        public int ServiceID { get; set; }
        public int OrderID { get; set; }
        public int Duration { get; set; }

        public LastOrderRenewOfServiceID(
            int serviceID,
            int orderID,
            int duration
            )
        {
            ServiceID = serviceID;
            OrderID = orderID;
            Duration = duration;
        }
    }
}
