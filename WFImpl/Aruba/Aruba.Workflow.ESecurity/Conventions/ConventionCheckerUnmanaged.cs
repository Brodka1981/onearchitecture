using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;
using System;

namespace Aruba.Workflow.ESecurity.Conventions
{
    [Obsolete("Utilizzare le funzionalità del CommonService")]
    public class ConventionCheckerUnmanaged : IConventionChecker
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