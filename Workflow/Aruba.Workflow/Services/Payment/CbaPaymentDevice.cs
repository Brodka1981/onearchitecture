using System.Collections.Generic;

namespace Aruba.Workflow.Services.Payment
{
    public class CbaPaymentDevice
    {
        public State State { get; set; }
        internal string ErrorMessage { get; set; }
        public int ID { get; set; }
        public List<CbaPaymentLogin> Logins { get; set; }        
    }

    public class CbaPaymentLogin
    {
        public int UserTypeID { get; set; }
        public string User { get; set; }
    }

    public enum State
    {
        Active = 0,
        NotActive = 1,
        Expired = 2,
        Deleted = 3
    }
}
