using System;
using System.Linq;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract
{
    public class DetailHelper
    {
        private readonly TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private readonly TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private readonly COMM_ReadModelInterface commReadModelInterface;

        private DetailHelper(TECHNO_COMM_ReadModelInterface technoCommReadModelInterface, TECHNO_CUST_ReadModelInterface technoCustReadModelInterface, COMM_ReadModelInterface commReadModelInterface)
        {
            this.technoCommReadModelInterface = technoCommReadModelInterface;
            this.technoCustReadModelInterface = technoCustReadModelInterface;
            this.commReadModelInterface = commReadModelInterface;
        }

        static public DetailHelper Create(UserContext userContext)
        {
            return new DetailHelper(new TECHNO_COMM_ReadModelInterface(userContext), new TECHNO_CUST_ReadModelInterface(userContext), new COMM_ReadModelInterface(userContext));
        }

        public ReadModel.CommercialContractDetails GetContract(int contractId, int? versionId = null)
        {
            ReadModel.CommercialContractDetails details = null;

            ReadModel.CommercialContract contract = technoCommReadModelInterface.GetCommercialContract(contractId, versionId);
            if (contract != null)
            {
                ReadModel.CommercialContractBasicInfo contractInfo = technoCommReadModelInterface.GetCommercialContractBasicInfo(contractId);

                details = new ReadModel.CommercialContractDetails
                {
                    Attachments = contract.Attachments,
                    ContractId = contract.ContractId,
                    BillingTypeId = contract.BillingTypeId,
                    BillingMonthlyFrequency = contract.BillingMonthlyFrequency,
                    BrandId = contract.BrandId,
                    CompanyId = contract.CompanyId,
                    ContractCode = contract.ContractCode,
                    SAPCode = contract.SAPCode,
                    OfferCode = contract.OfferCode,
                    ContractEmail = contract.ContractEmail,
                    NegotiationInProgress = contract.NegotiationInProgress,
                    RenewalFromCustomerArea = contract.RenewalFromCustomerArea,
                    ContractDate = contract.ContractDate,
                    ContractDurationMonth = contract.ContractDurationMonth,
                    ContractServices = contract.ContractServices,
                    ContractVersionId = contract.ContractVersionId,
                    ContractStatusId = contract.ContractStatusId,
                    Customer = contract.Customer,
                    LoginId = contract.LoginId,
                    IsAutoRenew = contract.IsAutoRenew,
                    IsDraft = contract.IsDraft,
                    IsDummy = contract.IsDummy,
                    IsEvaded = contract.IsEvaded,
                    IsToEvade = contract.IsToEvade,
                    ContractEvasionStatusId = contract.ContractEvasionStatusId,
                    Notes = contract.Notes,
                    BillingNote = contract.BillingNote,
                    PaymentTermId = contract.PaymentTermId,
                    OneTimePaymentTermId = contract.OneTimePaymentTermId,
                    RenewDurationMonth = contract.RenewDurationMonth,
                    HasAllVersionsOrders = contract.HasAllVersionsOrders,
                    HasCurrentVersionOrders = contract.HasCurrentVersionOrders,
                    IsDeletable = contract.IsDeletable,
                    IsHeaderModificable = contract.IsHeaderModificable,
                    HasPendingUpgrade = contract.HasPendingUpgrade,
                    HasLastEvadedConfiguration = contract.HasLastEvadedConfiguration,
                    NextRenewServiceDate = contract.NextRenewServiceDate,
                    ContractEffectiveDate = contract.ContractEffectiveDate,
                    ContractExpirationDate = contract.ContractExpirationDate,
                    ActiveCommContractsVersionId = contract.ActiveCommContractsVersionId,
                    LastCommContractsVersionId = contract.LastCommContractsVersionId,
                    IsInvoicingDepartmentOK = contract.IsInvoicingDepartmentOK,
                    SendMailToCustomer = contract.SendMailToCustomer,
                    IsBillingBody = contract.IsBillingBody,
                    IsEvadedConfiguration = contract.IsEvadedConfiguration,
                    EvasionFlowStatus = contract.EvasionFlowStatus,
                    IsRenewable = contract.IsRenewable,
                    IsDeprovisioned = contract.IsDeprovisioned,
                    IsBillingLocked = contract.IsBillingLocked,
                    MinRenewMonthPossible = contract.MinRenewMonthPossible,
                    HasPartialEvadedVersions = contract.HasPartialEvadedVersions,
                    NumberOfVersions = contract.NumberOfVersions,
                    AccountingCode = contract.AccountingCode,
                    CustomerVatRate = GetCustomerVatRateByLoginId(contract.LoginId),
                    SalesOperatorAddressId = contract.SalesOperatorAddressId,
                    IsFullyEvaded = contract.IsFullyEvaded,
                    MigratedContractCode = contract.MigratedContractCode,
                    MigratedLoginId = contract.MigratedLoginId,
                    MigratedCloudComputingId = contract.MigratedCloudComputingId,
                    MigrationDate=contract.MigrationDate,
                    HasPendingMigration = contract.HasPendingMigration,
                    ContractStamp = contractInfo.ContractStamp,
                    IsBillingPostponed = contract.IsBillingPostponed,
                    IsFlexible=contract.IsFlexible,
                    OfferCodeCurrent=contract.OfferCodeCurrent,
                    IdDocumento=contract.IdDocumento,
                    CodiceCIG=contract.CodiceCIG,
                    IsBillingManually = contract.IsBillingManually
                };

                if (contract.MigratedLoginId.HasValue)
                {
                    details.MigratedCustomer = technoCommReadModelInterface.GetCommercialContractCustomer(contract.MigratedLoginId.Value);
                }
            }

            return details;
        }

        public ReadModel.CommercialContractInvoicingDetails GetInvoicing(int contractId, int? versionId = null)
        {
            ReadModel.CommercialContractInvoicingDetails details = null;

            ReadModel.CommercialContractInvoicing contract = technoCommReadModelInterface.GetCommercialContractInvoicing(contractId, versionId);
            if (contract != null)
            {
                ReadModel.CommercialContractBasicInfo contractInfo = technoCommReadModelInterface.GetCommercialContractBasicInfo(contractId);

                details = new ReadModel.CommercialContractInvoicingDetails
                {
                    CustomerId = contract.CustomerId,
                    BillingType = contract.BillingType,
                    BrandId = contract.BrandId,
                    CompanyId = contract.CompanyId,
                    ContractAttachments = contract.ContractAttachments,
                    ContractCode = contract.ContractCode,
                    ContractDate = contract.ContractDate,
                    ContractDurationMonth = contract.ContractDurationMonth,
                    ContractId = contract.ContractId,
                    ContractInvoicingVersions = contract.ContractInvoicingVersions,
                    ContractVersionId = contract.ContractVersionId,
                    ContractServices = contract.ContractServices,
                    ContractStatusId = contract.ContractStatusId,
                    IsInvoicingDepartmentOK = contract.IsInvoicingDepartmentOK,
                    Login = contract.Login,
                    LoginId = contract.LoginId,
                    PaymentTerm = contract.PaymentTerm,
                    OneTimePaymentTerm = contract.OneTimePaymentTerm,
                    RenewDurationMonth = contract.RenewDurationMonth,
                    Username = contract.Username,
                    EvasionStatus = contract.EvasionStatus,
                    HasAllVersionsOrders = contract.HasAllVersionsOrders,
                    HasPendingUpgrade = contract.HasPendingUpgrade,
                    IsAutoRenew = contract.IsAutoRenew,
                    ContractEffectiveDate = contract.ContractEffectiveDate,
                    ContractExpirationDate = contract.ContractExpirationDate,
                    IsDummyContract = contract.IsDummyContract,
                    IsDraft = contract.IsDraft,
                    NextRenewServiceDate = contract.NextRenewServiceDate,
                    IsBillingLocked = contract.IsBillingLocked,
                    AccountingCode = contract.AccountingCode,
                    AccountingCodeDescription = technoCommReadModelInterface.GetCommercialContractAccountingCodeDescription(contract.AccountingCode),
                    CustomerVatRate = GetCustomerVatRate(contract.CustomerId),
                    SalesOperatorAddress = contract.SalesOperatorAddress,
                    Notes = contract.Notes,
                    BillingNote = contract.BillingNote,
                    ContractStamp = contractInfo.ContractStamp,
                    IsBillingPostponed = contract.IsBillingPostponed ,
                    IsFlexible = contract.IsFlexible                  
                };
            }

            return details;
        }

        public ReadModel.CommercialContractEvasionDetails GetEvasion(int contractId, int? versionId = null)
        {
            ReadModel.CommercialContractEvasionDetails details = null;

            ReadModel.CommercialContractEvasion contract = technoCommReadModelInterface.GetCommercialContractEvasion(contractId, versionId);
            if (contract != null)
            {
                details = new ReadModel.CommercialContractEvasionDetails
                {
                    AnagraficaId = contract.AnagraficaId,
                    BillingMonthlyFrequency = contract.BillingMonthlyFrequency,
                    BillingType = contract.BillingType,
                    BrandId = contract.BrandId,
                    CompanyId = contract.CompanyId,
                    ContractCode = contract.ContractCode,
                    SAPCode = contract.SAPCode,
                    ContractDate = contract.ContractDate,
                    ContractDurationMonth = contract.ContractDurationMonth,
                    ContractEffectiveDate = contract.ContractEffectiveDate,
                    ContractEvasionVersions = contract.ContractEvasionVersions,
                    ContractExpirationDate = contract.ContractExpirationDate,
                    ContractId = contract.ContractId,
                    ContractServices = contract.ContractServices,
                    ContractStatusId = contract.ContractStatusId,
                    ContractVersionId = contract.ContractVersionId,
                    EvasionStatus = contract.EvasionStatus,
                    IsAutoRenew = contract.IsAutoRenew,
                    IsCloudUser = contract.IsCloudUser,
                    IsDraft = contract.IsDraft,
                    IsDummyContract = contract.IsDummyContract,
                    IsEvaded = contract.IsEvaded,
                    IsInvoicingDepartmentOK = contract.IsInvoicingDepartmentOK,
                    IsPartialEvaded = contract.IsPartialEvaded,
                    IsToEvade = contract.IsToEvade,
                    LastEvadedConfigurationVersionID = contract.LastEvadedConfigurationVersionID,
                    Login = contract.Login,
                    LoginId = contract.LoginId,
                    NextRenewServiceDate = contract.NextRenewServiceDate,
                    NumberOfVersions = contract.NumberOfVersions,
                    PaymentTerm = contract.PaymentTerm,
                    OneTimePaymentTerm = contract.OneTimePaymentTerm,
                    RenewDurationMonth = contract.RenewDurationMonth,
                    Status = contract.Status,
                    Username = contract.Username,
                    AccountingCode = contract.AccountingCode,
                    AccountingCodeDescription = technoCommReadModelInterface.GetCommercialContractAccountingCodeDescription(contract.AccountingCode),
                    PaymentTermIsAnticipated = contract.PaymentTermIsAnticipated,
                    OneTimePaymentTermIsAnticipated = contract.OneTimePaymentTermIsAnticipated,
                    SalesOperatorAddress = contract.SalesOperatorAddress,
                    CloudLogin = contract.CloudLogin,
                    IsFlexible =contract.IsFlexible
                };
            }

            return details;
        }

        public ReadModel.CommercialContractVisionDetails GetVision(int contractId, int versionId)
        {
            ReadModel.CommercialContractVisionDetails details = null;

            ReadModel.CommercialContractVision contract = technoCommReadModelInterface.GetCommercialContractVision(contractId, versionId);
            if (contract != null)
            {
                int customerId = contract.CurrentVersion.CustomerId;
                decimal customerVatRate = GetCustomerVatRate(customerId);
                decimal vatMultiplier = 1 + (customerVatRate / 100);

                string accountingCode = contract.CurrentVersion.AccountingCode;
                string accountingCodeDescription = technoCommReadModelInterface.GetCommercialContractAccountingCodeDescription(accountingCode);

                details = new ReadModel.CommercialContractVisionDetails
                {
                    ContractId = contract.ContractId,
                    ContractCode = contract.ContractCode,
                    SalesOperatorAddress = contract.SalesOperatorAddress,
                    ContractServices = contract.ContractServices,
                    CurrentVersion = new ReadModel.CommercialContractVisionVersionDetails
                    {
                        ContractVersionId = contract.CurrentVersion.ContractVersionId.Value,
                        Status = contract.CurrentVersion.Status,
                        EvasionStatus = contract.CurrentVersion.EvasionStatus,
                        IsDraft = contract.CurrentVersion.IsDraft,
                        IsInvoicingDepartmentOK = contract.CurrentVersion.IsInvoicingDepartmentOK,
                        IsAutoRenew = contract.CurrentVersion.IsAutoRenew,
                        ContractDate = contract.CurrentVersion.ContractDate,
                        ContractDurationMonth = contract.CurrentVersion.ContractDurationMonth,
                        ContractExpirationDate = contract.CurrentVersion.ContractExpirationDate,
                        ContractEffectiveDate = contract.CurrentVersion.ContractEffectiveDate,
                        NextRenewServiceDate = contract.CurrentVersion.NextRenewServiceDate,
                        RenewDurationMonth = contract.CurrentVersion.RenewDurationMonth,
                        BillingType = contract.CurrentVersion.BillingType,
                        PaymentTerm = contract.CurrentVersion.PaymentTerm,
                        OneTimePaymentTerm = contract.CurrentVersion.OneTimePaymentTerm,
                        TotalCalculatedValue = contract.CurrentVersion.TotalCalculatedValue,
                        TotalDiscountValue = contract.CurrentVersion.TotalDiscountValue,
                        TotalOneTimeAmountWithoutVatValue = contract.CurrentVersion.TotalOneTimeAmountWithoutVatValue,
                        TotalOneTimeAmountWithVatValue = contract.CurrentVersion.TotalOneTimeAmountWithoutVatValue * vatMultiplier,
                        TotalRecurringAmountWithoutVatValue = contract.CurrentVersion.TotalRecurringAmountWithoutVatValue,
                        TotalRecurringAmountWithVatValue = contract.CurrentVersion.TotalRecurringAmountWithoutVatValue * vatMultiplier,
                        IsPartialEvaded = contract.CurrentVersion.IsPartialEvaded,
                        IsBillingLocked = contract.CurrentVersion.IsBillingLocked,
                        IsBillingPostponed = contract.CurrentVersion.IsBillingPostponed,
                        CustomerId = customerId,
                        AccountingCode = accountingCode,
                        AccountingCodeDescription = accountingCodeDescription,
                        CustomerVatRate = customerVatRate,
                        IsFlexible=contract.CurrentVersion.IsFlexible,
                        OfferCodeCurrent=contract.CurrentVersion.OfferCodeCurrent
                    }
                };

                if (contract.PreviousVersion != null)
                {
                    details.PreviousVersion = new ReadModel.CommercialContractVisionVersionDetails
                    {
                        ContractVersionId = contract.PreviousVersion.ContractVersionId.Value,
                        Status = contract.PreviousVersion.Status,
                        EvasionStatus = contract.PreviousVersion.EvasionStatus,
                        IsDraft = contract.PreviousVersion.IsDraft,
                        IsInvoicingDepartmentOK = contract.PreviousVersion.IsInvoicingDepartmentOK,
                        IsAutoRenew = contract.PreviousVersion.IsAutoRenew,
                        ContractDate = contract.PreviousVersion.ContractDate,
                        ContractDurationMonth = contract.PreviousVersion.ContractDurationMonth,
                        ContractExpirationDate = contract.PreviousVersion.ContractExpirationDate,
                        ContractEffectiveDate = contract.PreviousVersion.ContractEffectiveDate,
                        NextRenewServiceDate = contract.PreviousVersion.NextRenewServiceDate,
                        RenewDurationMonth = contract.PreviousVersion.RenewDurationMonth,
                        BillingType = contract.PreviousVersion.BillingType,
                        PaymentTerm = contract.PreviousVersion.PaymentTerm,
                        OneTimePaymentTerm = contract.PreviousVersion.OneTimePaymentTerm,
                        TotalCalculatedValue = contract.PreviousVersion.TotalCalculatedValue,
                        TotalDiscountValue = contract.PreviousVersion.TotalDiscountValue,
                        TotalOneTimeAmountWithoutVatValue = contract.PreviousVersion.TotalOneTimeAmountWithoutVatValue,
                        TotalOneTimeAmountWithVatValue = contract.PreviousVersion.TotalOneTimeAmountWithoutVatValue * vatMultiplier,
                        TotalRecurringAmountWithoutVatValue = contract.PreviousVersion.TotalRecurringAmountWithoutVatValue,
                        TotalRecurringAmountWithVatValue = contract.PreviousVersion.TotalRecurringAmountWithoutVatValue * vatMultiplier,
                        IsPartialEvaded = contract.PreviousVersion.IsPartialEvaded,
                        IsBillingLocked = contract.PreviousVersion.IsBillingLocked,
                        IsBillingPostponed = contract.PreviousVersion.IsBillingPostponed,
                        CustomerId = customerId,
                        AccountingCode = accountingCode,
                        AccountingCodeDescription = accountingCodeDescription,
                        CustomerVatRate = customerVatRate,
                        IsFlexible=contract.PreviousVersion.IsFlexible,
                        OfferCodeCurrent=contract.PreviousVersion.OfferCodeCurrent
                    };
                }
            }

            return details;
        }

        public ReadModel.CommercialContractCustomerDetails GetCustomerDetails(int loginId)
        {
            return new ReadModel.CommercialContractCustomerDetails
            {
                VatRate = GetCustomerVatRateByLoginId(loginId),
                HasCloudAccount = technoCommReadModelInterface.GetCommercialContractCloudComputing(loginId).Any(),
                HasOutgoingCloudMigration = technoCommReadModelInterface.GetCommercialContractMigrationCustomerContracts(loginId).Any(contract => contract.HasCloudServiceLastVersion && contract.HasPendingMigration),
                HasIncomingCloudMigration = technoCommReadModelInterface.GetCommercialContractPendingMigrations(loginId).Any(contract => contract.HasCloudServiceLastVersion)
            };
        }

        private decimal GetCustomerVatRate(int customerId)
        {
            return commReadModelInterface.GetVatRateForCustomer(customerId.ToString()).Rate;
        }

        private decimal GetCustomerVatRateByLoginId(int loginId)
        {
            int? customerId = technoCustReadModelInterface.GetAnagraficaIDByLoginId(loginId);
            if (!customerId.HasValue)
            {
                throw new Exception("GetAnagraficaIDByLoginId returned empty result.");
            }

            return GetCustomerVatRate(customerId.Value);
        }
    }
}