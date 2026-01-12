using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.Acs
{
    public class FiberServiceRouterInfo
    {
        public bool IsDeviceInfoAvailable { get; set; }
        public FiberServiceRouterStatus RouterStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastSyncAt { get; set; }
        public DateTime? LastRebootAt { get; set; }
        public string Vendor { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string SoftwareVersion { get; set; }
        public string MacAddress { get; set; }
        public string Ipv4Address { get; set; }
        public List<string> AvailableTaskCodes { get; set; }

        public FiberServiceVoipConfiguration VoipConfiguration { get; set; }
        public FiberServiceOrderCustomerType FiberServiceOrderCustomerType { get; set; }
    }

    public class FiberServiceVoipConfiguration
    {
        public string Uri { get; set; }
        public string Registrar { get; set; }
        public string DN { get; set; }
        public string Username { get; set; }
        public string Cpe { get; set; }
    }
}
