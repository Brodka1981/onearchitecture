using System.Collections.Generic;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors
{
    public class VisitingContext
    {
        public bool ValueCastingIssuesAsError { get; set; }
        public string PreferredCultureIsoCode { get; set; }
        public IEnumerable<string> CulturesIsoCodes { get; set; }
    }
}
