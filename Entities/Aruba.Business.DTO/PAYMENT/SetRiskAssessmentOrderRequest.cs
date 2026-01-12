using Aruba.Business.DTO.ExternalServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SetRiskAssessmentOrderRequest
    {
        public string OperationId { get; set; }
        public string OrderId { get; set; }
    }
}