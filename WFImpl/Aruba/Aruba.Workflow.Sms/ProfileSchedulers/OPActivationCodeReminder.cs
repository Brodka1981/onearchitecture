using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;

namespace Aruba.Workflow.Sms
{
    public class OPActivationCodeReminder : OperationBase<bool, ProfileSchedulerResult, NullWorkflowOperationValidator<bool>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPActivationCodeReminder(bool parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var readModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

                var maxDaysFromPayment = 30;// è il limite massimo di giorni dal pagamento da considerare per l'invio notifica
                var daysFromLastMail = 7; //sono i giorni da aspettare dall'ultimo invio della notifica
                //Quindi se imposto @MaxGiorniDaPagamento = 25 e @GiorniDaUltimoInvio = 7,
                //manderà una email a 7, 14, 21 giorni, sempre che la console sia attiva tutti i giorni

                //Seleziona gli ordini sms pagati ma con profilo non valido (mancato utilizzo activationcode o mancato invio documenti via fax)
                var profiles = readModelInterface.GetTrendooProfilesForActivationReminder(maxDaysFromPayment, daysFromLastMail);

                bool finalSuccess = true;
                string finalErrorMsg = null;

                var result = new ProfileSchedulerResult();

                foreach (var profile in profiles)
                {
                    bool notificationSmsSuccess = false;
                    string notificationSmsErrorMessage = "";

                    try
                    {
                        var idOrdine = profile.IDOrdine == null ? "?" : ((int)profile.IDOrdine).ToString();
                        var dataOrdine = profile.DataOrdine == null ? "?" : ((DateTime) profile.DataOrdine).ToString("dd/MM/yyyy");
                        var eventParameters = new List<PostNotificationEventParameter>
                        {
                            new PostNotificationEventParameter { Name = "IDORDINE", Value = idOrdine.ToString() },
                            new PostNotificationEventParameter { Name = "DATAORDINE", Value = dataOrdine },
                            new PostNotificationEventParameter { Name = "PROFILENAME", Value = profile.ProfileName }
                        };

                        var notificationEvent = new PostNotificationEvent
                        {
                            CompanyCode = "ARUBA",
                            BrandCode = "Aruba",
                            ContractCode = null,
                            LanguageID = 1,
                            Username = profile.Email,
                            UserID = 0,
                            NotificationTypeID = (int)NotificationType.SMS_Send_Activation_Code_Reminder,
                            NotificationEventParameters = eventParameters,
                            DeliveryData = new List<PostDeliveryData>
                            {
                                new PostDeliveryData
                                {
                                    ID = Guid.NewGuid(),
                                    ChannelID = (int)Business.DTO.Enums.DeliveryChannel.Mail,
                                    Recipient = profile.Email
                                }
                            }
                        };

                        var notificationSms = new OPSendNotificationEvent(notificationEvent);
                        notificationSms.Run();

                        var resultDelivery = notificationSms.Result.DeliveryData.First();
                        if (resultDelivery.Success)
                        {
                            notificationSmsSuccess = true;

                            var modelInterface = new TECHNO_SERV_ModelInterface(UserContext);
                            modelInterface.UpdateSmsActivationCodeReminder(profile.IDSmsMobyt);
                        }
                    }
                    catch (WorkflowOperationException wex)
                    {
                        notificationSmsErrorMessage = wex.ToString();
                        notificationSmsSuccess = false;
                    }
                    catch (Exception e)
                    {
                        notificationSmsErrorMessage = e.ToString();
                        notificationSmsSuccess = false;
                    }

                    if (!notificationSmsSuccess)
                    {
                        if (!string.IsNullOrEmpty(finalErrorMsg))
                            finalErrorMsg += ", " + Environment.NewLine;
                        finalErrorMsg += string.Format("Profile: {0} - {1}, Error: {2}", profile.IDSmsMobyt, profile.ProfileName, notificationSmsErrorMessage);
                    }

                    finalSuccess = finalSuccess && notificationSmsSuccess;

                    result.ProcessedProfiles.Add(new ProfileSchedulerResult.ProfileInfo
                    {
                        ProfileName = profile.ProfileName,
                        SmsMobytId = profile.IDSmsMobyt,
                        Success = notificationSmsSuccess,
                        Error = notificationSmsErrorMessage
                    });
                }

                Result = result;

                if (!finalSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_ACTIVATIONREMINDER_SENDMAIL_FAILED, finalErrorMsg);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_ACTIVATIONREMINDER_SENDMAIL_FAILED, e);
            }
        }

        public override void Reverse()
        {
            
        }
    }
}