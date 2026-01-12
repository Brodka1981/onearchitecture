namespace Aruba.Business.Notifications.Model.DTO
{
    public class PostRelease
    {
        public string ReleaseName { get; set; }
        public int? StatusId { get; set; }
        public string ReleaseCode { get; set; }
        public string Description { get; set; }
        public string ExternalUrl { get; set; }        
    }
}
