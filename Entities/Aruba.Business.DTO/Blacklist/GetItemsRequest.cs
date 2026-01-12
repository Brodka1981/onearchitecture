namespace Aruba.Business.DTO.Blacklist
{
    public class GetItemsRequest
    {
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public string Contains { get; set; }
        public int? ItemTypeID { get; set; }
        public int? StatusID { get; set; }
        public int? EntryTypeID { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
    }
}