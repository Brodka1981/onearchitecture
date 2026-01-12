using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid.Import
{
    public class OPOrder : OperationBase<OPImportSpidOrderRequest, OPImportSpidOrderResponse, NullWorkflowOperationValidator<OPImportSpidOrderRequest>>
    {
        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse() { }

        private readonly ISpidBusinessLayer _spidBl;

        public OPOrder(ISpidBusinessLayer spidBl, OPImportSpidOrderRequest parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPOrder", "ISpidBusinessLayer"));
            _spidBl = spidBl;
        }

        public override void Run()
        {
            Result = new OPImportSpidOrderResponse()
            {
                Severity = SeverityType.NONE,
                Message = string.Empty,
                StepName = this.GetType().Name,
                StepOrder = this.StepNumber,
                OrderID = string.Empty,
                IsImportOrderRenew = false,
                OnImportRetrying = false,
            };

            if (Parameter == null)
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(Result.StepName, "Parameter").Message);
                return;
            }

            if (Parameter.CustomerData == null)
            {
                AddInformation(SeverityType.WARNING, null, MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(Result.StepName, "Parameter.CustomerData").Message);
                return;
            }

            try
            {
                //Manage convention
                if (!_spidBl.IsImportedConvention(Parameter.ConventionCode)
                    && !_spidBl.IsImportedConventionForGenerateRenewOrder(Parameter.ConventionCode)
                    && !_spidBl.IsConversionConvention(Parameter.ConventionCode))
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar("Invalid ConventionCode"));

                //Create Order
                ESecurityOrder eSecurityOrder = CreateOrder();

                if (CanSaveOrder(eSecurityOrder))
                    SaveOrder(eSecurityOrder);
            }
            catch (WorkflowOperationException wex)
            {
                AddInformation(SeverityType.ERROR, null, wex.GetDescription());

                if (wex.InnerException != null)
                    AddInformation(SeverityType.ERROR, wex.InnerException, " - WorkflowOperationException InnerException - ");
            }
            catch (Exception ex)
            {
                AddInformation(SeverityType.FATAL, ex, string.Empty);

                if (ex.InnerException != null)
                    AddInformation(SeverityType.FATAL, ex.InnerException, " - Exception InnerException - ");
            }
        }

        private ESecurityOrder CreateOrder()
        {
            bool isUpgrade = Parameter.IdentityService == null;

            bool isRenew = _spidBl.IsImportedConventionForGenerateRenewOrder(Parameter.ConventionCode)
                            || _spidBl.IsConversionConvention(Parameter.ConventionCode);

            Result.IsImportOrderRenew = isRenew;

            int? identityService = null;
            string identityTypeCode;

            //Getting active identity service
            if (isUpgrade)
            {
                var spidService = _spidBl.GetSpidServiceDetails(Parameter.CustomerData.CustomerCode.ToInt());
                if (spidService == null)
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(
                        string.Format("Upselling order but identity product not found for customer {0}", Parameter.CustomerData.CustomerCode)
                        ));
                else
                {
                    identityService = spidService.ServiceID;
                    identityTypeCode = spidService.SpidIdentityTypeCode;
                }
            }
            else
                identityTypeCode = Parameter.IdentityService.IdentityTypeCode.ToString();

            var order = new ESecurityOrder()
            {
                AnagraphicData = new AnagraficaExtended()
                {
                    Anagrafica = new Business.ReadModel.Anagrafica()
                    {
                        CodCliente = Convert.ToInt32(Parameter.CustomerData.CustomerCode),
                        CodiceFiscale = Parameter.CustomerData.FiscalCode,
                        CognomeRs = Parameter.CustomerData.SubjectLegalTypeID == Business.ReadModel.Enums.SubjectLegalType.Company_Business ? Parameter.CustomerData.CustomerBusinessName : Parameter.CustomerData.CustomerLastName,
                        Nome = Parameter.CustomerData.CustomerFirstName,
                        Email = Parameter.CustomerData.Email,
                        Fax = Parameter.CustomerData.FaxNumber.ToString(),
                        Telefono = Parameter.CustomerData.PhoneNumber.ToString(),
                        Cell = Parameter.CustomerData.MobilePhoneNumber.ToString(),
                        Comune = Parameter.CustomerData.Commune,
                        IDAnagrafica = Convert.ToInt32(Parameter.CustomerData.CustomerCode),
                        Provincia = Parameter.CustomerData.ProvinceCode,
                        Stato = Parameter.CustomerData.StateCode,
                        Indirizzo = Parameter.CustomerData.Address,
                        Importato = 0,
                        PartitaIva = Parameter.CustomerData.VatNumber1,
                        IDTipoUtenteAnagrafica = (int)Parameter.CustomerData.SubjectLegalTypeID,
                        UserName = Parameter.CustomerData.UserName
                    }
                },
                SpidOrder = new Business.DTO.SpidOrder()
                {
                    ConventionCode = Parameter.ConventionCode,
                    IsAutoRenew = false,
                    RootProductCode = identityTypeCode,
                    IdentityRecognitionSelectedCode = _spidBl.GetIdentificationLabel(AidpRecognitionType.InPerson),
                    PricingType = isUpgrade ? Business.ReadModel.Enums.PricingType.Upgrade : isRenew ? Business.ReadModel.Enums.PricingType.Renew : Business.ReadModel.Enums.PricingType.FirstPurchase,
                    OrderItems = new List<ESecurityOrderItem>()
                    {
                        // identity
                        new ESecurityOrderItem()
                        {
                            IsRoot = true,
                            Renew_ExpMonths = null,
                            ProductCode = identityTypeCode,
                            Quantity = 1,
                            Duration = isUpgrade ? 0 : Parameter.IdentityService.DurationYears,
                            PricingType = isRenew ? Business.ReadModel.Enums.PricingType.Renew : Business.ReadModel.Enums.PricingType.FirstPurchase,
                            Renew_ServiceID = isUpgrade ? null : identityService,
                        }
                    },
                    SpidIdentityId = isRenew ? null : identityService
                },
                // setting order notification preferences
                SkipNotification = !Parameter.SendMailOrderConfirm,
                UseImportTemplateForNotification = Parameter.UseCustomTemplateForNotifications,
            };

            //Add otps
            if (Parameter.OptServices != null && Parameter.OptServices.Any())
            {
                foreach (var item in Parameter.OptServices)
                {
                    order.SpidOrder.OrderItems.Add(
                        new ESecurityOrderItem()
                        {
                            IsRoot = false,
                            Renew_ExpMonths = null,
                            Renew_ServiceID = null,
                            ProductCode = Enum.GetName(typeof(SpidOtpType), item.OTPType),
                            Duration = item.DurationYears,
                            PricingType = isRenew ? Business.ReadModel.Enums.PricingType.Renew : Business.ReadModel.Enums.PricingType.FirstPurchase,
                            Quantity = 1
                        });
                }
            }

            //Add l3
            if (Parameter.L3Services != null && Parameter.L3Services.Any())
            {
                foreach (var item in Parameter.L3Services)
                {
                    order.SpidOrder.OrderItems.Add(
                        new ESecurityOrderItem()
                        {
                            IsRoot = false,
                            Renew_ExpMonths = null,
                            Renew_ServiceID = null,
                            ProductCode = Enum.GetName(typeof(SpidL3Type), item.Type),
                            Duration = item.DurationYears,
                            PricingType = isRenew ? Business.ReadModel.Enums.PricingType.Renew : Business.ReadModel.Enums.PricingType.FirstPurchase,
                            Quantity = 1
                        });
                }
            }

            return order;
        }

        private bool CanSaveOrder(ESecurityOrder eSecurityOrder)
        {
            //Validating order

            var webApiCaller = new Aruba.WebApi.Client.WebApiCaller(Aruba.WebApi.Client.WebApiCaller.enWebApiUrlType.Common);

            var apiResponseAuth = webApiCaller.Authenticate(new WebApi.Entities.ApiRequest<UserAuthData>
            {
                ClientIP = Parameter.RequestClientIp,
                AppName = System.Configuration.ConfigurationManager.AppSettings["appname_webapi"],
                Version = System.Configuration.ConfigurationManager.AppSettings["version_webapi"],
                SessionID = Guid.NewGuid().ToString(),
                Body = new UserAuthData
                {
                    CompanyCode = System.Configuration.ConfigurationManager.AppSettings["companycode_webapi"],
                    Login = System.Configuration.ConfigurationManager.AppSettings["login_admin_esec"],
                    Password = System.Configuration.ConfigurationManager.AppSettings["pwd_admin_esec"]
                }
            });

            webApiCaller = new Aruba.WebApi.Client.WebApiCaller(Aruba.WebApi.Client.WebApiCaller.enWebApiUrlType.ESecurity);

            var apiRequest = new WebApi.Entities.ApiRequest<ESecurityOrder>
            {
                ClientIP = Parameter.RequestClientIp,
                AppName = System.Configuration.ConfigurationManager.AppSettings["appname_webapi"],
                Version = System.Configuration.ConfigurationManager.AppSettings["version_webapi"],
                SessionID = Guid.NewGuid().ToString(),
                AuthToken = apiResponseAuth.Body.SsoToken,
                Body = eSecurityOrder
            };

            var apiResponse = webApiCaller.CallEncodedWebApiPost<ESecurityOrder, bool>(
                apiRequest,
                "Order",
                "PostValidateEsecurityOrder");

            // if possibile
            if (apiResponse.Success)
                return true;

            // if already present 
            if (!apiResponse.ResultCode.Equals(MessageCodesESecurity.ERR_SPID_SERVICE_ALREADY_PRESENT.Code))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(apiResponse.ResultMessage));

            // check if is retry
            return CheckExistsAllServices();

        }

        private bool CheckExistsAllServices()
        {
            int customerId = Parameter.CustomerData.CustomerCode.ToInt();
            bool newOtp = Parameter.OptServices != null && Parameter.OptServices.Any();
            bool newL3 = Parameter.L3Services != null && Parameter.L3Services.Any();
            var spidService = _spidBl.GetSpidServiceFromCustomerId(customerId);

            if (spidService == null || !spidService.Any())
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(string.Concat("no spid service found for customerId: ", customerId)));

            var existsCredentials = spidService.Where(s =>
                   s.IdServiceState.HasValue
                && !s.IdServiceState.Value.Equals((int)ServiceStatus.Deleted)
                && s.Orders != null
                && !s.Orders.Count().Equals(0) // scarto i servizi con ordini annullati
                && s.Orders.All(h =>
                                (!h.Annullato.HasValue || !h.Annullato.Value)
                                // verifico la convenzione
                                && !string.IsNullOrWhiteSpace(Parameter.ConventionCode)
                                && !string.IsNullOrWhiteSpace(h.CodiceConvenzione)
                                && Parameter.ConventionCode.Equals(h.CodiceConvenzione, StringComparison.InvariantCultureIgnoreCase)               
                                )
               );

            if (existsCredentials == null || !existsCredentials.Any())
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(string.Concat("no valid services found for customerId: ", customerId)));

            // get identity
            var existIdentity = existsCredentials.FirstOrDefault(s => !s.ParentServiceId.HasValue && s.IdentificationTypeId.HasValue);

            if (existIdentity == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(string.Concat("no identity found for customerId: ", customerId)));

            // check if identityid is equal only when state is active
            if (Parameter.IdentityService != null
                && !string.IsNullOrWhiteSpace(Parameter.IdentityService.IdentityID)
                && !string.IsNullOrWhiteSpace(existIdentity.SpidId)
                && !Parameter.IdentityService.IdentityID.Equals(existIdentity.SpidId, StringComparison.InvariantCultureIgnoreCase)
                )
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(string.Concat("the IdentityId: ", existIdentity.SpidId, " for customerId: ", customerId, "is not equal from request: ", Parameter.IdentityService.IdentityID)));

            // get credentials
            var existsOtpCredentials = existsCredentials.Where(s => s.ParentServiceId.HasValue && s.OTPServiceTypeId.HasValue);

            // the spid must have otp mobile
            if (existsOtpCredentials == null || !existsOtpCredentials.Any())
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(string.Concat("no credentials founded for customerId: ", customerId, " with IdentityId: ", existIdentity.SpidId)));

            // if is a retry import, guess has same credential's ids
            // check if all otp are same credentialId only when state is active
            if (newOtp)
            {
                var distinctCredentialId = Parameter.OptServices.Select(o => o.CredentialID.ToUpper()).Distinct().ToList();

                // find same credentialid
                foreach (var item in existsOtpCredentials)
                {
                    // if not exists credentialid, then throw error
                    if (item.OTPExternalID.HasValue
                        && !distinctCredentialId.Contains(item.OTPExternalID.Value.ToString().ToUpper())
                    )
                        throw new WorkflowOperationException(
                            MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(
                                string.Concat("OTP Service: ", item.ServiceID, " already exists and active but the CredentialID found: ", item.OTPExternalID.Value, " is not present in the request")));
                }
            }

            // get credentials L3
            var existsl3Credentials = existsCredentials.Where(s => s.ParentServiceId.HasValue && s.L3ServiceTypeId.HasValue);

            // check if all l3 are same credentialId only when state is active
            if (newL3)
            {
                var distinctCredentialId = Parameter.L3Services.Select(o => o.CredentialID.ToUpper()).Distinct().ToList();
                foreach (var item in existsl3Credentials)
                {
                    // if not exists credentialid, then throw error
                    if (item.OTPExternalID.HasValue
                        && !distinctCredentialId.Contains(item.L3ExternalId.Value.ToString().ToUpper())
                    )
                        throw new WorkflowOperationException(
                            MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(
                                string.Concat("L3 Service: ", item.ServiceID, " already exists and active but the CredentialID found: ", item.L3ExternalId.Value, " is not present in the request")));
                }
            }

            //Compare the imported service credentials quantity with SPID imported order.
            if (
                (
                (existIdentity != null && Parameter.IdentityService != null) || (existIdentity == null && Parameter.IdentityService == null)
                )
                &&
                (
                (existsOtpCredentials.Count().Equals(0) && !newOtp) || existsOtpCredentials.Count().Equals(Parameter.OptServices.Count())
                )
                 &&
                (
                (existsl3Credentials.Count().Equals(0) && !newL3) || existsl3Credentials.Count().Equals(Parameter.L3Services.Count())
                )
                )
            {
                var order = existIdentity.Orders.First();

                Result.OrderID = string.IsNullOrWhiteSpace(order.IdMultiOrdine) ? order.IdOrdine.ToString() : order.IdMultiOrdine;
                Result.ServiceIdentityID = order.ServiceId.HasValue ? order.ServiceId.Value.ToString() : string.Empty;
                Result.OnImportRetrying = true;
                return false;
            }

            return true;
        }

        private void SaveOrder(ESecurityOrder eSecurityOrder)
        {
            //Passing context data user in save order workflow 
            UserContext.IDLoginTechnorail = GetLoginID();
            UserContext.UserName = Parameter.CustomerData.UserName;
            UserContext.IDAnagraficaTechnorail = Parameter.CustomerData.CustomerCode.ToInt();

            var workflowExecution = ExecuteWorkflow<ESecurityOrder>(
                    "Aruba.Workflow.ESecurity",
                    "Aruba.Workflow.ESecurity.WFSaveOrderESecurity",
                    eSecurityOrder, false);

            if (workflowExecution == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar("WFSaveOrderESecurity return null"));

            var orderResult = workflowExecution.GetResultValue<ESecurityOrderResult>();

            if (!workflowExecution.Success || orderResult == null || string.IsNullOrWhiteSpace(orderResult.OrderID))
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(
                        string.Format("Save order WorkFlow was not successfull: {0}",
                        workflowExecution.Error != null ? workflowExecution.Error.Message : workflowExecution.ResultMessage
                        )));

            Result.OrderID = orderResult.OrderID;
            Result.ServiceIdentityID = orderResult.MainServiceID.ToString();
        }

        private int GetLoginID()
        {
            int loginID = 0;

            loginID = _spidBl.GetLoginID(Parameter.CustomerData.UserName);
            if (loginID.Equals(0))
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_IMPORTERROR.AddPar(
                    string.Format("Order validation failed. Error: Unable to retrieve loginID for the CustomerCode {0}", Parameter.CustomerData.CustomerCode)
                    ));

            return loginID;
        }

        private void AddInformation(SeverityType typeSeverity, Exception ex, string extraMessage)
        {
            if (typeSeverity > Result.Severity)
                Result.Severity = typeSeverity;

            var appender = new StringBuilder(Result.Message);

            if (!string.IsNullOrWhiteSpace(extraMessage))
                appender.Append(extraMessage);

            if (ex != null)
            {
                if (ex.Message != null && !string.IsNullOrWhiteSpace(ex.Message))
                {
                    appender.Append(" Message: ");
                    appender.Append(ex.Message);
                }
                if (ex.StackTrace != null && !string.IsNullOrWhiteSpace(ex.StackTrace))
                {
                    appender.Append(" StackTrace: ");
                    appender.Append(ex.StackTrace);
                }
            }

            Result.Message = appender.ToString();


        }
    }

}
