using System;

namespace Aruba.Business.ReadModel
{
    public class PasswordResetRequest
    {
        public int PasswordResetRequestID { get; set; }
        public string RequestToken { get; set; }
        public int UserID { get; set; }
        public bool IsProcessed { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifyOnUtc { get; set; }
        public string ModifiedBy { get; set; }
    }
}