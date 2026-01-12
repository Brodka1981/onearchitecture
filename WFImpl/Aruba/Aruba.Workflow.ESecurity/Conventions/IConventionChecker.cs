using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;
using System;

namespace Aruba.Workflow.ESecurity.Conventions
{
    [Obsolete("Utilizzare le funzionalità del CommonService")]
    public interface IConventionChecker
    {
        int ServiceTypeId { get; }
        string ConventionCode { get; }
        UserEnabledConventionCheckResult CheckUserEnabledToConvention(UserEnabledConventionCheckRequestInternal request);
    }
}