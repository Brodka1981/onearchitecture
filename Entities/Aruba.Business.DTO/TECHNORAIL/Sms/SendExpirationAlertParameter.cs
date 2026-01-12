namespace Aruba.Business.DTO
{ 
    public class SendExpirationAlertParameter
    {
        public SendExpirationAlertInterval[] Intervals { get; set; }
    }

    public class SendExpirationAlertInterval
    {
        public int? Months { get; set; }
        public int? Days { get; set; }
    }
}
