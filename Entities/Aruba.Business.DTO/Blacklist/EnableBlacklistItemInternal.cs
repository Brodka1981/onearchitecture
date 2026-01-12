
namespace Aruba.Business.DTO.Blacklist
{
    public class EnableBlacklistItemInternal
    {
        public int ItemID { get; set; }
        public bool Enable { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }

        public EnableBlacklistItemInternal()
        {   }

        public EnableBlacklistItemInternal(EnableBlacklistItem entity)
        {
            ItemID = entity.ItemID;
            Enable = entity.Enable;
            Description = entity.Description;
            CreatedBy = entity.CreatedBy;
        }
    }
}
