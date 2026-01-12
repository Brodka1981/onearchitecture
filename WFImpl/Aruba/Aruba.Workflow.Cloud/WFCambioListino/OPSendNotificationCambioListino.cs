using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Cloud
{
    public class OPSendNotificationCambioListino : OperationBase<DTO.NotificationCambioListino, DTO.CambioListinoNotificationResult, NullWorkflowOperationValidator<DTO.NotificationCambioListino>>
    {
        public OPSendNotificationCambioListino(DTO.NotificationCambioListino parameter) : base(parameter)
        {
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public int StartIndex { get; set; }

        public override void Run()
        {
            if (Result == null)
            {
                Result = new DTO.CambioListinoNotificationResult();
                Result.NotificationsSent = new Dictionary<int, string>();
                Result.TotalNotificationsToSend = Parameter.Contracts.Count;
                StartIndex = 0;
            }
            else
            {
                StartIndex = Result.NotificationsSent.Count();
            }
            
            try
            {
                for (int i = StartIndex; i < Parameter.Contracts.Count; i++)
                {
                    DTO.ContractCambioListino contract = Parameter.Contracts[i];

                    string langCode = contract.Language == "it" ? "it" : "en";
                    string bodyText = langCode == "it" ? Parameter.AdditionalTextIT : Parameter.AdditionalTextEN;

                    var recipients = new List<NTF.Recipient>
                    {
                        new NTF.Recipient(contract.Email, NTF.AddressTypes.Mail)
                    };

                    var parameters = new List<NTF.Parameter>
                    {
                        new NTF.Parameter("CONTRACTCODE", contract.ContractCode),
                        new NTF.Parameter("BODYTEXT", bodyText),
                    };

                    NTF.NotificationsCaller.SendNotification(
                        NTF.ServiceTypes.CommercialContract,
                        NTF.NotificationTypes.CambioListino,
                        recipients: recipients,
                        parameters: parameters,
                        languageIsoCode: langCode,  /* lingua del template */
                        additionalInfo: new NTF.AdditionalInfo{  ContractCode = contract.ContractCode  }
                    );

                    Result.NotificationsSent.Add(i, $"{contract.ContractCode}_{contract.Email}");
                }

            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_POST_NOTIFICATION_CAMBIO_LISTINO)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }
    }

    
}
