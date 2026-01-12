namespace Aruba.Business.ReadModel
{
    public class CheckMobytUserStatusResult
    {
        public bool Success { get; set; }
        public bool Enabled { get; set; }
        public decimal Credit { get; set; }
        public string ErrorMessage { get; set; }
    }
}
