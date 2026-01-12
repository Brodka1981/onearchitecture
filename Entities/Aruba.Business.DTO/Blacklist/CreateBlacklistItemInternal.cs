
namespace Aruba.Business.DTO.Blacklist
{
    public class CreateBlacklistItemInternal
    {
        public string Item { get; set; }
        public int ItemTypeID { get; set; }
        public string CreatedBy { get; set; }
        public string Description { get; set; }

        public CreateBlacklistItemInternal()
        {   }

        public CreateBlacklistItemInternal(CreateBlacklistItem entity)
        {
            Item = entity.Item;
            ItemTypeID = entity.ItemTypeID;
            CreatedBy = entity.CreatedBy;
            Description = entity.Description;
        }
    }
}
