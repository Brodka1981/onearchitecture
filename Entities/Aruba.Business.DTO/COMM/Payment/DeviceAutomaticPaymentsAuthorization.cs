using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class DeviceAutomaticPaymentsAuthorization
    {
        public decimal AuthenticationAmount { get; set; }
        public int DeviceId { get; set; }
        public DeviceType DeviceType { get; set; }
        public ServiceType ServiceType { get; set; }
        public string[] CustomInfo { get; set; }
        public string RiskAssessmentOperationId { get; set; }
        public string ReturnUrl { get; set; }
        public string PARes { get; set; }
        public Guid? ReferenceTransaction { get; set; }
    }
}