using System;

namespace Aruba.Business.ReadModel.Blacklist
{
    public class BlacklistItem
    {
        public int ItemID { get; set; }
        public string Item { get; set; }
        public int ItemTypeID { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public string Description { get; set; }
        public int StatusID { get; set; }
        public int EntryTypeID { get; set; }
    }
}