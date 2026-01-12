using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class CancelPaymentOrderSDDResponse
    {
        public ResultData Result_Data { get; set; }

        public class ResultData
        {
            public CancelPaymentOrderSDDErrorType Code { get; set; }
            public bool Success { get; set; }
        }
    }
}
