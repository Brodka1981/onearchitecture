using System;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.WsEndUser.Enums;

namespace Aruba.Business.ReadModel
{

    /// <summary>
    /// ReadModel for Cloud OpenStack server details data
    /// </summary>
    public class CloudOpenStackServerDetails
    {
        public int DataCenterID { get; set; }

        public int ServerId { get; set; }

        public string Name { get; set; }

        public string UniqueName { get; set; }

        public CloudServerStatus ServerStatus{ get; set; }

        public string IPAddress { get; set; }

        public int FlavorId { get; set; }

        public string FlavorIdentificationCode { get; set; }

        public List<CloudOpenStackJob> ActiveJobs { get; set; }

        public int UserId{ get; set; }

        public DateTime CreationDate { get; set; }

    }


    public class CloudOpenStackJob
    {
        public int JobId { get; set; }

        public CloudJobType JobType { get; set; }
    }
}
