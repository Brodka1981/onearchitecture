using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class CreateMandateSddResponse
    {

        public string MandateId { get; set; }
        public ResultData Result_Data { get; set; }

        public class ResultData
        {
            public CreateMandateSddResponseCode Code { get; set; }
            public bool Success { get; set; }
        }
    }
}
