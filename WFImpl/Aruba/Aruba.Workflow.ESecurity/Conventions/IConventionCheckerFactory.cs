using System;

namespace Aruba.Workflow.ESecurity.Conventions
{
    [Obsolete("Utilizzare le funzionalità del CommonService")]
    public interface IConventionCheckerFactory
    {
        IConventionChecker GetConventionChecker(int serviceTypeId, string conventionCode);
        bool IsEmpty { get; }
    }
}