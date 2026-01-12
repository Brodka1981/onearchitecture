using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Linq;
using Aruba.Workflow.Cloud.Common;
using System.Collections.Generic;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPSetCloudAutoRecharge : OperationBase<DTO.SetCloudAutoRechargeParameter, ReadModel.SetCloudAutoRechargeResult, NullWorkflowOperationValidator<DTO.SetCloudAutoRechargeParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSetCloudAutoRecharge(DTO.SetCloudAutoRechargeParameter parameter, TECHNO_CLOUD_ModelInterface technoCloudModelInterface) : base(parameter)
        {
            _technoCloudModelInterface = technoCloudModelInterface;
        }

        private TECHNO_CLOUD_ModelInterface _technoCloudModelInterface;
        private ReadModel.CloudUserCredit _oldCloudUserCredit;
        private ReadModel.CloudComputing _cloudComputing;
        private bool _amountLimitUpdated = false;

        public override void Run()
        {
            try
            {
                string userName = string.Empty;
                var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                var technoCloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
                _cloudComputing = technoCloudReadModelInterface.GetCloudComputingByServiceID(Parameter.CloudComputingId);
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var loginInfo = technoCustReadModelInterface.GetLoginByLoginId(_cloudComputing.IDLogin);

                bool isToDeactivateAutoRecharge = false;
                if (_cloudComputing.EnableAutoRecharge == true && (Parameter.EnableAutoRecharge ?? true) == false)
                {
                    isToDeactivateAutoRecharge = true;
                }

                if (_cloudComputing.UserID.HasValue)
                {
                    var cloudUserInfo = technoCloudModelInterface.GetCloudUserByID(_cloudComputing.UserID.Value);
                    if (cloudUserInfo != null)
                    {
                        userName = cloudUserInfo.Username;
                    }
                }

                Result = new ReadModel.SetCloudAutoRechargeResult()
                {
                    UserName = userName,
                    CustomerID = loginInfo.IDAnagrafica.Value,
                    CloudComputingID = _cloudComputing.IDCloudComputing,
                    SendMail = _cloudComputing.UserID.HasValue,
                    IsToDeactivateAutoRecharge = isToDeactivateAutoRecharge
                };

                // -------------------  WsAdmin -----------------------------------------------------------------
                //Set Threshold SMS   
                bool result = true;
                if (_cloudComputing.UserID.HasValue && Parameter.CreditThreshold.HasValue)
                {
                    //Save old state of UserCredit to roolback
                    _oldCloudUserCredit = technoCloudReadModelInterface.GetCloudUserCredit(_cloudComputing.UserID.Value);

                    var rsSetThresholdLimitAccount = _technoCloudModelInterface.SetCloudTresholdLimitAmount(new Business.DTO.CloudTresholdLimitAmount()
					{
						UserId = _cloudComputing.UserID.Value,
						AmountLimit = Parameter.CreditThreshold.Value
					});

                    result = rsSetThresholdLimitAccount.Success;
                    _amountLimitUpdated = result;
                }

                // -------------------  Technorail -------------------------------------------------------------
                //Set Credit To Recharge only if before all it's correct
                if (result)
                {
                    decimal? creditThreshold = null;
                    decimal? creditToRecharge = null;
                    if (Parameter.CreditThreshold.HasValue && Parameter.CreditToRecharge.HasValue)
                    {
                        creditThreshold = Parameter.CreditThreshold;
                        creditToRecharge = Parameter.CreditToRecharge;
                        _technoCloudModelInterface.SetCloudAutoRecharge(Parameter.CloudComputingId, creditThreshold, creditToRecharge);
                    }
                }

                // -------------------- Servizio Addebiti -----------------------------------------------------
                //Set Credit Card
                if (Parameter.EnableAutoRecharge.HasValue)
                {
                    ServiceReferences.AddebitiService.WebServiceResultOfBoolean resultCba;
                    using (var serviceHelper = new Services.AutoRenew.AutoRenewServiceHelper())
                    {
                        resultCba = serviceHelper.SetOrUpdateServiceCardCba(1,
                                (int)DTO.Enums.ProductFamily.Cloud,
                                (int)Business.DTO.Enums.ServiceType.CloudComputing,
                                Parameter.CloudComputingId,
                                0,
                                Parameter.DeviceId.Value,
                                (int)Parameter.DeviceType,
                                false,
                                ClientIP,
                                null,
                                loginInfo.Login,
                                Parameter.EnableAutoRecharge.Value);

                        if (!resultCba.Success)
                        {
                            switch (resultCba.ResultCode)
                            {
                                case -4:
                                    throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_PUTAUTOMATICRENEWAL_EXPIRE_DATE_OUT_OF_RANGE)
                                    {
                                        SystemException = new Exception(resultCba.ResultMessage)
                                    };
                                case -25:
                                    //No error: Card Just Set
                                    break;
                                default:
                                    throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_PUTAUTOMATICRENEWAL_FAILED)
                                    {
                                        SystemException = new Exception(string.Format(resultCba.ResultMessage + " ResultCode: {0}", resultCba.ResultMessage))
                                    };
                            }
                        }
                    }
                }

                _technoCloudModelInterface.CommitTransaction();
                Result.Success = true;
            }
            catch (Exception)
            {
                Result.Success = false;
                if (_amountLimitUpdated && _oldCloudUserCredit != null)
                {
                    _technoCloudModelInterface.SetCloudTresholdLimitAmount(new Business.DTO.CloudTresholdLimitAmount()
                    {
                        UserId = _cloudComputing.UserID.Value,
                        AmountLimit = _oldCloudUserCredit.LowCreditAmountAlert.Value
                    });
                }
                _technoCloudModelInterface.RollbackTransaction();

                //If error send mail IF you are trying to activate autorecharge, otherwise false
                Result.SendMail = !Result.IsToDeactivateAutoRecharge;
                throw;
            }
            finally
            {
                if (Result.SendMail)
                {
                    SendMail();
                }
            }

        }

        public override void Reverse()
        {

        }

        private AnagraficaExtended GetAnagrafica(int CustomerID)
        {
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(CustomerID);
            if (anagraphicData == null || anagraphicData.Anagrafica == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CUSTOMERID_NOT_FOUND.AddPar(CustomerID));
            }

            return anagraphicData;
        }

        private void SendMail()
        {
            var cloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

          
            #region NV2 SetCloudAutoRechargeOK || SetCloudAutoRechargeKO

            var anagrafica = GetAnagrafica(Result.CustomerID);
            var cloudComputingService = cloudReadModelInterface.GetCloudComputingByServiceID(Result.CloudComputingID);
            var companyID = cloudComputingService.ParentCompanyId ?? cloudComputingService.CompanyID.Value;
            var companySettings = cloudReadModelInterface.GetCloudCompanySettings(companyID);
            var login = technoCustReadModelInterface.GetLoginByLoginId(_cloudComputing.IDLogin);
            var username = technoCustReadModelInterface.GetCloudComputingUsernameByLoginId(_cloudComputing.IDLogin);

            var recipients = new List<NTF.Recipient>()
            {
                new NTF.Recipient(anagrafica.Anagrafica.Email, NTF.AddressTypes.Mail)
            };

            var parameters = new List<NTF.Parameter>()
            {
                new NTF.Parameter("COGNOMEORAGIONESOCIALE", anagrafica.Anagrafica.CognomeRs),
                new NTF.Parameter("NOME",anagrafica.Anagrafica.Nome),
                new NTF.Parameter("USERNAME", username),
            };

            if(!Result.IsToDeactivateAutoRecharge)
            {
                parameters.Add(new NTF.Parameter("COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite));
                parameters.Add(new NTF.Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite));
                parameters.Add(new NTF.Parameter("LOGIN", login.Login));
                parameters.Add(new NTF.Parameter("P:LOGIN", login.Login));
            }

            NTF.NotificationTypes notificationType = Result.IsToDeactivateAutoRecharge ? NTF.NotificationTypes.DeactivationAutorecharge :
                    Result.Success ? NTF.NotificationTypes.SetCloudAutoRechargeOK : NTF.NotificationTypes.SetCloudAutoRechargeKO;

            NTF.NotificationsCaller.SendNotification(
            serviceType: NTF.ServiceTypes.CLOUD,
                notificationType: notificationType,
            recipients: recipients,
            parameters: parameters,
            languageIsoCode: anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty,
            additionalInfo: new NTF.AdditionalInfo()
            {
                CompanyID = UserContext.CompanyID,
                CustomerID = Result.CustomerID,
                ServiceID = _cloudComputing.IDCloudComputing
            },
            customInfo: new
            {
                CompanyCode = "ARUBA",
                BrandCode = "Aruba",
            }
            );
            #endregion
        }

    }
}
