using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ExternalServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class GetFraudRiskAssessmentRequest
    {
        public string OrderId { get; set; }
        public decimal OrderAmount { get; set; }
        public decimal? VoucherAmount { get; set; }
        public RiskAssessmentProductType ProductTypeId { get; set; }
        public ServiceType? ServiceType { get; set; }
        public RiskAssessmentOrderType OrderType { get; set; }
        public int? ServiceId { get; set; }
        public RiskAssessmentServiceType RiskAssessmentServiceType { get; set; }
    }
}