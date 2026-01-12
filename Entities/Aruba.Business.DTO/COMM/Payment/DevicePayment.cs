using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO
{
    public class DevicePayment
    {
        public string OrderId { get; set; }
        public int DeviceID { get; set; }
        public DTO.Enums.ServiceType ServiceType { get; set; }
        public DTO.Enums.DeviceType DeviceType { get; set; }        
        public string[] CustomInfo { get; set; }
        public string RiskAssessmentOperationId { get; set; }
        public string ReturnURL { get; set; }
        public string PARes { get; set; }
        public Guid? ReferenceTransaction { get; set; }
    }
}
