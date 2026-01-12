using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterLoginToAruQueueInfo
    {
        public int IdMyDatacenterLoginToAruQueue { get; set; }
        public string IdMultiOrdine { get; set; }
        public int? IdLogin { get; set; }
        public int? IdCloudComputing { get; set; }
        public int? NumRetry { get; set; }
    }
}

