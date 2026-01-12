using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ChangeSPIDIdentificationTypeRequest
    {
        public List<int> ListOfServiceID { get; set; }
        public int NewIdentificationTypeId { get; set; }
    }
}
