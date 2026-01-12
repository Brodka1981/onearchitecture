namespace Aruba.Business.ReadModel
{
    public class FiberServiceVoiceProfile
    {
        public int VoiceProfileId { get; set; }
        public int MessageNetFlatId { get; set; }
        public int MessageNetPriceListId { get; set; }
        public bool IsDefault { get; set; }
    }
}