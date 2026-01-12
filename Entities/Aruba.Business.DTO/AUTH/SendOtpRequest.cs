using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SendOtpRequest
    {
        public string Username { get; set; }
        public OtpChannelType ChannelType { get; set; }
        public string Channel { get; set; }
    }

    public class SendOtpRequestInternal
    {
        public string appId { get; set; }
        public string operationType { get; set; }
        public string channel { get; set; }
        public string userId { get; set; }
        public string channelInfo { get; set; }
    }
}
