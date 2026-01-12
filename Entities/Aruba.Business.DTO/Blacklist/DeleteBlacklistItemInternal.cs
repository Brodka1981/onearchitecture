
namespace Aruba.Business.DTO.Blacklist
{
    public class DeleteBlacklistItemInternal
    {
        public int ItemID { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }

        public DeleteBlacklistItemInternal()
        {   }

        public DeleteBlacklistItemInternal(DeleteBlacklistItem entity)
        {
            ItemID = entity.ItemID;
            Description = entity.Description;
            CreatedBy = entity.CreatedBy;
        }
    }
}
