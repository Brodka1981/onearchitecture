using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.DTO
{
    public sealed class SaveUserDevice
    {
        public string ServiceTypeCode { get; set; }
        public string User { get; set; }
        public string DeviceID { get; set; }
        public string ExternalReference { get; set; }
        public string OsType { get; set; }
        public string OsVersion { get; set; }
        public string LanguageIsoCode { get; set; }
        public string AppVersion { get; set; }
        public string UserAgent { get; set; }
        public string Provider { get; set; }
    }
}
