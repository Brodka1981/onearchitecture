using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Cloud.Controllers.FlexibleContracts.Validators
{
    public class SetFlexibleContractValidator : ApiControllerValidatorBase<DTO.SetFlexibleContractRequest>
    {
        TECHNO_CLOUD_ReadModelInterface TechnoCloudRMI { get; }
        TECHNO_CUST_ReadModelInterface TechnoCustRMI { get; }
        ServiceReferences.ServiceManager ServiceManager { get; }

        static readonly DTO.Enums.ArubaPaymentTypes[] ValidPaymentTypes =
            new DTO.Enums.ArubaPaymentTypes[] {
                DTO.Enums.ArubaPaymentTypes.PagamentoPosticipato30ggFineMese,
                DTO.Enums.ArubaPaymentTypes.PagamentoPosticipato60ggFineMese,
                DTO.Enums.ArubaPaymentTypes.PagamentoPosticipato90ggFineMese,
                DTO.Enums.ArubaPaymentTypes.PagamentoPosticipato120ggFineMese,
                DTO.Enums.ArubaPaymentTypes.PagamentoPosticipato180ggFineMese,
                DTO.Enums.ArubaPaymentTypes.Omaggio
            };

        public SetFlexibleContractValidator(ApiControllerBase controller) : base(controller)
        {
            TechnoCustRMI = new TECHNO_CUST_ReadModelInterface(controller.UserContext);
            TechnoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(controller.UserContext);
            ServiceManager = new ServiceReferences.ServiceManager();
        }

        public override void Validate(DTO.SetFlexibleContractRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_BODY_NULL);

            switch (body.changeType)
            {
                case DTO.SetFlexibleContractRequest.ChangeType_Created:
                    if (body.placedOn == null)
                        throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("placedOn is required"));
                    AssertRequiredContacts(body);
                    AssertLoginIsValid(body.businessPartner.@ref.commercialContract.login, body.businessPartner.@ref.commercialContract.id, string.Empty);
                    AssertRequiredFields(body);
                    AssertPriceListTypeIsValid(body.priceListType);
                    AssertPaymentTypeIsValid(body.pricing.paymentTerms);

                    var contracts = TechnoCloudRMI.GetFlexibleContracts(pageSize: 1, pageNum: 1, login: body.businessPartner.@ref.commercialContract.login, contractStatusFilter: (int)RM.Enums.FlexibleContractStatusFilters.ActivatingOrActivated);
                    if (contracts.TotalItems > 0)
                        throw new WorkflowOperationException(MessageCodesCloud.VLD_FLEXIBLECONTRACT_ALREADY_EXISTS);

                    break;

                case DTO.SetFlexibleContractRequest.ChangeType_Updated:
                    if (body.placedOn != null)
                        throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("placedOn must be null"));

                    AssertLoginIsValid(body.businessPartner.@ref.commercialContract.login, body.businessPartner.@ref.commercialContract.id, body.businessPartner.@ref.commercialContract.aru);
                    AssertContractExistence(body.@ref, body.businessPartner.@ref.commercialContract.login);
                    AssertRequiredFields(body);
                    AssertPriceListTypeIsValid(body.priceListType);
                    AssertPaymentTypeIsValid(body.pricing.paymentTerms);
                    break;

                case DTO.SetFlexibleContractRequest.ChangeType_TakeOver:
                    AssertRequiredContacts(body);
                    AssertLoginIsValid(body.businessPartner.@ref.commercialContract.login);
                    AssertAruIsValid(body.businessPartner.@ref.commercialContract.aru);
                    AssertRequiredFields(body);
                    AssertPriceListTypeIsValid(body.priceListType);
                    AssertPaymentTypeIsValid(body.pricing.paymentTerms);
                    break;

                case DTO.SetFlexibleContractRequest.ChangeType_Disabled:
                    if (body.placedOn != null)
                        throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("placedOn must be null"));

                    AssertLoginIsValid(body.businessPartner.@ref.commercialContract.login, body.businessPartner.@ref.commercialContract.id, body.businessPartner.@ref.commercialContract.aru);
                    AssertContractExistence(body.@ref, body.businessPartner.@ref.commercialContract.login);
                    break;
                /*  ChangeType_DurationExtension is deprecated since QA-26798  */
                //case DTO.SetFlexibleContractRequest.ChangeType_DurationExtension:
                //    if (body.placedOn != null)
                //        throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("placedOn must be null"));

                //    AssertLoginIsValid(body.businessPartner.@ref.commercialContract.login, body.businessPartner.@ref.commercialContract.id, body.businessPartner.@ref.commercialContract.aru);
                //    AssertContractExistence(body.@ref, body.businessPartner.@ref.commercialContract.login);
                //    AssertRequiredFields(body);
                //    AssertMontContractDurationIsValid(body);
                //    break;
                default:
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_CHANGE_TYPE);
            }
        }

        private void AssertPriceListTypeIsValid(string priceListType)
        {
            if (string.IsNullOrEmpty(priceListType))
                return;
            RM.PricelistType newPriceListType = TechnoCloudRMI.GetPricelistTypeBySAPCode(priceListType);
            if (newPriceListType == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("invalid priceListType"));
            }
        }

        private void AssertPaymentTypeIsValid(string paymentType)
        {
            int intPaymentType;
            if(int.TryParse(paymentType, out intPaymentType))
            {
                if (Enum.IsDefined(typeof(DTO.Enums.ArubaPaymentTypes), intPaymentType))
                {
                    if(ValidPaymentTypes.Contains((DTO.Enums.ArubaPaymentTypes)intPaymentType))
                        return;
                }
            }

            throw new WorkflowOperationException(MessageCodesCloud.VLD_FLEXIBLECONTRACT_INVALID_PAYMENT_TYPE);
        }

        private void AssertMontContractDurationIsValid(DTO.SetFlexibleContractRequest body)
        {
            if (body.monthsContractDuration == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("monthContractDuration is required"));

            var contract = TechnoCloudRMI.GetFlexibleContractById(GetFlexibleContractID(body.@ref));

            if((contract != null) && (contract.MonthsDuration.HasValue) && (contract.MonthsDuration > body.monthsContractDuration))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("monthContractDuration must be >= than actual value"));
        }

        private void AssertRequiredContacts(DTO.SetFlexibleContractRequest body)
        {
            if (body.techContacts.email == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("techContacts.email is required"));
            if (body.techContacts.phoneNo == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("techContacts.phoneNo is required"));
        }

        private void AssertRequiredFields(DTO.SetFlexibleContractRequest body)
        {
            if (string.IsNullOrEmpty(body.contractCode))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("contractCode is required"));
            if (string.IsNullOrEmpty(body.xCorrelationId))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("xCorrelationId is required"));
            if (string.IsNullOrEmpty(body.contractVersion))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("contractVersion is required"));
            if (body.pricing == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("pricing is required"));
            if (body.pricing.rates == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("pricing.rates is required"));
            if (string.IsNullOrEmpty(body.pricing.rates.period))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("pricing.rates.period is required"));
        }

        void AssertContractExistence(DTO.SetFlexibleContractRequest.Ref @ref, string login)
        {
            if (@ref == null || string.IsNullOrWhiteSpace(@ref.id))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("ref.id is required"));


            var contracts = TechnoCloudRMI.GetFlexibleContracts(pageSize: 1, pageNum: 1, login: login, contractStatusFilter: (int)RM.Enums.FlexibleContractStatusFilters.ActivatingOrActivated);
            if (contracts.TotalItems == 0)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("cannot find flexible contracts for specified login"));

            if (contracts.TotalItems > 1)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("there are too many flexible contracts for specified login"));

            var contract = contracts.Items.First();
            if (contract.FlexibleContractID != GetFlexibleContractID(@ref))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("invalid flexible contract id"));

            if (contract.ContractStatusID != (int)DTO.Enums.FlexibleContractStatus.Activated)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("flexible contract status must be equal to 'Activated'"));
        }

        int GetFlexibleContractID(DTO.SetFlexibleContractRequest.Ref @ref)
        {
            int flexibleContractId;
            if (!int.TryParse(@ref.id, out flexibleContractId))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER
                    .AddPar("invalid ref.id. Must be integer value."));
            return flexibleContractId;
        }

        void AssertLoginIsValid(string login)
        {
            var loginId = TechnoCustRMI.GetIDLoginByLogin(login);
            if (loginId == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("cannot find login"));
        }

        void AssertLoginIsValid(string login, string commercialContractId, string aru)
        {
            var loginId = TechnoCustRMI.GetIDLoginByLogin(login);
            if (loginId == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("cannot find login"));

            int registryIdInt;
            if (int.TryParse(commercialContractId, out registryIdInt))
            {
                var loginRecord = TechnoCustRMI.GetLoginByLoginId(loginId.Value);
                if (loginRecord.IDAnagrafica != registryIdInt)
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("login and registryId mismatch"));

                if (!string.IsNullOrEmpty(aru))
                {
                    string userName = TechnoCustRMI.GetCloudComputingUsernameByLoginId(loginId.Value);
                    if(userName != aru)
                        throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("username and aru mismatch: userName = " + userName + " aru = " + aru));
                }
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("invalid commercialContractId"));
            }
        }

        void AssertAruIsValid(string aru)
        {
            if (string.IsNullOrEmpty(aru))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("aru is required"));

            var cc = TechnoCloudRMI.GetLastClodComputingByUserName(aru);
            if (cc == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("cannot find specified aru on cloudComputing"));
            }

            using (var wsAdmin = ServiceManager.GetWsAdminService())
            {
                var getUserResult = wsAdmin.GetUserByUserName(aru);
                if (!getUserResult.Success || getUserResult.Value == null)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("specified aru doesn't exists on cloud"));
                }
                if (getUserResult.Value.Status != ServiceReferences.WsAdminService.UserStatus.Active)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_SETFLEXIBLECONTRACT_INVALID_PARAMETER.AddPar("specified aru is not Active"));
                }
            }
        }

    }
}