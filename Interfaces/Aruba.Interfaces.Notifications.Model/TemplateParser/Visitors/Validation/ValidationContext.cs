using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Validation
{
    public class ValidationContext : VisitingContext
    {
        readonly IEnumerable<string> _notificationSnippets;
        readonly IEnumerable<string> _notificationParameters;

        public ValidationContext(IEnumerable<string> notificationParameters,
            IEnumerable<string> notificationSnippets)
        {
            _notificationParameters = notificationParameters ?? Enumerable.Empty<string>();
            _notificationSnippets = notificationSnippets ?? Enumerable.Empty<string>();
        }

        public virtual bool ParameterExists(string parameterName)
        {            
            return _notificationParameters.Any(p =>
                p.Equals(parameterName, StringComparison.OrdinalIgnoreCase));
        }

        public virtual bool SnippetExists(string snippetName)
        {
            return _notificationSnippets.Contains(snippetName);
        }
    }
}
