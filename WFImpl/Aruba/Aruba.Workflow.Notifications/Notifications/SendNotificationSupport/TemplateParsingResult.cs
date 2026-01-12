namespace Aruba.Workflow.Notifications.Notifications.SendNotificationSupport
{
    public sealed class TemplateParsingResult
    {
        public string RenderedTemplate { get; }
        public string RenderedTemplateWithObfuscatedParamters { get; }

        public TemplateParsingResult(string renderedTemplate,
            string renderedTemplateWithObfuscatedParameters)
        {
            RenderedTemplate = renderedTemplate;
            RenderedTemplateWithObfuscatedParamters = renderedTemplateWithObfuscatedParameters;
        }
    }
}
