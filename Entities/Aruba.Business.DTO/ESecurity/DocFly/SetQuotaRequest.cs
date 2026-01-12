namespace Aruba.Business.DTO
{
    public class SetQuotaRequest
    {
        public string Token { get; set; }
        public string Username { get; set; }
        public int SpaceIncrement { get; set; }
    }
}
