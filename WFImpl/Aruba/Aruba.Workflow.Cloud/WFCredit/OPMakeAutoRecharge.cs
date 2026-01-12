using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using System.Globalization;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Cloud
{
    class OPMakeAutoRechargeState
    {
        public int? AutoRechargeOrderID { get; set; }
    }

    public class OPMakeAutoRecharge : OperationBase<DTO.CloudAutoRechargeRequest, ReadModel.CloudAutoRechargeResponse, NullWorkflowOperationValidator<DTO.CloudAutoRechargeRequest>>
    {
        private const string OperationName = "AutoRicarica";

        private DTO.CloudAutoRechargeRequest request;
        private OPMakeAutoRechargeState state;

        private TECHNO_CLOUD_ReadModelInterface technoCloudReadModelInterface;
        private TECHNO_CUST_ReadModelInterface tecnoCustReadModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;
        private TECHNO_CLOUD_ModelInterface technoCloudModelInterface;

        private CloudComputing cloudComputing;

        private List<MessageCode> notRetryMessageCodes;
        private List<MessageCode> alertUserMessageCodes;

        StringBuilder resultMessages;

        public OPMakeAutoRecharge(DTO.CloudAutoRechargeRequest parameter) : base(parameter) { }

        public override bool CanReverse => false;

        public override bool CanRetry => true;

        public override void Reverse() { /*Nothing to do*/ }

        /// <summary>
        /// Used to set up error message code to handle in Run() function
        /// </summary>
        private void InitHandledMessageCodes()
        {
            this.notRetryMessageCodes = new List<MessageCode>()
            {
                MessageCodesCloud.ERR_CLOUD_AUTORECHARGE_NOT_ENABLED,
                MessageCodesCloud.ERR_CLOUD_AVAILABLEBALANCE_GREATERTHAN_LOWCREDITAMOUNTALERT,
                MessageCodesCloud.ERR_CLOUD_AUTORENEW_DISABLED_OR_NOT_EXISTS,
                MessageCodesCloud.ERR_CLOUD_AUTORENEW_NOT_EVADED_RENEW_ORDER
            };

            this.alertUserMessageCodes = new List<MessageCode>()
            {
                MessageCodesCloud.ERR_CLOUD_AUTORENEW_DISABLED_OR_NOT_EXISTS,
                MessageCodesCloud.ERR_CLOUD_AUTORENEW_NOT_EVADED_RENEW_ORDER
            };
        }

        public override void Run()
        {
            resultMessages = new StringBuilder();

            // Retrieve CreditNotificationEventState
            state = GetObjectState<OPMakeAutoRechargeState>();
            request = this.Parameter;

            this.InitHandledMessageCodes();

            if (state == null)
                state = new OPMakeAutoRechargeState();

            //Each WF's operation has a Result
            this.Result = new CloudAutoRechargeResponse();

            technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
            tecnoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(this.UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(this.UserContext);
            technoCloudModelInterface = new TECHNO_CLOUD_ModelInterface(this.UserContext);

            cloudComputing = technoCloudReadModelInterface.GetClodComputingByUserName(request.Username);

            try
            {
                //Make recharge
                var makeAutoRechargeReq = new DTO.MakeCloudAutoRechargeParameter();
                makeAutoRechargeReq.CloudComputingId = cloudComputing.IDCloudComputing;
                makeAutoRechargeReq.OrderId = state.AutoRechargeOrderID;
                makeAutoRechargeReq.SendMail = true;
                var makeAutoRechargeResp = ExecuteWorkflow<DTO.MakeCloudAutoRechargeParameter>("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFMakeCloudAutoRecharge", makeAutoRechargeReq, false);

                //Process result
                ReadModel.MakeCloudAutoRechargeResult wfRes = new MakeCloudAutoRechargeResult();
#if DEBUG
                makeAutoRechargeResp = new MessageBrokerResponse();
                Random rand = new Random();
                makeAutoRechargeResp.Success = rand.Next().IsEven();
                if (!makeAutoRechargeResp.Success)
                {
                    var err = (rand.Next().IsEven()) ? this.notRetryMessageCodes.First() : this.alertUserMessageCodes.First();
                    makeAutoRechargeResp.Error = new WorkflowOperationException(err);
                }
#else
                wfRes = makeAutoRechargeResp.GetResultValue<ReadModel.MakeCloudAutoRechargeResult>();
#endif
                state.AutoRechargeOrderID = wfRes.OrderId;

                if (!makeAutoRechargeResp.Success)
                {
                    throw makeAutoRechargeResp.Error;
                }
            }
            catch (WorkflowOperationException woex)
            {
                HandleAutoRechargeErrors(woex);
            }
            catch (Exception ex)
            {
                var exc = new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CREDITNOTIFICATION_MAKE_AUTORECHARGE.AddPar(ex.Message), ex);
                HandleAutoRechargeErrors(exc);
            }
            finally
            {
                //Set result
                Result.AutoRechargeOrderID = state.AutoRechargeOrderID.Value;
                Result.AutoRechargeAmount = cloudComputing.CreditToAutoRecharge;
                Result.Message = resultMessages.ToString();
                //Set object state
                SetObjectState(state);
            }
        }


        private void HandleAutoRechargeErrors(WorkflowOperationException woex)
        {
            try
            {
                //Get Company Settings
                var companyID = cloudComputing.ParentCompanyId.HasValue ? cloudComputing.ParentCompanyId.Value : cloudComputing.CompanyID.Value;
                var companySettings = technoCloudReadModelInterface.GetCloudCompanySettings(companyID);

                //Get Cloud Contacts 
                var account = tecnoCustReadModelInterface.GetAnagraficaByLoginId(cloudComputing.IDLogin);
                var cloudOwner = technoCloudReadModelInterface.GetCloudOwner(cloudComputing.IDCloudComputing);
                var login = tecnoCustReadModelInterface.GetLoginByLoginId(cloudComputing.IDLogin);
                var anagrafica = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(account.IDAnagrafica);
                var cloudContacts = technoCloudReadModelInterface.GetCustomerCloudDetails(login.Login).GetAwaiter().GetResult();

                var notifyUser = true;
                var emailAddress = !string.IsNullOrEmpty(cloudContacts.Email) ? cloudContacts.Email  : account.Email;
                //Check email if empty warn and exit
                if (string.IsNullOrEmpty(emailAddress))
                {
                    resultMessages.Append("Cannot notify user because no valid email address was found.").AppendLine();
                    notifyUser = false;
                }

               
                var deliveryData = new List<DTO.PostDeliveryData>()
                {
                    new DTO.PostDeliveryData
                    {
                        ChannelID = (int)DeliveryChannel.Mail,
                        Recipient = emailAddress,
                        ID = Guid.NewGuid()
                    }
                };

                //Language
                string cultureCode = CloudHelper.GetCultureCode(cloudOwner.CommLanguage);
                int languageID = custReadModelInterface.GetLanguageId(string.Empty);
                try
                {
                    languageID = custReadModelInterface.GetCustomerLanguageId(account.IDAnagrafica.ToString());
                }
                catch { /*Anagrafica has not DatiAnagraficaAggiuntivi*/ }



                // IF AUTORENEW ERROR, SET WARNING. IF NOT, SEND MAIL ERROR
                if (this.notRetryMessageCodes.Where(m => m.Code == woex.MessageCode.Code).FirstOrDefault() != null)
                {
                    // No retry is required just log. The process Ends (no wf retry).                            
                    resultMessages.AppendFormat("Auto recharge cannot be made because an handled error occurs. Details: '{0}'", woex.Message).AppendLine();

                    if (this.alertUserMessageCodes.Where(m => m.Code == woex.MessageCode.Code).FirstOrDefault() != null)
                    {
                        if (notifyUser)
                        {
                            resultMessages.AppendFormat("User will be notified at {0}", GetDeliveryDataDestinations(deliveryData)).AppendLine();

                            #region NV2 AutoRechargeFailure
                            var recipients = new List<NTF.Recipient>()
                            {
                                new NTF.Recipient(emailAddress, NTF.AddressTypes.Mail)
                            };

                            var parameters = new List<NTF.Parameter>()
                            {
                                new NTF.Parameter("COGNOMEORAGIONESOCIALE", anagrafica.Anagrafica.CognomeRs),
                                new NTF.Parameter("COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                                new NTF.Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                                new NTF.Parameter("LOGIN", login.Login),
                                new NTF.Parameter("P:LOGIN", login.Login),
                                new NTF.Parameter("NOME",anagrafica.Anagrafica.Nome),
                                new NTF.Parameter("USERNAME", request.Username),
                                new NTF.Parameter("ERROR_TYPE", "TechError"),
                            };

                            NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.CLOUD,
                            notificationType: NTF.NotificationTypes.AutoRechargeFailure,
                            recipients: recipients,
                            parameters: parameters,
                            languageIsoCode: anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty,
                            additionalInfo: new NTF.AdditionalInfo()
                            {
                                CompanyID = UserContext.CompanyID,
                                CustomerID = account.IDAnagrafica
                            },
                            customInfo: new
                            {
                                CompanyCode = UserContext.CompanyCode,
                                BrandCode = CompanyCode
                            });
                            #endregion
                        }

                        AlertCustomerCare(woex, anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty);
                    }

                    //Avoid to schedule WF retry
                    return;
                }
                else
                {
                    resultMessages.AppendFormat("Auto recharge cannot be made because an error occurs. Details: '{0}'", woex.Message).AppendLine();
                    if (this.CurrentAttemp == this.MaxAttemps)
                    {
                        if (notifyUser)
                        {
                            resultMessages.AppendFormat("That is the last retry. User will be notified at {0}.", GetDeliveryDataDestinations(deliveryData)).AppendLine();
                            #region NV2 AutoRechargeFailure
                            var recipients = new List<NTF.Recipient>()
                            {
                                new NTF.Recipient(emailAddress, NTF.AddressTypes.Mail)
                            };

                            var parameters = new List<NTF.Parameter>()
                            {
                                new NTF.Parameter("COGNOMEORAGIONESOCIALE", anagrafica.Anagrafica.CognomeRs),
                                new NTF.Parameter("COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                                new NTF.Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                                new NTF.Parameter("LOGIN", login.Login),
                                new NTF.Parameter("P:LOGIN", login.Login),
                                new NTF.Parameter("NOME",anagrafica.Anagrafica.Nome),
                                new NTF.Parameter("USERNAME", request.Username),
                                new NTF.Parameter("ERROR_TYPE", "TechError"),
                            };

                            NTF.NotificationsCaller.SendNotification(
                            serviceType: NTF.ServiceTypes.CLOUD,
                            notificationType: NTF.NotificationTypes.AutoRechargeFailure,
                            recipients: recipients,
                            parameters: parameters,
                            languageIsoCode: anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty,
                            additionalInfo: new NTF.AdditionalInfo()
                            {
                                CompanyID = UserContext.CompanyID,
                                CustomerID = account.IDAnagrafica
                            },
                            customInfo: new
                            {
                                CompanyCode = UserContext.CompanyCode,
                                BrandCode = CompanyCode
                            });
                            #endregion
                        }

                        AlertCustomerCare(woex, anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty);
                    }
                }
            }
            catch (Exception e)
            {
                resultMessages.AppendFormat("Cannot handle autorecharge errors because an unxepected error occurs. Details '{0}'.", e.Message).AppendLine();
                throw;
            }

            //Schedule for retry (if CurrentAttemp == MaxAttemp message broker system doesn't schedule more)
            throw woex;
        }

        /// <summary>
        /// Insert nota and send email to customer care
        /// </summary>
        /// <param name="woex"></param>
        private void AlertCustomerCare(WorkflowOperationException woex, string lang)
        {
            resultMessages.Append("Customer care alert");

            var orderID = (state.AutoRechargeOrderID.HasValue ? state.AutoRechargeOrderID.Value.ToString() : "Non disponibile");
            var username = request.Username;
            var date = DateTime.Now.ToString(new CultureInfo("it-IT"));
            var errorType = "Problemi Tecnici";

            //Insert nota            
            var nota = string.Format("Ordine {0} - Autoricarica Fallita - {1}. Dettagli codice errore '{2}'", orderID, errorType, woex.MessageCode.Code);
            technoCloudModelInterface.InsertNote(cloudComputing.IDCloudComputing, "CloudComputing", nota, OperationName);

            resultMessages.Append(" nota inserted");

            var deliveryData = CloudHelper.BuildEmailDeliveryData(CloudConfig.CustomerCareEmailAddresses);

            #region NV2 AutoRechargeFailure
            var recipients = new List<NTF.Recipient>()
            {
                new NTF.Recipient(CloudConfig.CustomerCareEmailAddresses, NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>()
            {
                new NTF.Parameter("ERROR_TYPE", errorType),
                new NTF.Parameter("ORDER_ID", orderID),
                new NTF.Parameter("USERNAME", username),
                new NTF.Parameter("ERROR_CODE", woex.MessageCode.Code),
                new NTF.Parameter("DATETIME", DateTime.Now),
            };

            NTF.NotificationsCaller.SendNotification(
            serviceType: NTF.ServiceTypes.CLOUD,
            notificationType: NTF.NotificationTypes.AutoRechargeFailureCustomerCare,
            recipients: recipients,
            parameters: parameters,
            languageIsoCode: lang,
            additionalInfo: new NTF.AdditionalInfo()
            {
                CompanyID = UserContext.CompanyID,
            },
            customInfo: new
            {
                CompanyCode = UserContext.CompanyCode,
                BrandCode = CompanyCode,
                Username = this.UserContext.UserName,
            });
            #endregion

            resultMessages.AppendFormat(" mail to '{0}' sent.", GetDeliveryDataDestinations(deliveryData)).AppendLine();
        }

        private string GetDeliveryDataDestinations(List<DTO.PostDeliveryData> deliveryData)
        {
            if (deliveryData != null && deliveryData.Any())
                return string.Join(", ", deliveryData.Select(dd => dd.Recipient).ToArray());
            else
                return "";
        }
    }
}
