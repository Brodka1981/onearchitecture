using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public sealed class OverdraftOrdersToResume
    {
        public DateTime UsedDate { get; set; }
        public int TotalItems { get; set; }
        public List<OverdraftOrderToResume> Items { get; set; }
    }
}
