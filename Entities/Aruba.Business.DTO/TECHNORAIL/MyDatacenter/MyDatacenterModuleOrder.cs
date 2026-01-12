using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class MyDatacenterModuleOrder
    {
        public int? ServiceID { get; set; }

        public string CustomName { get; set; }

        public int Duration { get; set; }

        public MyDatacenterModuleType ModuleType { get; set; }

        public List<OrderElement> OrderElements { get; set; }

        public MyDatacenterModuleOrder() 
        { 

        }
    }
}
