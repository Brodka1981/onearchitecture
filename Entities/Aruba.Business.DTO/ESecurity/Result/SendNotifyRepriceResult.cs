using Aruba.Business.DTO.ESecurity.Result;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SendNotifyRepriceResult : BaseResult
    {
        public List<NotifyRepriceResult> NotifySended { get; set; }
    }
}
