namespace Aruba.Business.DTO
{
    public class SetQuotaResponse
    {
        public string Result { get; set; }
        public long Timestamp { get; set; }
        public int UserSpace { get; set; }
        public int ErrorType { get; set; }
        public string Error { get; set; }
    }
}
