using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ActivateCloudOrdersResult
    {
        public class ActivateCloudOrdersResultItem
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public int OrderID { get; set; }
            public bool SendMail { get; set; }
            public string NotificationMessage { get; set; }
        }                

        public List<ActivateCloudOrdersResultItem> ItemsProcessed { get; set; }
        
        public ActivateCloudOrdersResult()
        {
            ItemsProcessed = new List<ActivateCloudOrdersResultItem>();         
        }
    }

   

}
