using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.Blacklist
{
    public class BlacklistItemDetailsResult : BlacklistItem
    {
        public BlacklistItemHistory[] Histories { get; set; }
    }
}
