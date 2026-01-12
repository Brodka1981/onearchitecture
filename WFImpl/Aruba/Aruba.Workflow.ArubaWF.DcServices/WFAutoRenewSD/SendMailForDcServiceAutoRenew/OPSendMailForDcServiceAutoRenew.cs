using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Net.Mail;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.IO;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD
{
    public class OPSendMailForDcServiceAutoRenew : OperationBase<DTO.SendMailForDcServiceAutoRenewParameter, DTO.PostNotificationEvent, NullWorkflowOperationValidator<DTO.SendMailForDcServiceAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForDcServiceAutoRenew(DTO.SendMailForDcServiceAutoRenewParameter parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var companyCode = "ARUBA";
                var brandCode = "Aruba";
                var custReadModelInterface = new CUST_ReadModelInterface(UserContext);                

                //set NotificationTypeId
                int notificationTypeId = (int)Parameter.NotificationType;

                var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(Parameter.CustomerID);

                if (anagraphicData == null || anagraphicData.Anagrafica == null)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CUSTOMERID_NOT_FOUND.AddPar(Parameter.CustomerID));
                }

                var deliveryData = new List<DTO.PostDeliveryData>();
                deliveryData.Add(new DTO.PostDeliveryData
                {
                    ChannelID = 1,
                    Recipient = anagraphicData.Anagrafica.Email,
                    ID = Guid.NewGuid()
                });
                
                //Built deliveryData
                var notificationEvent = new DTO.PostNotificationEvent();
                notificationEvent.CompanyCode = companyCode;
                notificationEvent.BrandCode = brandCode;
                notificationEvent.NotificationTypeID = notificationTypeId;
                notificationEvent.DeliveryData = deliveryData;
                notificationEvent.NotificationEventParameters = Parameter.NotificationEventParameters;

                notificationEvent.UniqueContextCode = Parameter.UniqueContextCode;
                notificationEvent.Username = UserContext.UserName;
                notificationEvent.UserID = Parameter.CustomerID;
                notificationEvent.ServiceID = Parameter.ServiceId;
                notificationEvent.ServiceTypeID = (int)Parameter.ServiceType;
                Result = notificationEvent;

            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SEND_MAIL_FAILED,e);
            }
        }

        public override void Reverse()
        {

        }

    }
}
