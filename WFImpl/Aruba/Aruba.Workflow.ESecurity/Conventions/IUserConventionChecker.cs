using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;

namespace Aruba.Workflow.ESecurity.Conventions
{
    public interface IUserConventionChecker
    {
        int ServiceTypeId { get; set; }
        string ConventionCode { get; set; }
        UserEnabledConventionCheckResult CheckUserEnabledToConvention(UserEnabledConventionCheckRequestInternal request);
    }
}