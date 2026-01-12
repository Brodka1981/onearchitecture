using System.Collections.Generic;

namespace Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Spid
{

    public class UpdatedExentricaService
    {
        public int ServiceID { get; set; }
        public bool SuccessUpdate { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class RevokedExentricaService
    {
        public int ServiceID { get; set; }
        public bool SuccessRevoke { get; set; }
        public string ErrorMessage { get; set; }
        public bool RevokeSkipped { get; set; }
        public IList<UpdatedExentricaService> UpdatedResult { get; set; }
    }

    public class RevokedExentricaServiceResult
    {
        public string ErrorExecution { get; set; }
        public IList<RevokedExentricaService> RevokeResult { get; set; }
        public List<int> RevokedServices { get; set; }
        public List<int> DeletedChildServices { get; set; }

        public RevokedExentricaServiceResult()
        {
            RevokeResult = new List<RevokedExentricaService>();
            RevokedServices = new List<int>();
            DeletedChildServices = new List<int>();
        }
    }
}
