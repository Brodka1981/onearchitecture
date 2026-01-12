using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudFriendCode
    {
        public int FriendCodeID { get; set; }
        public int CloudComputingID { get; set; }
        public string FriendCode { get; set; }
        public int TellAFriendNetworkID { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? ValidityEndDate { get; set; }
        public DateTime? SharingDate { get; set; }
        public bool SentCoupon { get; set; }
        public bool IsFriendCodeValid { get; set; }
    }
}
