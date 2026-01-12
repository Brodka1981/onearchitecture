using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ExternalServices
{
    public class PutRiskAssessmentResponse
    {
        public string Id { get; set; }
        public string AlgorithmId { get; set; }
    }

    public class GetRiskAssessmentResponse
    {
        public bool Result { get; set; }
        public List<RiskAssessmentDetail> Details { get; set; }
    }

    public class RiskAssessmentDetail
    {
        public int Type { get; set; }
        public bool Result { get; set; }
    }

    public class RiskAssessmentOrderResponse
    {
        public string Id { get; set; }
        public string AlgorithmId { get; set; }
        public bool Result { get; set; }
        public List<RiskAssessmentDetail> Details { get; set; }
    }

}
