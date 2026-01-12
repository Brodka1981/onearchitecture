using System.Collections.Generic;
using System.Linq;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Validation
{
    public sealed class ArubaValidationContext : ValidationContext
    {
        readonly NOTIFICATIONV2_ReadModelInterface _readModelInterface;

        public ArubaValidationContext(IEnumerable<string> notificationParameters,
            NOTIFICATIONV2_ReadModelInterface readModelInterface)
            : base(notificationParameters, null)
        {
            _readModelInterface = readModelInterface;
        }

        public override bool SnippetExists(string snippetName)
        {
            return _readModelInterface.GetSnippetsByName(new[] { snippetName }).Any();
        }
    }
}
