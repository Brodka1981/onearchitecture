using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Linq;
using Aruba.Business.ReadModel;
using Enums = Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using CerberoSec = Aruba.ServiceReferences.CerberoSecService;
using CloudComputing = Aruba.ServiceReferences.CloudComputing;
using DTO = Aruba.Business.DTO;
using System.Text.RegularExpressions;
using System.Net.Http;
using Newtonsoft.Json;
using Aruba.Interfaces.Helpers.SysIntConnector;

namespace Aruba.Interfaces.ReadModel
{
    public partial class TECHNO_COMM_ReadModelInterface
    {
        public CommercialContractInfoResult GetCommercialContracts(string partitaIva = null, string companyName = null, string login = null, string cloudLogin = null, string contractCode = null,
            DateTime? contractDateFrom = null, DateTime? contractDateTo = null, int? orderId = null, DateTime? orderDateFrom = null, DateTime? orderDateTo = null,
            DateTime? invoicingCycleFrom = null, DateTime? invoicingCycleTo = null, int? contractStatusId = null, string contractEvasionStatusIds = null,
            bool? isInvoicingDepartmentOK = null, bool? isExpired = null, bool? isDraft = null, string multiorderId = null, string contractContentTypeIds = null,
            bool? isDeprovisioned = null, int? salesOperatorAddressId = null, bool? isFlexible = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            CommercialContractInfoResult result = new CommercialContractInfoResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var contracts = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContracts(partitaIva, companyName, login, cloudLogin, contractCode,
                contractDateFrom.HasValue ? (DateTime?)contractDateFrom.Value.Date : null, contractDateTo.HasValue ? (DateTime?)contractDateTo.Value.Date : null,
                orderId, orderDateFrom.HasValue ? (DateTime?)orderDateFrom.Value.Date : null, orderDateTo.HasValue ? (DateTime?)orderDateTo.Value.Date : null,
                invoicingCycleFrom.HasValue ? (DateTime?)invoicingCycleFrom.Value.Date : null, invoicingCycleTo.HasValue ? (DateTime?)invoicingCycleTo.Value.Date : null,
                contractStatusId, contractEvasionStatusIds, isInvoicingDepartmentOK, isExpired, isDraft, multiorderId, contractContentTypeIds, isDeprovisioned, salesOperatorAddressId,
                isFlexible, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.CommercialContracts = contracts.Select(contract => new CommercialContractInfo
            {
                CommContractsID = contract.CommContractsID,
                ContractCode = contract.ContractCode,
                SAPCode = contract.SAPCode,
                ContractEmail = contract.ContractEmail,
                CustomerID = contract.CustomerID,
                ContractDate = contract.ContractDate,
                ContractEffectiveDate = contract.ContractEffectiveDate,
                ContractExpirationDate = contract.ContractExpirationDate,
                NextRenewServiceDate = contract.NextRenewServiceDate,
                ContractDurationMonth = contract.ContractDurationMonth,
                ContractStatusId = contract.ContractStatusID,
                ContractEvasionStatusId = contract.ContractEvasionStatusID,
                HasPartialEvadedVersions = contract.HasPartialEvadedVersions.Value,
                EvasionFlowStatus = contract.EvasionFlowStatus,
                RenewDurationMonth = contract.RenewDurationMonth,
                CompanyName = contract.CompanyName,
                PartitaIva = contract.PartitaIva,
                Email = contract.Email,
                Address = contract.Address,
                Commune = contract.Commune,
                IsDraft = contract.IsDraft,
                ServicesPrice = contract.ServicesPrice,
                Login = contract.Login,
                LoginId = contract.LoginID,
                IsToEvade = contract.IsToEvade.Value, // this is guarded in SP so it will never be null (EF mapping issue)
                IsInvoicingDepartmentOK = contract.IsInvoicingDepartmentOK,
                SendMailToCustomer = contract.SendMailToCustomer,
                IsDummyContract = contract.IsDummyContract,
                IsExpired = contract.IsExpired.Value,
                ContractContentTypeID = contract.ContractContentTypeID,
                CloudLogin = contract.CloudLogin,
                
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        
        public List<CommercialContractServicesItemsByResourcesResult> GetCommercialContractServicesItemsByResources(string login = null, string resourcesCodes = null)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractsServicesItemsByResources(login, resourcesCodes)     
            .Select(contractsServicesItemsResources => new CommercialContractServicesItemsByResourcesResult
            {
                ContractCode = contractsServicesItemsResources.ContractCode,
                ServiceDescription = contractsServicesItemsResources.ServiceDescription,
                ItemDescription = contractsServicesItemsResources.ItemDescription,
                ResourceCode = contractsServicesItemsResources.ResourceCode,
                ServiceIdPosizioneSAP=contractsServicesItemsResources.ServiceIdPosizioneSAP,
                ItemIdPosizioneSAP=contractsServicesItemsResources.ItemIdPosizioneSAP,
                ItemActivationDate=contractsServicesItemsResources.itemActivationDate,
                ItemExpirationDate=contractsServicesItemsResources.itemExpirationDate
            }).ToList();            
        }

        public CommercialContractCloudInfoResult GetCommercialContractsCloud(string login = null, string cloudLogin = null, bool? isFlexible = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            CommercialContractCloudInfoResult result = new CommercialContractCloudInfoResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var contracts = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractsCloud(login, cloudLogin, isFlexible, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.CommercialContracts = contracts.Select(contract => new CommercialContractCloudInfo
            {
                CommContractsID = contract.CommContractsID,
                ContractCode = contract.ContractCode,
                ContractEmail = contract.ContractEmail,
                CustomerID = contract.CustomerID,
                ContractDate = contract.ContractDate,
                ContractEffectiveDate = contract.ContractEffectiveDate,
                ContractExpirationDate = contract.ContractExpirationDate,
                NextRenewServiceDate = contract.NextRenewServiceDate,
                ContractDurationMonth = contract.ContractDurationMonth,
                ContractStatusId = contract.ContractStatusID,
                ContractEvasionStatusId = contract.ContractEvasionStatusID,
                HasPartialEvadedVersions = contract.HasPartialEvadedVersions.Value,
                EvasionFlowStatus = contract.EvasionFlowStatus,
                RenewDurationMonth = contract.RenewDurationMonth,
                CompanyName = contract.CompanyName,
                PartitaIva = contract.PartitaIva,
                Email = contract.Email,
                Address = contract.Address,
                Commune = contract.Commune,
                IsDraft = contract.IsDraft,
                ServicesPrice = contract.ServicesPrice,
                Login = contract.Login,
                LoginId = contract.LoginID,
                IsToEvade = contract.IsToEvade.Value, // this is guarded in SP so it will never be null (EF mapping issue)
                IsInvoicingDepartmentOK = contract.IsInvoicingDepartmentOK,
                SendMailToCustomer = contract.SendMailToCustomer,
                IsDummyContract = contract.IsDummyContract,
                IsExpired = contract.IsExpired.Value,
                ContractContentTypeID = contract.ContractContentTypeID,
                CloudLogin = contract.CloudLogin,
                IsFlexible=contract.IsFlexible
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }
        public CommercialContractDistinctCloudArticlesInfoResult GetCommercialContractDistinctCloudArticlesByLogin(string login = null, int? contractID = null)
        {
            CommercialContractDistinctCloudArticlesInfoResult result = new CommercialContractDistinctCloudArticlesInfoResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var listOfArticleId = dal.ArubaTechnorailContext.USP_CommercialContracts_GetDistinctCloudArticlesByLogin(login, contractID, totalRecord);

            result.ArticlesID = listOfArticleId.Select(a => a.Value)
                .ToList();

            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }
        
        public CommercialContract GetCommercialContract(int contractId, int? versionId = null)
        {
            CommercialContract result = null;

            var contract = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContract(contractId, versionId).SingleOrDefault();
            if (contract != null)
            {
                result = new CommercialContract
                {
                    Attachments = GetCommercialContractAttachments(contract.CommContractsID),
                    ContractId = contract.CommContractsID,
                    BillingTypeId = contract.BillingTypeID,
                    BillingMonthlyFrequency = contract.BillingFrequency,
                    BrandId = contract.BrandID,
                    CompanyId = contract.CompanyID,
                    ContractCode = contract.ContractCode,
                    SAPCode = contract.SAPCode,
                    ContractDate = contract.ContractDate,
                    OfferCode = contract.OfferCode,
                    ContractEmail = contract.ContractEmail,
                    NegotiationInProgress = contract.NegotiationInProgress,
                    RenewalFromCustomerArea = contract.RenewalFromCustomerArea,
                    ContractDurationMonth = contract.ContractDurationMonth,
                    ContractServices = GetCommercialContractServices(contract.CommContractsID,versionId),
                    ContractVersionId = contract.ContractVersionID,
                    ContractStatusId = contract.ContractStatusID,
                    Customer = GetCommercialContractCustomer(contract.LoginID),
                    LoginId = contract.LoginID,
                    IsAutoRenew = contract.IsAutoRenew,
                    IsDraft = contract.IsDraft,
                    IsDummy = contract.IsDummyContract,
                    IsEvaded = contract.IsEvaded.HasValue ? contract.IsEvaded.Value : false,
                    IsToEvade = contract.IsToEvade.HasValue ? contract.IsToEvade.Value : false,
                    ContractEvasionStatusId = contract.ContractEvasionStatusId,
                    Notes = GetCommercialContractNotes(contract.CommContractsID),
                    BillingNote = contract.BillingNote,
                    PaymentTermId = contract.PaymentTermID,
                    OneTimePaymentTermId = contract.OneTimePaymentTermID,
                    RenewDurationMonth = contract.RenewDurationMonth,
                    HasAllVersionsOrders = contract.HasAllVersionsOrders.Value,
                    HasCurrentVersionOrders = contract.HasCurrentVersionOrders.Value,
                    IsDeletable = contract.IsDeletable.Value,
                    IsHeaderModificable = contract.IsHeaderModificable.Value,
                    HasPendingUpgrade = contract.HasPendingUpgrade,
                    HasLastEvadedConfiguration = contract.HasLastEvadedConfiguration.Value,
                    NextRenewServiceDate = contract.NextRenewServiceDate,
                    ContractEffectiveDate = contract.ContractEffectiveDate,
                    ContractExpirationDate = contract.ContractExpirationDate,
                    ActiveCommContractsVersionId = contract.ActiveCommContractsVersionID,
                    LastCommContractsVersionId = contract.LastCommContractsVersionID,
                    IsInvoicingDepartmentOK = contract.IsInvoicingDepartmentOK,
                    SendMailToCustomer = contract.SendMailToCustomer,
                    IsBillingBody = contract.IsBillingBody ?? false,
                    IsEvadedConfiguration = contract.IsEvadedConfiguration,
                    EvasionFlowStatus = contract.EvasionFlowStatus,
                    IsRenewable = contract.IsRenewable ?? false,
                    IsDeprovisioned = contract.IsDeprovisioned ?? false,
                    IsBillingLocked = contract.IsBillingLocked,
                    MinRenewMonthPossible = GetCommercialContractMonthsTo(contract.ContractExpirationDate, contract.BillingFrequency.GetValueOrDefault() != 0 ? contract.BillingFrequency.GetValueOrDefault() : 1),
                    HasPartialEvadedVersions = contract.HasPartialEvadedVersions.Value,
                    AccountingCode = contract.AccountingCode,
                    NumberOfVersions = contract.NumberOfVersions.Value,
                    SalesOperatorAddressId = contract.SalesOperatorAddressID,
                    IsFullyEvaded = contract.IsFullyEvaded.Value,
                    MigratedContractCode = contract.MigratedContractCode,
                    MigratedLoginId = contract.MigratedLoginID,
                    MigratedCloudComputingId = contract.MigratedCloudComputingID,
                    MigrationDate=contract.MigrationDate,
                    HasPendingMigration = contract.HasPendingMigration.Value,
                    IsBillingPostponed = contract.IsBillingPostponed,
                    IsFlexible=contract.IsFlexible,
                    OfferCodeCurrent=contract.OfferCodeCurrent,
                    IdDocumento=contract.IdDocumento,
                    CodiceCIG =contract.CodiceCIG,
                    ForcedActivationDate = contract.ForcedActivationDate,
                    IsBillingManually=contract.IsBillingManually
                };
            }

            return result;
        }

        public CustomerResult GetCommercialContractCustomer(int loginId)
        {
            CustomerResult contractCustomer = null;

            var totRec = new ObjectParameter("TotalRecord", typeof(int));
            var customer = dal.ArubaTechnorailContext.USP_Anagrafica_GetCustomers(null, null, null, loginId, null, null, null, null, null, null, null, null, null, null, null, null, true, null, null, totRec).SingleOrDefault();
            if (customer != null)
            {
                contractCustomer = new CustomerResult
                {
                    BrandCode = customer.BrandCode,
                    BrandName = customer.BrandName,
                    CompanyCode = customer.CompanyCode,
                    CompanyName = customer.CompanyName,
                    CustomerBusinessName = customer.BussinesName,
                    CustomerCode = customer.LoginId.ToString(),
                    CustomerFirstName = customer.FirstName,
                    CustomerLastName = customer.LastName,
                    Email = customer.Email,
                    FaxNumber = new PhoneNumber { Number = customer.FaxNumber },
                    FiscalCode = customer.FiscalCode,
                    MobilePhoneNumber = new PhoneNumber { Number = customer.MobilePhoneNumber },
                    PhoneNumber = new PhoneNumber { Number = customer.PhoneNumber },
                    UserName = customer.Login,
                    CloudUserName = customer.CloudLogin,
                    VatNumber1 = customer.VatNumber,
                    StateCode = customer.StateCode,
                    ProvinceCode = customer.ProvinceCode,
                    Commune = customer.Commune,
                    Address = customer.Address,
                    IsCloudRetailer = customer.IsCloudRetailer.Value
                };
            }

            return contractCustomer;
        }

        public List<CommercialContractNoteInfo> GetCommercialContractNotes(int contractId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractNotes(contractId)
                .Select(note => new CommercialContractNoteInfo
                {
                    NoteId = note.CommContractsNotesID,
                    Content = note.Note,
                    LastChangeAuthor = note.ModifiedBy,
                    LastChangeDate = note.ModifiedOn
                }).ToList();
        }

        private int GetCommercialContractMonthsTo(DateTime? beginDate, int step = 1)
        {
            int result = 0;

            if (beginDate.HasValue)
            {
                DateTime endDate = DateTime.Today;

                if (beginDate.Value < endDate)
                {
                    while (beginDate.Value <= endDate)
                    {
                        result += step;
                        beginDate = beginDate.Value.AddMonths(step);
                    }

                    result--;
                }
            }

            return result;
        }
        public List<CommercialContractService> GetCommercialContractServices(int contractId, int? versionId = null)
        {
            var contractServices = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractServicesByContractId(contractId, versionId).ToList();
            var listOfContractServiceIds = contractServices.Select(contractService => contractService.ServiceId);
            var contractServiceIds = string.Join(",", listOfContractServiceIds);
            var serviceItems = GetCommercialContractServiceItems(contractServiceIds);
            List<CommercialContractServiceMetadata> servicesMetadata = GetCommercialContractServicesMetadata(contractServiceIds);
            
            var result = contractServices.Select(contractService => new CommercialContractService
            {
                Description = contractService.Description,
                HasPricesInItemsDetail = contractService.HasPricesInItemsDetail,
                Items = serviceItems.ContainsKey(contractService.ServiceId)
                        ? serviceItems[contractService.ServiceId]
                        : new List<CommercialContractServiceItem>(),
                Note = contractService.Note,
                Quantity = contractService.Quantity,
                PriceMonthly = contractService.PriceMonthly,
                PriceOneTime = contractService.PriceOneTime,
                ServiceArticleCategoryId = contractService.ServiceArticleCategoryID,
                ServiceArticleCategoryName = contractService.ServiceArticleCategoryName,
                ServiceArticleId = contractService.ServiceArticleID,
                ServiceArticleSubCategoryId = contractService.ServiceArticleSubCategoryID,
                ServiceArticleSubCategoryName = contractService.ServiceArticleSubCategoryName,
                ServiceId = contractService.ServiceId,
                ServiceType = (CommercialContractServiceType)contractService.CommContractsServicesTypesID,
                IsDeprovisioned = contractService.IsDeprovisioned ?? false,               
                IsMetadataReady = contractService.IsMetadataReady,
                IsCustom=contractService.IsCustom,
                IdPosizioneSAP=contractService.IdPosizioneSAP,
                ServiceMetadataCollection = servicesMetadata.Where(serviceMetadata => serviceMetadata.ContractServicesId == contractService.ServiceId).ToList(),
            }).ToList();

            return result;
        }

        public Dictionary<int, List<CommercialContractServiceItem>> GetCommercialContractServiceItems(string contractServiceIds)
        {

            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractServicesItemsByContractServiceIds(contractServiceIds)
                .GroupBy(serviceItem => serviceItem.ServiceId)
                .ToDictionary(serviceItem => serviceItem.Key, groupedServiceItem => groupedServiceItem
                .Select(serviceItem => new CommercialContractServiceItem
                {
                    ArticleId = serviceItem.ArticleId,
                    CategoryId = serviceItem.CategoryId,
                    Description = serviceItem.Description,
                    IsBaseConfig = serviceItem.IsBaseConfig,
                    IsBundle = serviceItem.IsBundle,
                    IsMasterServiceArticle = serviceItem.IsMasterServiceArticle,
                    IsDiscountArticle = serviceItem.IsDiscountArticle,
                    OriginalPrice = serviceItem.OriginalPrice ?? 0,
                    PriceMonthly = serviceItem.PriceMonthly,
                    PriceOneTime = serviceItem.PriceOneTime,
                    ProductCode = serviceItem.ProductCode,
                    ArticleAccountingOneTime = serviceItem.ArticleAccountingOneTime.Value,
                    ArticleAccountingRecurrent = serviceItem.ArticleAccountingRecurrent.Value,
                    Quantity = serviceItem.Quantity,                   
                    ServiceItemId = serviceItem.ServiceItemId,
                    SubCategoryId = serviceItem.SubCategoryId,
                    ResourceCode = serviceItem.ResourceCode,
                    IdPosizioneSAP=serviceItem.IdPosizioneSAP,
                    ActivationDate=serviceItem.ActivationDate,
                    ExpirationDate=serviceItem.ExpirationDate,
                    IdPosizioneSAPRif=serviceItem.IdPosizioneSAPRif
                }).ToList());
        }

        public List<CommercialContractAttachmentInfo> GetCommercialContractAttachments(int contractId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractAttachmentsByContractId(contractId)
                .Select(attachment => new CommercialContractAttachmentInfo
                {
                    AttachmentId = attachment.CommContractAttachmentsID,
                    Filename = attachment.Filename,
                    InternalFilename = attachment.InternalFilename,
                    UploadDate = attachment.UploadDate
                }).ToList();
        }

        public CommercialContractAttachmentInfo GetCommercialContractAttachmentInfo(int attachmentId)
        {
            CommercialContractAttachmentInfo result = null;

            var attachment = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractAttachment(attachmentId).SingleOrDefault();

            if (attachment != null)
            {
                result = new CommercialContractAttachmentInfo
                {
                    AttachmentId = attachment.CommContractAttachmentsID,
                    Filename = attachment.Filename,
                    InternalFilename = attachment.InternalFilename,
                    UploadDate = attachment.UploadDate
                };
            }

            return result;
        }

        public List<CommercialContractArticleInfo> GetCommercialContractArticles(int? categoryId, int? subcategoryId, string description)
        {
            return dal.ArubaTechnorailContext.USP_Articoli_GetByCategorySubAndDesc(null, categoryId, subcategoryId, description).Select(a => new CommercialContractArticleInfo
            {
                ArticleId = a.ArticleId,
                CategoryId = a.CategoryId,
                CategoryName = a.CategoryName,
                SubCategoryId = a.SubCategoryId,
                SubCategoryName = a.SubCategoryName,
                ArticleDescription = a.ArticleDescription,
                OriginalPrice = a.OriginalPrice ?? 0,
                DefaultPriceActivation = a.PriceActivation,
                DefaultPriceRecurring = a.Price,
                DefaultPriceCost = a.OriginalPrice,
                ArticleAccountingOneTime = a.ArticleAccountingOneTime.Value,
                ArticleAccountingRecurrent = a.ArticleAccountingRecurrent.Value,
                IsCustomPackages=a.IsCustomPackages
            }).ToList();
        }

        public List<CommercialContractCategoryInfo> GetCommercialContractCategories()
        {
            return dal.ArubaTechnorailContext.USP_Articoli_GetAllCategories().Select(category => new CommercialContractCategoryInfo
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CategoryType = category.CategoryType
            }).ToList();
        }

        public List<CommercialContractSubcategoryInfo> GetCommercialContractSubcategories()
        {
            return dal.ArubaTechnorailContext.USP_Articoli_GetAllSubcategories().Select(subcategory => new CommercialContractSubcategoryInfo
            {
                SubcategoryId = subcategory.SubCategoryId,
                CategoryId = subcategory.CategoryId,
                SubcategoryName = subcategory.CategoryName,
                SortOrder = subcategory.SortOrder
            }).ToList();
        }

        public List<CommercialContractBillingType> GetCommercialContractBillingTypes()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetBillingTypes(null).Select(billingType => new CommercialContractBillingType
            {
                BillingTypeId = billingType.BillingTypeId,
                Description = billingType.Description,
                MonthlyFrequency = billingType.MonthlyFrequency
            }).ToList();
        }

        public CommercialContractBillingType GetCommercialContractBillingType(int billingTypeId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetBillingTypes(billingTypeId).Select(billingType => new CommercialContractBillingType
            {
                BillingTypeId = billingType.BillingTypeId,
                Description = billingType.Description,
                MonthlyFrequency = billingType.MonthlyFrequency
            }).SingleOrDefault();
        }

        public List<CommercialContractPaymentTerm> GetCommercialContractPaymentTerms()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetPaymentTerms().Select(paymentTerm => new CommercialContractPaymentTerm
            {
                PaymentTermId = paymentTerm.PaymentTermId,
                Description = paymentTerm.Description
            }).ToList();
        }

        public List<CommercialContractStatus> GetCommercialContractStatuses()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractStatuses().Select(contractStatus => new CommercialContractStatus
            {
                ContractStatusId = contractStatus.ContractsStatusID,
                Description = contractStatus.Description,
                IsDisabled = contractStatus.IsDisabled
            }).ToList();
        }

        public List<CommercialContractEvasionStatus> GetCommercialContractEvasionStatuses()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractEvasionStatuses().Select(contractStatus => new CommercialContractEvasionStatus
            {
                ContractEvasionStatusId = contractStatus.ContractsEvasionStatusID,
                Description = contractStatus.Description,
                IsEvaded = contractStatus.IsEvaded,
                IsToEvade = contractStatus.IsToEvade,
                IsToPay = contractStatus.IsToPay
            }).ToList();
        }

        public List<CommercialContractServiceTypeCategory> GetCommercialContractServiceTypeCategories()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetServicesTypesCategories()
                .Select(category => new CommercialContractServiceTypeCategory
                {
                    CompatibilityCategoryId = category.CompatibilityCategoryID,
                    CompatibilitySubCategoryId = category.CompatibilitySubCategoryID,
                    CompatibilityArticleId = category.CompatibilityArticleID,
                    ServiceType = category.ServiceTypeID
                }).ToList();
        }

        public List<CommercialContractServiceTypeCategory> GetCommercialContractMasterServiceArticleRules()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetMasterServiceArtcileRules()
                .Select(category => new CommercialContractServiceTypeCategory
                {
                    CompatibilityCategoryId = category.CompatibilityCategoryID,
                    CompatibilitySubCategoryId = category.CompatibilitySubCategoryID,
                    CompatibilityArticleId = category.CompatibilityArticleID,
                    ServiceType = category.ServiceTypeID
                }).ToList();
        }

