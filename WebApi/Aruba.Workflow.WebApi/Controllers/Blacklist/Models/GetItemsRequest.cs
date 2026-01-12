using System;

namespace Aruba.Workflow.WebApi.Controllers.Blacklist.Models
{
    public class GetItemsRequest
    {
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public string Contains { get; set; }
        public int? ItemTypeID { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
    }
}