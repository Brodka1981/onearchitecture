namespace Aruba.Business.DTO
{
    public class CloudDcsFirewallVlanIdRequest
    {
        public int FirewallId { get; set; }
        public string VlanId { get; set; }
        public string SearchString {  get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }

        public int? PageSize { get; set; }
        public int? Offset { get; set; }

        public CloudDcsFirewallVlanIdRequest() 
        {
            SortMode = "DESC";
            SortBy = "VLANID";
            PageSize = 20;
            SearchString = string.Empty;
        }
    }
}
