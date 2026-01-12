using System;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{

    /// <summary>
    /// ReadModel for OpenStack server data returned by Cloud creation api
    /// </summary>
    public class CloudOpenStackNewServer
    {
        public int JobId { get; set; }

        public int DataCenterID { get; set; }

        public int ServerId { get; set; }

        public string Name { get; set; }

        public string UniqueName { get; set; }

        public CloudServerStatus ServerStatus{ get; set; }

        public string IPAddress { get; set; }

        public int FlavorId { get; set; }

        public string FlavorIdentificationCode { get; set; }


        public int UserId{ get; set; }

        public DateTime CreationDate { get; set; }

    }
}
