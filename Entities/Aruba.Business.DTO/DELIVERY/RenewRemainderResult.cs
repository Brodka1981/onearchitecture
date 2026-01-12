namespace Aruba.Business.DTO
{
    public class RenewRemainderResult
    {
        public bool Success { get; set; }
        public int? OrderId { get; set; }
        public int ServiceId { get; set; }
        public int AnagraficId { get; set; }
        public int Interval { get; set; }
        public bool IsExpired { get; set; }
        public string ErrorMessage { get; set; }
    }
}
