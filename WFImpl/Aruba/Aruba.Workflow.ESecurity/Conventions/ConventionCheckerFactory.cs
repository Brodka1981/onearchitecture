using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Conventions
{
    [Obsolete("Utilizzare le funzionalità del CommonService")]
    public class ConventionCheckerFactory : IConventionCheckerFactory
    {
        private readonly List<IConventionChecker> _conventionCheckers = new List<IConventionChecker>();

        public void AddConventionChecker(IConventionChecker conventionChecker)
        {
            if (conventionChecker == null) throw new ArgumentNullException(nameof(conventionChecker));
            _conventionCheckers.Add(conventionChecker);
        }

        public IConventionChecker GetConventionChecker(int serviceTypeId, string conventionCode)
        {
            return _conventionCheckers
                .Where(x => x.ServiceTypeId.Equals(serviceTypeId) && x.ConventionCode.Equals(conventionCode, StringComparison.CurrentCultureIgnoreCase))
                .DefaultIfEmpty(new ConventionCheckerUnmanaged())
                .First();
        }

        public bool IsEmpty
        {
            get { return _conventionCheckers == null || !_conventionCheckers.Any(); }
        }
    }
}