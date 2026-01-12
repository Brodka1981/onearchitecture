using Aruba.Business.Notifications.Model.DTO;
using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering;

namespace Aruba.Workflow.Notifications.Notifications.SendNotificationSupport
{
    public sealed class MailSMSChannelsSendNotificationOperations
        : SendNotificationOperations
    {
        public MailSMSChannelsSendNotificationOperations(
            NOTIFICATIONV2_ModelInterface model,
            OPSendNotificationBase wfParam,
            ISendNotificationOperationsEventListener eventListener = null)
            : base(model, wfParam, eventListener)
        {
        }

        protected override TemplateParsingResult ExpandTemplateContent(TemplateParsingResult title, TemplateParsingResult content)
        {
            var expandedTemplate = ExpandTemplateContent(content.RenderedTemplate);
            var expandedTemplateWithObfuscatedParameter = ExpandTemplateContent(content.RenderedTemplateWithObfuscatedParamters);
            return new TemplateParsingResult(expandedTemplate, expandedTemplateWithObfuscatedParameter);
        }

        private string ExpandTemplateContent(string content)
        {
            //BaseTemplatedContent will eventually contain the master template text
            if (string.IsNullOrEmpty(Parameter.BaseTemplatedContent))
                return content;

            return Parameter.BaseTemplatedContent.Replace("{CONTENT}", content);
        }

        protected override EscapeKind GetParametersEscapeKind()
        {
            return
                ((MessageFormats)Parameter.MessageFormatId) == MessageFormats.Html ?
                    EscapeKind.Html : EscapeKind.None;
        }
    }
}
