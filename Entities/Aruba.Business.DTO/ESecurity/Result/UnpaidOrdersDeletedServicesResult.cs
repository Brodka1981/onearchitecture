using System.Collections.Generic;

namespace Aruba.Business.DTO.ESecurity.Result
{
    public class UnpaidOrdersDeletedServicesResult : BaseResult
    {
        public List<ServiceOrdersToDeleted> ListElements { get; set; }
    }
}
