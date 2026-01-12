
namespace Aruba.Business.DTO.Blacklist
{
    // Changing interface remember to update the WebApi documentation
    public class CreateBlacklistItem
    {
        public string Item { get; set; }
        public int ItemTypeID { get; set; }
        public string CreatedBy { get; set; }
        public string Description { get; set; }
    }
}
