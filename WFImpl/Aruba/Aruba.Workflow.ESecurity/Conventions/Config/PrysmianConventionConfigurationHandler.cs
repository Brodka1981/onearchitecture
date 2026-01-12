using System;
using System.Xml;
using System.Linq;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.Conventions.Config
{
    [Obsolete("Usarre la classe PrysmianConventionConfigurationSection per la config section")]
    public class PrysmianConventionConfigurationHandler : IConfigurationSectionHandler
    {
        public static readonly string SectionName = "PrysmianConventionConfiguration";

        public object Create(object parent, object configContext, XmlNode section)
        {
            var attrs = section.Attributes;

            if (attrs == null)
            {
                throw new ConfigurationErrorsException("No attributes found in PrysmianConventionConfigurationHandler");
            }

            try
            {
                var res = new PrysmianConventionCheckerConfig(
                    attrs["EmailDomains"].Value.Split(',').ToList(),
                    attrs["ConventionCode"].Value
                );
                return res;
            }
            catch (Exception ex)
            {
                throw new ConfigurationErrorsException(string.Format("Cannot find attributes provided in the section PrysmianConventionConfigurationHandler: {0}", ex));
            }
        }
    }
}