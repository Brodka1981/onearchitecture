using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO.SslCertificate
{
    public class ServiceDeliveryStatusSetting
    {
        public int ServiceID { get; set; }

        public ServiceDeliveryStatus? DeliveryStatus { get; set; }

        public string DeliveryMessage { get; set; }
    }
}