        public List<CommercialContractServiceTypeCategory> GetCommercialContractDiscountArticleRules()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetDiscountArticleRules()
                .Select(category => new CommercialContractServiceTypeCategory
                {
                    CompatibilityCategoryId = category.CompatibilityCategoryID,
                    CompatibilitySubCategoryId = category.CompatibilitySubCategoryID,
                    CompatibilityArticleId = category.CompatibilityArticleID,
                    ServiceType = category.ServiceTypeID
                }).ToList();
        }

        public List<CommercialContractServiceArticleCompatibilityRule> GetCommercialContractServiceArticleCompatibilityRules()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetServicesArticlesCategoriesCompatibilityRules()
                .Select(rule => new CommercialContractServiceArticleCompatibilityRule
                {
                    CategoryId = rule.CategoryID,
                    CompatibilityArticleId = rule.CompatibilityArticleID,
                    CompatibilityCategoryId = rule.CompatibilityCategoryID,
                    CompatibilitySubCategoryId = rule.CompatibilitySubCategoryID,
                    ServiceArticleId = rule.ServiceArticleID,
                    SubCategoryId = rule.SubCategoryID
                }).ToList();
        }

        public List<CommercialContractServiceArticleValidationRule> GetCommercialContractServiceArticleValidationRules()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetServicesArticlesCategoriesValidationRules()
                .Select(rule => new CommercialContractServiceArticleValidationRule
                {
                    CategoryId = rule.CategoryID,
                    CompatibilityArticleId = rule.CompatibilityArticleID,
                    CompatibilityCategoryId = rule.CompatibilityCategoryID,
                    CompatibilitySubCategoryId = rule.CompatibilitySubCategoryID,
                    IsOrRule = rule.IsOrRule,
                    ServiceArticleId = rule.ServiceArticleID,
                    SubCategoryId = rule.SubCategoryID,
                    MinQuantity = rule.MinQuantity,
                    MaxQuantity = rule.MaxQuantity
                }).ToList();
        }

        public bool IsServiceItemEvaded(int commContractId, int commContractVersionId, int serviceItemId)
        {
            var itemsCount = dal.ArubaTechnorailContext.Database.SqlQuery<int?>(
                                @"Select COUNT(*) 
                                from [CommContractsServicesItemsEvasion]
                                Where CommContractsId = @CommContractsId AND CommContractsVersionId = @CommContractsVersionId AND CurrentCommContractsServicesItemsID = @CurrentCommContractsServicesItemsID AND IsEvaded = 1", 
                                new System.Data.SqlClient.SqlParameter("CommContractsId", commContractId),
                                new System.Data.SqlClient.SqlParameter("CommContractsVersionId", commContractVersionId),
                                new System.Data.SqlClient.SqlParameter("CurrentCommContractsServicesItemsID", serviceItemId)
                        ).SingleOrDefault() ?? 0;

            return itemsCount > 0;
        } 

        public bool IsCommercialContractCodeUnique(string contractCode, int? contractId = null)
        {
            var result = new ObjectParameter("result", typeof(bool));

            dal.ArubaTechnorailContext.USP_CommercialContracts_IsContractCodeUnique(contractCode, contractId, result);

            return (bool)result.Value;
        }

        public CommercialContractMultiorder GetCommercialContractMultiorderDetail(string multiorderId)
        {
            var lstBase = dal.ArubaTechnorailContext.USP_CommercialContracts_GetMultiOrderDetail(multiorderId).ToList();
            var multiOrderDetail = lstBase
                .Select(mo => new CommercialContractMultiorder()
                {
                    ContractCode = mo.ContractCode,
                    ContractId = mo.CommContractsID,
                    RequestSavingType = (Business.ReadModel.Enums.CommContractsRequestSavingType)mo.CommContractsRequestSavingTypeId,
                    VersionId = mo.CommContractsVersionID
                })
                .FirstOrDefault();

            multiOrderDetail.Orders = lstBase.Select(mo => mo.IdOrdine).ToList();

            return multiOrderDetail;
        }

        public CommercialContractDetail GetCommercialContractDetail(string commercialContractCode, int? versionId)
        {
            var lstBase = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractDetail(commercialContractCode, versionId).ToList();
            
            var commercialContractDetail = lstBase.Select(
                c => new CommercialContractDetail()
                {
                    Id = c.contr_id,
                    CustomerId = c.contr_CustomerID,
                    CompanyId = c.contr_CompanyID,
                    ContractCode = c.contr_Code,
                    LastCommContractsVersionID = c.contr_LastCommContractsVersionID,
                    StatusID = c.contr_CommContractsStatusID,
                    EvasionStatus = c.contr_CommContractsEvasionStatusID.HasValue ? (Aruba.Business.ReadModel.Enums.CommContractsEvasionStatus)c.contr_CommContractsEvasionStatusID : (Aruba.Business.ReadModel.Enums.CommContractsEvasionStatus?)null,
                    IsEvaded = c.contr_CommContractsEvasionIsEvaded.HasValue ? c.contr_CommContractsEvasionIsEvaded : null,
                    IsToPay = c.contr_CommContractsEvasionIsToPay.HasValue ? c.contr_CommContractsEvasionIsToPay : null,
                    IsToEvade = c.contr_CommContractsEvasionIsToEvade.HasValue ? c.contr_CommContractsEvasionIsToEvade : null,
                    NextRenewServiceDate = c.contr_NextRenewServiceDate,
                    VersionID = c.contrvers_id,
                    ContractDate = c.contrvers_Date,
                    ContractInputDate = c.contrvers_ContractDate,
                    DurationMonth = c.contrvers_DurationMonth,
                    IsAutoRenew = c.contrvers_IsAutoRenew,
                    IsDraft = c.contrvers_IsDraft,
                    LoginID = c.contr_LoginID,
                    MultiordersCreated = c.contrvers_MultiordersCreated,
                    PaymentTermId = c.contrvers_PaymentTermsID.HasValue ? c.contrvers_PaymentTermsID.Value : (int?)null,
                    PaymentTermIsAnticipated = c.contrvers_PaymentIsAnticipated.HasValue ? c.contrvers_PaymentIsAnticipated.Value : (bool?)null,
                    PaymentTypeId = c.contrvers_PaymentTypeID,
                    OneTimePaymentTermId = c.contrvers_OneTimePaymentTermsID.HasValue ? c.contrvers_OneTimePaymentTermsID.Value : (int?)null,
                    OneTimePaymentTermIsAnticipated = c.contrvers_OneTimePaymentIsAnticipated.HasValue ? c.contrvers_OneTimePaymentIsAnticipated.Value : (bool?)null,
                    OneTimePaymentTypeId = c.contrvers_OneTimePaymentTypeID,
                    ServiceRenewMonthlyFrequency = c.contrvers_BillingTypeMonthlyFrequency,
                    HasPendingUpgrade = c.contrvers_HasPendingUpgrade,
                    Login = c.contr_Login,
                    PrevCommContractsVersionID = c.contrvers_PrevCommContractsVersionID,
                    IsInvoicingDepartmentOK = c.contrvers_IsInvoicingDepartmentOK,
                    IsEvadedConfiguration = c.contrvers_IsEvadedConfiguration,
                    FirstMultiorderCreated = c.contr_FirstMultiorderCreated,
                    SendMailToCustomer = c.contr_SendMailToCustomer,
                    IsDummyContract = c.contr_IsDummyContract,
                    BillingTypeId = c.contrvers_BillingTypeID,
                    RenewDurationMonth = c.contrvers_RenewDurationMonth,
                    IsBillingLocked = c.contrvers_IsBillingLocked,
                    IsBillingPostponed = c.contrvers_IsBillingPostponed,
                    IsFlexible = c.IsFlexible,
                    ForcedActivationDate = c.ForcedActivationDate
                })
                .GroupBy(x => new { x.Id })
                .Select(x => x.First()).ToList();

            commercialContractDetail.ForEach(s => s.Services =
                lstBase.Where(c => c.contr_id == s.Id && c.contrvers_id == s.VersionID)
                .GroupBy(x => x.serv_id)
                .Select(x => x.First())
                .Select(serv => new CommercialContractServiceDetail()
                {
                    Id = serv.serv_id,
                    Description = serv.serv_Description,
                    PriceMonthly = serv.serv_PriceMontly,
                    PriceOneTime = serv.serv_PriceOneTime,
                    Quantity = serv.serv_Quantity,
                    HasPricesInItemsDetail = serv.serv_HasPricesInItemsDetail,
                    ServiceArticleID = serv.serv_ServiceArticleID,
                    ServiceArticleDes = serv.serv_ServiceArticleDes,
                    ServiceArticleCode = serv.serv_ServiceArticleCode,
                    ServicesStatusID = serv.serv_ServicesStatusID,
                    ServiceType = (Business.ReadModel.Enums.CommContractsServiceType)serv.serv_ServiceTypeId,
                    ServiceTypeDes = serv.serv_ServiceTypeDes,
                    PrevCommContractsServicesID = serv.serv_PrevCommContractsServicesID,
                    EvadedQuantity = serv.serv_EvadedQuantity.GetValueOrDefault(0),
                    IsCustom=serv.serv_IsCustom,
                    IdPosizioneSAP=serv.serv_IdPosizioneSAP,
                    ServiceItems = lstBase.Where(i => i.serv_id == serv.serv_id)
                        .GroupBy(x => x.servitem_id)
                        .Select(x => x.First())
                        .Select(item => new CommercialContractServiceItemDetail()
                        {
                            Id = item.servitem_id,
                            ArticleID = item.servitem_ArticleId,
                            IsDiscountArticle = item.servitem_IsDiscountArticle,
                            CategoryId = item.servitem_CategoryId,
                            SubcategoryId = item.servitem_SubcategoryId,
                            ArticleDes = item.servitem_ArticleDes,
                            ArticleCode = item.servitem_ArticleCode,
                            Description = item.servitem_Des,
                            IsBaseConfig = item.servitem_IsBaseConfig,
                            ProductCode = item.servitem_ProductCode,
                            Quantity = item.servitem_Quantity,
                            IsBundle = item.servitem_IsBundle,
                            IsMasterServiceArticle = item.servitem_IsMasterServiceArticle,
                            PriceMonthly = item.servitem_PriceMonthly,
                            PriceOneTime = item.servitem_PriceOneTime,
                            PrevCommContractsServicesItemsID = item.servitem_PrevCommContractsServicesItemsID,
                            IdPosizioneSAP = item.servitem_IdPosizioneSAP,
                            IdPosizioneSAPRif=item.servItem_IdPosizioneSAPRif,
                            ActivationDate=item.servitem_ActivationDate,
                            ExpirationDate=item.servItem_ExpirationDate,
                            EvadedQuantity = item.servitem_EvadedQuantity.GetValueOrDefault(0)                            
                        }).ToList(),
                    ServicesAssigned = lstBase.Where(i => i.serv_id == serv.serv_id && i.assignserv_ServiceID.HasValue)
                        .GroupBy(x => x.assignserv_ServiceID)
                        .Select(x => x.First())
                        .Select(assignedService => new CommercialContractServicesAssigned()
                        {
                            ServiceID = assignedService.assignserv_ServiceID.Value,
                            StatusID = assignedService.assignserv_StatusID,
                            ExpirationDate = assignedService.assignserv_ExpirationDate
                        }).ToList(),
                    Orders = lstBase.Where(i => i.serv_id == serv.serv_id && i.orders_id.HasValue)
                        .GroupBy(x => x.orders_id)
                        .Select(x => x.First())
                        .Select(orders => new CommercialContractServiceOrder()
                        {
                            Id = orders.orders_id.Value,
                            Cancelled = orders.orders_Annullato.Value
                        }).ToList(),
                }).ToList()
            );

            return commercialContractDetail.FirstOrDefault();
        }

        public List<CommercialContractToRenew> GetCommercialContractsToRenew(DateTime dateLimit, DateTime datePrepaidLimit, int minDaysToMounth, bool? isFlexible = null,bool includePrepared=false)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractsToRenew(dateLimit, datePrepaidLimit, minDaysToMounth, isFlexible)
                .Where(x=> x.IDStatoPreparazione!=1 || includePrepared==true )
                .Select(contract => new CommercialContractToRenew()
                {
                    ContractCode = contract.ContractCode,
                    HasPendingMigration = contract.HasPendingMigration.Value,
                    IDStatoPreparazione = contract.IDStatoPreparazione

                }).ToList();
        }

        public List<CommercialContractServiceArticleTypeMap> GetCommercialContractServiceTypeMaps()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetArticleTypeMappings()
                .Select(m => new CommercialContractServiceArticleTypeMap()
                {
                    ArticleID = m.ArticleID,
                    ArticleType = (CommContractsArticleType)m.CommContractsArticleTypesID,
                    CategoryID = m.CategoryID,
                    SubCategoryID = m.SubCategoryID,
                    ServiceType = m.CommContractsServicesTypesID,
                    CorrelationArticleID = m.CorrelationArticleID,
                    CorrelationArticleDes = m.CorrelationArticleDes,
                    IsValidForDiscount = m.IsValidForDiscount ?? false
                }).ToList();
        }

        public CommercialContractMultiOrderInfoResult GetCommercialContractMultiOrders(int commercialContractId, DateTime? dateMigrationToSAP = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var result = new CommercialContractMultiOrderInfoResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));

            var multiOrders = new List<CommercialContractMultiOrderInfo>();
            var results = dal.ArubaTechnorailContext.USP_CommercialContracts_GetMultiOrders(commercialContractId, sortBy, sortMode, currentPage, pageSize, totalRecord).ToList();

            //Get only orders made before migration to sap
            if (dateMigrationToSAP != null)
                results = results.Where(x => x.OrderDate > dateMigrationToSAP).ToList();

            foreach (var ordersGroup in results.GroupBy(order => order.MultiOrdersID))
            {
                var multiOrder = new CommercialContractMultiOrderInfo
                {
                    MultiOrderID = ordersGroup.Key,
                    RequestSavingType = ordersGroup.First().RequestSavingType,
                    Canceled = ordersGroup.First().Canceled.Value,
                    IsCancellable = ordersGroup.First().IsCancellable.Value,
                    TotalCost = 0,
                    RequestSavingTypeId = ordersGroup.First().RequestSavingTypeId.HasValue ? (Enums.CommContractsRequestSavingType)ordersGroup.First().RequestSavingTypeId.Value : (Enums.CommContractsRequestSavingType?)null,
                    Orders = new List<CommercialContractOrderInfo>(),
                    MaxCommunicationDataOnUtc = ordersGroup.First().MaxCommunicationDataOnUtc
                };

                foreach (var order in ordersGroup)
                {
                    multiOrder.ContractVersionId = order.CommContractsVersionID.Value; // this value will be always present

                    if (order.OrderDate.HasValue && order.OrderDate.Value.Date > multiOrder.Date.Date)
                    {
                        multiOrder.Date = order.OrderDate.Value.Date;
                    }

                    if (order.TotalCost.HasValue)
                    {
                        multiOrder.TotalCost += order.TotalCost.Value;
                    }

                    multiOrder.Orders.Add(new CommercialContractOrderInfo
                    {
                        OrderID = order.OrderID,
                        Date = order.OrderDate,
                        Description = order.Description,
                        PaymentType = order.PaymentType,
                        SaleType = order.SaleType,
                        TotalCost = order.TotalCost,
                        IsFullyEvaded = order.IsOrderEvaded ?? false                        
                    });
                }

                multiOrder.IsFullyEvaded = !multiOrder.Canceled && !multiOrder.Orders.Any(order => !order.IsFullyEvaded);

                multiOrders.Add(multiOrder);
            }

            result.MultiOrders = multiOrders;
            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public CommercialContractMultiOrderInfoResult GetCommercialContractMultiOrder(int? commercialContractId=null, int? commercialContractVersionId= null, string commercialContractMultiOrdersId = null)
        {
            var result = new CommercialContractMultiOrderInfoResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));

            var multiOrders = new List<CommercialContractMultiOrderInfo>();

            var results = dal.ArubaTechnorailContext.USP_CommercialContracts_GetMultiOrder(commercialContractId, commercialContractVersionId,commercialContractMultiOrdersId).ToList();
            foreach (var ordersGroup in results.GroupBy(order => order.MultiOrdersID))
            {
                var multiOrder = new CommercialContractMultiOrderInfo
                {
                    MultiOrderID = ordersGroup.Key,
                    RequestSavingType = ordersGroup.First().RequestSavingType,
                    Canceled = ordersGroup.First().Canceled.Value,
                    IsCancellable = ordersGroup.First().IsCancellable.Value,
                    TotalCost = 0,
                    RequestSavingTypeId = ordersGroup.First().RequestSavingTypeId.HasValue ? (Enums.CommContractsRequestSavingType)ordersGroup.First().RequestSavingTypeId.Value : (Enums.CommContractsRequestSavingType?)null,
                    Orders = new List<CommercialContractOrderInfo>()
                };

                foreach (var order in ordersGroup)
                {
                    multiOrder.ContractVersionId = order.CommContractsVersionID.Value; // this value will be always present

                    if (order.OrderDate.HasValue && order.OrderDate.Value.Date > multiOrder.Date.Date)
                    {
                        multiOrder.Date = order.OrderDate.Value.Date;
                    }

                    if (order.TotalCost.HasValue)
                    {
                        multiOrder.TotalCost += order.TotalCost.Value;
                    }

                    multiOrder.Orders.Add(new CommercialContractOrderInfo
                    {
                        OrderID = order.OrderID,
                        Date = order.OrderDate,
                        Description = order.Description,
                        PaymentType = order.PaymentType,
                        SaleType = order.SaleType,
                        TotalCost = order.TotalCost,
                        IsFullyEvaded = order.IsOrderEvaded ?? false
                    });
                }

                multiOrder.IsFullyEvaded = !multiOrder.Canceled && !multiOrder.Orders.Any(order => !order.IsFullyEvaded);

                multiOrders.Add(multiOrder);
            }

            result.MultiOrders = multiOrders;

            return result;
        }

        public List<CommercialContractServiceInfo> GetCommercialContractServiceArticles(CommercialContractServiceType? serviceType, string description)
        {
            var result = new List<CommercialContractServiceInfo>();

            var categories = new List<CommercialContractServiceTypeCategoryPair>();

            var categoryMappings = dal.ArubaTechnorailContext.USP_CommercialContracts_GetServicesTypesCategories().Select(category => new CommercialContractServiceTypeCategoryPair
            {
                ServiceType = (CommercialContractServiceType)category.ServiceTypeID,
                CategoryID = category.CompatibilityCategoryID,
                SubcategoryID = category.CompatibilitySubCategoryID
            }).ToLookup(category => category.ServiceType);

            if (!serviceType.HasValue)
            {
                categories.AddRange(categoryMappings[CommercialContractServiceType.DedicatedServer]);
                categories.AddRange(categoryMappings[CommercialContractServiceType.Colocation]);
                categories.AddRange(categoryMappings[CommercialContractServiceType.Cloud]);
                categories.AddRange(categoryMappings[CommercialContractServiceType.ManagedServices]);
                categories.AddRange(categoryMappings[CommercialContractServiceType.Sconto]);
            }
            else
            {
                categories.AddRange(categoryMappings[serviceType.Value]);
            }

            foreach (var pair in categories)
            {
                if (pair.ServiceType == CommercialContractServiceType.DedicatedServer || pair.ServiceType == CommercialContractServiceType.Colocation)
                {
                    result.AddRange(dal.ArubaTechnorailContext.USP_Articoli_GetByCategorySubAndDescWithPackages(null, pair.CategoryID, pair.SubcategoryID, description)
                        .Select(article => new CommercialContractServiceInfo
                        {
                            ServiceType = (int)pair.ServiceType,
                            ArticleDescription = article.ArticleDescription,
                            ArticleId = article.ArticleId,
                            CategoryId = article.CategoryId,
                            SubCategoryId = article.SubCategoryId,
                            ArticleAccountingOneTime = article.ArticleAccountingOneTime.Value,
                            ArticleAccountingRecurrent = article.ArticleAccountingRecurrent.Value,
                            IsCustom=article.IsCustom
                        }));
                }
                else
                {
                    result.AddRange(dal.ArubaTechnorailContext.USP_Articoli_GetByCategorySubAndDesc(null, pair.CategoryID, pair.SubcategoryID, description)
                        .Select(article => new CommercialContractServiceInfo
                        {
                            ServiceType = (int)pair.ServiceType,
                            ArticleDescription = article.ArticleDescription,
                            ArticleId = article.ArticleId,
                            CategoryId = article.CategoryId,
                            SubCategoryId = article.SubCategoryId,
                            ArticleAccountingOneTime = article.ArticleAccountingOneTime.Value,
                            ArticleAccountingRecurrent = article.ArticleAccountingRecurrent.Value,
                            IsCustom = false

                        }));
                }
            }

            result = result.OrderBy(article => article.ArticleDescription).ToList();

            return result;
        }

        public CommercialContractEvasion GetCommercialContractEvasion(int contractId, int? versionId = null)
        {
            CommercialContractEvasion result = null;
            var contract = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractEvasion(contractId, versionId).SingleOrDefault();
            if (contract != null)
            {
                bool isCloudUser = contract.IsCloudUser.HasValue && contract.IsCloudUser.Value;

                result = new CommercialContractEvasion
                {
                    AnagraficaId = contract.IDAnagrafica.Value,
                    BillingType = contract.BillingType,
                    BillingMonthlyFrequency = contract.IsDummyContract ? contract.ContractDurationMonth.Value : contract.BillingMonthlyFrequency.Value, // will be always present because it's guarded in SP
                    BrandId = contract.BrandID,
                    CompanyId = contract.CompanyID,
                    ContractCode = contract.ContractCode,
                    SAPCode = contract.SAPCode,
                    ContractDate = contract.ContractDate,
                    ContractDurationMonth = contract.ContractDurationMonth,
                    ContractId = contract.ContractId,
                    ContractServices = GetCommercialContractEvasionServices(contract.ContractCode, contractId, contract.ContractVersionId.Value, contract.LoginID, isCloudUser),
                    ContractVersionId = contract.ContractVersionId.Value,
                    IsAutoRenew = contract.IsAutoRenew ?? false,
                    ContractStatusId = contract.ContractStatusId,
                    IsDraft = contract.IsDraft.Value,
                    Login = contract.Login,
                    LoginId = contract.LoginID,
                    NextRenewServiceDate = contract.NextRenewServiceDate,
                    ContractEffectiveDate = contract.ContractEffectiveDate,
                    ContractExpirationDate = contract.ContractExpirationDate,
                    PaymentTerm = contract.PaymentTerm,
                    PaymentTermIsAnticipated = contract.PaymentTermIsAnticipated ?? false,
                    OneTimePaymentTerm = contract.OneTimePaymentTerm,
                    OneTimePaymentTermIsAnticipated = contract.OneTimePaymentTermIsAnticipated ?? false,
                    RenewDurationMonth = contract.RenewDurationMonth,
                    Status = contract.Status,
                    Username = contract.CognomeRs,
                    EvasionStatus = contract.EvasionStatus,
                    ContractEvasionVersions = GetCommercialContractEvasionVersions(contractId),
                    IsEvaded = contract.IsEvaded,
                    IsToEvade = contract.IsToEvade,
                    LastEvadedConfigurationVersionID = contract.LastEvadedConfigurationVersionID,
                    IsDummyContract = contract.IsDummyContract,
                    IsInvoicingDepartmentOK = contract.IsInvoicingDepartmentOK.Value,
                    IsCloudUser = isCloudUser,
                    IsPartialEvaded = contract.IsPartialEvaded ?? false,
                    NumberOfVersions = contract.NumberOfVersions.Value,
                    AccountingCode = contract.AccountingCode,
                    SalesOperatorAddress = contract.SalesOperatorAddress,
                    CloudLogin = contract.CloudLogin,
                    IsFlexible =contract.IsFlexible,
                    OfferCodeCurrent=contract.OfferCodeCurrent
                };
            }

            return result;
        }

        public List<CommercialContractEvasionVersion> GetCommercialContractEvasionVersions(int contractId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractEvasionVersions(contractId)
                .Select(evasionVersion => new CommercialContractEvasionVersion
                {
                    VersionId = evasionVersion.CommContractsVersionID,
                    Status = evasionVersion.Description,
                    IsPartialEvaded = evasionVersion.IsPartialEvaded
                })
                .ToList();
        }

        public bool IsCommercialContractAutoEvadible(string contractCode, int versionId)
        {
            bool result = false;

            if (versionId > 1)
            {
                var autoEvasionData = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractAutoEvasionInfo(contractCode, versionId).SingleOrDefault();
                if (autoEvasionData != null && autoEvasionData.IsToEvade && !autoEvasionData.HasOrders.Value && autoEvasionData.IsPreviousVersionEvaded)
                {
                    var evasionData = GetCommercialContractEvasionData(contractCode, versionId);
                    result = !evasionData.Any(service => service.Items.Any(item => !item.IsEvaded));
                }
            }

            return result;
        }

        private List<CommercialContractServiceEvasionData> GetCommercialContractEvasionDataMapped(string contractCode, int versionId)
        {
            var result = new List<CommercialContractServiceEvasionData>();

            var contractEvasionData = dal.ArubaTechnorailContext.USP_CommercialContracts_GetEvasionData(contractCode, versionId).ToList();

            var evasionItemsByService = contractEvasionData
                .GroupBy(data => data.CurrentCommContractsServicesID.HasValue ? data.CurrentCommContractsServicesID.Value : data.PreviousCommContractsServicesID.Value, data => data)
                .ToDictionary(group => group.Key, group => group.ToList());

            foreach (var group in evasionItemsByService)
            {
                var serviceEvasionData = group.Value.First();

                int serviceResultQuantity = serviceEvasionData.CurrentCommContractsServicesID.HasValue ? serviceEvasionData.ServiceQuantity.Value : 0;

                bool isServiceAdded = serviceEvasionData.CurrentCommContractsServicesID.HasValue && !serviceEvasionData.PreviousCommContractsServicesID.HasValue;
                bool isServiceDeleted = !serviceEvasionData.CurrentCommContractsServicesID.HasValue && serviceEvasionData.PreviousCommContractsServicesID.HasValue;
                decimal? previousServicePriceOneTime = null;
                decimal? previousServicePriceMonthly = null;

                if (isServiceAdded)
                {
                    if (serviceEvasionData.ServicePriceOneTime.HasValue)
                    {
                        previousServicePriceOneTime = 0;
                    }
                    if (serviceEvasionData.ServicePriceMonthly.HasValue)
                    {
                        previousServicePriceMonthly = 0;
                    }
                }
                else if (isServiceDeleted)
                {
                    if (serviceEvasionData.ServicePriceOneTimeToUpgradeDowngrade.HasValue)
                    {
                        previousServicePriceOneTime = -serviceEvasionData.ServicePriceOneTimeToUpgradeDowngrade.Value;
                    }
                    if (serviceEvasionData.ServicePriceMonthlyToUpgradeDowngrade.HasValue)
                    {
                        previousServicePriceMonthly = -serviceEvasionData.ServicePriceMonthlyToUpgradeDowngrade.Value;
                    }
                }
                else
                {
                    if (serviceEvasionData.ServicePriceOneTimeToUpgradeDowngrade.HasValue && serviceEvasionData.ServicePriceOneTime.HasValue)
                    {
                        previousServicePriceOneTime = serviceEvasionData.ServicePriceOneTime.Value - serviceEvasionData.ServicePriceOneTimeToUpgradeDowngrade.Value;
                    }
                    if (serviceEvasionData.ServicePriceMonthlyToUpgradeDowngrade.HasValue && serviceEvasionData.ServicePriceMonthly.HasValue)
                    {
                        previousServicePriceMonthly = serviceEvasionData.ServicePriceMonthly.Value - serviceEvasionData.ServicePriceMonthlyToUpgradeDowngrade.Value;
                    }
                }

                var contractService = new CommercialContractServiceEvasionData
                {
                    ServiceId = group.Key,
                    ServiceArticleId = serviceEvasionData.ServiceArticleID.Value,
                    ServiceCategoryId = serviceEvasionData.ServiceCategoryID,
                    ServiceSubcategoryId = serviceEvasionData.ServiceSubCategoryID,
                    ServiceType = (CommercialContractServiceType)serviceEvasionData.CommContractsServicesTypesID.Value,
                    Description = serviceEvasionData.ServiceDescription,
                    Items = new List<CommercialContractServiceItemEvasionData>(),
                    IsUpgraded = !isServiceAdded && (serviceEvasionData.IsServiceUpgade.HasValue && serviceEvasionData.IsServiceUpgade.Value
                        || serviceEvasionData.HasItemsToUpgradeDowgrade.HasValue && serviceEvasionData.HasItemsToUpgradeDowgrade.Value)
                        && (!serviceEvasionData.IsServiceDowngrade.HasValue || serviceEvasionData.IsServiceDowngrade.HasValue && !serviceEvasionData.IsServiceDowngrade.Value),
                    IsDowngraded = !isServiceDeleted && serviceEvasionData.IsServiceDowngrade.HasValue && serviceEvasionData.IsServiceDowngrade.Value,
                    IsAdded = isServiceAdded,
                    IsDeleted = isServiceDeleted,                    
                    QuantityChange = serviceEvasionData.ServiceQuantityToUpgradeDowngrade.Value,
                    ResultQuantity = serviceResultQuantity,
                    PreviousQuantity = serviceResultQuantity - serviceEvasionData.ServiceQuantityToUpgradeDowngrade.Value,
                    OneTimePriceChange = serviceEvasionData.ServicePriceOneTimeToUpgradeDowngrade,
                    ResultOneTimePrice = serviceEvasionData.ServicePriceOneTime,
                    PreviousOneTimePrice = previousServicePriceOneTime,
                    MonthlyPriceChange = serviceEvasionData.ServicePriceMonthlyToUpgradeDowngrade,
                    ResultMonthlyPrice = serviceEvasionData.ServicePriceMonthly,
                    PreviousMonthlyPrice = previousServicePriceMonthly,
                    ServiceIsCustom = serviceEvasionData.ServiceIsCustom ?? false,
                    PreviousServiceId = serviceEvasionData.PreviousCommContractsServicesID,
                    CurrentServiceId = serviceEvasionData.CurrentCommContractsServicesID,                    
                    HasPricesInItemsDetail = serviceEvasionData.HasPricesInItemsDetail.Value,
                    EvadedQuantity = serviceEvasionData.ServiceEvadedQuantity ?? 0,
                    IsMetadataReady = serviceEvasionData.IsMetadataReady ?? false,
                    IsPriceOnlyChange = (!serviceEvasionData.ServiceQuantityToUpgradeDowngrade.HasValue || serviceEvasionData.ServiceQuantityToUpgradeDowngrade.Value == 0) && (serviceEvasionData.ServicePriceMonthlyToUpgradeDowngrade.HasValue && serviceEvasionData.ServicePriceMonthlyToUpgradeDowngrade.Value != 0 || serviceEvasionData.ServicePriceOneTimeToUpgradeDowngrade.HasValue && serviceEvasionData.ServicePriceOneTimeToUpgradeDowngrade.Value != 0),
                    ActivationDate = serviceEvasionData.ServiceActivationDate,
                    IDPosizioneSAP =serviceEvasionData.ServiceIDPosizioneSAP
                };

                foreach (var itemEvasionData in group.Value)
                {
                    int itemResultQuantity = itemEvasionData.CurrentCommContractsServicesItemsID.HasValue ? itemEvasionData.Quantity.Value : 0;

                    bool isItemAdded = itemEvasionData.CurrentCommContractsServicesItemsID.HasValue && !itemEvasionData.PreviousCommContractsServicesItemsID.HasValue;
                    bool isItemDeleted = !itemEvasionData.CurrentCommContractsServicesItemsID.HasValue && itemEvasionData.PreviousCommContractsServicesItemsID.HasValue;
                    bool isItemUpgraded = !isItemAdded && itemEvasionData.IsItemUpgade.HasValue && itemEvasionData.IsItemUpgade.Value;
                    bool isItemDowngraded = !isItemDeleted && itemEvasionData.IsItemDowngrade.HasValue && itemEvasionData.IsItemDowngrade.Value;
                    bool isPriceChanged = itemEvasionData.PriceMonthlyToUpgradeDowngrade.HasValue && itemEvasionData.PriceMonthlyToUpgradeDowngrade.Value != 0 || itemEvasionData.PriceOneTimeToUpgradeDowngrade.HasValue && itemEvasionData.PriceOneTimeToUpgradeDowngrade.Value != 0;

                    decimal? previousItemPriceOneTime = null;
                    decimal? previousItemPriceMonthly = null;

                    if (isItemAdded)
                    {
                        if (itemEvasionData.PriceOneTime.HasValue)
                        {
                            previousItemPriceOneTime = 0;
                        }
                        if (itemEvasionData.PriceMonthly.HasValue)
                        {
                            previousItemPriceMonthly = 0;
                        }
                    }
                    else if (isItemDeleted)
                    {
                        if (itemEvasionData.PriceOneTimeToUpgradeDowngrade.HasValue)
                        {
                            previousItemPriceOneTime = -itemEvasionData.PriceOneTimeToUpgradeDowngrade.Value;
                        }
                        if (itemEvasionData.PriceMonthlyToUpgradeDowngrade.HasValue)
                        {
                            previousItemPriceMonthly = -itemEvasionData.PriceMonthlyToUpgradeDowngrade.Value;
                        }
                    }
                    else
                    {
                        if (itemEvasionData.PriceOneTimeToUpgradeDowngrade.HasValue && itemEvasionData.PriceOneTime.HasValue)
                        {
                            previousItemPriceOneTime = itemEvasionData.PriceOneTime.Value - itemEvasionData.PriceOneTimeToUpgradeDowngrade.Value;
                        }
                        if (itemEvasionData.PriceMonthlyToUpgradeDowngrade.HasValue && itemEvasionData.PriceMonthly.HasValue)
                        {
                            previousItemPriceMonthly = itemEvasionData.PriceMonthly.Value - itemEvasionData.PriceMonthlyToUpgradeDowngrade.Value;
                        }
                    }

                    var serviceItem = new CommercialContractServiceItemEvasionData
                    {
                        ServiceItemId = itemEvasionData.CurrentCommContractsServicesItemsID.HasValue ? itemEvasionData.CurrentCommContractsServicesItemsID.Value : itemEvasionData.PreviousCommContractsServicesItemsID.Value,
                        ArticleId = itemEvasionData.ArticleID,
                        ArticleCategoryId = itemEvasionData.ArticleCategoryID,
                        ArticleSubcategoryId = itemEvasionData.ArticleSubCategoryID,
                        Description = itemEvasionData.ArticleDescription,
                        ResourceCode = itemEvasionData.ResourceCode,
                        ResourceAssignDate = itemEvasionData.ResourceAssignDate,
                        ResourceIsCustomProduct = itemEvasionData.ResourceIsCustomProduct,
                        IsMasterServiceArticle = itemEvasionData.IsMasterServiceArticle.HasValue && itemEvasionData.IsMasterServiceArticle.Value,
                        IsDiscountArticle = itemEvasionData.IsDiscountArticle.HasValue && itemEvasionData.IsDiscountArticle.Value,
                        IsUpgraded = isItemUpgraded,
                        IsDowngraded = isItemDowngraded,
                        IsAdded = isItemAdded,
                        IsDeleted = isItemDeleted,
                        IsEvaded = itemEvasionData.IsItemEvaded.Value,
                        CanEvadeItem = false,
                        QuantityChange = itemEvasionData.QuantityToUpgradeDowngrade.Value,
                        ResultQuantity = itemResultQuantity,
                        PreviousQuantity = itemResultQuantity - itemEvasionData.QuantityToUpgradeDowngrade.Value,
                        OneTimePriceChange = itemEvasionData.PriceOneTimeToUpgradeDowngrade,
                        ResultOneTimePrice = itemEvasionData.PriceOneTime,
                        PreviousOneTimePrice = previousItemPriceOneTime,
                        MonthlyPriceChange = itemEvasionData.PriceMonthlyToUpgradeDowngrade,
                        ResultMonthlyPrice = itemEvasionData.PriceMonthly,
                        PreviousMonthlyPrice = previousItemPriceMonthly,
                        EvadedQuantity = itemEvasionData.EvadedQuantity ?? 0,
                        PreviousServiceItemId = itemEvasionData.PreviousCommContractsServicesItemsID,
                        CurrentServiceItemId = itemEvasionData.CurrentCommContractsServicesItemsID,
                        IsPriceOnlyChange = (!itemEvasionData.QuantityToUpgradeDowngrade.HasValue || itemEvasionData.QuantityToUpgradeDowngrade.Value == 0) && isPriceChanged,
                        IsChanged = isItemAdded || isItemDeleted || isItemUpgraded || isItemDowngraded || isPriceChanged,
                        EvasionDate = itemEvasionData.ItemEvasionDate,
                        IDPosizioneSAP=itemEvasionData.ItemIDPosizioneSAP,
                        ActivationDate=itemEvasionData.ItemActivationDate,
                        ExpirationDate=itemEvasionData.ItemExpirationDate,
                        IdPosizioneSAPRif= itemEvasionData.ItemIdPosizioneSAPRif
                    };

                    contractService.Items.Add(serviceItem);
                }

                result.Add(contractService);
            }

            return result;
        }
        public List<CommercialContractServiceEvasionData> GetCommercialContractEvasionData(string contractCode, int versionId)
        {
            List<CommercialContractServiceEvasionData> currentContractServices = GetCommercialContractEvasionDataMapped(contractCode, versionId);

            var previousContractServices = new List<CommercialContractServiceEvasionData>();
            for (int previousVersionId = versionId - 1; previousVersionId > 0; --previousVersionId)
            {
                previousContractServices.AddRange(GetCommercialContractEvasionDataMapped(contractCode, previousVersionId));
            }

            foreach (CommercialContractServiceEvasionData contractService in currentContractServices)
            {
                foreach (CommercialContractServiceItemEvasionData serviceItem in contractService.Items)
                {
                    serviceItem.PreviousEvasionDate = GetCommercialContractServiceItemPreviousEvasionDate(serviceItem, previousContractServices);

                    if (!serviceItem.IsEvaded && !serviceItem.IsChanged)
                    {
                        serviceItem.IsEvaded = IsCommercialContractServiceItemStrictEvadible(serviceItem, previousContractServices);
                    }

                    if (serviceItem.IsEvaded)
                    {
                        serviceItem.CanEvadeItem = false;
                    }
                    else if (serviceItem.IsAdded)
                    {
                        serviceItem.CanEvadeItem = contractService.IsAdded || contractService.EvadedQuantity > 0
                            && (serviceItem.IsDiscountArticle || contractService.ServiceType != CommercialContractServiceType.Cloud || contractService.ServiceType != CommercialContractServiceType.ManagedServices || IsCommercialContractServiceItemEvadible(serviceItem, contractService, previousContractServices));
                    }
                    else
                    {
                        serviceItem.CanEvadeItem = IsCommercialContractServiceItemEvadible(serviceItem, contractService, previousContractServices);
                    }
                }

                if (contractService.IsDeleted && contractService.Items.Any(item => !item.CanEvadeItem))
                {
                    foreach (CommercialContractServiceItemEvasionData serviceItem in contractService.Items)
                    {
                        serviceItem.CanEvadeItem = false;
                    }
                }
            }

            return currentContractServices;
        }

        private bool IsCommercialContractServiceItemEvadible(CommercialContractServiceItemEvasionData serviceItem, CommercialContractServiceEvasionData contractService, List<CommercialContractServiceEvasionData> contractServices)
        {
            bool isEvadible = false;

            if ((contractService.ServiceType == CommercialContractServiceType.Cloud || contractService.ServiceType == CommercialContractServiceType.ManagedServices) && !serviceItem.IsDiscountArticle)
            {
                int? previousServiceId = contractService.PreviousServiceId;

                while (previousServiceId.HasValue)
                {
                    CommercialContractServiceEvasionData previousService = contractServices.SingleOrDefault(service => service.CurrentServiceId.HasValue && service.CurrentServiceId.Value == previousServiceId);
                    previousServiceId = null;

                    if (previousService != null)
                    {
                        IEnumerable<CommercialContractServiceItemEvasionData> previousServiceItems = previousService.Items.Where(item => item.ArticleId.HasValue && item.ArticleId == serviceItem.ArticleId);
                        bool hasItemsToCheck = previousServiceItems.Any();

                        if (hasItemsToCheck)
                        {
                            if (previousServiceItems.All(item => !string.IsNullOrWhiteSpace(item.ResourceCode)))
                            {
                                if (!string.IsNullOrWhiteSpace(serviceItem.ResourceCode))
                                {
                                    previousServiceItems = previousServiceItems.Where(item => item.ResourceCode == serviceItem.ResourceCode);
                                }

                                hasItemsToCheck = previousServiceItems.Any();

                                if (hasItemsToCheck)
                                {
                                    if (previousServiceItems.All(item => item.IsEvaded) || previousServiceItems.All(item => item.IsDeleted && (item.IsEvaded || IsCommercialContractServiceItemEvadible(item, previousService, contractServices))))
                                    {
                                        isEvadible = true;
                                    }
                                    else if (previousServiceItems.All(item => item.IsEvaded || !item.IsChanged))
                                    {
                                        previousServiceId = previousService.PreviousServiceId;
                                    }
                                }
                            }
                        }

                        if (!hasItemsToCheck)
                        {
                            if (previousService.PreviousServiceId.HasValue)
                            {
                                previousServiceId = previousService.PreviousServiceId;
                            }
                            else
                            {
                                isEvadible = true;
                            }
                        }
                    }
                }
            }
            else
            {
                isEvadible = IsCommercialContractServiceItemStrictEvadible(serviceItem, contractServices);
            }

            return isEvadible;
        }

        private bool IsCommercialContractServiceItemStrictEvadible(CommercialContractServiceItemEvasionData serviceItem, List<CommercialContractServiceEvasionData> contractServices)
        {
            bool isEvadible = false;

            IEnumerable<CommercialContractServiceItemEvasionData> contractItems = contractServices.SelectMany(service => service.Items);

            int? previousItemId = serviceItem.PreviousServiceItemId;

            while (previousItemId.HasValue)
            {
                CommercialContractServiceItemEvasionData previousItem = contractItems.SingleOrDefault(item => item.CurrentServiceItemId.HasValue && item.CurrentServiceItemId.Value == previousItemId);
                previousItemId = null;

                if (previousItem != null)
                {
                    if (previousItem.IsEvaded)
                    {
                        isEvadible = true;
                    }
                    else if (!previousItem.IsChanged)
                    {
                        previousItemId = previousItem.PreviousServiceItemId;
                    }
                }
            }

            return isEvadible;
        }

        private DateTime? GetCommercialContractServiceItemPreviousEvasionDate(CommercialContractServiceItemEvasionData serviceItem, List<CommercialContractServiceEvasionData> contractServices)
        {
            DateTime? previousEvasionDate = null;

            IEnumerable<CommercialContractServiceItemEvasionData> contractItems = contractServices.SelectMany(service => service.Items);

            int? previousItemId = serviceItem.PreviousServiceItemId;

            while (previousItemId.HasValue)
            {
                CommercialContractServiceItemEvasionData previousItem = contractItems.SingleOrDefault(item => item.CurrentServiceItemId.HasValue && item.CurrentServiceItemId.Value == previousItemId);
                previousItemId = null;

                if (previousItem != null)
                {
                    if (previousItem.EvasionDate.HasValue)
                    {
                        previousEvasionDate = previousItem.EvasionDate;
                    }
                    else
                    {
                        previousItemId = previousItem.PreviousServiceItemId;
                    }
                }
            }

            return previousEvasionDate;
        }

        public CommercialContractVision GetCommercialContractVision(int contractId, int versionId)
        {
            CommercialContractVision result = null;

            var currentVersion = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractEvasion(contractId, versionId).SingleOrDefault();

            if (currentVersion != null)
            {
                string contractCode = currentVersion.ContractCode;
                string salesOperatorAddress = currentVersion.SalesOperatorAddress;

                var currentPrices = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractSummaryPrices(contractCode, versionId).Single();

                

                result = new CommercialContractVision
                {
                    ContractId = contractId,
                    ContractCode = contractCode,
                    SalesOperatorAddress = salesOperatorAddress,
                    ContractServices = GetCommercialContractEvasionData(contractCode, versionId).Select(serviceEvasionData => new CommercialContractVisionService
                    {                        
                        ServiceType = serviceEvasionData.ServiceType,
                        ServiceCategoryId = serviceEvasionData.ServiceCategoryId,                        
                        ServiceSubcategoryId = serviceEvasionData.ServiceSubcategoryId,
                        ServiceArticleId = serviceEvasionData.ServiceArticleId,
                        Description = serviceEvasionData.Description,
                        IsAdded = serviceEvasionData.IsAdded,
                        IsDeleted = serviceEvasionData.IsDeleted,
                        IsUpgraded = serviceEvasionData.IsUpgraded,
                        IsDowngraded = serviceEvasionData.IsDowngraded,
                        ResultQuantity = serviceEvasionData.ResultQuantity,
                        PreviousQuantity = serviceEvasionData.PreviousQuantity,
                        QuantityChange = serviceEvasionData.QuantityChange,
                        ResultMonthlyPrice = serviceEvasionData.ResultMonthlyPrice,
                        PreviousMonthlyPrice = serviceEvasionData.PreviousMonthlyPrice,
                        MonthlyPriceChange = serviceEvasionData.MonthlyPriceChange,
                        ResultOneTimePrice = serviceEvasionData.ResultOneTimePrice,
                        PreviousOneTimePrice = serviceEvasionData.PreviousOneTimePrice,
                        OneTimePriceChange = serviceEvasionData.OneTimePriceChange,
                        IdPosizioneSAP=serviceEvasionData.IDPosizioneSAP,
     
                        ServiceMetadataCollection = GetCommercialContractServicesMetadata(serviceEvasionData.ServiceId.ToString()).Where(serviceMetadata => serviceMetadata.ContractServicesId == serviceEvasionData.ServiceId).ToList(),

                        Items = serviceEvasionData.Items.Select(itemEvasionData => new CommercialContractVisionServiceItem
                        {
                            Description = itemEvasionData.Description,
                            IsDiscountArticle = itemEvasionData.IsDiscountArticle,
                            IsAdded = itemEvasionData.IsAdded,
                            IsDeleted = itemEvasionData.IsDeleted,
                            IsUpgraded = itemEvasionData.IsUpgraded,
                            IsDowngraded = itemEvasionData.IsDowngraded,
                            ResultQuantity = itemEvasionData.ResultQuantity,
                            PreviousQuantity = itemEvasionData.PreviousQuantity,
                            QuantityChange = itemEvasionData.QuantityChange,
                            ResultMonthlyPrice = itemEvasionData.ResultMonthlyPrice,
                            PreviousMonthlyPrice = itemEvasionData.PreviousMonthlyPrice,
                            MonthlyPriceChange = itemEvasionData.MonthlyPriceChange,
                            ResultOneTimePrice = itemEvasionData.ResultOneTimePrice,
                            PreviousOneTimePrice = itemEvasionData.PreviousOneTimePrice,
                            OneTimePriceChange = itemEvasionData.OneTimePriceChange,
                            IdPosizioneSAP=itemEvasionData.IDPosizioneSAP,
                            ActivationDate=itemEvasionData.ActivationDate,
                            ExpirationDate=itemEvasionData.ExpirationDate,
                            IdPosizioneSAPRif= itemEvasionData.IdPosizioneSAPRif
                        }).ToList()
                    }).ToList(),
                    CurrentVersion = new CommercialContractVisionVersion
                    {
                        ContractVersionId = currentVersion.ContractVersionId.Value,
                        Status = currentVersion.Status,
                        EvasionStatus = currentVersion.EvasionStatus,
                        IsDraft = currentVersion.IsDraft.HasValue && currentVersion.IsDraft.Value,
                        IsInvoicingDepartmentOK = currentVersion.IsInvoicingDepartmentOK.HasValue && currentVersion.IsInvoicingDepartmentOK.Value,
                        IsAutoRenew = currentVersion.IsAutoRenew.HasValue && currentVersion.IsAutoRenew.Value,
                        ContractDate = currentVersion.ContractDate.HasValue ? (DateTime?)currentVersion.ContractDate.Value.Date : null,
                        ContractDurationMonth = currentVersion.ContractDurationMonth,
                        ContractExpirationDate = currentVersion.ContractExpirationDate,
                        ContractEffectiveDate = currentVersion.ContractEffectiveDate.HasValue ? (DateTime?)currentVersion.ContractEffectiveDate.Value.Date : null,
                        NextRenewServiceDate = currentVersion.NextRenewServiceDate.HasValue ? (DateTime?)currentVersion.NextRenewServiceDate.Value.Date : null,
                        RenewDurationMonth = currentVersion.RenewDurationMonth,
                        BillingType = currentVersion.BillingType,
                        PaymentTerm = currentVersion.PaymentTerm,
                        OneTimePaymentTerm = currentVersion.OneTimePaymentTerm,
                        TotalCalculatedValue = currentPrices.TotalCalculatedValue.Value, // guarded in SP
                        TotalDiscountValue = currentPrices.TotalDiscountValue.Value, // guarded in SP
                        TotalOneTimeAmountWithoutVatValue = currentPrices.TotalOneTimeAmountWithoutVatValue.Value, // guarded in SP
                        TotalRecurringAmountWithoutVatValue = currentPrices.TotalRecurringAmountWithoutVatValue.Value, // guarded in SP
                        IsPartialEvaded = currentVersion.IsPartialEvaded ?? false,
                        IsBillingLocked = currentVersion.IsBillingLocked ?? false,
                        AccountingCode = currentVersion.AccountingCode,
                        CustomerId = currentVersion.IDAnagrafica.Value,
                        IsBillingPostponed = currentVersion.IsBillingPostponed ?? false,
                        IsFlexible=currentVersion.IsFlexible,
                        OfferCodeCurrent=currentVersion.OfferCodeCurrent
                        
                    }
                };

                if (currentVersion.PrevCommContractsVersionID.HasValue)
                {
                    int previousVersionId = currentVersion.PrevCommContractsVersionID.Value;
                    var previousVersion = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractEvasion(contractId, previousVersionId).SingleOrDefault();

                    if (previousVersion != null)
                    {
                        var previousPrices = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractSummaryPrices(contractCode, previousVersionId).Single();

                        result.PreviousVersion = new CommercialContractVisionVersion
                        {
                            ContractVersionId = previousVersion.ContractVersionId.Value,
                            Status = previousVersion.Status,
                            EvasionStatus = previousVersion.EvasionStatus,
                            IsDraft = previousVersion.IsDraft.HasValue && previousVersion.IsDraft.Value,
                            IsInvoicingDepartmentOK = previousVersion.IsInvoicingDepartmentOK.HasValue && previousVersion.IsInvoicingDepartmentOK.Value,
                            IsAutoRenew = previousVersion.IsAutoRenew.HasValue && previousVersion.IsAutoRenew.Value,
                            ContractDate = previousVersion.ContractDate.HasValue ? (DateTime?)previousVersion.ContractDate.Value.Date : null,
                            ContractDurationMonth = previousVersion.ContractDurationMonth,
                            ContractExpirationDate = previousVersion.ContractExpirationDate,
                            ContractEffectiveDate = previousVersion.ContractEffectiveDate.HasValue ? (DateTime?)previousVersion.ContractEffectiveDate.Value.Date : null,
                            NextRenewServiceDate = previousVersion.NextRenewServiceDate.HasValue ? (DateTime?)previousVersion.NextRenewServiceDate.Value.Date : null,
                            RenewDurationMonth = previousVersion.RenewDurationMonth,
                            BillingType = previousVersion.BillingType,
                            PaymentTerm = previousVersion.PaymentTerm,
                            OneTimePaymentTerm = previousVersion.OneTimePaymentTerm,
                            TotalCalculatedValue = previousPrices.TotalCalculatedValue.Value, // guarded in SP
                            TotalDiscountValue = previousPrices.TotalDiscountValue.Value, // guarded in SP
                            TotalOneTimeAmountWithoutVatValue = previousPrices.TotalOneTimeAmountWithoutVatValue.Value, // guarded in SP
                            TotalRecurringAmountWithoutVatValue = previousPrices.TotalRecurringAmountWithoutVatValue.Value, // guarded in SP
                            IsPartialEvaded = previousVersion.IsPartialEvaded ?? false,
                            IsBillingLocked = previousVersion.IsBillingLocked ?? false,
                            AccountingCode = previousVersion.AccountingCode,
                            CustomerId = previousVersion.IDAnagrafica.Value,
                            IsBillingPostponed = previousVersion.IsBillingPostponed ?? false,
                            IsFlexible=previousVersion.IsFlexible,
                            OfferCodeCurrent=previousVersion.OfferCodeCurrent
                        };
                    }
                }
            }

            return result;
        }

        public List<CommercialContractEvasionService> GetCommercialContractEvasionServices(string contractCode, int contractId, int versionId, int loginId, bool includeResources)
        {
            var result = new List<CommercialContractEvasionService>();

            List<CommercialContractServiceEvasionData> evasionData = GetCommercialContractEvasionData(contractCode, versionId);
            string contractServiceIds = string.Join(",", evasionData.Select(serviceEvasionData => serviceEvasionData.ServiceId));
            Dictionary<int, List<int>> assignedOrders = GetCommercialContractEvasionAssignedOrders(contractServiceIds);
            List<CommercialContractEvasionAssignedService> assignedServices = GetCommercialContractEvasionAssignedServices(contractServiceIds);
            List<CommercialContractServiceMetadata> servicesMetadata = GetCommercialContractServicesMetadata(contractServiceIds);
            List<int> cloudArticleIDs = new List<int>();

            foreach (CommercialContractServiceEvasionData serviceEvasionData in evasionData)
            {
                var contractService = new CommercialContractEvasionService
                {
                    ServiceId = serviceEvasionData.ServiceId,
                    ServiceArticleId = serviceEvasionData.ServiceArticleId,
                    ServiceCategoryId = serviceEvasionData.ServiceCategoryId,
                    ServiceSubcategoryId = serviceEvasionData.ServiceSubcategoryId,
                    ServiceType = serviceEvasionData.ServiceType,
                    ServiceIsCustom=serviceEvasionData.ServiceIsCustom,
                    Description = serviceEvasionData.Description,
                    Items = serviceEvasionData.Items.Select(itemEvasionData => new CommercialContractEvasionServiceItem
                    {
                        ServiceItemId = itemEvasionData.ServiceItemId,
                        ArticleId = itemEvasionData.ArticleId,
                        Description = itemEvasionData.Description,
                        ResourceCode = itemEvasionData.ResourceCode,
                        ResourceAssignDate = itemEvasionData.ResourceAssignDate.HasValue ? (DateTime?)itemEvasionData.ResourceAssignDate.Value.Date : null,
                        ResourceIsCustomProduct = itemEvasionData.ResourceIsCustomProduct,
                        IsMasterServiceArticle = itemEvasionData.IsMasterServiceArticle,
                        IsDiscountArticle = itemEvasionData.IsDiscountArticle,
                        AvailableResources = new List<CommercialContractEvasionServiceItemAvailableResource>(),
                        IsUpgraded = itemEvasionData.IsUpgraded,
                        IsDowngraded = itemEvasionData.IsDowngraded,
                        IsAdded = itemEvasionData.IsAdded,
                        IsDeleted = itemEvasionData.IsDeleted,
                        IsEvaded = itemEvasionData.IsEvaded,
                        CanEvade = itemEvasionData.CanEvadeItem,
                        QuantityChange = itemEvasionData.QuantityChange,
                        ResultQuantity = itemEvasionData.ResultQuantity,
                        PreviousQuantity = itemEvasionData.PreviousQuantity,
                        EvadedQuantity = itemEvasionData.EvadedQuantity,
                        HasDetailPrice = itemEvasionData.ResultMonthlyPrice.HasValue || itemEvasionData.ResultOneTimePrice.HasValue,
                        EvasionDate = itemEvasionData.EvasionDate,
                        PreviousEvasionDate = itemEvasionData.PreviousEvasionDate,
                        IdPosizioneSAP=itemEvasionData.IDPosizioneSAP,
                        ActivationDate=itemEvasionData.ActivationDate,
                        ExpirationDate= itemEvasionData.ExpirationDate,
                        IdPosizioneSAPRif= itemEvasionData.IdPosizioneSAPRif
                    }).ToList(),
                    AssignedOrders = new List<int>(),
                    AssignedServices = assignedServices.Where(assignedService => assignedService.CommContractsServicesID == serviceEvasionData.ServiceId).ToList(),
                    IsUpgraded = serviceEvasionData.IsUpgraded,
                    IsDowngraded = serviceEvasionData.IsDowngraded,
                    IsAdded = serviceEvasionData.IsAdded,
                    IsDeleted = serviceEvasionData.IsDeleted,
                    IsEvaded = serviceEvasionData.Items.Any(itemEvasionData => itemEvasionData.IsEvaded),
                    CanEvade = serviceEvasionData.Items.Any(itemEvasionData => itemEvasionData.CanEvadeItem),
                    QuantityChange = serviceEvasionData.QuantityChange,
                    ResultQuantity = serviceEvasionData.ResultQuantity,
                    PreviousQuantity = serviceEvasionData.PreviousQuantity,
                    EvadedQuantity = serviceEvasionData.EvadedQuantity,
                    PreviousServiceId = serviceEvasionData.PreviousServiceId,
                    HasPricesInItemsDetail = serviceEvasionData.HasPricesInItemsDetail,
                    IsMetadataReady = serviceEvasionData.IsMetadataReady,
                    ServiceMetadataCollection = servicesMetadata.Where(serviceMetadata => serviceMetadata.ContractServicesId == serviceEvasionData.ServiceId).ToList(),
                    ActivationDate = serviceEvasionData.ActivationDate,
                    IdPosizioneSAP=serviceEvasionData.IDPosizioneSAP
                };

                if (assignedOrders.ContainsKey(contractService.ServiceId))
                {
                    contractService.AssignedOrders = assignedOrders[contractService.ServiceId];
                }

                if (contractService.ServiceType == CommercialContractServiceType.Cloud || contractService.ServiceType == CommercialContractServiceType.ManagedServices)
                {
                    cloudArticleIDs.AddRange(contractService.Items.Where(item => item.ArticleId.HasValue).Select(item => item.ArticleId.Value));
                }

                result.Add(contractService);
            }

            if (includeResources && cloudArticleIDs.Count > 0)
            {
                var serviceManager = new ServiceManager();
                //CloudComputing.CloudComputingSoapClient cloudComputingService = serviceManager.GetCloudComputingService();
                //CloudComputing.WebServiceResultOfListOfCloudComputingResource resources = cloudComputingService.GetResourcesByArticleId(loginId, cloudArticleIDs.ToArray());

                /*if (!resources.Success || resources.Value == null)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTEVASIONINFO_CLOUDRESOURCESFETCH.AddPar(resources.ResultCode, resources.ResultMessage));
                }*/

                //List<string> returnedResourceCodes = resources.Value.SelectMany(product => product.Resources.Select(resource => resource.ResourceCode)).ToList();
                //List<CommercialContractEvasionUsedResourceCode> usedResources = GetCommercialContractEvasionUsedResourceCodes(returnedResourceCodes, contractId, versionId);
                //List<string> unavailableResourceCodes = GetCommercialContractEvasionUnavailableResourceCodes(returnedResourceCodes).Select(resource => resource.ResourceCode).ToList();
                string customProductSpecialResourceCode = ConfigurationManager.AppSettings["ContractCloudServiceCustomProductSpecialResourceCode"].ToStringEx("0-0000");
                string productCloudResourceCodeInactive = ConfigurationManager.AppSettings["ContractCloudServiceProductCloudResourceCodeInactive"].ToStringEx("9999-9999");
                string productResourceCodeDescriptionInactive = ConfigurationManager.AppSettings["ContractCloudServiceProductResourceCodeDescriptionInactive"].ToStringEx("risorsa cloud");
                string productResourceCodeDescriptionGeneric = ConfigurationManager.AppSettings["ContractCloudServiceProductResourceCodeDescriptionGeneric"].ToStringEx("risorsa arriva");

                //var resourcesUsedOutsideContract = new List<string>();
                //var resourcesUsedInContract = new List<CommercialContractEvasionUsedResourceCode>();

                /*foreach (CommercialContractEvasionUsedResourceCode usedResource in usedResources)
                {
                    if (usedResource.ContractId == contractId)
                    {
                        resourcesUsedInContract.Add(usedResource);
                    }
                    else
                    {
                        resourcesUsedOutsideContract.Add(usedResource.ResourceCode);
                    }
                }*/

                foreach (CommercialContractEvasionService service in result)
                {
                    if (service.ServiceType == CommercialContractServiceType.Cloud || service.ServiceType == CommercialContractServiceType.ManagedServices)
                    {
                        /*List<CommercialContractEvasionUsedResourceCode> resourcesUsedInCurrentServiceVersion = resourcesUsedInContract.Where(resource => resource.ServiceId == service.ServiceId).ToList();
                        List<CommercialContractEvasionUsedResourceCode> resourcesUsedInPreviousServiceVersion = service.PreviousServiceId.HasValue
                            ? resourcesUsedInContract.Where(resource => resource.ServiceId == service.PreviousServiceId.Value).ToList()
                            : new List<CommercialContractEvasionUsedResourceCode>();*/

                        foreach (CommercialContractEvasionServiceItem item in service.Items)
                        {
                            if (item.ArticleId.HasValue)
                            {
                                /*CloudComputing.CloudComputingResource resourceSet = resources.Value.SingleOrDefault(res => res.ArticleID == item.ArticleId.Value);
                                if (resourceSet != null)
                                {
                                    var availableResources = new List<CloudComputing.ArticleResource>();

                                    foreach (CloudComputing.ArticleResource resource in resourceSet.Resources)
                                    {
                                        if (unavailableResourceCodes.Contains(resource.ResourceCode))
                                        {
                                            // resource is waiting to be disabled = unavailable
                                            continue;
                                        }

                                        if (resourcesUsedInCurrentServiceVersion.Any(res => res.ResourceCode == resource.ResourceCode))
                                        {
                                            // resource is assigned to item present in current version of this service = available
                                            availableResources.Add(resource);
                                            continue;
                                        }

                                        if (service.PreviousServiceId.HasValue && resourcesUsedInPreviousServiceVersion.Any(res => res.ResourceCode == resource.ResourceCode))
                                        {
                                            // resource is assigned to item present in previous version of this service = available
                                            availableResources.Add(resource);
                                            continue;
                                        }

                                        if (resourcesUsedInContract.Any(res => res.ResourceCode == resource.ResourceCode))
                                        {
                                            // resource is assigned to item present in other service in this contract = unavailable
                                            continue;
                                        }

                                        if (resourcesUsedOutsideContract.Contains(resource.ResourceCode))
                                        {
                                            // resource is assigned to item present in service in other contract = unavailable
                                            continue;
                                        }

                                        // resource is not present in any active contract = available
                                        availableResources.Add(resource);
                                    }*/

                                //item.ResourceIsCustomProduct = !string.IsNullOrWhiteSpace(item.ResourceCode) && item.ResourceCode == customProductSpecialResourceCode ? true : resourceSet.IsCustomProduct;
                                /*item.AvailableResources = availableResources
                                    .Select(res => new CommercialContractEvasionServiceItemAvailableResource
                                    {
                                        Code = res.ResourceCode,
                                        CreationDate = res.CreationDate.Date,
                                        Description = res.Description
                                    })
                                    .OrderBy(res => res.Code)
                                    .ToList();
                                */
                                /*if (!string.IsNullOrWhiteSpace(item.ResourceCode) && item.ResourceCode != customProductSpecialResourceCode)
                                {
                                    CommercialContractEvasionServiceItemAvailableResource existingResource = item.AvailableResources.SingleOrDefault(res => res.Code == item.ResourceCode);
                                    if (existingResource == null)
                                    {
                                        item.AvailableResources.Add(new CommercialContractEvasionServiceItemAvailableResource
                                        {
                                            Code = item.ResourceCode,
                                            CreationDate = item.ResourceAssignDate.Value,
                                            IsCreationPending = true
                                        });
                                    }
                                }*/

                                item.ResourceIsCustomProduct = !string.IsNullOrWhiteSpace(item.ResourceCode) && item.ResourceCode == customProductSpecialResourceCode ? true : false;

                                if (item.ResourceIsCustomProduct.HasValue && item.ResourceIsCustomProduct.Value)
                                {
                                    item.AvailableResources.Add(new CommercialContractEvasionServiceItemAvailableResource
                                    {
                                        Code = customProductSpecialResourceCode,
                                        CreationDate = null,
                                        Description = null
                                    });
                                }
                                else if (!string.IsNullOrWhiteSpace(item.ResourceCode))
                                {
                                    item.AvailableResources.Add(new CommercialContractEvasionServiceItemAvailableResource
                                    {
                                        Code = item.ResourceCode,
                                        CreationDate = item.ResourceAssignDate,
                                        Description = productResourceCodeDescriptionGeneric
                                    });
                                }
                                else
                                {
                                    item.AvailableResources.Add(new CommercialContractEvasionServiceItemAvailableResource
                                    {
                                        Code = productCloudResourceCodeInactive,
                                        CreationDate = DateTime.Now.Date,
                                        Description = productResourceCodeDescriptionInactive
                                    });
                                }
                                //}
                            }
                        }
                    }
                }
            }

            return result;
        }

        public List<CommercialContractEvasionService> GetCommercialContractEvasionServicesOld(string contractCode, int contractId, int versionId, int loginId, bool includeResources)
        {
            var result = new List<CommercialContractEvasionService>();

            List<CommercialContractServiceEvasionData> evasionData = GetCommercialContractEvasionData(contractCode, versionId);
            string contractServiceIds = string.Join(",", evasionData.Select(serviceEvasionData => serviceEvasionData.ServiceId));
            Dictionary<int, List<int>> assignedOrders = GetCommercialContractEvasionAssignedOrders(contractServiceIds);
            List<CommercialContractEvasionAssignedService> assignedServices = GetCommercialContractEvasionAssignedServices(contractServiceIds);
            List<CommercialContractServiceMetadata> servicesMetadata = GetCommercialContractServicesMetadata(contractServiceIds);
            List<int> cloudArticleIDs = new List<int>();

            foreach (CommercialContractServiceEvasionData serviceEvasionData in evasionData)
            {
                var contractService = new CommercialContractEvasionService
                {
                    ServiceId = serviceEvasionData.ServiceId,
                    ServiceArticleId = serviceEvasionData.ServiceArticleId,
                    ServiceCategoryId = serviceEvasionData.ServiceCategoryId,
                    ServiceSubcategoryId = serviceEvasionData.ServiceSubcategoryId,
                    ServiceType = serviceEvasionData.ServiceType,
                    ServiceIsCustom = serviceEvasionData.ServiceIsCustom,
                    Description = serviceEvasionData.Description,
                    Items = serviceEvasionData.Items.Select(itemEvasionData => new CommercialContractEvasionServiceItem
                    {
                        ServiceItemId = itemEvasionData.ServiceItemId,
                        ArticleId = itemEvasionData.ArticleId,
                        Description = itemEvasionData.Description,
                        ResourceCode = itemEvasionData.ResourceCode,
                        ResourceAssignDate = itemEvasionData.ResourceAssignDate.HasValue ? (DateTime?)itemEvasionData.ResourceAssignDate.Value.Date : null,
                        ResourceIsCustomProduct = itemEvasionData.ResourceIsCustomProduct,
                        IsMasterServiceArticle = itemEvasionData.IsMasterServiceArticle,
                        IsDiscountArticle = itemEvasionData.IsDiscountArticle,
                        AvailableResources = new List<CommercialContractEvasionServiceItemAvailableResource>(),
                        IsUpgraded = itemEvasionData.IsUpgraded,
                        IsDowngraded = itemEvasionData.IsDowngraded,
                        IsAdded = itemEvasionData.IsAdded,
                        IsDeleted = itemEvasionData.IsDeleted,
                        IsEvaded = itemEvasionData.IsEvaded,
                        CanEvade = itemEvasionData.CanEvadeItem,
                        QuantityChange = itemEvasionData.QuantityChange,
                        ResultQuantity = itemEvasionData.ResultQuantity,
                        PreviousQuantity = itemEvasionData.PreviousQuantity,
                        EvadedQuantity = itemEvasionData.EvadedQuantity,
                        HasDetailPrice = itemEvasionData.ResultMonthlyPrice.HasValue || itemEvasionData.ResultOneTimePrice.HasValue,
                        EvasionDate = itemEvasionData.EvasionDate,
                        PreviousEvasionDate = itemEvasionData.PreviousEvasionDate,
                        IdPosizioneSAP = itemEvasionData.IDPosizioneSAP
                    }).ToList(),
                    AssignedOrders = new List<int>(),
                    AssignedServices = assignedServices.Where(assignedService => assignedService.CommContractsServicesID == serviceEvasionData.ServiceId).ToList(),
                    IsUpgraded = serviceEvasionData.IsUpgraded,
                    IsDowngraded = serviceEvasionData.IsDowngraded,
                    IsAdded = serviceEvasionData.IsAdded,
                    IsDeleted = serviceEvasionData.IsDeleted,
                    IsEvaded = serviceEvasionData.Items.Any(itemEvasionData => itemEvasionData.IsEvaded),
                    CanEvade = serviceEvasionData.Items.Any(itemEvasionData => itemEvasionData.CanEvadeItem),
                    QuantityChange = serviceEvasionData.QuantityChange,
                    ResultQuantity = serviceEvasionData.ResultQuantity,
                    PreviousQuantity = serviceEvasionData.PreviousQuantity,
                    EvadedQuantity = serviceEvasionData.EvadedQuantity,
                    PreviousServiceId = serviceEvasionData.PreviousServiceId,
                    HasPricesInItemsDetail = serviceEvasionData.HasPricesInItemsDetail,
                    IsMetadataReady = serviceEvasionData.IsMetadataReady,
                    ServiceMetadataCollection = servicesMetadata.Where(serviceMetadata => serviceMetadata.ContractServicesId == serviceEvasionData.ServiceId).ToList(),
                    ActivationDate = serviceEvasionData.ActivationDate,
                    IdPosizioneSAP = serviceEvasionData.IDPosizioneSAP
                };

                if (assignedOrders.ContainsKey(contractService.ServiceId))
                {
                    contractService.AssignedOrders = assignedOrders[contractService.ServiceId];
                }

                if (contractService.ServiceType == CommercialContractServiceType.Cloud || contractService.ServiceType == CommercialContractServiceType.ManagedServices)
                {
                    cloudArticleIDs.AddRange(contractService.Items.Where(item => item.ArticleId.HasValue).Select(item => item.ArticleId.Value));
                }

                result.Add(contractService);
            }

            if (includeResources && cloudArticleIDs.Count > 0)
            {
                var serviceManager = new ServiceManager();
                CloudComputing.CloudComputingSoapClient cloudComputingService = serviceManager.GetCloudComputingService();
                CloudComputing.WebServiceResultOfListOfCloudComputingResource resources = cloudComputingService.GetResourcesByArticleId(loginId, cloudArticleIDs.ToArray());

                if (!resources.Success || resources.Value == null)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTEVASIONINFO_CLOUDRESOURCESFETCH.AddPar(resources.ResultCode, resources.ResultMessage));
                }

                List<string> returnedResourceCodes = resources.Value.SelectMany(product => product.Resources.Select(resource => resource.ResourceCode)).ToList();
                List<CommercialContractEvasionUsedResourceCode> usedResources = GetCommercialContractEvasionUsedResourceCodes(returnedResourceCodes, contractId, versionId);
                List<string> unavailableResourceCodes = GetCommercialContractEvasionUnavailableResourceCodes(returnedResourceCodes).Select(resource => resource.ResourceCode).ToList();
                string customProductSpecialResourceCode = ConfigurationManager.AppSettings["ContractCloudServiceCustomProductSpecialResourceCode"].ToStringEx("0-0000");

                var resourcesUsedOutsideContract = new List<string>();
                var resourcesUsedInContract = new List<CommercialContractEvasionUsedResourceCode>();

                foreach (CommercialContractEvasionUsedResourceCode usedResource in usedResources)
                {
                    if (usedResource.ContractId == contractId)
                    {
                        resourcesUsedInContract.Add(usedResource);
                    }
                    else
                    {
                        resourcesUsedOutsideContract.Add(usedResource.ResourceCode);
                    }
                }

                foreach (CommercialContractEvasionService service in result)
                {
                    if (service.ServiceType == CommercialContractServiceType.Cloud || service.ServiceType == CommercialContractServiceType.ManagedServices)
                    {
                        List<CommercialContractEvasionUsedResourceCode> resourcesUsedInCurrentServiceVersion = resourcesUsedInContract.Where(resource => resource.ServiceId == service.ServiceId).ToList();
                        List<CommercialContractEvasionUsedResourceCode> resourcesUsedInPreviousServiceVersion = service.PreviousServiceId.HasValue
                            ? resourcesUsedInContract.Where(resource => resource.ServiceId == service.PreviousServiceId.Value).ToList()
                            : new List<CommercialContractEvasionUsedResourceCode>();

                        foreach (CommercialContractEvasionServiceItem item in service.Items)
                        {
                            if (item.ArticleId.HasValue)
                            {
                                CloudComputing.CloudComputingResource resourceSet = resources.Value.SingleOrDefault(res => res.ArticleID == item.ArticleId.Value);
                                if (resourceSet != null)
                                {
                                    var availableResources = new List<CloudComputing.ArticleResource>();

                                    foreach (CloudComputing.ArticleResource resource in resourceSet.Resources)
                                    {
                                        if (unavailableResourceCodes.Contains(resource.ResourceCode))
                                        {
                                            // resource is waiting to be disabled = unavailable
                                            continue;
                                        }

                                        if (resourcesUsedInCurrentServiceVersion.Any(res => res.ResourceCode == resource.ResourceCode))
                                        {
                                            // resource is assigned to item present in current version of this service = available
                                            availableResources.Add(resource);
                                            continue;
                                        }

                                        if (service.PreviousServiceId.HasValue && resourcesUsedInPreviousServiceVersion.Any(res => res.ResourceCode == resource.ResourceCode))
                                        {
                                            // resource is assigned to item present in previous version of this service = available
                                            availableResources.Add(resource);
                                            continue;
                                        }

                                        if (resourcesUsedInContract.Any(res => res.ResourceCode == resource.ResourceCode))
                                        {
                                            // resource is assigned to item present in other service in this contract = unavailable
                                            continue;
                                        }

                                        if (resourcesUsedOutsideContract.Contains(resource.ResourceCode))
                                        {
                                            // resource is assigned to item present in service in other contract = unavailable
                                            continue;
                                        }

                                        // resource is not present in any active contract = available
                                        availableResources.Add(resource);
                                    }

                                    item.ResourceIsCustomProduct = !string.IsNullOrWhiteSpace(item.ResourceCode) && item.ResourceCode == customProductSpecialResourceCode ? true : resourceSet.IsCustomProduct;
                                    item.AvailableResources = availableResources
                                        .Select(res => new CommercialContractEvasionServiceItemAvailableResource
                                        {
                                            Code = res.ResourceCode,
                                            CreationDate = res.CreationDate.Date,
                                            Description = res.Description
                                        })
                                        .OrderBy(res => res.Code)
                                        .ToList();

                                    if (!string.IsNullOrWhiteSpace(item.ResourceCode) && item.ResourceCode != customProductSpecialResourceCode)
                                    {
                                        CommercialContractEvasionServiceItemAvailableResource existingResource = item.AvailableResources.SingleOrDefault(res => res.Code == item.ResourceCode);
                                        if (existingResource == null)
                                        {
                                            item.AvailableResources.Add(new CommercialContractEvasionServiceItemAvailableResource
                                            {
                                                Code = item.ResourceCode,
                                                CreationDate = item.ResourceAssignDate.Value,
                                                IsCreationPending = true
                                            });
                                        }
                                    }

                                    if (item.ResourceIsCustomProduct.HasValue && item.ResourceIsCustomProduct.Value)
                                    {
                                        item.AvailableResources.Add(new CommercialContractEvasionServiceItemAvailableResource
                                        {
                                            Code = customProductSpecialResourceCode,
                                            CreationDate = null,
                                            Description = null
                                        });
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return result;
        }
        public List<CommercialContractEvasionUsedResourceCode> GetCommercialContractEvasionUsedResourceCodes(List<string> resourceCodesToCheck, int evadedContractId, int evadedVersionId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractEvasionUsedResourceCodes(string.Join(",", resourceCodesToCheck), evadedContractId, evadedVersionId)
                .Where(result => result.ServiceItemArticleID.HasValue)
                .Select(result => new CommercialContractEvasionUsedResourceCode
                {
                    ResourceCode = result.ResourceCode,
                    ContractId = result.CommContractsID,
                    ContractVersionId = result.CommContractsVersionID,
                    ContractCode = result.ContractCode,
                    ServiceId = result.CommContractsServicesID,
                    ServiceDescription = result.ServiceDescription,
                    ServiceItemId = result.CommContractsServicesItemsID,
                    ServiceItemDescription = result.ServiceItemDescription,
                    ServiceItemArticleId = result.ServiceItemArticleID.Value,
                    ServiceIdPosizioneSAP=result.ServiceIdPosizioneSAP,
                    ServiceItemIdPosizioneSAP=result.ServiceItemIdPosizioneSAP,
                    ServiceItemActivationDate=result.ServiceItemActivationDate,
                    ServiceItemExpirationDate=result.ServiceItemExpirationDate
                }).ToList();
        }

        public List<CommercialContractEvasionUnavailableResourceCode> GetCommercialContractEvasionUnavailableResourceCodes(List<string> resourceCodesToCheck)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractEvasionUnavailableResourceCodes(string.Join(",", resourceCodesToCheck))
                .Select(resourceCode => new CommercialContractEvasionUnavailableResourceCode
                {
                    ResourceCode = resourceCode
                }).ToList();
        }

        private Dictionary<int, List<int>> GetCommercialContractEvasionAssignedOrders(string contractServiceIds)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractEvasionAssignedOrdersByContractServiceIds(contractServiceIds)
                .GroupBy(order => order.CommContractsServicesID)
                .ToDictionary(order => order.Key, groupedOrders => groupedOrders.Select(order => order.OrderID).ToList());
        }

        private List<CommercialContractEvasionAssignedService> GetCommercialContractEvasionAssignedServices(string contractServiceIds)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractEvasionAssignedServicesByContractServiceIds(contractServiceIds).Select(assignedService => new CommercialContractEvasionAssignedService
            {
                CommContractsServicesID = assignedService.CommContractsServicesID,
                CommContractsServiceArticleID = assignedService.ServiceArticleID,
                CommContractsServiceTypeID = assignedService.CommContractsServicesTypesID,
                ServiceId = assignedService.ServiceID,
                Name = assignedService.NomeServer,
                ExpirationDate = assignedService.ExpirationDate
            }).ToList();
        }

        public List<CommercialContractServiceMetadata> GetCommercialContractServicesMetadata(string contractServiceIds)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractServicesMetadataByContractServiceIds(contractServiceIds)
                .Select(serviceMetadata => new CommercialContractServiceMetadata
                {
                    ContractServicesId = serviceMetadata.CommContractsServicesID,
                    ContractServicesMetadataDefinitionId = serviceMetadata.CommContractsServicesMetadataDefinitionID,
                    Type = Enum.IsDefined(typeof(Enums.MetadataDefinitionType), serviceMetadata.Type.Trim()) ? serviceMetadata.Type : String.Empty,
                    Key = serviceMetadata.Key,
                    Value = ResolveCommercialContractServicesMetadata(serviceMetadata.CommContractsServicesID, serviceMetadata.Type, serviceMetadata.Key, serviceMetadata.Value),
                    Required = serviceMetadata.Required,
                    IsHiddenKey=serviceMetadata.IsHiddenKey,
                    Disabled=serviceMetadata.Disabled
                }).ToList();
        }
        public string ResolveCommercialContractServicesMetadata(int ContractServicesId, string Type, string Key, string Value)
        {
            string metadataValue = Value;
            if ((Enum.IsDefined(typeof(Enums.MetadataDefinitionType), Type.Trim()) ? Type.ToLower() : String.Empty) == "password")
            {
                if(!string.IsNullOrWhiteSpace(Value) && Value.Trim() == "inserted")
                {
                    //leggo la password su cerbero
                    metadataValue = CommercialContractGetMetadataPassword(ContractServicesId, UserContext.CompanyID);
                    /*if (string.IsNullOrEmpty(metadataValue)) {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CERBERO_GETPWD_EXCEPTION);
                    }*/
                }

            }
            return metadataValue;
        }
        internal static string CommercialContractGetMetadataPassword(int externalServiceID, int idCompany)
        {
            string result = null;

            var serviceManager = new ServiceManager();
            var ipAddress = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName()).AddressList[0].ToString();
            var cerberoSecClient = serviceManager.GetCerberoSecService();
            CerberoSec.ResponseOfGetServicePasswordResponse response = new CerberoSec.ResponseOfGetServicePasswordResponse();
            CerberoSec.GetServicePasswordRequest servicePar = new CerberoSec.GetServicePasswordRequest();
            servicePar.Authorization = serviceManager.GetCommercialContractCerberoSecAuthorization();
          
            servicePar.IPRequest = ipAddress;
            servicePar.Data = new CerberoSec.GetServicePasswordRequestData
            {
                    ServiceTypeID = serviceManager.GetCommercialContractMetadataServiceTypeID(),
                    externalServiceID = externalServiceID
            };
          
            response = cerberoSecClient.GetServicePassword(servicePar, idCompany);
            
            if (response.ResponseResult.Success == true)
            {
                string password = "";

                var servicePasswords = response.ResponseData.ServicePassword;
                if (servicePasswords.Length > 1)
                {
                    password = !string.IsNullOrWhiteSpace(servicePasswords[1].passwordValue)
                        ? servicePasswords[1].passwordValue
                        : servicePasswords[0].passwordValue;
                }
                else if (servicePasswords.Length == 1)
                {
                    password = servicePasswords[0].passwordValue;
                }

                //cripto la password se non vuota
                if (!String.IsNullOrEmpty(password))
                {
                    password = new Aruba.SecureString(password).SecureData;
                }

                result = password;             
            }
            return result;
        }
        public CommercialContractEvasionServiceValidate GetCommercialContractEvasionServiceValidationInfo(int serviceId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_EvasionServiceValidate(serviceId)
                .Select(item => new CommercialContractEvasionServiceValidate
                {
                    ServerDedicatiPosizioneArmadio = item.ServerDedicatiPosizioneArmadio,
                    CostruzioneServerIDTabServizio = item.CostruzioneServerIDTabServizio,
                    AssegnazioneIPIDTabServizio = item.AssegnazioneIPIDTabServizio,
                    ServerName = item.ServerName
                }).FirstOrDefault();
        }

        public List<CommercialContractDedicatedServerValidationCheckResult> GetCommercialContractEvasionDedicatedServerCheck(CommercialContractEvasion contract, List<int> serviceItemsToEvade, CommercialContractServiceType serviceType)
        {
            var result = new List<CommercialContractDedicatedServerValidationCheckResult>();

            var evasionData = GetCommercialContractEvasionData(contract.ContractCode, contract.ContractVersionId);

            var articleTypeMappings = dal.ArubaTechnorailContext.USP_CommercialContracts_GetArticleTypeMappings().ToList();
            var bandwidthMappings = articleTypeMappings.Where(mapping => mapping.CommContractsServicesTypesID == (int)serviceType
                && mapping.CommContractsArticleTypesID == (int)CommContractsArticleType.Bandwidth);
            var systemMappings = articleTypeMappings.Where(mapping => mapping.CommContractsServicesTypesID == (int)serviceType
                && mapping.CommContractsArticleTypesID == (int)CommContractsArticleType.OperatingSystem);
            var hardwareMappings = articleTypeMappings.Where(mapping => mapping.CommContractsServicesTypesID == (int)serviceType
                && mapping.CommContractsArticleTypesID == (int)CommContractsArticleType.DedicatedServerHardware);
            var activationMappings = articleTypeMappings.Where(mapping => mapping.CommContractsServicesTypesID == (int)serviceType
                && mapping.CommContractsArticleTypesID == (int)CommContractsArticleType.OneTimePayment);

            foreach (var dedicatedServerService in contract.ContractServices.Where(service => service.ServiceType == serviceType && (service.IsAdded || service.IsUpgraded)))
            {
                foreach (var dedicatedServer in dedicatedServerService.AssignedServices)
                {
                    var serviceEvasionData = evasionData.Single(service => service.ServiceId == dedicatedServer.CommContractsServicesID).Items;

                    if (serviceEvasionData.Any(data => serviceItemsToEvade.Contains(data.ServiceItemId)))
                    {
                        var itemsToEvade = serviceEvasionData.Where(item => (item.IsAdded || item.IsUpgraded) && serviceItemsToEvade.Contains(item.ServiceItemId));
                        var itemsInServer = serviceEvasionData.Where(item => !item.IsAdded && !item.IsDeleted || item.IsEvaded || item.IsDeleted && !serviceItemsToEvade.Contains(item.ServiceItemId));
                        var serverInfo = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerInfo(dedicatedServer.ServiceId).SingleOrDefault();
                        var isUpgrade = serverInfo != null && serverInfo.ServerAttivo.HasValue && serverInfo.ServerAttivo.Value;

                        if (!isUpgrade)
                        {

                            /* tolti i controlli di validazione  */
                            /*
                             * bool serverOk = false;
                             * bool osOk = false;
                             * bool bandaOk = false;
                             * int? artSo;
                             * int? artBanda;
                            */
                            bool serverOk = true;
                            bool osOk = true;
                            bool bandaOk = true;
                            bool attivaOk = true;
                            
                            
                            var check = dal.ArubaTechnorailContext.USP_CommercialContracts_EvasionActivationCheck(dedicatedServer.ServiceId, contract.ContractId, contract.ContractVersionId).FirstOrDefault();
                            if (check != null)
                            {
                                //var banda = dal.ArubaTechnorailContext.USP_CommercialContracts_EvasionActivationBandwidth(dedicatedServer.ServiceId, check.idordine).ToList();
                                var costo = dal.ArubaTechnorailContext.USP_CommercialContracts_EvasionActivationPrice(dedicatedServer.ServiceId, check.idordine).ToList();

                                if (costo.Count > 0)
                                {
                                    attivaOk = true;
                                }

                                foreach (var item in itemsToEvade)
                                {
                                    /*
                                    bool isHardwareArticle = hardwareMappings.Any(mapping =>
                                        mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                        && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                        && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                        && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value);

                                    bool isSystemArticle = systemMappings.Any(mapping => mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                        && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                        && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                        && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value);

                                    bool isBandwidthArticle = bandwidthMappings.Any(mapping => mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                        && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                        && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                        && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value);

                                    if (isHardwareArticle)
                                    {
                                        serverOk = true;
                                    }

                                    if (isSystemArticle)
                                    {
                                        artSo = item.ArticleId;
                                        osOk = true;
                                    }

                                    if (isBandwidthArticle && banda.Count > 0)
                                    {
                                        artBanda = item.ArticleId;
                                        bandaOk = true;
                                    }
                                    */
                                    //if (!check.IDArticoloServizio.HasValue)
                                    //{
                                    //    bool isActivationArticle = activationMappings.Any(mapping => mapping.CorrelationArticleID.HasValue && item.ArticleId.HasValue
                                    //        && mapping.CorrelationArticleID.Value == item.ArticleId.Value);

                                    //    if (isActivationArticle)
                                    //    {
                                    //        attivaOk = true;
                                    //    }
                                    //}
                                    //else
                                    //{
                                    //    attivaOk = true;
                                    //}
                                }
                               
                                result.Add(new CommercialContractDedicatedServerValidationCheckResult()
                                {
                                    ContractServiceId = dedicatedServerService.ServiceId,
                                    AssignedServiceId = dedicatedServer.ServiceId,
                                    IsServerValid = serverOk,
                                    IsSystemValid = osOk,
                                    IsBandwidthValid = bandaOk,
                                    IsActivationReady = attivaOk
                                });
                            }
                        }
                        else
                        {
                            /* tolti i controlli di validazione */
                            /*
                            bool isHardwareInServer = itemsInServer.Any(item => hardwareMappings.Any(mapping => mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value));

                            bool isBandwidthInServer = itemsInServer.Any(item => bandwidthMappings.Any(mapping => mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value));

                            bool isSystemInServer = itemsInServer.Any(item => systemMappings.Any(mapping => mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value));

                            bool isHardwareToEvade = itemsToEvade.Any(item => item.ResultQuantity > 0
                                && hardwareMappings.Any(mapping => mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value));

                            bool isBandwidthToEvade = itemsToEvade.Any(item => item.ResultQuantity > 0
                                && bandwidthMappings.Any(mapping => mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value));

                            bool isSystemToEvade = itemsToEvade.Any(item => item.ResultQuantity > 0
                                && systemMappings.Any(mapping => mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value));
                            
                            bool isHardwareValid = isHardwareInServer && !isHardwareToEvade || !isHardwareInServer && isHardwareToEvade;
                            bool isBandwidthValid = isBandwidthInServer && !isBandwidthToEvade || !isBandwidthInServer && isBandwidthToEvade;
                            bool isSystemValid = isSystemInServer && !isSystemToEvade || !isSystemInServer && isSystemToEvade;
                            */
                            bool isHardwareValid = true;
                            bool isBandwidthValid = true;
                            bool isSystemValid = true;

                            result.Add(new CommercialContractDedicatedServerValidationCheckResult()
                            {
                                ContractServiceId = dedicatedServerService.ServiceId,
                                AssignedServiceId = dedicatedServer.ServiceId,
                                IsServerValid = isHardwareValid,
                                IsSystemValid = isSystemValid,
                                IsBandwidthValid = isBandwidthValid,
                                IsActivationReady = isHardwareValid && isSystemValid && isBandwidthValid,
                            });
                        }
                    }
                    else
                    {
                        result.Add(new CommercialContractDedicatedServerValidationCheckResult()
                        {
                            ContractServiceId = dedicatedServerService.ServiceId,
                            AssignedServiceId = dedicatedServer.ServiceId,
                            IsServerValid = true,
                            IsSystemValid = true,
                            IsBandwidthValid = true,
                            IsActivationReady = true
                        });
                    }
                }
            }

            return result;
        }

        public int? GetCommercialContractId(string contractCode)
        {
            var contractId = new ObjectParameter("contractId", typeof(int?));
            dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractId(contractCode, contractId);

            return contractId.Value != DBNull.Value ? (int?)contractId.Value : null;
        }

        public List<ContractVersionWaitForPayment> GetCommercialContractsWaitForPayment()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractsWaitForPayment()
                .Select(c => new ContractVersionWaitForPayment()
                {
                    ContractCode = c.ContractCode,
                    Version = c.VersionId
                })
                .ToList();
        }

        public CommercialContractPaymentInfo GetCommercialContractsOrdersPayed(string contractCode, int versionId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_IsOrdersOfContractPayed(contractCode, versionId)
                .Select(c => new CommercialContractPaymentInfo()
                {
                    ContractCode = c.ContractCode,
                    ActualEvasionStatus = (Business.ReadModel.Enums.CommContractsEvasionStatus)c.CommContractsEvasionStatusID,
                    IsAllOrdersPayed = c.isPayed.HasValue ? c.isPayed.ToBool() : false
                })
                .FirstOrDefault();
        }

        public int? GetCommercialContractLastContractVersionEvaded(string contractCode)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetLastVersionEvaded(contractCode).FirstOrDefault();
        }

        public CommercialContractOrderDetail GetCommercialContractOrderDetail(int orderId)
        {
            var result = new CommercialContractOrderDetail();

            var orderDetails = dal.ArubaTechnorailContext.USP_CommercialContracts_GetOrderDetail(orderId).ToList();

            var orderDetail = orderDetails.FirstOrDefault();
            if (orderDetail != null)
            {
                result.OrderId = orderDetail.OrderId;
                result.OrderDescription = orderDetail.OrderDescription;
                result.OrderDate = orderDetail.OrderDate;
                result.ClientName = orderDetail.CustomerTypeId == (int)Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business
                    ? orderDetail.BussinesName
                    : string.Join(" ", orderDetail.FirstName, orderDetail.LastName).Trim();

                result.Items = orderDetails.Select(item => new CommercialContractItem()
                {
                    ArticleId = item.ArticleId,
                    ArticleDescription = item.ArticleDescription,
                    Price = item.Price,
                    Quantity = item.Quantity,
                    Duration = item.Duration,
                    IsRenew = item.IsRenew.Value, // safe to use Value here because it's guarded in SP,
                    IsFlagEvaso = item.FlagEvaso,
                    EvasionDate = item.EvasionDate.HasValue ? (DateTime?)item.EvasionDate.Value.Date : null,
                    CompetenceStartDate = item.CompetenceStartDate.HasValue ? (DateTime?)item.CompetenceStartDate.Value.Date : null,
                    CompetenceEndDate = item.CompetenceEndDate.HasValue ? (DateTime?)item.CompetenceEndDate.Value.Date : null,
                    ServiceId = item.ServiceId
                })
                    .ToList();
            }

            return result;
        }

        public CommercialContractInvoicing GetCommercialContractInvoicing(int contractId, int? versionId = null)
        {
            CommercialContractInvoicing result = null;
            var contract = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractInvoicingDetails(contractId, versionId).SingleOrDefault();

            if (contract != null)
            {
                // it's safe to use value property on nullables below, because it's already present on this stage (guarded in SP)
                result = new CommercialContractInvoicing
                {
                    CustomerId = contract.CustomerID,
                    BillingType = contract.BillingType,
                    BrandId = contract.BrandID,
                    CompanyId = contract.CompanyID,
                    ContractCode = contract.ContractCode,
                    ContractDate = contract.ContractDate.Value,
                    ContractDurationMonth = contract.ContractDurationMonth.Value,
                    ContractId = contract.ContractId,
                    ContractVersionId = contract.ContractVersionId.Value,
                    ContractStatusId = contract.ContractStatusId,
                    IsInvoicingDepartmentOK = contract.IsInvoicingDepartmentOK.Value,
                    Login = contract.Login,
                    LoginId = contract.LoginID,
                    PaymentTerm = contract.PaymentTerm,
                    OneTimePaymentTerm = contract.OneTimePaymentTerm,
                    RenewDurationMonth = contract.RenewDurationMonth,
                    Username = contract.CognomeRs,
                    EvasionStatus = contract.EvasionStatus,
                    HasAllVersionsOrders = contract.HasAllVersionsOrders.Value,
                    HasPendingUpgrade = contract.HasPendingUpgrade.Value,
                    IsAutoRenew = contract.IsAutoRenew.Value,
                    ContractEffectiveDate = contract.ContractEffectiveDate,
                    ContractExpirationDate = contract.ContractExpirationDate,
                    IsDummyContract = contract.IsDummyContract,
                    IsDraft = contract.IsDraft.Value,
                    NextRenewServiceDate = contract.NextRenewServiceDate,
                    IsBillingLocked = contract.IsBillingLocked.Value,
                    AccountingCode = contract.AccountingCode,
                    SalesOperatorAddress = contract.SalesOperatorAddress,
                    BillingNote = contract.BillingNote,
                    IsBillingPostponed = contract.IsBillingPostponed.Value,
                    IsFlexible = contract.IsFlexible
                };

                result.ContractInvoicingVersions = GetCommercialContractInvoicingVersions(contractId);
                result.ContractAttachments = GetCommercialContractAttachments(contractId);
                result.ContractServices = GetCommercialContractServices(contractId, contract.ContractVersionId.Value);
                result.Notes = GetCommercialContractNotes(contractId);
            }

            return result;
        }

        public List<CommercialContractAssignedResource> GetCommercialContractAssignedServices(int serviceId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetAssignedServices(serviceId)
                .Select(assignedResource => new CommercialContractAssignedResource
                {
                    ActivationDate = assignedResource.ActivationDate,
                    ArticleDescription = assignedResource.ArticleDescription,
                    ExpirationDate = assignedResource.ExpirationDate,
                    Quantity = assignedResource.Quantity,
                    DetailID = assignedResource.IDDetail,
                    ServiceID = assignedResource.ServiceID,
                    ServiceName = assignedResource.ServiceName,
                    ServicesTypeID = assignedResource.CommContractsServicesTypesID
                }).ToList();
        }

        public bool IsCommercialContractMultiOrderCancellable(string multiorderId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_IsMultiOrderCancellable(multiorderId).Single().Value;
        }

        public bool CheckCommercialContractOwner(string contractCode, int? userId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_CheckContractOwner(contractCode, userId).SingleOrDefault().Value;
        }

        private List<CommercialContractInvoicingVersion> GetCommercialContractInvoicingVersions(int contractId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractInvoicingVersions(contractId)
                .Select(invoicingVersion => new CommercialContractInvoicingVersion
                {
                    VersionId = invoicingVersion.CommContractsVersionID,
                    HasPendingUpgrade = invoicingVersion.HasPendingUpgrade
                })
                .ToList();
        }

        public List<CommercialContractInvoicingOkVersion> GetCommercialContractInvoicingOkVersions(int contractId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractInvoicingOkVersions(contractId)
                .Select(invoicingOkVersion => new CommercialContractInvoicingOkVersion
                {
                    VersionId = invoicingOkVersion.CommContractsVersionID,
                    IsInvoicingDepartmentOK = invoicingOkVersion.IsInvoicingDepartmentOK > 0
                })
                .ToList();
        }

        public List<CommercialContractExpiringInfo> GetCommercialContractsExpiring(DateTime? dateLowerLimit, DateTime? dateUpperLimit, bool? isAutoRenew = null, bool? isFlexible = null, bool includePrepared = false)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractsExpiring(dateUpperLimit, dateLowerLimit, isAutoRenew, isFlexible)
                .Where(x=> x.IDStatoPreparazione!=1 || includePrepared==true)
                .Select(contract => new CommercialContractExpiringInfo()
                {
                    ContractCode = contract.ContractCode,
                    ExpiringDate = contract.ExpiringDate.GetValueOrDefault(),
                    IsAutoRenew = contract.IsAutoRenew.GetValueOrDefault(),
                    CustomerID = contract.CustomerID,
                    LoginID = contract.LoginID,
                    SendMailToCustomer = contract.SendMailToCustomer,
                    ContractDurationMonth = contract.ContractDurationMonth,
                    ContractDate = contract.ContractDate,
                    RenewDurationMonth = contract.RenewDurationMonth,
                    HasPendingMigration = contract.HasPendingMigration.Value,
                    IDStatoPreparazione = contract.IDStatoPreparazione
                })
                .ToList();
        }

        public List<CommercialContractExpiredInfo> GetCommercialContractsExpired(DateTime dateFrom, DateTime dateTo, bool? isAutoRenew, bool? isFlexible = null, bool includePrepared = false)
        {

            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractsExpiring(dateTo, dateFrom, isAutoRenew, isFlexible)
                .Where(x => x.IDStatoPreparazione != 1 || includePrepared == true)
                .Select(c => new CommercialContractExpiredInfo()
                {
                    ContractCode = c.ContractCode,
                    ExpiringDate = c.ExpiringDate.GetValueOrDefault(),
                    IsAutoRenew = c.IsAutoRenew.GetValueOrDefault(),
                    CustomerID = c.CustomerID,
                    LoginID = c.LoginID
                })
                .ToList();
        }
        public List<CommercialContractExpiringInfo> GetCommercialContractsExpiredWithMigrationPending(DateTime? dateLowerLimit, DateTime? dateUpperLimit, bool? isAutoRenew = null, bool? isFlexible = null)
        {
            //USP_CommercialContracts_GetContractsExpiredWithMigrationPending_Result
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractsExpiredWithMigrationPending(dateUpperLimit, dateLowerLimit, isAutoRenew, isFlexible)
                .Select(contract => new CommercialContractExpiringInfo()
                {
                    ContractCode = contract.ContractCode,
                    ExpiringDate = contract.ExpiringDate.GetValueOrDefault(),
                    IsAutoRenew = contract.IsAutoRenew.GetValueOrDefault(),
                    CustomerID = contract.CustomerID,
                    LoginID = contract.LoginID,
                    SendMailToCustomer = contract.SendMailToCustomer,
                    ContractDurationMonth = contract.ContractDurationMonth,
                    ContractDate = contract.ContractDate,
                    RenewDurationMonth = contract.RenewDurationMonth,
                    HasPendingMigration = contract.HasPendingMigration.Value
                })
                .ToList();
        }
        public List<CommContractsOperatorsAddressesInfo> GetCommercialContractOperatorsAddresses(string email = null, bool? isAccounting = null, bool? isCustomerCare = null, bool? isOperator = null, bool? isSeller = null)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetCommContractsOperatorsAddresses(email, isAccounting, isCustomerCare, isOperator, isSeller)
                .Select(operatorInfo => new CommContractsOperatorsAddressesInfo()
                {
                    OperatorAddressId = operatorInfo.CommContractsOperatorsAddressesID,
                    IsAccounting = operatorInfo.IsAccounting,
                    IsCustomerCare = operatorInfo.IsCustomerCare,
                    IsOperator = operatorInfo.IsOperator,
                    IsSeller = operatorInfo.IsSeller,
                    Email = operatorInfo.Email
                })
                .ToList();
        }

        public List<CommercialContractServiceTypeInfo> GetCommercialContractServiceTypes()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractServiceTypes().Select(serviceType => new CommercialContractServiceTypeInfo
            {
                ContractServiceTypeId = serviceType.ContractServiceTypeID,
                Description = serviceType.Description
            }).ToList();
        }

        public List<CommercialContractServiceMetadataDefinition> GetCommercialContractServiceMetadataDefinitions()
        {         

            var definitions = dal.ArubaTechnorailContext.USP_CommercialContracts_GetServicesMetadataDefinitions();

            var definitionValuesGroup = dal.ArubaTechnorailContext.USP_CommercialContracts_GetServicesMetadataDefinitionsValues()                
                .OrderBy(definitionValue => definitionValue.Order)
                .GroupBy(definitionValue => definitionValue.CommContractsServicesMetadataDefinitionID)
                .ToList();

            return definitions.Select(definition => new CommercialContractServiceMetadataDefinition
            {
                ContractsMetadataDefinitionId = definition.CommContractsServicesMetadataDefinitionID,
                ServiceTypeId = definition.CommContractsServicesTypesID,
                CategoryId = definition.CategoryID,
                SubCategoryId = definition.SubCategoryID,
                ServiceArticleId = definition.ServiceArticleID,
                Key = definition.Key,
                Values = definition.IsListOfValues
                    ? definitionValuesGroup.Single(definitionValueGroup => definitionValueGroup.Key == definition.CommContractsServicesMetadataDefinitionID)
                                           .Select(definitionValue => new CommercialContractServiceMetadataDefinitionValue
                                           {
                                               ContractsServicesMetadataDefinitionValuesId = definitionValue.CommContractsServicesMetadataDefinitionValuesID,
                                               Value = definitionValue.Value
                                           }).ToList()
                    : null,
                Label = definition.Label,
                Required = definition.Required,
                IsHiddenKey=definition.IsHiddenKey,
                Disabled=definition.Disabled,            
                Type = definition.Type
            }).ToList();
        }

        public List<CommercialContractServiceMetadataDefinition> GetCommercialContractServiceMetadataDefinitions(int serverType, int serviceArticleID)
        {

            var definitions = dal.ArubaTechnorailContext.USP_CommercialContracts_GetServicesMetadataDefinitions().Where(x => x.ServiceArticleID == serviceArticleID && x.CommContractsServicesTypesID == serverType);

            var definitionValuesGroup = dal.ArubaTechnorailContext.USP_CommercialContracts_GetServicesMetadataDefinitionsValues()
                .OrderBy(definitionValue => definitionValue.Order)
                .GroupBy(definitionValue => definitionValue.CommContractsServicesMetadataDefinitionID)
                .ToList();

            return definitions.Select(definition => new CommercialContractServiceMetadataDefinition
            {
                ContractsMetadataDefinitionId = definition.CommContractsServicesMetadataDefinitionID,
                ServiceTypeId = definition.CommContractsServicesTypesID,
                CategoryId = definition.CategoryID,
                SubCategoryId = definition.SubCategoryID,
                ServiceArticleId = definition.ServiceArticleID,
                Key = definition.Key,
                Values = definition.IsListOfValues
                    ? definitionValuesGroup.Single(definitionValueGroup => definitionValueGroup.Key == definition.CommContractsServicesMetadataDefinitionID)
                                           .Select(definitionValue => new CommercialContractServiceMetadataDefinitionValue
                                           {
                                               ContractsServicesMetadataDefinitionValuesId = definitionValue.CommContractsServicesMetadataDefinitionValuesID,
                                               Value = definitionValue.Value
                                           }).ToList()
                    : null,
                Label = definition.Label,
                Required = definition.Required,
                IsHiddenKey = definition.IsHiddenKey,
                Disabled = definition.Disabled,
                Type = definition.Type
            }).ToList();
        }

        public List<CommercialContractServiceMetadata> GetCommercialContractServiceMetadataDefinitions(string serviceMetadataDefinitionIds)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractServiceMetadataDefinitionsByDefinitionIds(serviceMetadataDefinitionIds)
                .Select(serviceMetadata => new Aruba.Business.ReadModel.CommercialContractServiceMetadata
                {
                    ContractServicesMetadataDefinitionId = serviceMetadata.CommContractsServicesMetadataDefinitionID,
                    Key = serviceMetadata.Key,
                    Required = serviceMetadata.Required,
                    IsHiddenKey=serviceMetadata.IsHiddenKey,
                    Disabled =serviceMetadata.Disabled
                }).ToList();
        }

        public List<CommercialContractResource> GetCommercialContractResourcesCloudExpired()
        {

            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractsResources(false, true)
                        .Select(b => new CommercialContractResource()
                        {
                            ArticleID = b.ArticleID,
                            CommContractsID = b.CommContractsID,
                            CommContractsServicesItemsID = b.CommContractsServicesItemsID,
                            ContractCode = b.ContractCode,
                            ContractExpirationDate = b.ContractExpirationDate,
                            Description = b.Description,
                            Login = b.Login,
                            IDRisorsaEsterna = b.IDRisorsaEsterna,
                            ResourceCode = b.ResourceCode,
                            DataInizioValidita = b.DataInizioValidita,
                            DataFineValidita = b.DataFineValidita,
                            EvasionFlowStatus = b.EvasionFlowStatus,
                            Quantita = b.Quantita,
                            ResourceAssignDate = b.ResourceAssignDate
                        })
                        .ToList();
        }

        public List<CommercialContractExpiredContract> GetCommercialContractsExpired()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetExpiredContracts()
                .Select(contract => new CommercialContractExpiredContract
                {
                    Address = contract.Address,
                    ContractId = contract.CommContractsID,
                    Commune = contract.Commune,
                    CompanyName = contract.CompanyName,
                    ContractCode = contract.ContractCode,
                    ContractContentTypeID = contract.ContractContentTypeID,
                    ContractExpirationDate = contract.ContractExpirationDate,
                    Email = contract.Email,
                    Login = contract.Login,
                    PartitaIva = contract.PartitaIva,
                    CloudLogin = contract.CloudLogin,
                    IsNegotiationInProgress = contract.IsNegotiationInProgress.ToBool(),
                    StatoContratto = contract.StatoContratto,
                    StatoContrattoDescrizione =  contract.StatoContrattoDescrizione
                }).ToList();
        }

        public List<CommercialContractExpiredResource> GetCommercialContractExpiredResources()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetExpiredResources()
                .Select(contract => new CommercialContractExpiredResource
                {
                    Address = contract.Address,
                    ContractId = contract.CommContractsID,
                    Commune = contract.Commune,
                    CompanyName = contract.CompanyName,
                    ContractCode = contract.ContractCode,
                    ContractContentTypeID = contract.ContractContentTypeID,
                    ContractExpirationDate = contract.ContractExpirationDate,
                    Email = contract.Email,
                    Login = contract.Login,
                    PartitaIva = contract.PartitaIva,
                    CloudLogin = contract.CloudLogin
                }).ToList();
        }

        public List<CommercialContractExpiredContractService> GetCommercialContractServicesFromExpiredContract(int contractId)
        {
            var services = dal.ArubaTechnorailContext.USP_CommercialContracts_GetServicesFromExpiredContract(contractId).ToList();

            return services.Select(service => new CommercialContractExpiredContractService
            {
                Description = service.ServiceDescription,
                CommContractsServiceId = service.CommContractsServiceID,
                ServiceId = service.ServiceID,
                ServiceArticleId = service.ServiceArticleID,
                IsPrivateCloud = service.IsPrivateCloud.Value,
                StatusId = service.ServiceStatusID,
                Status = service.Status,
                ServiceTypeId = service.ServiceTypeID,
                IdPosizioneSAP = service.ServiceIdPosizioneSAP,
                CanCancel = service.CanCancel.Value,
                CanMoveExternal = service.CanMoveExternal.Value
            }).ToList();
        }

        public List<CommercialContractExpiredResourceService> GetCommercialContractServicesFromExpiredResource(int contractId)
        {
            var services = dal.ArubaTechnorailContext.USP_CommercialContracts_GetServicesFromExpiredResource(contractId).ToList();
            var serviceItems = services.GroupBy(service => service.ServiceID)
                .ToDictionary(service => service.Key, groupedService => groupedService.Select(item => new CommercialContractExpiredResourceServiceItem
                {
                    Description = item.ItemDescription,
                    Quantity = item.ItemQuantity,
                    ServiceItemId = item.ItemID,
                    StatusId = item.ServiceItemStatusID,
                    Status = item.ServiceItemStatus,
                    IsResourceExpired = item.IsResourceExpired.Value
                }).ToList());

            return services.Select(service => new { service.CloudServiceID, service.CommContractsServiceID, service.ServiceDescription, service.ServiceArticleID, service.IsPrivateCloud, service.ServiceID })
                .Distinct()
                .Select(service => new CommercialContractExpiredResourceService
                {
                    Description = service.ServiceDescription,
                    CommContractsServiceId = service.CommContractsServiceID,
                    CloudServiceId = service.CloudServiceID,
                    ServiceArticleId = service.ServiceArticleID,
                    IsPrivateCloud = service.IsPrivateCloud.Value,
                    Items = serviceItems.ContainsKey(service.ServiceID)
                        ? serviceItems[service.ServiceID]
                        : new List<CommercialContractExpiredResourceServiceItem>()
                }).ToList();
        }

        public List<CommercialContractResourceToDisable> GetCommercialContractResourcesToDisable()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetResourcesToDisable()
                .Select(resource => new CommercialContractResourceToDisable
                {
                    ResourceCode = resource.ResourceCode,
                    LoginId = resource.LoginID
                }).ToList();
        }

        public Dictionary<int, List<int>> GetCommercialContractDiscountArticleIds()
        {
            var discountArticles = new Dictionary<int, List<int>>();

            var discountArticleRules = GetCommercialContractDiscountArticleRules().ToLookup(serviceTypeCategory => serviceTypeCategory.ServiceType);

            foreach (var discountArticleRule in discountArticleRules)
            {
                foreach (var articleRule in discountArticleRule)
                {
                    List<int> articleIds = new List<int>();
                    if (articleRule.CompatibilityArticleId.HasValue)
                        articleIds.Add(articleRule.CompatibilityArticleId.Value);
                    else
                        articleIds.AddRange(GetCommercialContractArticles(articleRule.CompatibilityCategoryId, articleRule.CompatibilitySubCategoryId, null).Select(article => article.ArticleId));

                    if (discountArticles.ContainsKey(articleRule.ServiceType))
                        discountArticles[articleRule.ServiceType].AddRange(articleIds);
                    else
                        discountArticles[articleRule.ServiceType] = articleIds.ToList();
                }
            }

            return discountArticles;
        }

        public Dictionary<int, List<int>> GetCommercialContractMasterServiceArticleIds()
        {
            var masterServiceArticles = new Dictionary<int, List<int>>();

            var masterServiceArticleRules = GetCommercialContractMasterServiceArticleRules()
                .ToLookup(serviceTypeCategory => serviceTypeCategory.ServiceType);

            foreach (var masterServiceArticleRule in masterServiceArticleRules)
            {
                foreach (var articleRule in masterServiceArticleRule)
                {
                    var articleIds = GetCommercialContractArticles(articleRule.CompatibilityCategoryId, articleRule.CompatibilitySubCategoryId, null)
                        .Select(article => article.ArticleId);

                    if (masterServiceArticles.ContainsKey(articleRule.ServiceType))
                    {
                        masterServiceArticles[articleRule.ServiceType].AddRange(articleIds);
                    }
                    else
                    {
                        masterServiceArticles[articleRule.ServiceType] = articleIds.ToList();
                    }
                }
            }

            return masterServiceArticles;
        }

        public List<CommercialContractOceanoUnaccountedData> GetCommercialContractOceanoUnaccountedData(int? limit = null, DateTime? minEvasionDate = null, DateTime? maxEvasionDate = null)
        {
            var result = new List<CommercialContractOceanoUnaccountedData>();

            var oceanoUnaccountedItems = dal.ArubaTechnorailContext.USP_CommercialContracts_GetOceanoUnaccountedItems(limit, minEvasionDate, maxEvasionDate).ToList();
            IEnumerable<int> orderIds = oceanoUnaccountedItems.Select(item => item.IDOrdine.Value).Distinct();

            foreach (int orderId in orderIds)
            {
                var orderItems = oceanoUnaccountedItems.Where(item => item.IDOrdine == orderId);

                CommercialContractOceanoUnaccountedData data = orderItems.Select(item => new CommercialContractOceanoUnaccountedData
                {
                    ContractCode = item.ContractCode,
                    CustomerId = item.CustomerID,
                    Login = item.Login,
                    IsBillingBody = item.IsBillingBody,
                    BillingNote = item.BillingNote,
                    ServiceTypeId = item.CommContractsServicesTypesID,
                    ServiceId = item.CommContractsServicesID,
                    ServiceDescription = item.ServiceDescription,
                    OrderId = item.IDOrdine.Value,
                    OrderDate = item.DataOrdine.Value,
                    PaymentId = item.IDPagamento.Value,
                    PaymentTypeId = item.IDTipoPagamenti.Value,
                    PaymentDate = item.DataPagamento.Value,
                    VatCode = item.CodiceIVA,
                    CurrencyCode = item.CodiceValuta,
                    AccountingCode = item.AccountingCode
                }).First();

                data.Items = orderItems.Select(item => new CommercialContractOceanoUnaccountedItem
                {
                    ItemId = item.IDItems,
                    ArticleId = item.ArticleID.Value,
                    ArticleDescription = item.ArticleDescription,
                    Quantity = item.Quantita,
                    Cost = item.Costo.Value,
                    EvasionDate = item.DataEvasione.Value,
                    StartDate = item.DataInizioCompetenza.Value,
                    EndDate = item.DataFineCompetenza.Value,
                    IsOneTimeCost = item.OneTimeCost.Value,
                    IsDiscountArticle = item.DiscountArticle,
                    IsBillingPostponed = item.IsBillingPostponed
                }).ToList();

                result.Add(data);
            }

            return result;
        }

        public List<CommercialContractEvasionOrderItem> GetCommercialContractEvasionOrderItems(int contractId, int contractVersionId, DateTime evasionDate, DateTime serviceExpirationDate)
        {
            List<CommercialContractEvasionOrderItem> orderItems = dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractEvasionItems(contractId, contractVersionId)
                .Select(item => new CommercialContractEvasionOrderItem
                {
                    ContractItemId = item.CommContractsServicesItemsID,
                    ItemId = item.IDItems,
                    OrderId = item.IDOrdine.Value,
                    ArticleId = item.IDArticolo.Value,
                    BundleId = item.IDPacchettoOrdinato,
                    Duration = item.Durata,
                    IsEvaded = item.FlagEvaso,
                    Price = item.Costo.Value,
                    Quantity = item.Quantita,
                    AdjustedPrice = null,
                    AdjustedDuration = null,
                    IsAdjusted = false,
                    IsFree = false,
                    RequestSavingType = (Enums.CommContractsRequestSavingType)item.CommContractsRequestSavingTypeId,
                    StartDate = item.DataInizioCompetenza ?? DateTime.MinValue,
                    EndDate = item.DataFineCompetenza ?? DateTime.MinValue,
                    IsBillingPostponed = item.IsBillingPostponed
                })
                .ToList();

            evasionDate = evasionDate.Date;
            foreach (CommercialContractEvasionOrderItem item in orderItems)
            {
                if (!item.IsEvaded)
                {
                    if (evasionDate > serviceExpirationDate)
                    {
                        //case Upgrade with Expired service
                        item.StartDate = serviceExpirationDate;
                        item.EndDate = serviceExpirationDate;
                    }
                    else // not expired
                    {
                        if (item.Duration > 0)
                        {
                            item.StartDate = evasionDate;
                            item.EndDate = serviceExpirationDate;
                        }
                        else
                        {
                            if (item.IsBillingPostponed)
                            {
                                item.StartDate = serviceExpirationDate;
                                item.EndDate = serviceExpirationDate;
                            }
                            else
                            {
                                item.StartDate = evasionDate;
                                item.EndDate = evasionDate;
                            }
                        }
                    }
                }

                if (item.RequestSavingType == Enums.CommContractsRequestSavingType.Upgrade || item.RequestSavingType == Enums.CommContractsRequestSavingType.FirstOrder)
                {
                    int newDuration = DateHelper.GetMounthDifferenceDefect(item.StartDate, item.EndDate);

                    if (newDuration != item.Duration && item.Duration > 0)
                    {
                        decimal newPrice = (item.Price / item.Duration) * newDuration;

                        // Update item with new price and ALWAYS duration
                        if (newDuration <= 0)
                        {
                            newDuration = 1;
                            newPrice = 0;

                            item.IsFree = true;
                        }

                        item.IsAdjusted = true;
                        item.AdjustedDuration = newDuration;
                        item.AdjustedPrice = newPrice;
                    }
                }
            }

            return orderItems;
        }

        public DateTime GetCommercialContractEvasionServiceExpirationDate(CommercialContractEvasion contract, DateTime evasionDate)
        {
            /*if (contract.IsFlexible)
            {
                return !contract.LastEvadedConfigurationVersionID.HasValue
                 ? evasionDate.Date.AddDays((contract.BillingMonthlyFrequency == 0 ? contract.ContractDurationMonth.Value : contract.BillingMonthlyFrequency)*30)
                 : contract.NextRenewServiceDate.Value;


            }
            else
            {*/
                return !contract.LastEvadedConfigurationVersionID.HasValue
                    ? evasionDate.Date.AddMonths(contract.BillingMonthlyFrequency == 0 ? contract.ContractDurationMonth.Value : contract.BillingMonthlyFrequency)
                    : contract.NextRenewServiceDate.Value;
            //}
        }

        public List<CommercialContractAccountingCodeInfo> GetCommercialContractAccountingCodes(string accountingCode = null)
        {
            ObjectResult<Technorail.DAL.USP_CommercialContracts_GetAccountingCodes_Result> accountingCodes;

            try
            {
                accountingCodes = dal.ArubaTechnorailContext.USP_CommercialContracts_GetAccountingCodes(accountingCode);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMONLOOKUP_ACCOUNTINGCODESFETCH)
                {
                    SystemException = e
                };
            }

            return accountingCodes.Select(codeInfo => new CommercialContractAccountingCodeInfo
            {
                Code = codeInfo.AccountingCode,
                Description = codeInfo.Description
            }).ToList();
        }

        public string GetCommercialContractAccountingCodeDescription(string accountingCode)
        {
            string description = null;

            if (!string.IsNullOrWhiteSpace(accountingCode))
            {
                CommercialContractAccountingCodeInfo accountingCodeInfo = GetCommercialContractAccountingCodes(accountingCode).SingleOrDefault();

                if (accountingCodeInfo != null)
                {
                    description = accountingCodeInfo.Description;
                }
            }

            return description;
        }

        public List<CommercialContractEvasionDedicatedServerInfo> GetCommercialContractEvasionDedicatedServerInfo(int contractId, int contractVersionId)
        {

            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractEvasionDedicatedServerInfo(contractId, contractVersionId)
                .Select(server => new CommercialContractEvasionDedicatedServerInfo
                {
                    ServerId = server.idserverdedicato,
                    ServerName = server.NomeServer,
                    ServiceArticleId = server.IDArticoloServizio,
                    OrderId = server.idordine
                })
                .ToList();
        }
        public CommercialContractDedicatedServerInfo GetCommercialContractDedicatedServerInfo(int? serviceId)
        {

            return dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerInfo(serviceId).Select(data => new CommercialContractDedicatedServerInfo
            {
                IDAnagrafica = data.IDAnagrafica,
                IDArticolo =data.IDArticolo,
                IDCollegamento=data.IDCollegamento,
                NomeServer=data.NomeServer,
                MaxIDOrdine=data.MaxIDOrdine,
                ContractCode=data.ContractCode,
                CommContractsID=data.CommContractsID,
                IsDummyContract=data.IsDummyContract,
                IPAddress = data.IPAddress,
                DataAttivazione = data.DataAttivazione,
                DataScadenza = data.DataScadenza,
                Renewable = data.Renewable,
                Status = data.Status,
                FlagEvaso = data.FlagEvaso,
                IDPagamento = data.IDPagamento,
                ServerAttivo = data.ServerAttivo,
                IdOfferta = data.IdOfferta,
                CostoUnitario = data.CostoUnitario,
                ServerSpianato = data.ServerSpianato,
                DataPrimoOrdine = data.DataPrimoOrdine,
                IdLogin = data.IdLogin,
                EnableAutoRinnovo = data.EnableAutoRinnovo,
                FrequenzaAutoRinnovo = data.FrequenzaAutoRinnovo,
                DeviceID = data.DeviceID,
                DeviceType = data.DeviceType,
                NextRenewDate = data.NextRenewDate,
                LastOrderPrice = data.LastOrderPrice,
                DurataUltimoOrdine = data.DurataUltimoOrdine,
                Offerta1MeseAttiva = data.Offerta1MeseAttiva,
                SwitchIp = data.SwitchIp,
                SwitchPort = data.SwitchPort
            }).SingleOrDefault();
        
        }
        public CommercialContractLastInvoicedService GetCommercialContractLastInvoicedService(int serviceId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetLastInvoicedService(serviceId)
				.Select(service => new CommercialContractLastInvoicedService
            	{
                	ContractServiceId = service.CommContractsServicesID,
                	ContractVersionId = service.CommContractsVersionID
            	}).Single();
        }

        public List<CommercialContractMigrationCustomerContract> GetCommercialContractMigrationCustomerContracts(int loginId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractMigrationCustomerContracts(loginId).Select(contract => new CommercialContractMigrationCustomerContract
            {
                ContractCode = contract.ContractCode,
                ContractId = contract.ContractId,
                HasCloudServiceAnyVersion = contract.HasCloudServiceAnyVersion ?? false,
                HasCloudServiceLastVersion = contract.HasCloudServiceLastVersion ?? false,
                IsFullyEvaded = contract.IsFullyEvaded ?? false,
                LastCommContractsVersionID = contract.LastCommContractsVersionID,
                HasPendingMigration = contract.HasPendingMigration ?? false,
                IsAutoRenew = contract.IsAutoRenew ?? false,
                InLastBillingCycle = contract.ContractExpirationDate.HasValue && contract.NextRenewServiceDate.HasValue 
                    && (contract.ContractExpirationDate.Value.Month - contract.NextRenewServiceDate.Value.Month + 12 * (contract.ContractExpirationDate.Value.Year - contract.NextRenewServiceDate.Value.Year)) < 1
            }).ToList();
        }

        public List<CommercialContractPendingMigration> GetCommercialContractPendingMigrations(int loginId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractMigrationsPending(loginId).Select(contract => new CommercialContractPendingMigration
            {
                ContractId = contract.ContractId,
                ContractCode = contract.ContractCode,
                HasCloudServiceLastVersion = contract.HasCloudServiceLastVersion ?? false
            }).ToList();
        }

        public List<CommercialContractCloudComputing> GetCommercialContractCloudComputing(int loginId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetCloudComputing(loginId).Select(cloudComputing => new CommercialContractCloudComputing
            {
                IDCloudComputing = cloudComputing.IDCloudComputing,
                IDLogin = cloudComputing.IDLogin,
                IDStato = cloudComputing.IDStato,
                UserID = cloudComputing.UserID
            }).ToList();
        }

        public CommercialContractCloudComputing GetCommercialContractActiveCloudComputing(int loginId)
        {
            return GetCommercialContractCloudComputing(loginId).FirstOrDefault(entry => entry.IDStato == (int)Enums.CloudServiceState.Active && entry.UserID.HasValue);
        }

        public List<CommercialContractCustomerUsedResource> GetCommercialContractCustomerUsedResources(int loginId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetCustomerUsedResources(loginId).Select(resource => new CommercialContractCustomerUsedResource
            {
                CommContractsID = resource.CommContractsID,
                CommContractsVersionID = resource.CommContractsVersionID,
                ContractCode = resource.ContractCode,
                ResourceCode = resource.ResourceCode
            }).ToList();
        }

        public List<CommercialContractCustomerUsedResourceDetail>GetCommercialContractCustomerUsedResourcesDetail(int loginId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetCustomerUsedResourcesDetail(loginId).Select(resources => new CommercialContractCustomerUsedResourceDetail
            {
                CommContractsID=resources.CommContractsID,
                CommContractsVersionID=resources.CommContractsVersionID,
                ContractCode=resources.ContractCode,
                ResourceCode = resources.ResourceCode,
                Description =resources.Description,
                Quantity = resources.Quantity,
                IsOneTime = resources.IsOneTime.Value,
                IsDeprovisioned = resources.IsDeprovisioned,
                IsActive = resources.IsActive,
                IsToActivate = resources.IsToActivate,
                IsDisabled = resources.IsDisabled,
                IsToDisable = resources.IsToDisable,
                IsExternal = resources.IsExternal

            }).ToList();

        }

        public CommercialContractBasicInfo GetCommercialContractBasicInfo(int contractId)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractBasicInfo(contractId, null).Select(data => new CommercialContractBasicInfo
            {
                ContractId = data.CommContractsID,
                ContractCode = data.ContractCode,
                CustomerId = data.CustomerID,
                LoginId = data.LoginID,
                IsDisabled = data.IsDisabled,
                HasPendingMigration = data.HasPendingMigration.Value,
                ContractStamp = data.ModifiedOn.HasValue ? data.ModifiedOn.Value.Ticks.ToString() : "X"
            }).SingleOrDefault();
        }

        public CommercialContractBasicInfo GetCommercialContractBasicInfo(string contractCode)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractBasicInfo(null, contractCode).Select(data => new CommercialContractBasicInfo
            {
                ContractId = data.CommContractsID,
                ContractCode = data.ContractCode,
                CustomerId = data.CustomerID,
                LoginId = data.LoginID,
                IsDisabled = data.IsDisabled,
                HasPendingMigration = data.HasPendingMigration.Value
            }).SingleOrDefault();
        }

        public CommercialContractMigrationConditions GetCommercialContractMigrationConditions(int contractId, bool includeAruConditions = true)
        {
            var contractsToMigrate = new List<CommercialContractMigrationCustomerContract>();
            var contractsToEvade = new List<CommercialContractMigrationCustomerContract>();
            var contractsToDeprovision = new List<CommercialContractMigrationCustomerContract>();            
            var contractsToExpire = new List<CommercialContractMigrationCustomerContract>();
            var extraResources = new List<CommercialContractCustomerUsedResourceDetail>();
            var contractsToDeprovisionDetails = new List<CommercialContractCustomerUsedResourceDetail>();

            bool isCloudAccountMigrationNeeded = false;

            CommercialContractBasicInfo contractInfo = GetCommercialContractBasicInfo(contractId);

            if (contractInfo != null)
            {
                List<CommercialContractMigrationCustomerContract> customerContracts = GetCommercialContractMigrationCustomerContracts(contractInfo.LoginId);
                CommercialContractMigrationCustomerContract currentContract = customerContracts.Single(contract => contract.ContractId == contractId);

                isCloudAccountMigrationNeeded = currentContract.HasCloudServiceLastVersion;

                if (includeAruConditions && isCloudAccountMigrationNeeded)
                {
                    IEnumerable<CommercialContractMigrationCustomerContract> cloudContracts = customerContracts.Where(contract => contract.HasCloudServiceAnyVersion);

                    contractsToEvade = cloudContracts.Where(contract => !contract.IsFullyEvaded).ToList();
                    contractsToMigrate = cloudContracts.Where(contract => contract.IsFullyEvaded && contract.HasCloudServiceLastVersion).ToList();
                    contractsToExpire = cloudContracts.Where(contract => contract.InLastBillingCycle && !contract.IsAutoRenew).ToList();
                    List<CommercialContractCustomerUsedResourceDetail> activeResourceCodesDetail = new List<CommercialContractCustomerUsedResourceDetail>();
                    List<CommercialContractCustomerUsedResourceDetail> usedResourcesDetail = new List<CommercialContractCustomerUsedResourceDetail>();
                    // risorse da chiamata Cloud
                    activeResourceCodesDetail = GetCommercialContractActiveResourceCodesDetail(contractInfo.LoginId);
                    // risorse da Technorail
                    usedResourcesDetail = GetCommercialContractCustomerUsedResourcesDetail(contractInfo.LoginId);
                    // resourcesNeverUsed
                    var usedResourceList = usedResourcesDetail.Select(r => r.ResourceCode).ToList();
                   
                    /* escludo dalle risorse extra contratto i resourcesCode composti da ContractCode_ServiceID con Quantità=1 
                     * perchè sono risorse riferite al Bundle e non referenziate in Contratti Commerciali
                     */
                    var bundleDesc = contractInfo.ContractCode.Trim() + "_";
                    List<string> usedBundleDesc = cloudContracts.Select(c => c.ContractCode.Trim() + "_").ToList();
                    extraResources = activeResourceCodesDetail.Where(resources => !usedResourceList.Contains(resources.ResourceCode)
                                        && !(Regex.Replace(resources.Description, "[\n\r\t]", String.Empty).RemoveCharInString(" ").StartsWith(bundleDesc) && Regex.Replace(resources.Description, "[\n\r\t]", String.Empty).RemoveCharInString(" ").Substring(bundleDesc.Length).Any(char.IsDigit) && resources.Quantity == 1)
                                        ).Select(resource => new CommercialContractCustomerUsedResourceDetail()
                                        {
                                            ContractCode = String.Empty,
                                            CommContractsID = 0,
                                            CommContractsVersionID = 0,
                                            ResourceCode = resource.ResourceCode,
                                            Description = resource.Description,
                                            Quantity = resource.Quantity,
                                            IsOneTime = resource.IsOneTime,
                                            IsDeprovisioned = resource.IsDeprovisioned,
                                            IsActive = resource.IsActive,
                                            IsToActivate = resource.IsToActivate,
                                            IsDisabled = resource.IsDisabled,
                                            IsToDisable = resource.IsToDisable,
                                            IsExternal = resource.IsExternal
                                        }).ToList();

                  
                    foreach (string usedBundle in usedBundleDesc)
                    {
                        extraResources.RemoveAll(r => Regex.Replace(r.Description, "[\n\r\t]", String.Empty).RemoveCharInString(" ").StartsWith(usedBundle) && Regex.Replace(r.Description, "[\n\r\t]", String.Empty).RemoveCharInString(" ").Substring(usedBundle.Length).Any(char.IsDigit) && r.Quantity == 1);
                       
                    }
                    // resourceUsed
                    
                    List<CommercialContractCustomerUsedResourceDetail> resourceUsed = activeResourceCodesDetail.Where(resources => usedResourceList.Contains(resources.ResourceCode)).Select(resource => new CommercialContractCustomerUsedResourceDetail()
                    {
                        ContractCode = String.Empty,
                        CommContractsID = 0,
                        CommContractsVersionID = 0,
                        ResourceCode = resource.ResourceCode,
                        Description = resource.Description,                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      
                        Quantity = resource.Quantity,
                        IsOneTime = resource.IsOneTime,
                        IsDeprovisioned = resource.IsDeprovisioned,
                        IsActive = resource.IsActive,
                        IsToActivate = resource.IsToActivate,
                        IsDisabled = resource.IsDisabled,
                        IsToDisable = resource.IsToDisable,
                        IsExternal = resource.IsExternal
                    }).ToList();
                    var activeUsedResourceList = resourceUsed.Select(r => r.ResourceCode).ToList();
                    contractsToDeprovision = cloudContracts.Where(contract => contract.IsFullyEvaded                                            
                                            && usedResourcesDetail.Any(prevResource => prevResource.CommContractsID == contract.ContractId && prevResource.CommContractsVersionID < contract.LastCommContractsVersionID
                                            && !(prevResource.IsOneTime || prevResource.IsDeprovisioned || prevResource.IsDisabled)
                                            && !usedResourcesDetail.Any(lastResource => lastResource.CommContractsID == contract.ContractId && lastResource.CommContractsVersionID == contract.LastCommContractsVersionID && lastResource.ResourceCode == prevResource.ResourceCode)
                                            && activeUsedResourceList.Contains(prevResource.ResourceCode))).ToList();
                    
                   foreach(var contract in contractsToDeprovision)
                   {
                        var contractToAdd = usedResourcesDetail.Where(prevResource => prevResource.CommContractsID == contract.ContractId && prevResource.CommContractsVersionID < contract.LastCommContractsVersionID
                                                && !(prevResource.IsOneTime || prevResource.IsDeprovisioned || prevResource.IsDisabled)
                                                && !usedResourcesDetail.Any(lastResource => lastResource.CommContractsID == contract.ContractId && lastResource.CommContractsVersionID == contract.LastCommContractsVersionID && lastResource.ResourceCode == prevResource.ResourceCode)
                                                && activeUsedResourceList.Contains(prevResource.ResourceCode)).Select(detail =>   new CommercialContractCustomerUsedResourceDetail()
                                                {
                                                    CommContractsID = contract.ContractId,
                                                    CommContractsVersionID = detail.CommContractsVersionID,
                                                    ContractCode = detail.ContractCode,
                                                    ResourceCode = detail.ResourceCode,
                                                    Description = detail.Description,
                                                    Quantity = detail.Quantity,
                                                    IsOneTime = detail.IsOneTime,
                                                    IsDeprovisioned = detail.IsDeprovisioned,
                                                    IsActive = detail.IsActive,
                                                    IsToActivate = detail.IsToActivate,
                                                    IsDisabled = detail.IsDisabled,
                                                    IsToDisable = detail.IsToDisable,
                                                    IsExternal = detail.IsExternal
                                                }).ToList();
                            
                        contractsToDeprovisionDetails.AddRange(contractToAdd);                                             
                    }         
                }
                else
                {
                    if (currentContract.IsFullyEvaded)
                    {
                        contractsToMigrate = new List<CommercialContractMigrationCustomerContract> { currentContract };
                    }
                    else
                    {
                        contractsToEvade = new List<CommercialContractMigrationCustomerContract> { currentContract };
                    }

                    if (currentContract.InLastBillingCycle && !currentContract.IsAutoRenew)
                    {
                        contractsToExpire = new List<CommercialContractMigrationCustomerContract> { currentContract };
                    }
                }
            }

            return new CommercialContractMigrationConditions
            {
                ContractsToEvade = contractsToEvade.Select(contract => contract.ContractCode).ToList(),
                ContractsToMigrate = contractsToMigrate.Select(contract => contract.ContractCode).ToList(),
                ContractsToExpire = contractsToExpire.Select(contract => contract.ContractCode).ToList(),
                ContractsToDeprovision = contractsToDeprovision.Select(contract => contract.ContractCode).ToList(),
                IsCloudAccountMigrationNeeded = isCloudAccountMigrationNeeded,
                IsIncomingCloudMigrationPending = GetCommercialContractPendingMigrations(contractInfo.LoginId).Any(contract => contract.HasCloudServiceLastVersion),
                ExtraResources =extraResources,
                ContractsToDeprovisionDetails =contractsToDeprovisionDetails
            };
        }

        public List<string> GetCommercialContractActiveResourceCodes(int loginId)
        {
            var serviceManager = new ServiceManager();
            CloudComputing.CloudComputingSoapClient cloudComputingService = serviceManager.GetCloudComputingService();

            CloudComputing.WebServiceResultOfListOfArticleResource result = null;
            try
            {
                result = cloudComputingService.GetActiveResources(loginId);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CLOUDCOMPUTING_CLIENTEXCEPTION.AddPar("GetActiveResources", ex.Message));
            }

            if (!result.Success || result.Value == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CLOUDCOMPUTING_SERVICEEXCEPTION.AddPar("GetActiveResources", result.ResultCode, result.ResultMessage));
            }

            return result.Value.Select(resource => resource.ResourceCode).ToList();
        }
        public List<CommercialContractCustomerUsedResourceDetail> GetCommercialContractActiveResourceCodesDetail(int loginId)
        {
            var serviceManager = new ServiceManager();
            CloudComputing.CloudComputingSoapClient cloudComputingService = serviceManager.GetCloudComputingService();

            CloudComputing.WebServiceResultOfListOfArticleResource result = null;
            try
            {
                result = cloudComputingService.GetActiveResources(loginId);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CLOUDCOMPUTING_CLIENTEXCEPTION.AddPar("GetActiveResources", ex.Message));
            }

            if (!result.Success || result.Value == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CLOUDCOMPUTING_SERVICEEXCEPTION.AddPar("GetActiveResources", result.ResultCode, result.ResultMessage));
            }

            return result.Value.Select(resource => new CommercialContractCustomerUsedResourceDetail()
            {
                ContractCode = String.Empty,
                CommContractsID = 0,
                CommContractsVersionID = 0,
                ResourceCode = resource.ResourceCode,
                Description = resource.Description,
                Quantity = resource.Quantity,
                IsOneTime = false,
                IsDeprovisioned = false,
                IsActive = false,
                IsToActivate = false,
                IsDisabled = false,
                IsToDisable = false,
                IsExternal = false
            }).ToList();

        }
        public CommercialContractCommunicationDetails GetCommunicationDetails(int communicationId, int? ownerID = null)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetCommunication(communicationId).Select(communication => new CommercialContractCommunicationDetails
            {
                CommunicationId = communication.CommunicationID,
                CommContractsId = communication.CommContractsID,
                CustomerId = communication.CustomerID,
                LoginId= communication.LoginID,
                LanguageISOCode = communication.LanguageISOCode,
                ServiceTypeCode = communication.ServiceTypeCode,
                NotificationTypeCode = communication.NotificationTypeCode,
                Recipient = communication.Recipient,
                Subject = communication.Subject,
                Content = communication.Content,
                CommunicationDataOnUtc = communication.CommunicationDataOnUtc,
                UniqueContextCode = communication.UniqueContextCode,
                DeliveryFailed = communication.DeliveryFailed,
                DeliveryError = communication.DeliveryError,
                CommContractsVersionID = communication.CommContractsVersionID,
                MultiOrdersID = communication.MultiOrdersID,
                RecipientType = communication.RecipientType
            }).SingleOrDefault();           
        }

        public CustomerCommercialContractCommunicationDetailsInfo GetCustomerCommercialContractCommunication(int communicationId, int? ownerID = null)
        {
            var communication = dal.ArubaTechnorailContext.USP_Customer_CommercialContracts_GetCommunication(communicationId).SingleOrDefault();
            if (communication == null || ownerID.HasValue && communication.LoginID != ownerID)
            {
                return null;
            }

            return new CustomerCommercialContractCommunicationDetailsInfo
            {
                CommunicationId = communication.CommunicationID,
                Recipient = communication.Recipient,
                Subject = communication.Subject,
                Content = communication.Content,
                CommunicationDataOnUtc = communication.CommunicationDataOnUtc
            };
        }

        public CommercialContractCommunicationDetails GetLastCommunication(int? commContractsID, int? customerID, int? loginID, string recipient, string serviceTypeCode, string notificationTypeCode, bool? deliveryFailed, int? commContractsVersionID, string multiOrdersID, int? recipientType)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetLastCommunication(commContractsID, customerID, loginID, recipient, serviceTypeCode, notificationTypeCode, deliveryFailed, commContractsVersionID, multiOrdersID, recipientType).Select(communication => new CommercialContractCommunicationDetails
            {
                CommunicationId = communication.CommunicationID,
                CommContractsId = communication.CommContractsID,
                CustomerId = communication.CustomerID,
                LoginId = communication.LoginID,
                LanguageISOCode = communication.LanguageISOCode,
                ServiceTypeCode = communication.ServiceTypeCode,
                NotificationTypeCode = communication.NotificationTypeCode,
                Recipient = communication.Recipient,
                Subject = communication.Subject,
                Content = communication.Content,
                CommunicationDataOnUtc = communication.CommunicationDataOnUtc,
                UniqueContextCode = communication.UniqueContextCode,
                DeliveryFailed = communication.DeliveryFailed,
                DeliveryError = communication.DeliveryError,
                CommContractsVersionID = communication.CommContractsVersionID,
                MultiOrdersID = communication.MultiOrdersID,
                RecipientType = communication.RecipientType
            }).SingleOrDefault();
        }

        public CommercialContractCommunicationInfoResult GetCommercialContractCommunications(int commercialContractId, int ?commContractsVersionID, string multiOrdersID, bool? deliveryFailed, int? recipientType, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            CommercialContractCommunicationInfoResult result = new CommercialContractCommunicationInfoResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));

            var communications = dal.ArubaTechnorailContext.USP_CommercialContracts_GetCommunications(commercialContractId, commContractsVersionID, multiOrdersID, deliveryFailed, recipientType, sortBy, sortMode, currentPage, pageSize, totalRecord).ToList();
            result.Communications = communications.Select(communication => new CommercialContractCommunicationInfo
            {
                CommunicationId = communication.CommunicationID,
                CommunicationDataOnUtc = communication.CommunicationDataOnUtc,
                Content = communication.Content,
                DeliveryError = communication.DeliveryError,
                Recipient = communication.Recipient,
                Subject = communication.Subject,
                CommContractsVersionID = communication.CommContractsVersionID,
                MultiOrdersID = communication.MultiOrdersID,
                RecipientType = communication.RecipientType
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public CustomerCommercialContractCommunicationsInfoResult GetCustomerCommercialContractCommunications(int commercialContractId, int? recipientType, int? status, int? ownerID = null, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var result = new CustomerCommercialContractCommunicationsInfoResult();
            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));

            var communications = dal.ArubaTechnorailContext.USP_Customer_CommercialContracts_GetCommunications(commercialContractId, ownerID, recipientType, status, sortBy, sortMode, currentPage, pageSize, totalRecord).ToList();
            result.CommercialContractCommunications = communications.Select(communication => new CustomerCommercialContractCommunicationInfo
            {
                CommunicationId = communication.CommunicationID.Value,
                Recipient = communication.Recipient,
                Subject = communication.Subject,
                CommunicationDataOnUtc = communication.CommunicationDataOnUtc.Value,
                Status = communication.Status.Value
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public List<CommercialContractCommunicationUndeliveredData> GetCommercialContractCommunicationUndeliveredData(int? limit = null, DateTime? minDate = null, DateTime? maxDate = null)
        {
            var result = new List<CommercialContractCommunicationUndeliveredData>();

            var communicationUndeliveredItems = dal.ArubaTechnorailContext.USP_CommercialContracts_GetCommunicationsUndelivered(limit, minDate, maxDate);
            if (communicationUndeliveredItems != null)
            {
                result = communicationUndeliveredItems.Select(item => new CommercialContractCommunicationUndeliveredData
                {
                    CommunicationId = item.CommunicationID,
                    CommContractsId = item.CommContractsID,
                    CustomerId = item.CustomerID,
                    LoginId = item.LoginID,
                    LanguageISOCode = item.LanguageISOCode,
                    ServiceTypeCode = item.ServiceTypeCode,
                    NotificationTypeCode = item.NotificationTypeCode,
                    Recipient = item.Recipient,
                    Subject = item.Subject,
                    Content = item.Content,
                    CommunicationDataOnUtc = item.CommunicationDataOnUtc,
                    UniqueContextCode = item.UniqueContextCode,
                    DeliveryFailed = item.DeliveryFailed,
                    DeliveryError = item.DeliveryError,
                    CommContractsVersionID = item.CommContractsVersionID,
                    MultiOrdersID = item.MultiOrdersID
                }).ToList();
            }
            
            return result;
        }

        public List<CommercialContractMultiOrderItem> GetCommercialContractMultiOrderItems(int itemId)
        {
            var result = new List<CommercialContractMultiOrderItem>();
            var items = dal.ArubaTechnorailContext.USP_CommercialContracts_GetMultiOrderItemsFromItem(itemId).ToList();
            if (items != null)
            {
                result = items.Select(item => new CommercialContractMultiOrderItem
                {
                    MultiOrdersID = item.MultiOrdersID,
                    RequestSavingTypeId = item.RequestSavingTypeId,
                    ServicesItemsID = item.ServicesItemsID,
                    IDOrdine = item.IDOrdine,
                    IDItems = item.IDItems,
                    FlagEvaso = item.FlagEvaso
                }).ToList();
            }

            return result;
        }

        
        public List<CommercialContractCommunication> GetCommercialContractCommunicationsDelivered(int? communicationID, int? commContractsID, int? customerID, int? loginID, string languageISOCode, string serviceTypeCode, string notificationTypeCode, string recipient, string uniqueContextCode, bool? deliveryFailed, int? commContractsVersionID, string multiOrdersID, int? recipientType)
        {
            List<CommercialContractCommunication> result = new List<CommercialContractCommunication>();

            
            var communications = dal.ArubaTechnorailContext.USP_CommercialContracts_GetCommunicationsDelivered(communicationID, commContractsID, customerID, loginID, languageISOCode, serviceTypeCode, notificationTypeCode, recipient, uniqueContextCode, deliveryFailed, commContractsVersionID, multiOrdersID, recipientType).ToList();
            if (communications != null)
            {
               result = communications.Select(communication => new CommercialContractCommunication
                {
                    CommunicationId = communication.CommunicationID,
                    CommContractsId = communication.CommContractsID,
                    CustomerId= communication.CustomerID,
                    LoginId= communication.LoginID,
                    LanguageISOCode= communication.LanguageISOCode,
                    ServiceTypeCode= communication.ServiceTypeCode,
                    NotificationTypeCode= communication.NotificationTypeCode,
                    Recipient = communication.Recipient,
                    Subject = communication.Subject,
                    Content = communication.Content,
                    CommunicationDataOnUtc = communication.CommunicationDataOnUtc,
                    UniqueContextCode= communication.UniqueContextCode,
                    DeliveryFailed= communication.DeliveryFailed,
                    DeliveryError = communication.DeliveryError,                               
                    CommContractsVersionID = communication.CommContractsVersionID,
                    MultiOrdersID = communication.MultiOrdersID,
                    RecipientType = communication.RecipientType
                }).ToList();
            }
            return result;
        }
        public List<CommercialContractCommunicationMistakenData> GetCommercialContractCommunicationMistakenData(string operationType, int? limit = null, DateTime? minDate = null, DateTime? maxDate = null)
        {
            /*
             *  var communicationsToProcess = new List<ReadModel.CommercialContractCommunicationMistakenData>();

            communicationsToProcess = technoCommReadModelInterface.GetCommercialContractCommunicationMistakenData(operationType,maxCommunicationsToProcess, minDateToProcess, maxDateToProcess);
     
             */
            var result = new List<CommercialContractCommunicationMistakenData>();

            var communicationMistakenItems = dal.ArubaTechnorailContext.USP_CommercialContracts_GetCommunicationsMistaken(operationType, limit, minDate, maxDate);
            if (communicationMistakenItems != null)
            {
                result = communicationMistakenItems.Select(item => new CommercialContractCommunicationMistakenData
                {
                    CommunicationID = item.CommunicationID,
                    CommContractsID = item.CommContractsID,
                    CommContractsVersionID = item.CommContractsVersionID,
                    MultiOrdersID = item.MultiOrdersID,
                    Recipient = item.Recipient,
                    RecipientType = item.RecipientType,
                    CompanyID=item.CompanyID,
                    CustomerID = item.CustomerID,
                    LoginID = item.LoginID,
                    ContractCode=item.ContractCode,
                    CommunicationDataOnUtc = item.CommunicationDataOnUtc,
                    NotificationTypeCode = item.NotificationTypeCode,
                    ContractEffectiveDate = item.ContractEffectiveDate,
                    ContractExpirationDate = item.ContractExpirationDate,
                    ExpiryDate = item.ExpiryDate,
                    Stato = item.Stato,
                }).ToList();
            }

            return result;
        }

        public List<CommercialContractListContractsActiveResources> GetContracsCodeActiveResourcesByLogin(int loginId, string contractCode)
        {

            List<CommercialContractListContractsActiveResources> listContractsToSetFlexible = new List<CommercialContractListContractsActiveResources>();

            List<string> listaContratti = new List<string>();

            int? contractId = GetCommercialContractId(contractCode);

            LoginInfo login = dal.ArubaTechnorailContext.USP_Anagrafica_GetLoginByLoginId(loginId).
                 Select(u => new LoginInfo
                 {
                     IDLogin = u.IDLogin,
                     IDAnagrafica = u.IDAnagrafica,
                     Login = u.Login
                 }).SingleOrDefault();

            List<int> listIdArticles = GetCommercialContractDistinctCloudArticlesByLogin(login.Login, contractId).ArticlesID;

            var serviceManager = new ServiceManager();
            CloudComputing.CloudComputingSoapClient cloudComputingService = serviceManager.GetCloudComputingService();
            CloudComputing.WebServiceResultOfListOfCloudComputingResource resources = cloudComputingService.GetResourcesByArticleId(loginId, listIdArticles.ToArray());

            if (resources.Success && resources.Value != null)
            {
                List<string> returnedResourceCodesList = resources.Value.SelectMany(product => product.Resources.Select(resource => resource.ResourceCode)).ToList();

                if (returnedResourceCodesList.Count > 0)
                {
                    string resourceCodes = "";

                    foreach (string resourceCode in returnedResourceCodesList)
                    {
                        resourceCodes += resourceCode + ",";
                    }

                    resourceCodes.Substring(0, resourceCodes.Length - 1);

                    List<CommercialContractServicesItemsByResourcesResult> commercialContractServicesItemsByResourcesList = GetCommercialContractServicesItemsByResources(login.Login, resourceCodes);

                    //string msg = "";

                    foreach (CommercialContractServicesItemsByResourcesResult commercialContractServicesItemsResources in commercialContractServicesItemsByResourcesList)
                    {
                        //escludo il contratto che sto lavorando https://jira.aruba.it/browse/DEV-8882
                        if (contractCode != commercialContractServicesItemsResources.ContractCode)
                        {

                            if (!listaContratti.Exists(e => e.Equals(commercialContractServicesItemsResources.ContractCode)))
                            {

                                int? contractIdItemsResources = GetCommercialContractId(commercialContractServicesItemsResources.ContractCode);

                                if (contractIdItemsResources.HasValue)
                                {

                                    CommercialContract contract = GetCommercialContract((int)contractIdItemsResources);

                                    if (!contract.IsFlexible)
                                    {

                                        if (!contract.IsFullyEvaded || contract.IsDraft || contract.ContractServices.FindAll(x => x.ServiceType == Aruba.Business.ReadModel.CommercialContractServiceType.Colocation ||  x.ServiceType == Aruba.Business.ReadModel.CommercialContractServiceType.DedicatedServer).Count > 0)
                                        {
                                            //non è possibile passarlo flexible 
                                            listContractsToSetFlexible.Add(new CommercialContractListContractsActiveResources()
                                            {
                                                ContractCode = commercialContractServicesItemsResources.ContractCode,
                                                IsFlexibleValid = false
                                            });                                            
                                            listaContratti.Add(commercialContractServicesItemsResources.ContractCode);
                                        }
                                        else
                                        {
                                            //è possibile passarlo flexible                                           
                                            listContractsToSetFlexible.Add(new CommercialContractListContractsActiveResources()
                                            {
                                                ContractCode = commercialContractServicesItemsResources.ContractCode,
                                                IsFlexibleValid = true
                                            });
                                            listaContratti.Add(commercialContractServicesItemsResources.ContractCode);
                                        }                                        
                                    }
                                }
                            }                           
                        }
                    }                    
                }
            }

            //9836

            List<int> commercialContractEvasionStatus = GetCommercialContractEvasionStatuses().Where(x => x.IsToEvade == true).Select(x =>  x.ContractEvasionStatusId ).ToList();

            string stringEvasionStatus = string.Join(",", commercialContractEvasionStatus);
            //foreach (CommercialContractEvasionStatus commercialContractEvasionState in commercialContractEvasionStatus)
            //{
            //}
            //"11,12,13,21"
            //contractContentTypeIds:"2,5"
            CommercialContractInfoResult commercialContractInfoResult = GetCommercialContracts(login: login.Login, contractStatusId: (int)Aruba.Business.ReadModel.Enums.CommercialContractStatus.Enabled, contractEvasionStatusIds: stringEvasionStatus, isInvoicingDepartmentOK:true, isExpired:false, isFlexible:false);

            List<CommercialContractInfo> commercialContractsInfo = commercialContractInfoResult.CommercialContracts.Where(x => x.ContractContentTypeID != (int)Aruba.Business.ReadModel.CommercialContractServiceType.DedicatedServer && x.ContractContentTypeID != (int)Aruba.Business.ReadModel.CommercialContractServiceType.Colocation && x.ContractContentTypeID != (int)Aruba.Business.ReadModel.CommercialContractServiceType.Sconto).ToList();

            foreach (CommercialContractInfo commercialContractInfo in commercialContractsInfo)
            {
                if (!listaContratti.Exists(e => e.Equals(commercialContractInfo.ContractCode)))
                {
                    if (commercialContractInfo.ContractContentTypeID != (int)Aruba.Business.ReadModel.CommercialContractServiceType.Cloud && commercialContractInfo.ContractContentTypeID != (int)Aruba.Business.ReadModel.CommercialContractServiceType.ManagedServices)
                    {
                        CommercialContract contract = GetCommercialContract(commercialContractInfo.CommContractsID);
                        if ( contract.ContractServices.FindAll(x => x.ServiceType == Aruba.Business.ReadModel.CommercialContractServiceType.Cloud || x.ServiceType == Aruba.Business.ReadModel.CommercialContractServiceType.ManagedServices).Count > 0)
                        {
                            //non è possibile passarlo flexible 
                            listContractsToSetFlexible.Add(new CommercialContractListContractsActiveResources()
                            {
                                ContractCode = commercialContractInfo.ContractCode,
                                IsFlexibleValid = false
                            });
                            listaContratti.Add(commercialContractInfo.ContractCode);
                        }
                    }
                    else
                    {
                        listContractsToSetFlexible.Add(new CommercialContractListContractsActiveResources()
                        {
                            ContractCode = commercialContractInfo.ContractCode,
                            IsFlexibleValid = false
                        });
                        listaContratti.Add(commercialContractInfo.ContractCode);
                    }
                }
            }

            //commercialContracts.CommercialContracts[0].ContractContentTypeID


            return listContractsToSetFlexible;
        }

        public void IsCommercialContractCloudFlexibleValid(int loginId, List<DTO.CommercialContractService> contractServices, Interfaces.Common.UserContext userContext)
        {

            TECHNO_CUST_ReadModelInterface readModelInterfaceCust = new TECHNO_CUST_ReadModelInterface(userContext);

            LoginInfo login = readModelInterfaceCust.GetLoginByLoginId(loginId);
            List<DTO.CommercialContractService> listaServicesCloud = new List<DTO.CommercialContractService>();
            
            //STO CREANDO UN CONTRATTO CLOUD O MISTO
            listaServicesCloud = contractServices.FindAll(x => x.ServiceType == DTO.CommercialContractServiceType.Cloud || x.ServiceType == DTO.CommercialContractServiceType.ManagedServices);
            
            if (listaServicesCloud.Count >0 )
            {                
                List<CommercialContractCloudInfo> commercialContractCloudInfoListFlexible = GetCommercialContractsCloud(login.Login, null, true).CommercialContracts.FindAll(x => x.IsDraft == false);
                if (commercialContractCloudInfoListFlexible.Count > 0)
                {
                    string contractDetails = "";
                    foreach (var contractInfo in commercialContractCloudInfoListFlexible)
                    {
                        if (string.IsNullOrWhiteSpace(contractDetails))
                        {
                            contractDetails += contractInfo.ContractCode.ToString();
                        }
                        else
                        {
                            contractDetails += ", " + contractInfo.ContractCode.ToString();
                        }
                    }

                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_FLEXIBLE_BLOCKING_01.AddPar(contractDetails));
                }
            }          
        }

        public List<CommercialContractPrivateCloud> GetCommercialContractsPrivateCloud()
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractsPrivateCloud()
                .Select(contract => new CommercialContractPrivateCloud
                {
                    LoginID = contract.LoginID,
                    CommContractsID = contract.CommContractsID,
                    ContractCode = contract.ContractCode,
                    CommContractsVersionID = contract.CommContractsVersionID,
                    ContractExpirationDate = contract.ContractExpirationDate,
                    QtaPrivateCloud = contract.QtaPrivateCloud

                }).ToList();
        }

        public List<CommercialContractOrderResourcesDetail> GetCommercialContractsOrderResourcesDetail(int? commContractsID, int? commContractsVersionID, int? orderID)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_GetContractOrderResourcesDetail(commContractsID, commContractsVersionID, orderID)
                .Select(risorsa => new CommercialContractOrderResourcesDetail
                {

                    CommContractsID = risorsa.CommContractsID,
                    CommContractsVersionID = risorsa.CommContractsVersionID,
                    CommContractsServicesID = risorsa.CommContractsServicesID,
                    CommContractsServicesTypesID = risorsa.CommContractsServicesTypesID,
                    ServiceArticleID = risorsa.ServiceArticleID,
                    CommContractsServicesItemsID = risorsa.CommContractsServicesItemsID,
                    ResourceCode = risorsa.ResourceCode,
                    MultiOrdersID = risorsa.MultiOrdersID,
                    OrderID = risorsa.OrderID,
                    IDRisorsaEsterna = risorsa.IDRisorsaEsterna,
                    CodiceRisorsa = risorsa.CodiceRisorsa,
                    IDArticolo = risorsa.IDArticolo,
                    DataInizioValidita = risorsa.DataInizioValidita,
                    DataFineValidita = risorsa.DataFineValidita,
                    DataInserimento = risorsa.DataInserimento,
                    Quantita = risorsa.Quantita,
                    Tag = risorsa.Tag,
                    LoginID = risorsa.LoginID,
                    ServiceIdPosizioneSAP =risorsa.ServiceIdPosizioneSAP,
                    ServiceItemIdPosizioneSAP =risorsa.ServiceItemIdPosizioneSAP,
                    ServiceItemActivationDate=risorsa.ServiceItemActivationDate,
                    ServiceItemExpirationDate=risorsa.ServiceItemExpirationDate
                }).ToList();
        }

        public InfoOfOrder GetInfoOfOrder(int idOrdine, int idArticolo)
        {
            return dal.ArubaTechnorailContext.GetInfoOfOrder(idOrdine, idArticolo)
                  .Select(info => new InfoOfOrder
                  {
                      IDOrdine = info.IDOrdine,
                      DataEvasione = info.DataEvasione,
                      DataInizioCompetenza = info.DataInizioCompetenza,
                      DataFineCompetenza = info.DataFineCompetenza,
                      PercentualeIVA = info.PercentualeIVA
                  }).First();
        }

        public CodiciMigrazioneConnettivita GetCodiciMigrazioneConnettivita(int idOrdine)
        {
            return dal.ArubaTechnorailContext.USP_GetCodiciMigrazioneConnettivitaByIdOrdine(idOrdine)
                  .Select(codiceMigrazione => new CodiciMigrazioneConnettivita
                  {
                      IdOrdine = codiceMigrazione.IdOrdine,
                      CodiceMigrazione = codiceMigrazione.CodiceMigrazione,
                      DataInserimento = codiceMigrazione.DataInserimento,
                      CodiceMigrazioneFonia = codiceMigrazione.CodiceMigrazioneFonia,
                      MeseRifTraffico = codiceMigrazione.MeseRifTraffico,
                      NumeroChiamate = codiceMigrazione.NumeroChiamate,
                      DurataTotale = codiceMigrazione.DurataTotale,
                      DurataMedia = codiceMigrazione.DurataMedia,
                      Elaborata = !codiceMigrazione.Elaborata.HasValue ? false : codiceMigrazione.Elaborata.Value,
                      DataUltimaElaborazione = codiceMigrazione.DataUltimaElaborazione,
                      NumeroTentativiElaborazioni = codiceMigrazione.NumeroTentativiElaborazioni
                  }).FirstOrDefault();
        }

        public List<int?> GetItemsFoniaDaLavorare()
        {
            return dal.ArubaTechnorailContext.USP_GetItemsFoniaDaLavorare().ToList<int?>();
        }

        public List<AdslActiveDetails> GetAdslActive()
        {
            return dal.ArubaTechnorailContext.USP_GetAdslActive()
                    .Select(adsl => new AdslActiveDetails
                    {
                        DescrizioneArt = adsl.DescrizioneArt,
                        IDAdsl = adsl.IDAdsl,
                        Login = adsl.Login,
                        DistrettoLinea = adsl.DistrettoLinea,
                        NumeroLinea = adsl.NumeroLinea,
                        FlagSenzaFonia = adsl.FlagSenzaFonia,
                        DataScadenza = adsl.DataScadenza,
                        Email = adsl.Email,
                        IDOrdine = adsl.IDOrdine,
                        IDAnagrafica = (int?)adsl.IDAnagrafica,
                        CostoServizio = adsl.CostoServizio,
                        CostoAttivazione = adsl.CostoAttivazione,
                        DurataOrdine = adsl.DurataOrdine
                    }).ToList();
        }
    

        #region SysIntConnector
        public List<CommContractSAPRichiesteData> GetCommercialContractSAPRichieste(int? idRichiesta=null, int? idOperazione=null, int? idContratto = null, int? idVersione=null, string codiceContratto = null, int? codiceOperazione=null, string operazione=null, int? idLogin=null, int? idAnagrafica = null, string idStatiRichiesta = null, string sortBy = null, string sortMode = null, int? limit=null)
        {
            var result = new List<CommContractSAPRichiesteData>();
            var richieste = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetRichieste(idRichiesta, idOperazione, idContratto, idVersione,codiceContratto, codiceOperazione, operazione, idLogin, idAnagrafica, idStatiRichiesta, sortBy, sortMode, limit);
            if (richieste != null)
            {
                result = richieste.Select(item => new CommContractSAPRichiesteData
                {
                    xCorrelationId=item.xCorrelationID,
                    IDRichiesta = item.IDRichiesta,
                    IDOperazione = item.IDOperazione,
                    IDContratto = item.IDContratto,
                    IDVersione=item.IDVersione,
                    CodiceContratto = item.CodiceContratto,
                    IDLogin = item.IDLogin,
                    IDAnagrafica =item.IDAnagrafica,
                    ParametriRichiesta = item.ParametriRichiesta,
                    IDStatoRichiesta = item.IDStatoRichiesta,
                    ErroreRichiesta = item.ErroreRichiesta,
                    DataRichiesta = item.DataRichiesta,
                    DataInizioElaborazione = item.DataInizioElaborazione,
                    DataAggiornamentoElaborazione = item.DataAggiornamentoElaborazione,
                    CodiceOperazione = item.CodiceOperazione,
                    Operazione = item.Operazione,
                    MaxTentativi = item.MaxTentativi,
                    StatoRichiesta = item.StatoRichiesta,
                    IDSequenza= item.IDSequenza,
                    NomeSequenza =item.NomeSequenza,
                    DataInizio = item.DataInizio,
                    DataAggiornamento = item.DataAggiornamento,
                    Eseguita = item.Eseguita,
                    MessaggioElaborazione = item.MessaggioElaborazione,
                    NumeroTentativiEseguiti = item.NumeroTentativiEseguiti,
                    NumeroTentativiRestanti = item.NumeroTentativiRestanti.HasValue ? item.NumeroTentativiRestanti.Value : 0,
                    EsitoInviato = item.EsitoInviato,
                    ErroreInvioEsito = item.ErroreInvioEsito,
                    DataInvioEsito = item.DataInvioEsito,
                    NumeroTentativiInvioEsito = item.NumeroTentativiInvioEsito
                }).ToList();
            }
            return result;
        }

        public CommContractSAPRichiestaDataDetail GetCommercialContractSAPRichiestaDetail(int idRichiesta)
        {
            var result = new CommContractSAPRichiestaDataDetail();
            CommContractSAPRichiesteData richiesta = GetCommercialContractSAPRichieste(idRichiesta:idRichiesta).FirstOrDefault();
            if (richiesta != null)
            {
                result = new CommContractSAPRichiestaDataDetail
                {
                    xCorrelationId=richiesta.xCorrelationId,
                    IDRichiesta = richiesta.IDRichiesta,
                    IDOperazione = richiesta.IDOperazione,
                    IDContratto = richiesta.IDContratto,
                    IDVersione=richiesta.IDVersione,
                    CodiceContratto = richiesta.CodiceContratto,
                    IDLogin = richiesta.IDLogin,
                    IDAnagrafica = richiesta.IDAnagrafica,
                    ParametriRichiesta = richiesta.ParametriRichiesta,
                    IDStatoRichiesta = richiesta.IDStatoRichiesta,
                    ErroreRichiesta = richiesta.ErroreRichiesta,
                    DataRichiesta = richiesta.DataRichiesta,
                    DataInizioElaborazione = richiesta.DataInizioElaborazione,
                    DataAggiornamentoElaborazione = richiesta.DataAggiornamentoElaborazione,
                    CodiceOperazione = richiesta.CodiceOperazione,
                    Operazione = richiesta.Operazione,
                    MaxTentativi = richiesta.MaxTentativi,
                    StatoRichiesta = richiesta.StatoRichiesta,
                    IDSequenza = richiesta.IDSequenza,
                    NomeSequenza = richiesta.NomeSequenza,
                    DataInizio = richiesta.DataInizio,
                    DataAggiornamento = richiesta.DataAggiornamento,
                    Eseguita = richiesta.Eseguita,
                    MessaggioElaborazione = richiesta.MessaggioElaborazione,
                    NumeroTentativiEseguiti = richiesta.NumeroTentativiEseguiti,
                    NumeroTentativiRestanti = richiesta.NumeroTentativiRestanti.HasValue ? richiesta.NumeroTentativiRestanti.Value : 0,
                    CommercialContractSAPSequenzaEsecuzione = GetCommercialContractSAPSequenzaEsecuzioneOperazioni(idRichiesta: idRichiesta)
                };
            }
            return result;
        }
        public List<CommercialContractSAPOperazioni> GetCommercialContractSAPOperazioni(int? idOperazione = null, int? codiceOperazione = null, string operazione = null)
        {
            var result = new List<CommercialContractSAPOperazioni>();
            var operazioni = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetOperazioni(idOperazione, codiceOperazione, operazione);
            if (operazioni != null)
            {
                result = operazioni.Select(o => new CommercialContractSAPOperazioni
                {
                    IDOperazione = o.IDOperazione,
                    CodiceOperazione = o.CodiceOperazione,
                    Operazione = o.Operazione,
                    DescrizioneEstesa = o.DescrizioneEstesa,
                    MaxTentativi = o.MaxTentativi.GetValueOrDefault(0)
                }).ToList();
            }
            return result;
        }
        public List<CommercialContractSAPStatiRichieste> GetCommercialContractSAPStatiRichieste(int? idStatoRichiesta=null, bool? isOpen = null, bool? isClosed = null, bool? isFailed = null)
        {
            var result = new List<CommercialContractSAPStatiRichieste>();
            var statiRichieste = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetStatiRichieste(idStatoRichiesta, isOpen, isClosed, isFailed);
            if (statiRichieste != null)
            {
                result = statiRichieste.Select(s => new CommercialContractSAPStatiRichieste
                {
                    IDStatoRichiesta=s.IDStatoRichiesta,
                    StatoRichiesta= s.StatoRichiesta, 
                    IsOpen=s.IsOpen,
                    IsClosed=s.IsClosed,
                    IsFailed= s.IsFailed
                }).ToList();
            }
            return result;

        }
        public CommercialContractSAPSequenzaEsecuzione GetCommercialContractSAPSequenzaEsecuzione(int? idRichiesta=null, int? idSequenza=null)
        {
            var result = new CommercialContractSAPSequenzaEsecuzione();
            var sequenza = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetSequenzaEsecuzione(idRichiesta, idSequenza).FirstOrDefault();

            if (sequenza != null)
            {
                result = new CommercialContractSAPSequenzaEsecuzione
                {
                    IDEsecuzione = sequenza.IDEsecuzione,
                    IDRichiesta=sequenza.IDRichiesta,
                    IDSequenza = sequenza.IDSequenza,
                    NomeSequenza=sequenza.NomeSequenza,
                    ParametriRisposta = sequenza.ParametriRisposta,
                    DataInizio = sequenza.DataInizio,
                    DataAggiornamento = sequenza.DataAggiornamento,
                    Eseguita = sequenza.Eseguita,
                    MessaggioElaborazione = sequenza.MessaggioElaborazione,
                    NumeroTentativi = sequenza.NumeroTentativi
                };
            }

            return result;
        }
        public List<CommercialContractSAPSequenzaEsecuzione> GetCommercialContractSAPSequenzaEsecuzioneOperazioni(int? idRichiesta = null, int? idSequenza = null)
        {
            var result = new List<CommercialContractSAPSequenzaEsecuzione>();
            var sequenza = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetSequenzaEsecuzione(idRichiesta, idSequenza).ToList();

            if (sequenza != null)
            {
                result = sequenza.Select(s => new CommercialContractSAPSequenzaEsecuzione
                {
                    IDEsecuzione = s.IDEsecuzione,
                    IDRichiesta = s.IDRichiesta,
                    IDSequenza = s.IDSequenza,
                    NomeSequenza = s.NomeSequenza,
                    ParametriRisposta = s.ParametriRisposta,
                    DataInizio = s.DataInizio,
                    DataAggiornamento = s.DataAggiornamento,
                    Eseguita = s.Eseguita,
                    MessaggioElaborazione = s.MessaggioElaborazione,
                    NumeroTentativi = s.NumeroTentativi
                }).ToList();
            }

            return result;
        }
        public CommercialContractSAPRequestsInfoResult GetCommContractSAPRichiestePaginate(string ragioneSociale = null, string login = null, int? iDOperazione = null, string codiceContratto = null,
            string iDStatiRichiesta = null, string sortBy = null, string sortMode = null, int ? currentPage = null, int? pageSize = null)
        {
            CommercialContractSAPRequestsInfoResult result = new CommercialContractSAPRequestsInfoResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var contractsSAP = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetRichiestePaginate(ragioneSociale, login, iDOperazione, codiceContratto, iDStatiRichiesta, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.CommercialContractsRequestSAP = contractsSAP.Select(contractSAP => new CommercialContractSAPRequestInfo
            {
                xCorrelationId = contractSAP.xCorrelationId,
                IDRichiesta = contractSAP.IDRichiesta,
                IDOperazione = contractSAP.IDOperazione,
                IDContratto = contractSAP.IDContratto,
                IDVersione= contractSAP.IDVersione,
                CodiceContratto = contractSAP.CodiceContratto,
                SAPCode = contractSAP.SAPCode,
                IDLogin = contractSAP.IDLogin,
                IDAnagrafica = contractSAP.IDAnagrafica,
                RagioneSociale = contractSAP.RagioneSociale,
                IDStatoRichiesta = contractSAP.IDStatoRichiesta,
                ErroreRichiesta = contractSAP.ErroreRichiesta,
                DataRichiesta = contractSAP.DataRichiesta,
                DataInizioElaborazione = contractSAP.DataInizioElaborazione,
                DataAggiornamentoElaborazione = contractSAP.DataAggiornamentoElaborazione,
                CodiceOperazione = contractSAP.CodiceOperazione,
                Operazione = contractSAP.Operazione,
                MaxTentativi = contractSAP.MaxTentativi,
                StatoRichiesta = contractSAP.StatoRichiesta,
                IDSequenza = contractSAP.IDSequenza,
                NomeSequenza = contractSAP.NomeSequenza,
                DataInizio = contractSAP.DataInizio,
                DataAggiornamento = contractSAP.DataAggiornamento,
                Eseguita = contractSAP.Eseguita,
                MessaggioElaborazione = contractSAP.MessaggioElaborazione,
                NumeroTentativiEseguiti = contractSAP.NumeroTentativiEseguiti,
                NumeroTentativiRestanti = contractSAP.NumeroTentativiRestanti,
                EsitoInviato = contractSAP.EsitoInviato,
                ErroreInvioEsito = contractSAP.ErroreInvioEsito,
                DataInvioEsito = contractSAP.DataInvioEsito,
                NumeroTentativiInvioEsito = contractSAP.NumeroTentativiInvioEsito,
                Login = contractSAP.Login                
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public CommercialContractSAPExportContractsInfoResult GetCommContractSAPExportContractsPaginato(string partitaIva = null, string ragioneSociale = null, string login = null, string contractCode = null, string contractCodeList = null, int? orderId = null, string multiOrderId = null, int? salesOperatorAddressId = null, bool? isCloudServices = null, string iDStatiPreparazione = null, string iDStatiExport = null, DateTime? exportDateFrom = null, DateTime? exportDateTo = null, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            CommercialContractSAPExportContractsInfoResult result = new CommercialContractSAPExportContractsInfoResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var contractsSAP = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetExportContractsPaginato(partitaIva, ragioneSociale, login, contractCode, contractCodeList, orderId, multiOrderId, salesOperatorAddressId, isCloudServices.GetValueOrDefault(false),iDStatiPreparazione, iDStatiExport, exportDateFrom, exportDateTo, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.CommercialContractsSAPExportContract = contractsSAP.Select(contractSAP => new CommercialContractSAPExportContractsInfo
            {
                CommContractsID =contractSAP.CommContractsID,
                IDVersione=contractSAP.IDVersione,
                IDCloudComputing= contractSAP.IDCloudComputing,
                CustomerID = contractSAP.CustomerID,
                LoginID = contractSAP.LoginID,
                ContractCode = contractSAP.ContractCode,
                NegotiationInProgress = contractSAP.NegotiationInProgress,
                ContractDate = contractSAP.ContractDate,
                ContractEffectiveDate = contractSAP.ContractEffectiveDate,
                ContractDurationMonth = contractSAP.ContractDurationMonth,
                ContractExpirationDate = contractSAP.ContractExpirationDate,
                IsExpired = contractSAP.IsExpired,
                ContractEvasionStatusID = contractSAP.ContractEvasionStatusID,
                HasPartialEvadedVersions = contractSAP.HasPartialEvadedVersions,
                EvasionFlowStatus = contractSAP.EvasionFlowStatus,
                IsToEvade = contractSAP.IsToEvade,
                CompanyName = contractSAP.CompanyName,
                PartitaIva = contractSAP.PartitaIva,
                Email = contractSAP.Email,
                Address = contractSAP.Address,
                Comune = contractSAP.Comune,
                IsDraft = contractSAP.IsDraft,
                IsAutoRenew = contractSAP.IsAutoRenew,
                IsInvoicingDepartmentOK = contractSAP.IsInvoicingDepartmentOK,
                IsCloudServices=contractSAP.IsCloudServices.GetValueOrDefault(false),
                IsFlexible=contractSAP.IsFlexible.GetValueOrDefault(false),
                IDExport = contractSAP.IDExport,
                DataAccodamento = contractSAP.DataAccodamento,
                IDStatoPreparazione = contractSAP.IDStatoPreparazione,
                ErrorePreparazione = contractSAP.ErrorePreparazione,
                DataRichiestaPreparazione = contractSAP.DataRichiestaPreparazione,
                DataPreparazione = contractSAP.DataPreparazione,
                IDStatoExport = contractSAP.IDStatoExport,
                ErroreExport = contractSAP.ErroreExport,
                DataRichiestaExport = contractSAP.DataRichiestaExport,
                DataExport = contractSAP.DataExport,
                prep_IDDetail = contractSAP.prep_IDDetail,
                prep_DataInizio = contractSAP.prep_DataInizio,
                prep_DataPreparazione = contractSAP.prep_DataPreparazione,
                exp_IDDetail = contractSAP.exp_IDDetail,
                exp_DataInizio = contractSAP.exp_DataInizio,
                exp_DataExport = contractSAP.exp_DataExport,
                StatoPreparazione = contractSAP.StatoPreparazione,
                StatoExport = contractSAP.StatoExport,
                NumeroTentativiPreparazione = contractSAP.NumeroTentativiPreparazione,
                NumeroTentativiExport = contractSAP.NumeroTentativiExport,
                NoteExport = contractSAP.NoteExport,
                Login = contractSAP.Login
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }
        public List<CommContractsSAPExportContractsData> GetCommContractSAPExportContracts(int? idExport = null,  int? idContratto = null, string codiceContratto = null,string contractsIDList = null, bool? isCloudServices = null, string idStatiPreparazione = null,string idStatiExport = null,string sortBy = null, string sortMode = null, int? limit = null)
        {
            var result = new List<CommContractsSAPExportContractsData>();
            var contratti = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetExportContracts(idExport, idContratto, codiceContratto, contractsIDList, isCloudServices.GetValueOrDefault(false), idStatiPreparazione, idStatiExport,sortBy, sortMode, limit);
            if (contratti  != null)
            {
                result = contratti.Select(item => new CommContractsSAPExportContractsData
                {
                    IDExport = item.IDExport,
                    IDContratto = item.IDContratto,
                    IDVersione = item.IDVersione,
                    IDCloudComputing= item.IDCloudComputing,
                    CodiceContratto = item.CodiceContratto,
                    IsCloudServices=item.IsCloudServices.GetValueOrDefault(false),
                    IsFlexible=item.IsFlexible.GetValueOrDefault(false),
                    DataAccodamento = item.DataAccodamento,
                    IDStatoPreparazione = item.IDStatoPreparazione,
                    ErrorePreparazione = item.ErrorePreparazione,
                    DataRichiestaPreparazione = item.DataRichiestaPreparazione,
                    DataPreparazione = item.DataPreparazione,
                    IDStatoExport = item.IDStatoExport,
                    ErroreExport = item.ErroreExport,
                    DataRichiestaExport = item.DataRichiestaExport,
                    DataExport = item.DataExport,
                    prep_IDDetail = item.prep_IDDetail,
                    prep_DataInizio = item.prep_DataInizio,
                    prep_DataPreparazione = item.prep_DataPreparazione,
                    exp_IDDetail = item.exp_IDDetail,
                    exp_DataInizio = item.exp_DataInizio,
                    exp_DataExport = item.exp_DataExport,
                    StatoPreparazione = item.StatoPreparazione,
                    StatoExport = item.StatoExport,
                    NumeroTentativiPreparazione = item.NumeroTentativiPreparazione,
                    NumeroTentativiExport = item.NumeroTentativiExport,
                    NoteExport = item.NoteExport
                }).ToList();
            }
            return result;
        }
        public List<CommContractsSAPContractsCloudComputingData> GetCommContractsSAPContractsCloudComputing(string login=null, string cloudLogin=null, string contractCode=null, int? idCloudComputing=null, int? idLogin=null,int? commContractsID=null, int? flexibleContractID=null)
        {
            var result = new List<CommContractsSAPContractsCloudComputingData>();
            var contratti = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetContractsCloudComputing(login,cloudLogin,contractCode,idCloudComputing,idLogin,commContractsID,flexibleContractID);
            if (contratti != null)
            {
                result = contratti.Select(item => new CommContractsSAPContractsCloudComputingData
                {
                    CustomerID = item.CustomerID,
                    Login = item.Login,
                    CloudLogin = item.CloudLogin,
                    CodiceContratto = item.CodiceContratto,
                    Cloud_CodiceContratto = item.Cloud_CodiceContratto,
                    Contr_CodiceContratto = item.Contr_CodiceContratto,
                    IDCloudComputing = item.IDCloudComputing,
                    FlexibleContractID = item.FlexibleContractID,
                    CommContractsID = item.CommContractsID,
                    idVersione = item.idVersione,
                    DataContratto = item.DataContratto,
                    DataDecorrenza = item.DataDecorrenza,
                    DataScadenza = item.DataScadenza,
                    MesiDurataContratto = item.MesiDurataContratto,
                    AutoRinnovabile = item.AutoRinnovabile,
                    MesiDurataRinnovo = item.MesiDurataRinnovo,
                    idTerminiPagamento = item.idTerminiPagamento,
                    idTerminiPagamentoOneTime = item.idTerminiPagamentoOneTime,
                    TipoPagamenti = item.TipoPagamenti,
                    idTipoFatturazione = item.idTipoFatturazione,
                    Cloud_idTipoFatturazione = item.Cloud_idTipoFatturazione,
                    Contr_idTipoFatturazione = item.Contr_idTipoFatturazione,
                    MonthlyCommitment = item.MonthlyCommitment,
                    Cli_email = item.Cli_email,
                    Cli_Telefono = item.Cli_Telefono,
                    CodiceOfferta = item.CodiceOfferta,
                    PurchaseOrder=item.PurchaseOrder,
                    CodiceCIG =item.CodiceCIG,
                    CodiceOffertaCorrente =item.CodiceOffertaCorrente,
                    InizioValidita=item.InizioValidita,
                    PrezzoNettoUnitarioUnaTantum=item.PrezzoNettoUnitarioUnaTantum,
                    Contr_BillingNote=item.Contr_BillingNote,
                    Cloud_Note_Utente=item.Cloud_Note_Utente,
                    Cloud_Note_Timestamp =item.Cloud_Note_Timestamp,
                    Cloud_Note_NotaInterna =item.Cloud_Note_NotaInterna,
                    BloccoFatturazione=item.BloccoFatturazione,
                    Contr_BloccoFatturazione =item.Contr_BloccoFatturazione,
                    IDStato =item.IDStato,
                    IsDisabled =item.IsDisabled,
                    IsMigrated =item.IsMigrated,
                    MigrationNote =item.MigrationNote,
                    ContractExpirationDate =item.ContractExpirationDate,
                    Contr_NegotiationInProgress=item.Contr_NegotiationInProgress,
                    Contr_IsProcessing=item.Contr_IsProcessing,
                    NextRenewServiceDate = item.NextRenewServiceDate,
                    IsDraft =item.IsDraft,
                    HasPendingDraft=item.HasPendingDraft
                }).ToList();
            }

            return result;

        }
        public List<CommercialContractSAPExportContractsDetail>GetCommContractsSAPExportContractsDetail(int? idExport=null, int? idDetail=null, bool? isToPrepare=null, bool? isToExport=null)
        {
            var result = new List<CommercialContractSAPExportContractsDetail>();
            
            var dettagliExport = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetExportContractsDetail(idExport, idDetail, isToPrepare, isToExport);
            if (dettagliExport != null)
            {
                result = dettagliExport.Select(detail => new CommercialContractSAPExportContractsDetail
                {
                    IDDetail =detail.IDDetail,
                    IDExport =detail.IDExport,
                    DataInizio =detail.DataInizio,
                    IsToPrepare =detail.IsToPrepare,
                    IsToExport =detail.IsToExport,
                    IDStatoOperazione =detail.IDStatoOperazione,
                    StatoOperazione = detail.StatoOperazione,
                    DataOperazione = detail.DataOperazione,
                    ErroreOperazione = detail.ErroreOperazione
                }).ToList();
            }
            return result;
        }
        public List<CommercialContractSAPServiceItemToEvade> GetCommContractsSAPServiceItemToEvade(int? idContratto=null, int? idVersione=null, int? serviceID=null)
        {
            var result = new List<CommercialContractSAPServiceItemToEvade>();
            var contractsServiceToEvade = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetServiceItemToEvade(idContratto, idVersione, serviceID);
            if(contractsServiceToEvade != null)
            {
                result = contractsServiceToEvade.Select(service => new CommercialContractSAPServiceItemToEvade
                {
                    IDContratto = service.IDContratto,
                    IDVersione = service.IDVersione,
                    CommContractsServicesID = service.CommContractsServicesID,
                    CommContractsServicesItemsID = service.CommContractsServicesItemsID,
                    OriginalServiceItemID = service.OriginalServiceItemID,
                    IdPosizioneSAP = service.IdPosizioneSAP,
                    IdPosizioneSAPRif = service.IdPosizioneSAPRif,
                    EvasionDate = service.EvasionDate,
                    IsEvaded = service.ISEvaded.GetValueOrDefault(false)
                }).ToList();
            }
           return result;
        }
        public List<CommercialContractSAPInvioEsitoLog> GetCommercialContractSAPInvioEsitoLog(int? idRichiesta = null)
        {
            
            var result = new List<CommercialContractSAPInvioEsitoLog>();
            var esitoLog = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetInvioEsitoLog(idRichiesta).ToList();

            if (esitoLog != null)
            {
                
                result = esitoLog.Select(l => new CommercialContractSAPInvioEsitoLog
                {
                    IDLog = l.IDLog,
                    IDRichiesta = l.IDRichiesta,
                    ErroreInvioEsito = l.ErroreInvioEsito,
                    DataInvioEsito = l.DataInvioEsito,
                    ParametriEsito = l.ParametriEsito
                }).ToList();
            }

            return result;
        }
        public List<CommContractSAPRichiesteData> GetCommContractsSAPRichiesteEsitoNonInviato(int? limit = null)
        {
            var result = new List<CommContractSAPRichiesteData>();

            var richieste = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetRichiesteEsitoNonInviato(limit);
            
            if (richieste != null)
            {
                result = richieste.Select(item => new CommContractSAPRichiesteData
                {
                    IDRichiesta = item.IDRichiesta,
                    xCorrelationId=item.xCorrelationId,
                    IDOperazione = item.IDOperazione,
                    IDContratto = item.IDContratto,
                    IDVersione = item.IDVersione,
                    CodiceContratto = item.CodiceContratto,
                    IDLogin = item.IDLogin,
                    IDAnagrafica = item.IDAnagrafica,
                    ParametriRichiesta = item.ParametriRichiesta,
                    IDStatoRichiesta = item.IDStatoRichiesta,
                    ErroreRichiesta = item.ErroreRichiesta,
                    DataRichiesta = item.DataRichiesta,
                    DataInizioElaborazione = item.DataInizioElaborazione,
                    DataAggiornamentoElaborazione = item.DataAggiornamentoElaborazione,
                    CodiceOperazione = item.CodiceOperazione,
                    Operazione = item.Operazione,
                    MaxTentativi = item.MaxTentativi,
                    StatoRichiesta = item.StatoRichiesta,
                    IDSequenza = item.IDSequenza,
                    NomeSequenza = item.NomeSequenza,
                    DataInizio = item.DataInizio,
                    DataAggiornamento = item.DataAggiornamento,
                    Eseguita = item.Eseguita,
                    MessaggioElaborazione = item.MessaggioElaborazione,
                    NumeroTentativiEseguiti = item.NumeroTentativiEseguiti,
                    NumeroTentativiRestanti = item.NumeroTentativiRestanti.HasValue ? item.NumeroTentativiRestanti.Value : 0,
                    EsitoInviato = item.EsitoInviato,
                    ErroreInvioEsito = item.ErroreInvioEsito,
                    DataInvioEsito = item.DataInvioEsito,
                    NumeroTentativiInvioEsito = item.NumeroTentativiInvioEsito
                }).ToList();
            }

            return result;
        }

        public List<CommContractSAPServiceItemDowngradeToEvade> GetCommContractsSAPServiceItemDowngradeToEvade(int? idContratto=null, int? commContractsServicesID=null, DateTime? dataRiferimento=null, bool? getCloudServices=null)
        {
            var result = new List<CommContractSAPServiceItemDowngradeToEvade>();
            dal.ArubaTechnorailContext.Database.CommandTimeout = 180;
            var contractItems = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetServiceItemDowngradeToEvade(idContratto, commContractsServicesID, dataRiferimento, getCloudServices);

            if (contractItems != null)
            {
                result = contractItems.Select(contractItem => new CommContractSAPServiceItemDowngradeToEvade
                {
                    CommContractsID = contractItem.CommContractsID,
                    ContractCode = contractItem.ContractCode,
                    CommContractsVersionID = contractItem.CommContractsVersionID,
                    NextRenewServiceDate = contractItem.NextRenewServiceDate,
                    ContractEffectiveDate = contractItem.ContractEffectiveDate,
                    ContractExpirationDate = contractItem.ContractExpirationDate,
                    StatoContratto = contractItem.StatoContratto,
                    HasCloudServices = contractItem.HasCloudServices,
                    NegotiationInProgress = contractItem.NegotiationInProgress,
                    IsFullyEvaded = contractItem.IsFullyEvaded,
                    ServiceContractsVersion = contractItem.ServiceContractsVersion,
                    CommContractsServicesTypesID = contractItem.CommContractsServicesTypesID,
                    CommContractsServicesID = contractItem.CommContractsServicesID,
                    CommContractsServicesItemsID = contractItem.CommContractsServicesItemsID,
                    IsUpgraded = contractItem.IsUpgraded,
                    IsDowngraded = contractItem.IsDowngraded,
                    IsDeleted = contractItem.IsDeleted
                }).ToList();
            }

            return result;
        }

        public List<CommContractsSAPContractTotalPriceByPosition> GetCommContractsSAPContractTotalPriceByPosition(int? idContratto, int? versionID=null,int? servicesID=null, int? servicesItemsID=null,int? serviceIdPosizioneSAP=null,int? itemIdPosizioneSAP=null)
        {
            var result = new List<CommContractsSAPContractTotalPriceByPosition>();
            var contract = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetContractTotalPriceByPosition(idContratto, versionID, servicesID, servicesItemsID, serviceIdPosizioneSAP, itemIdPosizioneSAP);
            if(contract != null)
            {
                result = contract.Select(x => new CommContractsSAPContractTotalPriceByPosition {
                    CommContractsID=x.CommContractsID.GetValueOrDefault(0),
                    CommContractsVersionID=x.CommContractsVersionID.GetValueOrDefault(0),
                    ServiceIdPosizioneSAP=x.ServiceIdPosizioneSAP,
                    ItemIdPosizioneSAP=x.ItemIdPosizioneSAP,
                    TotalPriceMonthly=x.TotalPriceMonthly.GetValueOrDefault(0),
                    TotalPriceOneTime =x.TotalPriceOneTime.GetValueOrDefault(0)
                }).ToList();
            }
            return result;
        }
        public List<CommercialContractServiceEvasionData> GetCommercialContractSAPEvasionDataMapped(string contractCode, int versionId)
        {
            return GetCommercialContractEvasionDataMapped(contractCode, versionId);
        }
        public bool IsCommercialContractSAPServiceItemStrictEvadible(CommercialContractServiceItemEvasionData serviceItem, List<CommercialContractServiceEvasionData> contractServices)
        {
            return IsCommercialContractServiceItemStrictEvadible(serviceItem, contractServices);
            
        }
        public bool IsCommercialContractSAPServiceItemEvadible(CommercialContractServiceItemEvasionData serviceItem, CommercialContractServiceEvasionData contractService, List<CommercialContractServiceEvasionData> contractServices)
        {
            return IsCommercialContractServiceItemEvadible(serviceItem, contractService,contractServices);

        }

        public bool IsCommercialContractPicked(int? contractId = null, string contractCode=null)
        {
            var result = new ObjectParameter("isPicked", typeof(bool));

            dal.ArubaTechnorailContext.USP_CommercialContracts_IsContractPicked(contractId,contractCode,result);

            return (bool)result.Value;
        }
        public List<CommercialContractSAPExportContractsPrepareAction> GetCommercialContractSAPExportContractsPrepareAction(int? idAction=null, int? idExport=null, int? idSequenza = null, bool? eseguita=null)
        {
            var result = new List<CommercialContractSAPExportContractsPrepareAction>();
            var sequenza = dal.ArubaTechnorailContext.USP_CommContractsSAP_GetExportContractsPrepareAction(idAction, idExport,idSequenza, eseguita).ToList();
           
            if (sequenza != null)
            {
                result = sequenza.Select(s => new CommercialContractSAPExportContractsPrepareAction
                {
                    IDAction = s.IDAction,
                    IDExport = s.IDExport,
                    IDSequenza = s.IDSequenza,
                    NomeSequenza = s.NomeSequenza,
                    ParametriRisposta = s.ParametriRisposta,
                    Eseguita = s.Eseguita,
                    ErroreOperazione = s.ErroreOperazione
                }).ToList();
            }

            return result;
        }

        public string GetServerNameFromContractService(int? contractId, int? idSapPosition)
        {
            var result = dal.ArubaTechnorailContext.Database.SqlQuery<Technorail.DAL.USP_GetServerDedicatiByName_Result>(
                                @"Select DISTINCT  (IDServerDedicato), NomeServer
                                    From ServerDedicati sd
                                    INNER JOIN CommContractsServicesAssignedServices ass ON  ass.ServiceID = sd.IDServerDedicato
                                    INNER JOIN CommContractsServices s ON s.CommContractsServicesID = ass.CommContractsServicesID
                                    WHERE s.CommContractsID = @contractId AND s.IdPosizioneSAP = @idSapPosition",
                                 new System.Data.SqlClient.SqlParameter("@contractId", contractId),
                                 new System.Data.SqlClient.SqlParameter("@idSapPosition", idSapPosition)
                          ).FirstOrDefault();

            return result?.NomeServer ?? "";//result;
        }

        public List<CommercialContractWelcomePacks> GetCommercialContractWelcomePacks(int? contractId)
        {
            var result = dal.ArubaTechnorailContext.Database.SqlQuery<CommercialContractWelcomePacks>(
                                @"SELECT I.ServerFarmID, SF.Name
                                FROM Island I
                                INNER Join ServerDedicati SD on SD.IslandID = I.IslandID
                                INNER Join ServerFarm SF on I.ServerFarmID = SF.ServerFarmID
                                WHERE SD.IDServerDedicato IN 
	                                (SELECT ServiceID FROM CommContractsServicesAssignedServices 
	                                WHERE CommContractsServicesID IN
		                                (SELECT CommContractsServicesID
		                                    FROM CommContractsServices 
		                                    WHERE CommContractsID = @contractId
		                                    AND CommContractsServicesTypesID IN (1,4)
		                                    )
	                                )",
                                 new System.Data.SqlClient.SqlParameter("@contractId", contractId)

                          ).ToList();

            return result;
        }


        public bool CallbackSAPKeyCloak() {
            
            string keyCloakApiUrlBase = ConfigurationManager.AppSettings["SAP.RequestDataNoAuth.KeyCloak.ApiBaseUrl"];
            string keyCloakClientId = ConfigurationManager.AppSettings["SAP.RequestDataNoAuth.KeyCloak.ClientId"];
            string keyCloakClientSecret = ConfigurationManager.AppSettings["SAP.RequestDataNoAuth.KeyCloak.ClientSecret"];
            var keykloakInterface = new KeyCloakSysIntInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);

            var access_token = keykloakInterface.GetAccessToken();
            if (access_token != null)
            {
                return true;
            }
            return false;
        }

        public OAuth2GetTokenResponse RequestClientCredentialsTokenAsync()
        {

            using (var httpClient = new HttpClient())
            {
                string keyCloakApiUrlBase = ConfigurationManager.AppSettings["SAP.KeyCloak.ApiBaseUrl"];
                string keyCloakClientId = ConfigurationManager.AppSettings["SAP.KeyCloak.ClientId"];
                string keyCloakClientSecret = ConfigurationManager.AppSettings["SAP.KeyCloak.ClientSecret"];
                HttpContent content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    {"grant_type", "client_credentials"},
                    {"client_id", keyCloakClientId},
                    {"client_secret", keyCloakClientSecret},
                    {"scope", "openid general"} //Default value (general, openid etc)
				});

                //var response = await httpClient.PostAsync(keyCloakApiUrlBase, content);

                //var jsonContent = await response.Content.ReadAsStringAsync();

                var response = httpClient.PostAsync(keyCloakApiUrlBase, content).Result;
                var oauth2Response = JsonConvert.DeserializeObject<OAuth2GetTokenResponse>(response.Content.ReadAsStringAsync().Result);

                /*if (String.IsNullOrWhiteSpace(oauth2Response.access_token))
                {

                }*/             

                return oauth2Response;
            }
        }
        #endregion
    }

    
}