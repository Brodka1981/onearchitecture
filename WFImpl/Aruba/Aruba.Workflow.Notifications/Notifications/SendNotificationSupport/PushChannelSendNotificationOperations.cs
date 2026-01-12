using Aruba.Business.Notifications.Model.DTO;
using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.Interfaces.DeliveryProvider.PushProvider;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering;
using Aruba.Interfaces.Notifications.Model.XMLParameters;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Aruba.Workflow.Notifications.Notifications.SendNotificationSupport
{
    public sealed class PushChannelSendNotificationOperations : SendNotificationOperations
    {
        public PushChannelSendNotificationOperations(
            NOTIFICATIONV2_ModelInterface model, 
            OPSendNotificationBase wfParam, 
            ISendNotificationOperationsEventListener eventListener = null) 
            : base(model, wfParam, eventListener)
        {
        }

        private string ExpandTemplateContent(string title, string content)
        {
            //if delivery channel is push the BaseTemplatedContent will eventually contain the master json
            JObject baseJson = null;
            JObject langSpecificJson = null;

            if (!string.IsNullOrEmpty(Parameter.BaseTemplatedContent))
            {
                baseJson = JsonSerializer.StringToObject<JObject>(Parameter.BaseTemplatedContent);
            }

            if (JsonSerializer.IsValidJson(content))
            {
                langSpecificJson = JsonSerializer.StringToObject<JObject>(content);
            }
            else
            {
                var langSpecJsonText =
                    $"{{ \"notification\": {{ \"title\": {JsonConvert.ToString(title)}, \"body\": {JsonConvert.ToString(content)} }} }}";
                langSpecificJson = JsonSerializer.StringToObject<JObject>(langSpecJsonText);
            }

            if (baseJson != null)
            {
                baseJson.Merge(
                    langSpecificJson,
                    new JsonMergeSettings
                    {
                        MergeArrayHandling = MergeArrayHandling.Replace,
                        MergeNullValueHandling = MergeNullValueHandling.Merge
                    });
            }
            else
            {
                baseJson = langSpecificJson;
            }

            return baseJson.ToString();
        }

        protected override TemplateParsingResult ExpandTemplateContent(TemplateParsingResult title, 
            TemplateParsingResult content)
        {
            var expandedTemplate = 
                ExpandTemplateContent(title.RenderedTemplate, 
                content.RenderedTemplate);

            var expandedTemplateWithObfuscatedParameters = 
                ExpandTemplateContent(title.RenderedTemplateWithObfuscatedParamters, 
                content.RenderedTemplateWithObfuscatedParamters);

            return new TemplateParsingResult(expandedTemplate, expandedTemplateWithObfuscatedParameters);
        }

        public override void ProcessSendResult(SendResult sendResult)
        {
            var recipient = XMLHelper.ParseXml<PushRecipient>(Parameter.Recipient);
            if (sendResult.Success)
            {
                if (!recipient.IsTopic())
                {
                    Model.UpdateUserDeviceLastAccess(serviceTypeID: Parameter.ServiceTypeID, deviceID: recipient.Value);
                }
            }
            else
            {
                //unregister devices if needed..
                var fcmError = sendResult.Error as FCMError;
                if (fcmError != null)
                {
                    if (fcmError.IsUnregisteredTokenError() && !recipient.IsTopic())
                    {
                        try
                        {
                            Model.DisconnectDevice(checkScope: false, serviceTypeID: Parameter.ServiceTypeID, deviceID: recipient.Value);                            
                        }
                        catch(WorkflowOperationException wef)
                        {                                                        
                            if (wef.MessageCode.Code != MessageCodes.VLD_NOTIFICATION_NON_EXISTING_CONNECTED_USERDEVICES.Code)
                                throw;
                        }
                    }
                }
            }

            base.ProcessSendResult(sendResult);
        }

        protected override bool IsErrorThatBlocksRetries(DeliveryProviderError deliveryProviderError)
        {
            var fcmError = deliveryProviderError as FCMError;
            if (fcmError != null)
            {
                //se il token non esiste è inutile ritentare l'invio
                if (fcmError.IsUnregisteredTokenError())
                {
                    return true;
                }
            }

            return false;
        }

        protected override EscapeKind GetParametersEscapeKind()
        {
            return EscapeKind.Json;
        }
    }
}
