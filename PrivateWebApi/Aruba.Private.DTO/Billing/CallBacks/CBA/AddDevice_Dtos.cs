using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Aruba.Private.DTO.Billing.CallBacks.CBA
{
    public class AddDevice_Request : CBA_Request<AddDevice_RequestData>
    {

    }

    public class AddDevice_RequestData
    {
        
        public int DeviceType { get; set; }
        
        public int Device_ID { get; set; }
    }

    public class AddDevice_Response : CBA_Response
    {
    }
}