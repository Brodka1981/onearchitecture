using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;
using Aruba.Interfaces.Notifications.Model.Extensions;
using System.Collections.Generic;
using Aruba.Interfaces.Notifications.Model.TemplateParser;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Validation;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Business.Notifications.Model.DeliveryProvider;
using Newtonsoft.Json.Linq;
using Aruba.Business.Notifications.Model.Common;
using System.Text.RegularExpressions;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class PostNotificationTemplateInternalValidator : ApiControllerValidatorBase<DTO.PostNotificationTemplateInternal>
    {
        public PostNotificationTemplateInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostNotificationTemplateInternal body)
        {
            Validate(body, noteMandatory: true, validateTemplateContent: true);
        }

        public void Validate(DTO.PostNotificationTemplateInternal body, bool noteMandatory, bool validateTemplateContent)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (body.NotificationID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_NOTIFICATION_ID);

            if (body.ChannelID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_CHANNEL_ID);

            if (body.LanguageID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_LANGUAGE_ID);

            if (DeliveryChannels.Push != (DeliveryChannels)body.ChannelID &&
                    (string.IsNullOrWhiteSpace(body.TemplateTitle) || body.TemplateTitle.Length > 1000))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_TEMPLATE_TITLE);

            if (string.IsNullOrWhiteSpace(body.TemplateContent))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_TEMPLATE_CONTENT);

            if (noteMandatory && string.IsNullOrWhiteSpace(body.Note))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_EMPTY_NOTE);

            if (!string.IsNullOrWhiteSpace(body.Note) && body.Note.Length > 250)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_NOTE_TOO_LONG);

            if (body.Attachments != null)
                body.Attachments.ForEach(a => AttachmentsHelper.ValidateAttachment(a));

            if (validateTemplateContent)
            {
                var readModel = new NOTIFICATIONV2_ReadModelInterface(null);
                var notification = readModel.GetNotification(body.NotificationID);
                var parameters = notification.Parameters.Select(p => p.ParameterName).ToArray();

                if (DeliveryChannels.Push == (DeliveryChannels)body.ChannelID &&
                        body.LanguageID == NotificationLanguagesConstants.DefaultLanguageId)
                {
                    MessageCode errorMessageCode;
                    if (!FCMPayloadContentValidation.ValidatePushChannelJsonContent(body.TemplateContent, out errorMessageCode))
                    {
                        throw new WorkflowOperationException(errorMessageCode);
                    }
                }
                else
                {
                    if (!ValidateTemplate(body.TemplateContent, parameters, readModel))
                    {
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_TEMPLATE_CONTENT);
                    }
                }
            }
        }

        private static bool ValidateTemplate(string template,
            IEnumerable<string> parameters,
            NOTIFICATIONV2_ReadModelInterface readModelInterface)
        {
            try
            {
                var parsingContext = ParsingContext.New()
                    .AddAllKnownParsers()
                    .WithDefaultLastChanceParsers()
                    .Build();
                var templateReader = new TemplateReader(parsingContext, template);
                var root = templateReader.BuildTemplateTree();

                var validationContext = new ArubaValidationContext(parameters, readModelInterface);
                var validationVisitor = new ValidationVisitor(validationContext);

                root.Accept(validationContext, validationVisitor);
                return validationVisitor.IsValidTemplate;
            }
            catch (TemplateFormatException)
            {
                return false;
            }
        }

        static class FCMPayloadContentValidation
        {
            private static readonly string[] AllowedMessageKeys = 
                new[] { "data", "notification", "android", "apns", "webpush" };

            public static bool ValidatePushChannelJsonContent(string content, out MessageCode errorMessageCode)
            {
                errorMessageCode = null;

                try
                {
                    //remove all parameters to correctly validate content
                    content = NotificationsRegexes.ParametersRegex.Replace(content, string.Empty);

                    var root = JsonSerializer.StringToObject<JObject>(content);

                    var containsOnlyValidProperties = 
                        root.Children<JProperty>()
                            .All(p => AllowedMessageKeys.Contains(p.Name));
                    if (!containsOnlyValidProperties)
                    {
                        errorMessageCode = MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_FCM_ROOT_CONTAINS_UNKNOWN_PROPERTIES;
                        return false;
                    }

                    return true;
                }
                catch
                {
                    errorMessageCode = MC.MessageCodes.VLD_NOTIFICATION_NOTIFICATION_TEMPLATE_BAD_FCM_ROOT;
                    return false;
                }
            }
        }
    }
}