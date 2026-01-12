using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class DeleteExentricaService
    {
        public int ServiceID { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public string ErrorCode { get; set; }
    }

    public class DeleteExentricaServiceResult
    {
        public List<DeleteExentricaService> ListResult { get; set; }
    }
}
