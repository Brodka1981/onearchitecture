using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class AbuseCloudHistory : AbuseCloudModel
    {
        public int HistoryID { get; set; }
        public DateTime DateHistory { get; set; }
    }
}
