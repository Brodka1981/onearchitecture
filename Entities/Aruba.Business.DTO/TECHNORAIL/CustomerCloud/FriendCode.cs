using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FriendCode
    {
        public TellAFriendNetworkTypes TellAFriendNetwork { get; set; }
        public int UserId { get; set; }
        public DateTime? ValidityEndDate { get; set; }
    }
}
