using Aruba.Business.Notifications.Model.Common;
using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Notifications.Notifications.SendNotificationSupport;
using DTO = Aruba.Business.Notifications.Model.DTO;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using XML = Aruba.Interfaces.Notifications.Model.XMLParameters;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPSendNotificationTemplate : OPSendNotificationBase<DTO.OPSendNotificationTemplate>
    {
        NOTIFICATIONV2_ModelInterface _model;

        public OPSendNotificationTemplate(DTO.OPSendNotificationTemplate parameter) : base(parameter)
        { }

        public override void Run()
        {
            _model = new NOTIFICATIONV2_ModelInterface(UserContext);

            if (Parameter.ChannelID != (int)DeliveryChannels.Push)
            {
                //master template
                if (Parameter.MasterTemplateID != null)
                {

                    var masterTemplate = _model.GetMasterTemplate(Parameter.MasterTemplateID);
                    if (masterTemplate == null)
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_NON_EXISTING_MASTER_TEMPLATE);
                    if (string.IsNullOrEmpty(masterTemplate.TemplateContent))
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_MASTER_TEMPLATE_BAD_TEMPLATE_CONTENT);

                    Parameter.BaseTemplatedContent = masterTemplate.TemplateContent;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(Parameter.LanguageIsoCode))
                {
                    //not default language
                    if (Parameter.NotificationID > 0)
                    {
                        var defaultTemplate =
                            _model.GetNotificationTemplate(
                                Parameter.NotificationID,
                                NotificationLanguagesConstants.DefaultLanguageId,
                                (int)DeliveryChannels.Push);

                        Parameter.BaseTemplatedContent = defaultTemplate?.TemplateContent;
                    }
                }

                var pushRecipient = new XML.PushRecipient(RecipientTypes.TYPE_TOKEN, Parameter.Recipient);
                Parameter.Recipient = XMLHelper.ToXml(pushRecipient);
            }

            base.Run();
        }

        protected override ISendNotificationOperationsEventListener GetOperationsEventListener()
        {
            return null;
        }
    }
}
