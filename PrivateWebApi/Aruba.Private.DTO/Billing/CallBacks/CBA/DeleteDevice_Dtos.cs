using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace Aruba.Private.DTO.Billing.CallBacks.CBA
{
    public class DeleteDevice_Request : CBA_Request<DeleteDevice_RequestData>
    {

    }

    public class DeleteDevice_RequestData
    {
   
        public int DeviceType { get; set; }
   
        public int Device_ID { get; set; }
    }

    public class DeleteDevice_Response : CBA_Response
    {
        public bool DeleteServiceCardCbaByDevice_Success { get; set; }

        public bool NotifyDeleteDevice_Success { get; set; }
    }
}
