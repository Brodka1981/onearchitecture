using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;
using System;

namespace Aruba.Workflow.ESecurity.Conventions
{
    [Obsolete("Utilizzare le funzionalità del CommonService")]
    public interface IConventionManager
    {
        UserEnabledConventionCheckResult CheckUserEnabledToConvention(int serviceTypeId, string conventionCode, OwnerData userData);
    }
}