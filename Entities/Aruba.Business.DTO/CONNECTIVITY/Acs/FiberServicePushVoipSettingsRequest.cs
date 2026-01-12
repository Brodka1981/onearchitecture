namespace Aruba.Business.DTO.CONNECTIVITY.Acs
{
    public class FiberServicePushVoipSettingsRequest
    {
        public int ServiceId { get; set; }
        public string Domain { get; set; }
        public string Uri { get; set; }
        public string Username { get; set; }
        public string DN { get; set; }
        public string Password { get; set; }
        public string Group { get; set; }
    }
}
