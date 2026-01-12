namespace Aruba.Business.DTO
{
    public class ToggleSmsTresholdLimitAlert
    {
        public int CloudId { get; set; }
        public string PhoneNumber { get; set; }
        public bool Enabled { get; set; }
    }
}
