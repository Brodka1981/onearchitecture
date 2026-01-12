using System;
using System.Collections.Generic;
using Aruba.ImportTool.Models;

namespace Aruba.ImportTool.Mappers
{
    public class CatalogRuleMapper
    {
        public List<ImportCatalogRule> MapApplicabilityVerifier(List<ImportCatalogRule> importCatalogRules)
        {
            importCatalogRules.ForEach(importCatalogRule =>
            {
                if (!String.IsNullOrWhiteSpace(importCatalogRule.ApplicabilityVerifier))
                {
                    importCatalogRule.ApplicabilityVerifier = String.Format("Aruba.Common.Extensions.DedicatedServerCustomCatalogRules.Rules.{0}Rule",
                        importCatalogRule.ApplicabilityVerifier);
                }
            });

            return importCatalogRules;
        }
    }
}
