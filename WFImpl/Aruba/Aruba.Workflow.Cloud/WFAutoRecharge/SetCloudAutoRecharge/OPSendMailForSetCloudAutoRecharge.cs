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

namespace Aruba.Workflow.Cloud
{
    public class OPSendMailForSetCloudAutoRecharge : OperationBase<DTO.SendMailForSetCloudAutoRechargeParameter, DTO.PostNotificationEvent, NullWorkflowOperationValidator<DTO.SendMailForSetCloudAutoRechargeParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForSetCloudAutoRecharge(DTO.SendMailForSetCloudAutoRechargeParameter parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var companyCode = "ARUBA";
                var brandCode = "Aruba";
                var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
                var cloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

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

                var cloudComputingService = cloudReadModelInterface.GetCloudComputingByServiceID(Parameter.CloudComputingID);
                var companyID = cloudComputingService.ParentCompanyId ?? cloudComputingService.CompanyID.Value;
                var companySettings = cloudReadModelInterface.GetCloudCompanySettings(companyID);

                //Built deliveryData
                var notificationEvent = new DTO.PostNotificationEvent();
                notificationEvent.CompanyCode = companyCode;
                notificationEvent.BrandCode = brandCode;
                notificationEvent.NotificationTypeID = notificationTypeId;
                notificationEvent.DeliveryData = deliveryData;                
                notificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                {
                    new DTO.PostNotificationEventParameter() { Name = "USERNAME", Value = Parameter.UserName },
                    new DTO.PostNotificationEventParameter() { Name = "COMPANY_SIGNATURE", Value = companySettings.CompanyEmailSignature },
                    new DTO.PostNotificationEventParameter() { Name = "COMPANY_MAIN_WEBSITE", Value = companySettings.CompanyMainWebSite }                    
                };

                notificationEvent.Username = UserContext.UserName;                
                notificationEvent.UserID = Parameter.CustomerID;
                notificationEvent.ServiceID = Parameter.CloudComputingID;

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
