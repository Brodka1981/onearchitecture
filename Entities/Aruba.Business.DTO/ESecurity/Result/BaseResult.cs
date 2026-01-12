using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.ESecurity.Result
{
    public class BaseResult
    {
        public SeverityType Severity { get; set; }

        public string Message { get; set; }

        public string StepName { get; set; }

        public int StepOrder { get; set; }

    }
}
