using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Cloud.WFCloudPleskAutomation.PleskAPI
{
    public class RequestGetDeletionStatus
    {
        public long IdDeletePleskLicense { get; set; }
    }

    public class RequestCreateKey
    {
        public int IdTypeLicense { get; set; }

        public int[] IdTypeLicenseAddon { get; set; }

        public string NameTabService { get; set; }

        public string OperatorAssignment { get; set; }

        public string AssignedTo { get; set; }
    }

    public class RequestTerminateKey
    {
        public string LicenseCode { get; set; }

        public string NameTabService { get; set; }

        public string OperatorTermination { get; set; }
    }

    public class ResponseCreateKey
    {
        public int IdCreateProcessPleskLicense { get; set; }
    }

    public class ResponseTerminateKey
    {
        public int IdCreateProcessPleskLicense { get; set; }
    }

    public class ResponseGetKeyPleskProcess
    {
        public int IdLicense { get; set; }

        public string LicenseCode { get; set; }

        public string AttivationCode { get; set; }
    }
}
