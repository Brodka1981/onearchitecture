using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerBoxStorageService
    {
        public Enums.DedicatedServerBoxStorageServiceType ServiceType { get; set; }
        public Enums.DedicatedServerBoxStorageServiceStatus ServiceStatus { get; set; }

        public bool Error { get; set; }

        public string ErrorMessage { get; set; }

        public DedicatedServerBoxStorageService() 
        {
            Error = false;
            ErrorMessage = string.Empty;
        }

        public DedicatedServerBoxStorageService(string name, string status, bool error = false, string errMessage = "")
        {
            ServiceType = EvaluateServiceType(name);
            ServiceStatus = EvaluateServiceStatus(status);
            Error = error;
            ErrorMessage = errMessage;
        }
        
        public DedicatedServerBoxStorageService(Enums.DedicatedServerBoxStorageServiceType serviceType, Enums.DedicatedServerBoxStorageServiceStatus serviceStatus, bool error = false, string errMessage = "")
        {
            ServiceType = serviceType;
            ServiceStatus = serviceStatus;
            Error = error;
            ErrorMessage = errMessage;
        }

        #region Private Methods

        private Enums.DedicatedServerBoxStorageServiceType EvaluateServiceType(string name)
        {
            Enums.DedicatedServerBoxStorageServiceType result;

            switch (name.ToLower())
            {
                case "webdav":
                    result = Enums.DedicatedServerBoxStorageServiceType.WebDav;
                    break;
                case "samba":
                    result = Enums.DedicatedServerBoxStorageServiceType.Samba;
                    break;
                case "ssh":
                    result = Enums.DedicatedServerBoxStorageServiceType.Ssh;
                    break;
                case "rsyncd":
                    result = Enums.DedicatedServerBoxStorageServiceType.RSyncd;
                    break;
                case "publicip":
                    result = Enums.DedicatedServerBoxStorageServiceType.ExternalReachability;
                    break;
                case "snapfolder":
                    result = Enums.DedicatedServerBoxStorageServiceType.SnapShotDirectoryDisplay;
                    break;
                default:
                    result = Enums.DedicatedServerBoxStorageServiceType.Unknown;
                    break;
            }

            return result;
        }

        private Enums.DedicatedServerBoxStorageServiceStatus EvaluateServiceStatus(string status)
        {
            Enums.DedicatedServerBoxStorageServiceStatus result;

            switch (status.ToLower())
            {
                case "running":
                    result = Enums.DedicatedServerBoxStorageServiceStatus.Running;
                    break;

                case "stopped":
                    result = Enums.DedicatedServerBoxStorageServiceStatus.Stopped;
                    break;

                default:
                    result = Enums.DedicatedServerBoxStorageServiceStatus.Unknown;
                    break;
            }

            return result;
        }

        #endregion
    }
}
