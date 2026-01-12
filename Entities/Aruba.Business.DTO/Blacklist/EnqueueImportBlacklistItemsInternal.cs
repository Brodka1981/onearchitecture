namespace Aruba.Business.DTO.Blacklist
{
    public class EnqueueBlacklistImportOperationInternal
    {
        public string ServiceUrl { get; set; }
        public string ServiceUser { get; set; }

        public EnqueueBlacklistImportOperationInternal()
        {   }

        public EnqueueBlacklistImportOperationInternal(string serviceUrl, string serviceUser)
        {
            ServiceUrl = serviceUrl;
            ServiceUser = serviceUser;
        }
    }
}
