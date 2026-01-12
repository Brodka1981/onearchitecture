using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterServiceCommercialInfo
    {
        public int ServiceID { get; set; }
        public MyDatacenterModuleType ServiceType { get; set; }
        public string ServiceName { get; set; }
        public string ServiceCustomName { get; set; }
        public string ServiceDescription { get; set; }
        public int TechnorailArticleID { get; set; }

    }
}
