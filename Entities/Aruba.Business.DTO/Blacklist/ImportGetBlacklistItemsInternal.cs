namespace Aruba.Business.DTO.Blacklist
{
    public class ImportGetBlacklistItemsInternal
    {
        public int? OperationID { get; set; }
        public string ServiceUrl { get; set; }
        public string ServiceUser { get; set; }

        public ImportGetBlacklistItemsInternal()
        {   }

        public ImportGetBlacklistItemsInternal(int? operationID, string serviceUrl, string serviceUser)
        {
            OperationID = operationID;
            ServiceUrl = serviceUrl;
            ServiceUser = serviceUser;
        }
    }
}
