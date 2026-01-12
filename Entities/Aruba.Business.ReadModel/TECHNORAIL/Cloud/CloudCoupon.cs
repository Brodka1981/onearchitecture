using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudCoupon
    {
        public int CouponID { get; set; }
        public string Code { get; set; }
        public decimal Value { get; set; }
        public int Available { get; set; }
        public string SentTo { get; set; }
        public DateTime? SentDate { get; set; }
        public int? FriendCodeID { get; set; }
        public string FriendCode { get; set; }
        public int? CloudCouponTypeID { get; set; }
        public string CloudCouponTypeDescription { get; set; }        
        public string Operator { get; set; }
        public bool ValidForRenewing { get; set; }
        public bool IsFriendCodeValid { get; set; }
    }
}
