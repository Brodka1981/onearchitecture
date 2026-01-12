using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Blacklist
{
    public class BlacklistItemsResult
    {
        public IEnumerable<BlacklistItem> Items { get; set; }
        public int PageNum { get; set; }
        public int TotalItems { get; set; }
    }
}