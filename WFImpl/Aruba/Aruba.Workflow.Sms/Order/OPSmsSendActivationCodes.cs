using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.WFNotification;
using System.Configuration;
using System.Text.RegularExpressions;
using Aruba.Interfaces.Helpers.NV3;
using Aruba.Business.DTO.Enums;

namespace Aruba.Workflow.Sms
{
    public class OPSmsSendActivationCodes : OperationBase<DTO.WFSmsSendActivationCodes_Request, RM.WFSmsSendActivationCodes_Response, NullWorkflowOperationValidator<DTO.WFSmsSendActivationCodes_Request>>
    {
        private NotificationApiClient notificationApiClient;

        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPSmsSendActivationCodes(DTO.WFSmsSendActivationCodes_Request parameter) : base(parameter) { }

        public override void Run()
        {
            string languageIsoCode = "IT";
            try
            {
                notificationApiClient = new NotificationApiClient(base.ClientIP);
                var maxAttemps = Parameter.MaxAttemps ?? 0;
                if (Parameter.MaxAttemps == null)
                {
                    if (!int.TryParse(ConfigurationManager.AppSettings["SmsActivationNumberMaxAttemps"], out maxAttemps))
                    {
                        throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SENDACTIVATIONCODE_FAILED, "parameter MaxAttemps not in config");
                    }
                }
                var SmsActivationNumberSizeAlphaChars = 0;
                if (!int.TryParse(ConfigurationManager.AppSettings["SmsActivationNumberSizeAlphaChars"], out SmsActivationNumberSizeAlphaChars))
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SENDACTIVATIONCODE_FAILED, "parameter SmsActivationNumberSizeAlphaChars not in config");
                }
                var SmsActivationNumberSizeNumbChars = 0;
                if (!int.TryParse(ConfigurationManager.AppSettings["SmsActivationNumberSizeNumbChars"], out SmsActivationNumberSizeNumbChars))
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SENDACTIVATIONCODE_FAILED, "parameter SmsActivationNumberSizeNumbChars not in config");
                }


                var technoServ = new TECHNO_SERV_ReadModelInterface(UserContext);
                var technoCust = new CUST_ReadModelInterface(UserContext);
                var result = new RM.WFSmsSendActivationCodes_Response();

                var profilesSms = technoServ.GetTrendooProfilesToSendActivationCode(maxAttemps);

                var finalSuccess = true;
                string finalErrorMsg = null;

                foreach (var profile in profilesSms)
                {
                    var notificationSmsSuccess = false;
                    var notificationSmsErrorMessage = "";
                    var notificationSmsMessage = string.Empty;

                    try
                    {
                        if (profile.IDAnagrafica == null)
                        {
                            throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SENDACTIVATIONCODE_FAILED, "IDAnagrafica is null");
                        }
                        int idAnagrafica = profile.IDAnagrafica ?? -1;

                        var activationCodes = "";

                        if (string.IsNullOrEmpty(profile.ActivationCode))
                        {
                            activationCodes = RandomAlfaNum(SmsActivationNumberSizeAlphaChars, SmsActivationNumberSizeNumbChars);
                            technoServ.UpdateSmsActivationCodes(profile.IDSmsMobyt, activationCodes);
                        }
                        else
                        {
                            activationCodes = profile.ActivationCode;
                        }

                        var anagrafica = technoCust.GetAnagraficaByIDAnagrafica(idAnagrafica);
                        var cellNumber = anagrafica.Cell.RemoveWhitespacesSmart();
                        var phoneNumber = anagrafica.Telefono.RemoveWhitespacesSmart();

                        //ad prefix IT
                        if (!string.IsNullOrEmpty(cellNumber) && !cellNumber.StartsWith("+"))
                        {
                            cellNumber = "+39" + cellNumber;
                        }

                        if (!string.IsNullOrEmpty(phoneNumber) && !phoneNumber.StartsWith("+"))
                        {
                            phoneNumber = "+39" + phoneNumber;
                        }


                        //If cust hasn't cell number, i try with phone number
                        if (string.IsNullOrEmpty(cellNumber) && !string.IsNullOrEmpty(phoneNumber) && phoneNumber.StartsWith("+393"))
                        {
                            cellNumber = phoneNumber;
                        }

                        if (!Regex.Match(cellNumber, @"^(\+[0-9]{3,30})$").Success)
                        {
                            throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SENDACTIVATIONCODE_FAILED, "Cell number " + cellNumber + " not valid");
                        }
                        if (!cellNumber.StartsWith("+393") && cellNumber.StartsWith("+39"))
                        {
                            throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SENDACTIVATIONCODE_FAILED, "Cell number " + cellNumber + " not a valid italian mobile number");
                        }

                        List<DTO.PostNotificationEventParameter> notificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                                    {
                                        new DTO.PostNotificationEventParameter() {Name = "ACTIVATIONCODE", Value = activationCodes},
                                        new DTO.PostNotificationEventParameter() {Name = "PROFILENAME", Value = profile.ProfileName},
                                    };


                        var notificationResult = SendSmsNotification(cellNumber, languageIsoCode, notificationEventParameters);
                        notificationResult.EnsureSuccess();
                        notificationSmsSuccess = notificationResult.IsSuccess;

                        notificationSmsMessage = notificationResult.ResultSuccess?.Message;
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

                    //setting flags and 'TentativiInvioActivationCode'
                    technoServ.UpdateFlagsActivationCodes(profile.IDSmsMobyt, notificationSmsSuccess);

                    if (!notificationSmsSuccess)
                    {
                        if (!string.IsNullOrEmpty(finalErrorMsg))
                            finalErrorMsg += ", " + Environment.NewLine;
                        finalErrorMsg += string.Format("Profile: {0} - {1}, Error: {2}", profile.IDSmsMobyt, profile.ProfileName, notificationSmsErrorMessage);
                    }

                    finalSuccess = finalSuccess && notificationSmsSuccess;

                    result.ProfileProcessed.Add(new RM.WFSmsSendActivationCodes_Response.WFSmsSendActivationCodes_Response_ProfilesProcessed()
                    {
                        IDLogin = profile.IDLogin ?? 0,
                        IDSmsMobyt = profile.IDSmsMobyt,
                        UsernameMobyt = profile.ProfileName,
                        Error = notificationSmsErrorMessage,
                        Success = notificationSmsSuccess,
                        NotificationMessage = notificationSmsMessage
                    });
                }

                Result = result;

                if (!finalSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_SENDACTIVATIONCODE_FAILED, finalErrorMsg);
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_INTERNAL_PAYMENT_NOTIFICATION_FAILURE)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {

        }


        private string RandomAlfaNum(int sizeA, int sizeN)
        {
            Random random = new Random();
            StringBuilder builder = new StringBuilder();
            var a = System.Linq.Enumerable.Range(0, sizeA).Select(c => (char)random.Next('A', 'Z' + 1)).ToArray();
            var n = System.Linq.Enumerable.Range(0, sizeN).Select(c => (char)random.Next('0', '9' + 1)).ToArray();
            builder.Append(a);
            builder.Append(n);
            return builder.ToString();
        }

        private ApiResult<SendNotificationResponse> SendSmsNotification(string mobileNumber, string langIsoCode, List<DTO.PostNotificationEventParameter> parameters)
        {
            SendNotificationRequest requestSendNotification = new SendNotificationRequest(
                        NV3ServiceType.Sms,
                        NV3NotificationType.SmsActivationCodes,
                        langIsoCode);

            requestSendNotification.AddRecipent(mobileNumber, Recipient.AddressTypes.Phone);
            parameters.ForEach(parameter => requestSendNotification.AddParameter(parameter.Name, parameter.Value));
            return notificationApiClient.SendNotification(requestSendNotification);
        }
    }
}
