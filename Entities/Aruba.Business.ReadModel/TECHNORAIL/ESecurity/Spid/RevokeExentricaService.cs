using System.Collections.Generic;

namespace Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Spid
{
    public class RevokeExentricaService
    {
        public int ServiceID { get; set; }
        public bool SuccessRevoke { get; set; }
        public string ErrorMessage { get; set; }
        public bool RevokeSkipped { get; set; }
    }

    public class RevokeEcentricaServiceResult
    {
        public IList<RevokeExentricaService> RevokeResult { get; set; }
        public List<int> RevokedServices { get; set; }
        public List<int> DeletedChildServices { get; set; }

        public RevokeEcentricaServiceResult()
        {
            RevokeResult = new List<RevokeExentricaService>();
            RevokedServices = new List<int>();
            DeletedChildServices = new List<int>();
        }
    }
}
