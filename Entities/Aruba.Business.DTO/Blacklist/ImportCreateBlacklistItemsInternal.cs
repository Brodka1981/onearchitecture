
namespace Aruba.Business.DTO.Blacklist
{
    public class ImportCreateBlacklistItemsInternal
    {
        public int? OperationID { get; set; }
        public string ServiceUser { get; set; }
        public CreateBlacklistItemInternal[] Items { get; set; }

        public ImportCreateBlacklistItemsInternal()
        {   }

        public ImportCreateBlacklistItemsInternal(int? operationID, string serviceUser, CreateBlacklistItemInternal[] items)
        {
            OperationID = operationID;
            ServiceUser = serviceUser;
            Items = items;
        }
    }
}
