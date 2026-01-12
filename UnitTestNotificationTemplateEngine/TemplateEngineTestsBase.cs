using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.TemplateParser;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering.Output;
using System.Collections.Generic;
using System.Text;

namespace UnitTestNotificationTemplateEngine
{
    public abstract class TemplateEngineTestsBase
    {
        protected TreeNode BuildTemplateTree(string template)
        {
            var parsingContext = ParsingContext.New()
                .AddAllKnownParsers()
                .WithDefaultLastChanceParsers()
                .Build();
            var templateReader = new TemplateReader(parsingContext, template);

            return templateReader.BuildTemplateTree();
        }

        protected string RenderNotificationTemplate(string template,
           IList<NotificationParameter> parameters = null,
           IDictionary<string, string> snippets = null,
           string preferredCultureIsoCode = null,
           IEnumerable<string> cultureIsoCodes = null,
           EscapeKind escapeKind = EscapeKind.None)
        {
            var root = BuildTemplateTree(template);
            return RenderNotificationTemplate(root, parameters, snippets, 
                preferredCultureIsoCode, cultureIsoCodes, escapeKind);
        }

        protected string RenderNotificationTemplate(TreeNode root,
           IList<NotificationParameter> parameters = null,
           IDictionary<string, string> snippets = null,
           string preferredCultureIsoCode = null,
           IEnumerable<string> cultureIsoCodes = null,
           EscapeKind escapeKind = EscapeKind.None)
        {
            var sb = new StringBuilder();
            var renderingContext = new RenderingContext(
                parameters,
                snippets,
                output: new StringBuilderRenderingOutput(sb),
                parameterConverter: new DefaultParameterConverter()          
            );
            renderingContext.ValueCastingIssuesAsError = true;
            renderingContext.PreferredCultureIsoCode = preferredCultureIsoCode;
            renderingContext.CulturesIsoCodes = cultureIsoCodes;
            renderingContext.EscapeKind = escapeKind;
            renderingContext.ParameterFormatter = new DefaultParameterFormatter(renderingContext);

            var renderer = new RenderingVisitor(renderingContext,
                renderObfustacatedParametersValues: true);
            root.Accept(renderingContext, renderer);
            return sb.ToString();
        }
    }
}
