using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;
using System;

namespace Aruba.Workflow.ESecurity.Conventions
{
    [Obsolete("Utilizzare le funzionalità del CommonService")]
    public interface IConventionProvider
    {
        bool IsConventionActive(UserEnabledConventionCheckRequestInternal request);
    }
}