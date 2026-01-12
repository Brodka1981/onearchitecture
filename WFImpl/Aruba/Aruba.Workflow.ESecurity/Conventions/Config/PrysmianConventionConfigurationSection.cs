using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.Conventions.Config
{
    [Obsolete("Utilizzare le funzionalità del CommonService")]
    public class PrysmianConventionConfigurationSection : ConfigurationSection
    {
        public static readonly string Name = "PrysmianConventionConfiguration";

        [ConfigurationProperty("ServiceTypeId", IsRequired = true)]
        public int ServiceTypeId
        {
            get { return (int)this["ServiceTypeId"]; }
            set { this["ServiceTypeId"] = value; }
        }

        [ConfigurationProperty("ConventionCode", IsRequired = true)]
        public string ConventionCode
        {
            get { return (string)this["ConventionCode"]; }
            set { this["ConventionCode"] = value; }
        }

        [ConfigurationProperty("EmailDomains", DefaultValue = "*")]
        [TypeConverter(typeof(CommaDelimitedListConverter<string>))]
        public List<string> EmailDomains
        {
            get { return (List<string>)this["EmailDomains"]; }
            set { this["EmailDomains"] = value; }
        }
    }
}
