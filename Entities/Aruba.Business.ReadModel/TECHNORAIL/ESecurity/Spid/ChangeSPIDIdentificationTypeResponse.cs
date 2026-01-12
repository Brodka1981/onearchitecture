using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class SPIDIdentificationTypeChanged
    {
        public int ServiceID { get; set; }

        public bool Success { get; set; }

        public string ErrorCode { get; set; }

        public string ErrorMessage { get; set; }
    }

    public class ChangeSPIDIdentificationTypeResponse
    {
        public List<SPIDIdentificationTypeChanged> ListResult { get; set; }
        
    }
}
