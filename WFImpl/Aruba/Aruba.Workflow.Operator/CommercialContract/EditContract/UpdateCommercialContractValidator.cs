using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.EditContract
{
    public class UpdateCommercialContractValidator : WorkflowOperationValidatorBase<DTO.CommercialContractUpdate>
    {
        public override void Validate(DTO.CommercialContractUpdate data)
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
      

                ReadModel.CommercialContractBasicInfo contractInfo = readModelInterface.GetCommercialContractBasicInfo(data.ContractId.Value);

            if (contractInfo == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTEXIST);
            }

            if (contractInfo.IsDisabled)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTDISABLED);
            }

            if (contractInfo.HasPendingMigration)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTMIGRATIONPENDING);
            }

            if (data.ContractStamp != contractInfo.ContractStamp)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTCHANGED);
            }

            var contract = readModelInterface.GetCommercialContract(data.ContractId.Value);
            bool isContractSap = true;
            if (contract.ContractServices.All(service => !service.IdPosizioneSAP.HasValue))
                isContractSap = false;

            if (contract.ContractExpirationDate.HasValue)
            {
                if (data.ContractExpirationDate.HasValue && contract.NextRenewServiceDate.HasValue && data.ContractExpirationDate.Value < contract.NextRenewServiceDate.Value)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_COMMCONTRACT_EXPIRATIONDATE_NOTVALID);
                }
            }
            if (!contract.IsHeaderModificable && (contract.LoginId != data.LoginId || contract.ContractCode != data.ContractCode || contract.AccountingCode != data.AccountingCode))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_COMMCONTRACT_IS_ACTIVE);
            }

            if (!data.IsDraft)
            {
                if (data.ContractVersionId.HasValue && data.ContractVersionId > 1 && !isContractSap)
                {
                    var previousContractVersion = readModelInterface.GetCommercialContractDetail(data.ContractCode, data.ContractVersionId - 1);
                    
                    if (SameVersions(CreateComparisonDTO(previousContractVersion), CreateComparisonDTO(data)) && previousContractVersion.DurationMonth != data.ContractDurationMonth)
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_COMMCONTRACT_USE_EXTEND_DURATION);
                    }
                }

                int duration = data.ContractDurationMonth.Value;

                if (data.ContractVersionId == 1)
                {
                    //First Order

                    //Check that total price of services are > 0
                    var totalServices = data.ContractServices.Sum(s => s.Items.Sum(si => (si.PriceMonthly ?? 0) * (si.IsDiscountArticle ? -1 : 1) * (si.Quantity ?? 0) * duration + (si.PriceOneTime ?? 0) * (si.IsDiscountArticle ? -1 : 1) * (si.Quantity ?? 0)));
                    if (totalServices < 0)
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_TOTAL_PRICE_NEGATIVE);
                    }
                }

                //Check that all Services except Discount are >= 0
                foreach (var service in data.ContractServices)
                {
                    if (service.ServiceType != DTO.CommercialContractServiceType.Sconto)
                    {
                        var total = service.Items.Sum(si => (si.PriceMonthly ?? 0) * (si.IsDiscountArticle ? -1 : 1) * (si.Quantity ?? 0) * duration + (si.PriceOneTime ?? 0) * (si.IsDiscountArticle ? -1 : 1) * (si.Quantity ?? 0));
                        if (total < 0)
                        {
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_SERVICE_PRICE_NEGATIVE);
                        }
                    }
                }
            }

            if (!readModelInterface.IsCommercialContractCodeUnique(data.ContractCode, data.ContractId))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_CONTRACT_CODE_IS_NOT_UNIQUE);
            }

            if (!readModelInterface.IsCustomerValid(data.LoginId))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_CUSTOMER_DOES_NOT_HAVE_REQUIRED_DATA);
            }

            if (data.ContractServices.Any(service => service.ServiceType == DTO.CommercialContractServiceType.Cloud))
            {
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var customer = technoCustReadModelInterface.GetCustomers(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, data.LoginId, true).Customers.SingleOrDefault();
                if (customer != null && !string.IsNullOrWhiteSpace(customer.CloudUserName) && customer.IsCloudRetailer)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_CONTRACTS_CUSTOMER_IS_RETAILER);
                }
            }

            if (data.SalesOperatorAddressId.HasValue)
            {
                ReadModel.CommContractsOperatorsAddressesInfo salesOperatorAddress = readModelInterface.GetCommercialContractOperatorsAddresses()
                    .SingleOrDefault(address => address.OperatorAddressId == data.SalesOperatorAddressId.Value);

                if (salesOperatorAddress == null || !salesOperatorAddress.IsSeller)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTCOMPOSITION_SELLERADDRESSNOTVALID);
                }
            }

            if (!data.IsDraft && data.ContractServices.Any(service => service.ServiceType == DTO.CommercialContractServiceType.Cloud)
                && readModelInterface.GetCommercialContractMigrationCustomerContracts(data.LoginId).Any(loginContract => loginContract.HasCloudServiceLastVersion && loginContract.HasPendingMigration))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTCOMPOSITION_CLOUDACCOUNTMIGRATION);
            }

            //controllo data scadenza
            ReadModel.CommercialContract dbContract = readModelInterface.GetCommercialContract(data.ContractId.Value);
            if (dbContract.ForcedActivationDate.HasValue && !data.ContractExpirationDate.HasValue)
            {                
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEXPIRATIONDATE_REQUIRED);
            }
        }

        bool SameVersions(DTO.CommercialContract previousVersion, DTO.CommercialContract currentVersion)
        {
            if (
                previousVersion.IsDummy != currentVersion.IsDummy
                || previousVersion.ContractDate != currentVersion.ContractDate
                || previousVersion.IsAutoRenew != currentVersion.IsAutoRenew
                || previousVersion.RenewDurationMonth != currentVersion.RenewDurationMonth
                || previousVersion.PaymentTermId != currentVersion.PaymentTermId
                || previousVersion.OneTimePaymentTermId != currentVersion.OneTimePaymentTermId
                || previousVersion.BillingTypeId != currentVersion.BillingTypeId
                || previousVersion.IsBillingLocked != currentVersion.IsBillingLocked
                || previousVersion.IsBillingPostponed != currentVersion.IsBillingPostponed
                )
                return false;

            if (!SameServices(previousVersion.ContractServices, currentVersion.ContractServices) || !SameServices(currentVersion.ContractServices, previousVersion.ContractServices))
                return false;

            return true;
        }

        bool SameServices(List<DTO.CommercialContractService> services1, List<DTO.CommercialContractService> services2)
        {
            var excludedServices = new List<DTO.CommercialContractService>();

            foreach (var service1 in services1)
            {
                bool serviceOk = false;

                var matchedServices = services2.Where(service2 =>
                    !excludedServices.Contains(service2)
                    && service1.ServiceArticleId == service2.ServiceArticleId
                    && service1.Description == service2.Description
                    && service1.PriceOneTime == service2.PriceOneTime
                    && service1.PriceMonthly == service2.PriceMonthly
                    && service1.Quantity == service2.Quantity
                    && service1.HasPricesInItemsDetail == service2.HasPricesInItemsDetail
                    && service1.ServiceType == service2.ServiceType
                );

                foreach (var matchedService in matchedServices)
                {
                    if (SameItems(service1.Items, matchedService.Items) && SameItems(matchedService.Items, service1.Items))
                    {
                        serviceOk = true;
                        excludedServices.Add(matchedService);
                        break;
                    }
                }

                if (!serviceOk)
                    return false;
            }

            return true;
        }

        bool SameItems(List<DTO.CommercialContractServiceItem> items1, List<DTO.CommercialContractServiceItem> items2)
        {
            var excludedItems = new List<DTO.CommercialContractServiceItem>();

            foreach (var item1 in items1)
            {
                var matchedItem = items2.FirstOrDefault(item2 =>
                    !excludedItems.Contains(item2)
                    && item2.ArticleId == item1.ArticleId
                    && item2.Description == item1.Description
                    && item2.Quantity == item1.Quantity
                    && item2.ProductCode == item1.ProductCode
                    && item2.IsBaseConfig == item1.IsBaseConfig
                    && item2.IsBundle == item1.IsBundle
                    && item2.IsMasterServiceArticle == item1.IsMasterServiceArticle
                    && item2.IsDiscountArticle == item1.IsDiscountArticle
                    && item2.PriceOneTime == item1.PriceOneTime
                    && item2.PriceMonthly == item1.PriceMonthly
                );

                if (matchedItem != null)
                {
                    excludedItems.Add(matchedItem);
                }
                else
                {
                    return false;
                }
            }

            return true;
        }

        DTO.CommercialContract CreateComparisonDTO(DTO.CommercialContractUpdate input)
        {
            var output = new DTO.CommercialContract();

            output.LoginId = input.LoginId;
            output.ContractCode = input.ContractCode;
            output.IsDummy = input.IsDummy;
            output.ContractDate = input.ContractDate;
            output.IsAutoRenew = input.IsAutoRenew;
            output.RenewDurationMonth = input.RenewDurationMonth;
            output.PaymentTermId = input.PaymentTermId;
            output.OneTimePaymentTermId = input.OneTimePaymentTermId;
            output.BillingTypeId = input.BillingTypeId;
            output.IsBillingLocked = input.IsBillingLocked;
            output.IsBillingPostponed = input.IsBillingPostponed;
            output.ContractServices = new List<DTO.CommercialContractService>();

            foreach (var inputService in input.ContractServices)
            {
                var outputService = new DTO.CommercialContractService();

                outputService.ServiceArticleId = inputService.ServiceArticleId;
                outputService.Description = inputService.Description;
                outputService.PriceOneTime = inputService.PriceOneTime;
                outputService.PriceMonthly = inputService.PriceMonthly;
                outputService.Quantity = inputService.Quantity;
                outputService.HasPricesInItemsDetail = inputService.HasPricesInItemsDetail;
                outputService.ServiceType = inputService.ServiceType;
                outputService.Items = new List<DTO.CommercialContractServiceItem>();

                foreach (var inputItem in inputService.Items)
                {
                    var outputItem = new DTO.CommercialContractServiceItem();

                    outputItem.ArticleId = inputItem.ArticleId;
                    outputItem.Description = inputItem.Description;
                    outputItem.Quantity = inputItem.Quantity;
                    outputItem.ProductCode = inputItem.ProductCode;
                    outputItem.IsBaseConfig = inputItem.IsBaseConfig;
                    outputItem.IsBundle = inputItem.IsBundle;
                    outputItem.IsMasterServiceArticle = inputItem.IsMasterServiceArticle;
                    outputItem.IsDiscountArticle = inputItem.IsDiscountArticle;
                    outputItem.PriceOneTime = inputItem.PriceOneTime;
                    outputItem.PriceMonthly = inputItem.PriceMonthly;

                    outputService.Items.Add(outputItem);
                }

                output.ContractServices.Add(outputService);
            }

            return output;
        }

        DTO.CommercialContract CreateComparisonDTO(ReadModel.CommercialContractDetail input)
        {
            var output = new DTO.CommercialContract();

            output.LoginId = input.LoginID;
            output.ContractCode = input.ContractCode;
            output.IsDummy = input.IsDummyContract;
            output.ContractDate = input.ContractInputDate;
            output.IsAutoRenew = input.IsAutoRenew;
            output.RenewDurationMonth = input.RenewDurationMonth;
            output.PaymentTermId = input.PaymentTermId;
            output.OneTimePaymentTermId = input.OneTimePaymentTermId;
            output.BillingTypeId = input.BillingTypeId;
            output.IsBillingLocked = input.IsBillingLocked;
            output.IsBillingPostponed = input.IsBillingPostponed;
            output.ContractServices = new List<DTO.CommercialContractService>();

            foreach (var inputService in input.Services)
            {
                var outputService = new DTO.CommercialContractService();

                outputService.ServiceArticleId = inputService.ServiceArticleID;
                outputService.Description = inputService.Description;
                outputService.PriceOneTime = inputService.PriceOneTime;
                outputService.PriceMonthly = inputService.PriceMonthly;
                outputService.Quantity = inputService.Quantity;
                outputService.HasPricesInItemsDetail = inputService.HasPricesInItemsDetail ?? false;
                outputService.ServiceType = (DTO.CommercialContractServiceType)((int)inputService.ServiceType);
                outputService.Items = new List<DTO.CommercialContractServiceItem>();

                foreach (var inputItem in inputService.ServiceItems)
                {
                    var outputItem = new DTO.CommercialContractServiceItem();

                    outputItem.ArticleId = inputItem.ArticleID;
                    outputItem.Description = inputItem.Description;
                    outputItem.Quantity = inputItem.Quantity;
                    outputItem.ProductCode = inputItem.ProductCode;
                    outputItem.IsBaseConfig = inputItem.IsBaseConfig;
                    outputItem.IsBundle = inputItem.IsBundle;
                    outputItem.IsMasterServiceArticle = inputItem.IsMasterServiceArticle;
                    outputItem.IsDiscountArticle = inputItem.IsDiscountArticle;
                    outputItem.PriceOneTime = inputItem.PriceOneTime;
                    outputItem.PriceMonthly = inputItem.PriceMonthly;

                    outputService.Items.Add(outputItem);
                }

                output.ContractServices.Add(outputService);
            }

            return output;
        }
    }
}