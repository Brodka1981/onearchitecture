using Aruba.Business.DTO.ESecurity.Result;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ServiceToNotifyRepriceResult : BaseResult
    {
        public List<ServiceToNotifyReprice> NotifyToSend { get; set; }
    }
}
