using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;

namespace Aruba.Workflow.ESecurity.Conventions
{
    public class UserConventionCheckerUnmanaged : IUserConventionChecker
    {
        public int ServiceTypeId { get; set; }
        public string ConventionCode { get; set; }

        public UserEnabledConventionCheckResult CheckUserEnabledToConvention(UserEnabledConventionCheckRequestInternal request)
        {
            return new UserEnabledConventionCheckResult
            {
                Success = true,
            };
        }
    }
}