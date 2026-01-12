using System;

namespace Aruba.Business.ReadModel
{
    public class RenewLockingCondition
    {
        public bool ExpireDateLock { get; set; }
        public DateTime? ExpireDateLockValue { get; set; }

        public bool StatusLock { get; set; }
        public string StatusLockDescription { get; set; }
        public bool IdentityOrderToProcessExist { get; set; }
        public string IdentityLockingOrder { get; set; }
        public bool ArticleOrderToProcessExist { get; set; }
        public string ArticleLockingOrder { get; set; }
    }
}
