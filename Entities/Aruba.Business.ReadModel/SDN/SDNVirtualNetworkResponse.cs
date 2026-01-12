using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.SDN
{
    public class SDNVirtualNetworkResponse
    {
        public string OwnerUserId { get; set; }
        public string FriendlyName { get; set; }
        public string Region { get; set; }
        public SDNVirtualNetworkStatus Status { get; set; }
        public string NetworkId { get; set; }//guid?
        public DateTime? CreateDate { get; set; }
        public DateTime? DeleteDate { get; set; }
    }

    public class SDNVirtualNetworkDetailsResponse 
    {
        public SDNNetwork Network { get; set; }
        public List<SDNUser> User { get; set; }
        public List<SDNResource> Resources { get; set; }
    }

    public class SDNNetwork: SDNVirtualNetworkResponse
    {
        public List<SDNOperationDetails> Operations { get; set; }
    }

    public class SDNOperationDetails
    {
        public string id { get; set; }
        public string type { get; set; }
        public string status { get; set; }
        public string callbackUrl { get; set; }
        public int responseErrorCode { get; set; }
        public string responseErrorMessage { get; set; }
        public DateTime createdAt { get; set; }
    }

    public class SDNUser
    {
        public string UserId { get; set; }
        public string Role { get; set; }
    }

    public class SDNSetStatusVirtualNetwork
    {
        public string IdVirtualNetwork { get; set; }
        public string SwaasUserName { get; set; }
        public SDNVirtualNetworkStatus Status { get; set; }
    }

    public enum SDNVirtualNetworkStatus
    {
        Activating = 0,
        Active = 1,
        Deactivating = 2,
        Deactivated = 3,
        ActivationFailed = 4,
        Suspended = 5,
        Suspending = 6,
        Desuspending = 7

    }
}
