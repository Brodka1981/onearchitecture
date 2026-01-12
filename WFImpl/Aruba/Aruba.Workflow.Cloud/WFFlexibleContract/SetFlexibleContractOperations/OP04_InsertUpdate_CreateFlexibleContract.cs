using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud.SetFlexibleContractOperations
{
    public class OP04_InsertUpdate_CreateFlexibleContract : InsertUpdate_StepBase
    {
        readonly string ApplicationName = ConfigurationManager.AppSettings["FlexibleContracts.SysInt.AppName"];

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        protected override int ErrorCode { get { return 502; } }


        public OP04_InsertUpdate_CreateFlexibleContract(DTO.SetFlexibleContract_InsertUpdateContext parameter)
            : base(parameter)
        {}

        protected override void RunStep()
        {
            var technoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var webApiCaller = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common);

            var apiResponseAuth = webApiCaller.Authenticate(new WebApi.Entities.ApiRequest<DTO.UserAuthData>
            {
                ClientIP = ClientIP,
                AppName = ApplicationName,
                Version = null,
                SessionID = Guid.NewGuid().ToString(),
                Body = new DTO.UserAuthData
                {
                    CompanyCode = ConfigurationManager.AppSettings["WebApiCloudUser.CompanyCode"],
                    Login = ConfigurationManager.AppSettings["WebApiCloudUser.UserName"],
                    Password = ConfigurationManager.AppSettings["WebApiCloudUser.Password"]
                }
            });
            if (!apiResponseAuth.Success)
                throw new Exception(apiResponseAuth.ExceptionMessage);

            decimal? overDraftValue = Context.Request.pricing.commitment * 10;
            int paymentTypeIDValue = int.Parse(Context.Request.pricing.paymentTerms);
            bool commitmentAdjustmentOrderEnabled;

            if (Context.Request.IsInsert())
            {
                if (Context.FlexibleContractId == null)
                {
                    var createFlexibleContractRequest = new WebApi.Entities.ApiRequest<DTO.CreateFlexibleContractRequest>()
                    {
                        AuthToken = apiResponseAuth.Body.SsoToken,
                        ClientIP = ClientIP,
                        AppName = ApplicationName,
                        Version = null,
                        SessionID = Guid.NewGuid().ToString(),
                        Body = new DTO.CreateFlexibleContractRequest
                        {
                            CompanyCode = "ARE",
                            InvoiceFrequency = Context.Request.pricing.rates.ParsePeriod(),
                            LanguageCode = null,
                            Login = Context.Login.Login,
                            Note = ApplicationName,
                            OperatorName = ApplicationName,
                            Overdraft = overDraftValue,
                            PaymentTypeID = paymentTypeIDValue,
                            ContractCode = Context.Request.contractCode,
                            MonthsContractDuration = Context.Request.monthsContractDuration,
                            SysINTCallback = true,
                            xCorrelationId = Context.Request.xCorrelationId,
                            ContractVersion = Context.Request.contractVersion
                        }
                    };

                    webApiCaller = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud);
                    var createResult = webApiCaller.CallWebApiPost<DTO.CreateFlexibleContractRequest, RM.SaveFlexibleContractResult>(createFlexibleContractRequest,
                        "FlexibleContracts", "CreateFlexibleContract");
                    if (!createResult.Success)
                        throw new Exception(createResult.ExceptionMessage);
                    if (createResult.Body?.InsertedFlexibleContractId == null)
                        throw new Exception("Unable to get the newly created FlexibleContract Id");

                    Context.FlexibleContractId = createResult.Body.InsertedFlexibleContractId;
                    Context.xCorrelationId = Context.Request.xCorrelationId;
                    Context.contractCode = Context.Request.contractCode;
                    Context.contractVersion = Context.Request.contractVersion;
                }

                commitmentAdjustmentOrderEnabled = Context.Request.pricing.commitment > 0;
            }
            else
            {
                int flexibleContractId = int.Parse(Context.Request.@ref.id);
                var TechnoCloudMI = new TECHNO_CLOUD_ModelInterface(UserContext);
                TechnoCloudMI.UpdateFlexibleContractDates(flexibleContractId, Context.Request.startsOn, Context.Request.expiresOn, Context.Request.monthsContractDuration);
                Context.FlexibleContractId = flexibleContractId;
                Context.xCorrelationId = Context.Request.xCorrelationId;
                Context.contractCode = Context.Request.contractCode;
                Context.contractVersion = Context.Request.contractVersion;

                var contract = technoCloudRMI.GetFlexibleContractById(Context.FlexibleContractId.Value);
                // in caso di update il controllo-commitment viene attivato forzatamente solo se si passa
                // da commitment 0 a maggiore di 0
                if (contract.MonthlyCommitment.GetValueOrDefault() == 0 && Context.Request.pricing?.commitment > 0)
                {
                    commitmentAdjustmentOrderEnabled = true;
                }
                else
                {
                    commitmentAdjustmentOrderEnabled = contract.EnableCommitmentAdjustmentOrder.GetValueOrDefault();
                }
            }

            var request = new WebApi.Entities.ApiRequest<DTO.UpdateFlexibleContract>()
            {
                AuthToken = apiResponseAuth.Body.SsoToken,
                ClientIP = ClientIP,
                AppName = ApplicationName,
                Version = null,
                SessionID = Guid.NewGuid().ToString(),
                Body = new DTO.UpdateFlexibleContract
                {
                    FlexibleContractID = Context.FlexibleContractId.Value,
                    Note = ApplicationName,
                    MonthlyCommitment = Context.Request.pricing?.commitment,
                    ContractCode = Context.Request.contractCode,
                    InvoiceFrequency = Context.Request.pricing?.rates?.ParsePeriod(),
                    PaymentTypeID = paymentTypeIDValue,
                    CommitmentAdjustmentOrderEnabled = commitmentAdjustmentOrderEnabled
                }
            };

            webApiCaller = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud);
            var result = webApiCaller.CallVoidWebApiPost(request, "FlexibleContracts", "UpdateFlexibleContract");
            if (!result.Success)
                throw new Exception(result.ExceptionMessage);
        }

        public override void Reverse()
        { }
    }
}
