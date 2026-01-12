using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Conventions.Config
{
    [Obsolete]
    public class PrysmianConventionCheckerConfig
    {
        public string PrysmianConventionCode { get; private set; }
        public List<string> PrysmianDomainsNames { get; private set; }

        public PrysmianConventionCheckerConfig() { }

        public PrysmianConventionCheckerConfig(List<string> prysmiansDomainNames, string prysmianConventionCode)
        {
            if (prysmiansDomainNames == null || !prysmiansDomainNames.Any()) throw new ArgumentNullException(nameof(prysmiansDomainNames));

            if (string.IsNullOrWhiteSpace(prysmianConventionCode))
                throw new ArgumentException("Value cannot be null or whitespace.", nameof(prysmianConventionCode));

            PrysmianDomainsNames = prysmiansDomainNames;
            PrysmianConventionCode = prysmianConventionCode;
        }
    }
}