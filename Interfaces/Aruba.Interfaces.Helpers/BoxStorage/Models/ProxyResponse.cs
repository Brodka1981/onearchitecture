using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models
{
    public class ProxyResponse
    {
        public List<ProxyResponseDetail> detail { get; set; }
    }

    public class ProxyResponseDetail
    {
        public string code { get; set; }
        public string msg { get; set; }
        public string description { get; set; }
        public bool remote { get; set; }

        public ProxyResponseCode GetProxyResponseCode()
        {
            ProxyResponseCode decodedCode;

            switch(this.code)
            {
                case "404.15":
                    decodedCode = ProxyResponseCode.SERVER_NOT_FOUND;
                    break;
                case "404.16":
                    decodedCode = ProxyResponseCode.USER_NOT_FOUND;
                    break;
                case "406":
                    decodedCode = ProxyResponseCode.USER_SUSPENDED;
                    break;
                case "409.1":
                case "409.2":
                    decodedCode = ProxyResponseCode.TASK_IN_PROGRESS;
                    break;
                case "409.9":
                    decodedCode = ProxyResponseCode.TASK_ALREADY_RUNNING;
                    break;
                case "422":
                    decodedCode = ProxyResponseCode.VALIDATION_ERROR;
                    break;
                case "503.8":
                    decodedCode = ProxyResponseCode.MAINTENANCE_IN_PROGRESS;
                    break;
                default:
                    decodedCode = ProxyResponseCode.GENERIC_ERROR;
                    break;
            }

            return decodedCode;
        }
    }

    public enum ProxyResponseCode
    {
        SERVER_NOT_FOUND,
        USER_NOT_FOUND,
        GENERIC_ERROR,
        SERVER_ERROR,
        USER_SUSPENDED,
        VALIDATION_ERROR,
        MAINTENANCE_IN_PROGRESS,
        TASK_IN_PROGRESS,
        TASK_ALREADY_RUNNING
    }

}
