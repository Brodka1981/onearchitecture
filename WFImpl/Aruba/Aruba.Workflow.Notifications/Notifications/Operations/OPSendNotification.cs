using Aruba.Interfaces.Notifications.Model;
using Aruba.Workflow.Notifications.Notifications.SendNotificationSupport;
using System.Collections.Generic;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPSendNotification : OPSendNotificationBase<DTO.OPSendNotification>
    {
        private NOTIFICATIONV2_ModelInterface _model;

        public OPSendNotification(DTO.OPSendNotification parameter) : base(parameter)
        { }

        public override void Run()
        {
            _model = new NOTIFICATIONV2_ModelInterface(UserContext);

            var deliveryData = _model.GetSendingDeliveryData(Parameter.DeliveryDataID.Value);

            if (deliveryData == null)
            {
                /* DeliveryData probably removed by Sync */
                Result = new RM.WFSendNotificationResult
                {
                    Success = false
                };
                return;
            }
            var notificationParameters = _model.GetNotificationParameters(Parameter.NotificationEventID.Value);
            Parameter.Retries = deliveryData.Retries;
            Parameter.MaxRetries = deliveryData.MaxRetries;
            Parameter.TemplatedTitle = deliveryData.NotRenderedTemplatedTitle;
            Parameter.TemplatedContent = SystemParameterParser.Execute(deliveryData.NotRenderedTemplatedContent);
            Parameter.MessageFormatId = deliveryData.FormatID;
            Parameter.Sender = deliveryData.Sender;
            Parameter.Recipient = deliveryData.Recipient;
            Parameter.Parameters = notificationParameters;
            Parameter.Attachments = deliveryData.Attachments;
            Parameter.CertificationType = deliveryData.CertificationType;
            Parameter.LanguageIsoCode = deliveryData.LanguageIsoCode;
            Parameter.BaseTemplatedContent = GetParsedBaseTemplateContent(deliveryData, notificationParameters);
            Parameter.ReplyTo = deliveryData.ReplyTo;

            DecryptObfuscatedParameters(Parameter.Parameters);

            base.Run();
        }

        private string GetParsedBaseTemplateContent(RM.SendingDeliveryData deliveryData, List<RM.NotificationParameter> NotificationParameters)
        {
            var baseTemplate = DynamicParameterParser.Execute(deliveryData.BaseTemplatedContent, NotificationParameters, deliveryData.ChannelID);
            baseTemplate = SystemParameterParser.Execute(baseTemplate);
            return baseTemplate;
        }

        private void DecryptObfuscatedParameters(List<RM.NotificationParameter> parameters)
        {
            foreach (var p in parameters)
            {
                if (p.ToObfuscate)
                {
                    var secureString = new SecureString() { IsCrypted = true };
                    secureString.SetClearTextValue(p.ParameterValue);
                    p.ParameterValue = secureString.GetClearTextValue();
                }
            }
        }

        protected override ISendNotificationOperationsEventListener GetOperationsEventListener()
        {
            return new DefaultSendNotificationOperationsEventListener(
                    model: _model,
                    wfParameter: Parameter,
                    parentWorkflow: ParentWorkflow);
        }
    }
}
