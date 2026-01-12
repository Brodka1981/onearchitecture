using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SendNotifyRepriceRequest 
    {
        public string TemplateMail { get; set; }
        public string Language { get; set; }
        public List<ServiceToNotifyReprice> NotifyToSend { get; set; }
    }
}
