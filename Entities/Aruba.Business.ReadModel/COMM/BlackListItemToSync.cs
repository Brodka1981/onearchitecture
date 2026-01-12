using Aruba.Business.ReadModel.Blacklist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public sealed class BlackListItemToSync
    {
        public int ItemID { get; set; }
        public string Item { get; set; }
        public BlacklistItemTypes ItemType { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public string Description { get; set; }
        public BlacklistStatuses Status { get; set; }
        public int EntryTypeID { get; set; }
    }
}
