
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetFraudRiskAssessmentResponse
    {
        public string OperationId { get; set; }
        public bool Result { get; set; }

        public List<FraudRiskAssessmentDetail> Details { get; set; }
    }

    public class FraudRiskAssessmentDetail
    {
        public int Type { get; set; }
        public bool Result { get; set; }
    }
}