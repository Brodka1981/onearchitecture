using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.NV3
{
    internal class NotificationApiResponse
    {
        public int? MessageId { get; set; }
        public string Message { get; set; }
        public string MessageDetail { get; set; }
        public bool Success { get; set; }
        public string ResultCode { get; set; }
        public string ResultMessage { get; set; }
        public string ExceptionMessage { get; set; }
        public string Version { get; set; }
    }


    internal class NotificationApiResponse<T> : NotificationApiResponse
    {
        public T Body { get; set; }
    }
}
