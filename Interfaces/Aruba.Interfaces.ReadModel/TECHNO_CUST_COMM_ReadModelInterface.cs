using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.WsAdminService;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Linq;
using C4C = Aruba.Interfaces.Helpers.C4C;

namespace Aruba.Interfaces.ReadModel
{
    public class TECHNO_CUST_COMM_ReadModelInterface : ModelInterfaceBase
    {
        private ArubaTechnorailDAL dal = new ArubaTechnorailDAL();

        public TECHNO_CUST_COMM_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public CustomerCommercialContractsInfoResult GetCommercialContracts(string login, int nextRenewCloudInDays, int? pageSize, int? currentPage, string sortBy, string sortMode)
        {
            CustomerCommercialContractsInfoResult result = new CustomerCommercialContractsInfoResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var contracts = dal.ArubaTechnorailContext.USP_Customer_CommercialContracts_GetContracts(login, nextRenewCloudInDays, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.CommercialContracts = contracts.Select(contract => new CustomerCommercialContractInfo
            {
                ContractCode = contract.ContractCode,
                ContractDate = contract.ContractDate,
                ContractExpirationDate = contract.ContractExpirationDate,
                ContractId = contract.CommContractsID.Value,
                ContractStatusId = (Aruba.Business.ReadModel.Enums.CommercialContractStatus)contract.ContractStatusID,
                ServiceTypes = contract.Description != null ? contract.Description.Split(',').Where(d => !string.IsNullOrEmpty(d)).ToList() : null
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public CustomerCommercialContract GetCustomerCommercialContract(int contractId, int nextRenewCloudInDays, int? ownerID = null)
        {
            CustomerCommercialContract result = null;

            var contract = dal.ArubaTechnorailContext.USP_Customer_CommercialContracts_GetContract(contractId, nextRenewCloudInDays).SingleOrDefault();

            if (contract == null || ownerID.HasValue && contract.LoginID != ownerID)
            {
                return null;
            }

            if (contract != null)
            {
                result = new CustomerCommercialContract
                {
                    ContractId = contract.CommContractsID,
                    ContractCode = contract.ContractCode,
                    ContractDate = contract.ContractDate,
                    ContractExpirationDate = contract.ContractExpirationDate,
                    ContractDurationMonth = contract.ContractDurationMonth,
                    ContractServices = GetCustomerCommercialContractServices(contract.CommContractsID, nextRenewCloudInDays),
                    IsAutoRenew = contract.IsAutoRenew.GetValueOrDefault(false),
                    PaymentTerm = contract.PaymentTerm,
                    BillingFrequency = contract.BillingFrequency,
                    RenewDurationMonth = contract.RenewDurationMonth,
                    NextRenewServiceDate = contract.NextRenewServiceDate,
                    ContractStatusId = (Aruba.Business.ReadModel.Enums.CommercialContractStatus)contract.ContractStatusID,
                    ServiceTypes = contract.Description.Split(',').Where(d => !string.IsNullOrEmpty(d)).ToList(),
                    ServicePrice = contract.ServicesPrice,
                    MonthlyServicePrice = contract.MonthlyServicesPrice,
                    CurrencyCode = "EUR",
                    HasUnpaidOrders = contract.HasUnpaidOrders.GetValueOrDefault(false),
                    IsAnticipated = contract.IsAnticipated.GetValueOrDefault(false),
                    WasAutoRenew = contract.WasAutoRenew,
                    IsEvaded = contract.IsEvaded.GetValueOrDefault(false),
                    IsRenewable = contract.IsRenewable.GetValueOrDefault(false),
                    OneTimePaymentTerm = contract.OneTimePaymentTerm,
                    HasPendingMigration = contract.HasPendingMigration.GetValueOrDefault(false),
                    RenewalFromCustomerArea = contract.RenewalFromCustomerArea
                };
            }

            return result;
        }

        public CustomerCommercialContractForEmail GetCustomerCommercialContractForEmail(int contractId, int nextRenewCloudInDays)
        {
            CustomerCommercialContractForEmail result = null;
            var contract = dal.ArubaTechnorailContext.USP_Customer_CommercialContracts_GetContract(contractId, nextRenewCloudInDays).SingleOrDefault();

            if (contract != null)
            {
                result = new CustomerCommercialContractForEmail
                {
                    ContractCode = contract.ContractCode,
                    ContractEmail = contract.ContractEmail,
                    CommContractsID = contract.CommContractsID,
                    ContractDate = contract.ContractDate,
                    ContractExpirationDate = contract.ContractExpirationDate,
                    ContractServices = GetCustomerCommercialContractServicesForEmail(contract.CommContractsID, nextRenewCloudInDays),
                    ServicePrice = contract.ServicesPrice,
                    LoginId = contract.LoginID
                };
            }

            return result;
        }

        private bool CheckContractIsRenewable(USP_Customer_CommercialContracts_GetContract_Result contract)
        {
            return (contract.ContractStatusID == (int)Aruba.Business.ReadModel.Enums.CommercialContractStatus.Enabled
                    && contract.IsEvaded.GetValueOrDefault(false))
                    ||
                    (contract.ContractStatusID == (int)Aruba.Business.ReadModel.Enums.CommercialContractStatus.Disabled
                    && DateTime.Today <= contract.ContractExpirationDate.Value.AddDays(int.Parse(ConfigurationManager.AppSettings["DisabledContractRenewDays"])).Date);
        }

        public bool IsAutomaticRenewalEnable(int? commercialContractId)
        {
            var result = dal.ArubaTechnorailContext.USP_Customer_CommercialContract_CanAutoRenew(commercialContractId).SingleOrDefault();
            return result.HasValue && result.Value ? true : false;
        }

        public List<CustomerCommercialContractServiceAssociatedService> GetCustomerCommercialContractServicesAssociatedServices(int serviceId, int serviceTypeId, int? customerId)
        {
            var services = dal.ArubaTechnorailContext.USP_Customer_CommercialContracts_GetAssociatedServices(serviceId, serviceTypeId, customerId);
            return services.Select(service => new CustomerCommercialContractServiceAssociatedService
            {
                AssociatedServiceId = service.ServiceId,
                IpAddress = service.IPAddress,
                ServiceName = service.ServerName
            }).ToList();
        }

        private List<CustomerCommercialContractService> GetCustomerCommercialContractServices(int contractId, int nextRenewCloudInDays)
        {
            var contractServices = dal.ArubaTechnorailContext.USP_Customer_CommercialContracts_GetContractServicesByContractId(contractId, nextRenewCloudInDays).ToList();

            var result = contractServices
                           .GroupBy(contract => contract.ServiceId, (key, services) => new
                           {
                               Contract = services.First(),
                               Descriptions = services,
                           })
                           .Select(services => new CustomerCommercialContractService
                           {
                               ServiceId = services.Contract.ServiceId,
                               ServiceName = services.Contract.ServiceName,
                               ServiceType = (CommercialContractServiceType)services.Contract.CommContractsServicesTypesID,
                               ServiceStatus = (Aruba.Business.ReadModel.Enums.CommercialContractServiceStatus)services.Contract.Status,
                               HasEvadedOrder = services.Contract.HasEvadedOrder ?? false,
                               IsOwner = services.Contract.IsOwner ?? false,
                               ServiceIdPosizioneSAP = services.Contract.ServiceIdPosizioneSAP,
                               PriceMonthly = services.Contract.SumPriceMonthly,
                               PriceOneTime = services.Contract.SumPriceOneTime,
                               Descriptions = services.Descriptions.Select(service => new CustomerCommercialContractServiceDescription
                               {
                                   Id = service.DescriptionId,
                                   Description = service.Description,
                                   Quantity = service.Quantity,
                                   PriceMonthly = service.PriceMonthly,
                                   PriceOneTime = service.PriceOneTime
                               })
                           })
                           .ToList();

            return result;
        }

        private List<CustomerCommercialContractServiceForEmail> GetCustomerCommercialContractServicesForEmail(int contractId, int nextRenewCloudInDays)
        {
            var contractServices = dal.ArubaTechnorailContext.USP_Customer_CommercialContracts_GetContractServicesByContractId(contractId, nextRenewCloudInDays).ToList();

            var result = contractServices
                            .GroupBy(contract => contract.ServiceId, (key, services) => new
                            {
                                Contract = services.First(),
                                Descriptions = services,
                            })
                            .Select(services => new CustomerCommercialContractServiceForEmail
                            {
                                ServiceId = services.Contract.ServiceId,
                                ServiceName = services.Contract.ServiceName,
                                Descriptions = services.Descriptions.Select(service => new CustomerCommercialContractServiceForEmailDescription
                                {
                                    Id = service.DescriptionId,
                                    Description = service.Description,
                                    Quantity = service.Quantity.GetValueOrDefault()
                                })
                            })
                            .ToList();

            return result;
        }

        public CustomerFlexCommercialContractsResult GetCustomerFlexibleCommercialContracts(string login, int? pageSize, int? currentPage, string sortBy, string sortMode)
        {
            CustomerFlexCommercialContractsResult result = new CustomerFlexCommercialContractsResult();

            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            var contracts = dal.ArubaTechnorailContext.USP_Customer_FlexCommercialContracts_GetContracts(login, sortBy, sortMode, currentPage, pageSize, totalRecord);

            result.CommercialContracts = contracts.Select(contract => new CustomerFlexCommercialContract
            {
                ContractCode = contract.ContractCode,
                ContractExpirationDate = contract.ContractExpirationDate,
                ContractId = contract.CommContractsID.Value,
                ContractStatusId = (Aruba.Business.ReadModel.Enums.FlexCommercialContractStatus)contract.ContractStatusID
            }).ToList();

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public CustomerFlexCommercialContractDetail GetCustomerFlexibleCommercialContract(int contractId, int? ownerID = null)
        {
            string langDefaultISOCode = "IT";
            CustomerFlexCommercialContractDetail result = null;
            C4C.ApiClient apiClient = new C4C.ApiClient();
            var contract = dal.ArubaTechnorailContext.USP_Customer_FlexCommercialContracts_GetContract(contractId).SingleOrDefault();

            if (contract == null || ownerID.HasValue && contract.LoginID != ownerID)
                throw new UnauthorizedAccessException();

            result = new CustomerFlexCommercialContractDetail
            {
                ContractId = contract.CommContractsID,
                ContractCode = contract.ContractCode,
                ContractDate = contract.ContractDate,
                ContractExpirationDate = contract.ContractExpirationDate,
                ContractDurationMonth = contract.ContractDurationMonth,
                PaymentTypeID = contract.PaymentTypeID,
                BillingFrequency = contract.BillingFrequency,
                ContractStatusId = (Aruba.Business.ReadModel.Enums.FlexCommercialContractStatus)contract.ContractStatusID,
                TotalAmount = contract.TotalAmount,
                Language = string.IsNullOrEmpty(contract.Language) ? langDefaultISOCode : contract.Language.ToUpper(),
                IsPriceListHidden = contract.HideContractInCustomerArea
            };

            int? cloudCompanyId = contract.ParentCompanyID ?? contract.CompanyID;
            using (var cloudComputingService = new ServiceManager().GetWsAdminService(cloudCompanyId))
            {
                WsResultOfUser cloudUser = cloudComputingService.GetUserById(contract.UserID.GetValueOrDefault());
                if (cloudUser.Success)
                {
                    var wsPriceLists = cloudUser.Value.PriceLists;
                    if (wsPriceLists != null && wsPriceLists.Length > 0)
                    {
                        var priceListName = wsPriceLists[0].PriceListName;
                        var priceList = dal.ArubaTechnorailContext.USP_Cloud_GetPricelistTypeByName(priceListName).FirstOrDefault();
                        if (priceList != null)
                        {
                            var codeC4C = result.Language == langDefaultISOCode ? priceList.CodiceC4C : priceList.CodiceC4C_EN;
                            if (!string.IsNullOrEmpty(codeC4C))
                            {
                                var c4cPriceListDocs = apiClient.GetDocuments(codeC4C);
                                if (!c4cPriceListDocs.IsSuccess)
                                    throw new WorkflowOperationException(MessageCodesCustomerCommercialContract.ERR_CRC_GET_DOCUMENT_FAILED.AddPar(c4cPriceListDocs.ResponseStatus, c4cPriceListDocs.RequestPayload, c4cPriceListDocs.ResponseContent));

                                result.PriceList = c4cPriceListDocs.ResultData?.Select(priceListDoc => new CustomerFlexCommercialContractProductSheet
                                {
                                    FileName = priceListDoc.FileName,
                                    ObjectId = priceListDoc.Code,
                                    DateTime = priceListDoc.DateTime
                                }).FirstOrDefault();
                            }

                            var manageService = result.Language == langDefaultISOCode ? priceList.CodiceManaged : priceList.CodiceManaged_EN;
                            if (!string.IsNullOrEmpty(manageService))
                            {
                                var managePriceListDocs = apiClient.GetDocuments(manageService);
                                if (!managePriceListDocs.IsSuccess)
                                    throw new WorkflowOperationException(MessageCodesCustomerCommercialContract.ERR_CRC_GET_DOCUMENT_FAILED.AddPar(managePriceListDocs.ResponseStatus, managePriceListDocs.RequestPayload, managePriceListDocs.ResponseContent));

                                result.ManagedServicesPriceList = managePriceListDocs.ResultData?.Select(priceListDoc => new CustomerFlexCommercialContractProductSheet
                                {
                                    FileName = priceListDoc.FileName,
                                    ObjectId = priceListDoc.Code,
                                    DateTime = priceListDoc.DateTime
                                }).FirstOrDefault();
                            }
                        }
                    }
                }
            }

            return result;
        }

        public CustomerFlexCommercialContractProductSheetsResult GetFlexibleCommercialContractProductSheets(string langCode, int? pageSize, int? currentPage, string sortBy, string sortMode, string nameDocument)
        {
            CustomerFlexCommercialContractProductSheetsResult result = new CustomerFlexCommercialContractProductSheetsResult();

            var codes = GetFlexibleCommercialContractProductSheetInfo(langCode)
                .Select(s => s.CodeC4C)
                .ToList();

            if (codes.Count == 0)
                return result;

            C4C.ApiClient apiClient = new C4C.ApiClient();
            var productSheetsCodes = string.Join(",", codes);
            var productSheetsDocs = apiClient.GetDocuments(productSheetsCodes);
            if (!productSheetsDocs.IsSuccess)
                throw new WorkflowOperationException(MessageCodesCustomerCommercialContract.ERR_CRC_GET_DOCUMENT_FAILED.AddPar(productSheetsDocs.ResponseStatus, productSheetsDocs.RequestPayload, productSheetsDocs.ResponseContent));

            var query = productSheetsDocs.ResultData?.Select(priceListDoc => new CustomerFlexCommercialContractProductSheet
            {
                FileName = priceListDoc.FileName,
                ObjectId = priceListDoc.Code,
                DateTime = priceListDoc.DateTime
            }).AsQueryable();

            if (nameDocument != null)
            {
                query = query.Where(x => x.FileName.ToLower().Contains(nameDocument.ToLower()));
            }

            var totalCount = query.Count();
            if (sortBy != null && sortMode != null)
                query = query.OrderBy(sortBy, sortMode);

            if (currentPage != null && pageSize != null)
                query = query.Skip((currentPage.Value - 1) * pageSize.Value)
                                .Take(pageSize.Value);
            result.CurrentPage = currentPage;
            result.TotalRecord = totalCount;
            result.ProductSheets = query.ToList();

            return result;
        }

        public CustomerFlexCommercialContractProductSheetContent GetFlexibleCommercialContractProductSheetContent(string fileName, string objectId)
        {
            CustomerFlexCommercialContractProductSheetContent result = new CustomerFlexCommercialContractProductSheetContent();
            C4C.ApiClient apiClient = new C4C.ApiClient();

            var productSheetDocs = apiClient.GetDocument(fileName, objectId);
            if (!productSheetDocs.IsSuccess)
                throw new WorkflowOperationException(MessageCodesCustomerCommercialContract.ERR_CRC_GET_DOCUMENT_FAILED.AddPar(productSheetDocs.ResponseStatus, productSheetDocs.RequestPayload, productSheetDocs.ResponseContent));

            result.FileName = fileName;
            result.Content = new SecureBinary(productSheetDocs.ResultData);

            return result;
        }

        private List<CustomerFlexCommercialContractProductSheetInfo> GetFlexibleCommercialContractProductSheetInfo(string langCode)
        {
            string langDefaultISOCode = "IT";
            string langOtherISOCode = "EN";

            string langISOCode = string.IsNullOrEmpty(langCode) || langCode?.ToUpper() == langDefaultISOCode ? langDefaultISOCode : langOtherISOCode;
            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));
            return dal.ArubaTechnorailContext.USP_Customer_FlexCommercialContracts_GetProductSheets(langISOCode, null, null, totalRecord)
                .Select(s => new CustomerFlexCommercialContractProductSheetInfo
                {
                    Id = s.ProductSheetId.Value,
                    Description = s.Description,
                    CodeC4C = s.CodeC4C
                }).ToList();
        }

        public CustomerCommercialContractDocuments GetCommercialContractDocuments ( int contractId)
        {
            var result = new CustomerCommercialContractDocuments();
            var helper = new C4C.DocumentHelper();
            C4C.ApiClient apiClient = new C4C.ApiClient();
            var colocationDocs = apiClient.GetDocuments(helper.GetColocationList());
            if (!colocationDocs.IsSuccess)
                throw new WorkflowOperationException(MessageCodesCustomerCommercialContract.ERR_CRC_GET_DOCUMENT_FAILED.AddPar(colocationDocs.ResponseStatus, colocationDocs.RequestPayload, colocationDocs.ResponseContent));

            var colocationQuery = colocationDocs.ResultData?.Select(colocationDoc => new CustomerFlexCommercialContractProductSheet
            {
                FileName = colocationDoc.FileName,
                ObjectId = colocationDoc.Code,
                DateTime = colocationDoc.DateTime
            });

            result.Colocations = new CustomerCommercialContractDocumentsResult
            {
                CurrentPage = 1,
                TotalRecord = colocationQuery.Count(),
                Items = colocationQuery.ToList()
            };

            var productsheetsDocs = apiClient.GetDocuments(helper.GetProductSheets());
            if (!productsheetsDocs.IsSuccess)
                throw new WorkflowOperationException(MessageCodesCustomerCommercialContract.ERR_CRC_GET_DOCUMENT_FAILED.AddPar(productsheetsDocs.ResponseStatus, productsheetsDocs.RequestPayload, productsheetsDocs.ResponseContent));

            var productsheetsQuery = productsheetsDocs.ResultData?.Select(productsheetsDoc => new CustomerFlexCommercialContractProductSheet
            {
                FileName = productsheetsDoc.FileName,
                ObjectId = productsheetsDoc.Code,
                DateTime = productsheetsDoc.DateTime
            });

            result.ProductSheets = new CustomerCommercialContractDocumentsResult
            {
                CurrentPage = 1,
                TotalRecord = productsheetsQuery.Count(),
                Items = productsheetsQuery.ToList()
            };


            var serverFarmIds = GetCommercialContractWelcomePacks(contractId).Select(pack => pack.ServerFarmId).ToList();
            var welcomePacks = helper.GetWelcomePacks(serverFarmIds);

            if (welcomePacks.Length > 0)
            {
                var welcomePacksDocs = apiClient.GetDocuments(welcomePacks);
                if (!welcomePacksDocs.IsSuccess)
                    throw new WorkflowOperationException(MessageCodesCustomerCommercialContract.ERR_CRC_GET_DOCUMENT_FAILED.AddPar(welcomePacksDocs.ResponseStatus, welcomePacksDocs.RequestPayload, welcomePacksDocs.ResponseContent));

                var welcomePacksQuery = welcomePacksDocs.ResultData?.Select(welcomePacksDoc => new CustomerFlexCommercialContractProductSheet
                {
                    FileName = welcomePacksDoc.FileName,
                    ObjectId = welcomePacksDoc.Code,
                    DateTime = welcomePacksDoc.DateTime
                });

                result.WelcomePacks = new CustomerCommercialContractDocumentsResult
                {
                    CurrentPage = 1,
                    TotalRecord = welcomePacksQuery.Count(),
                    Items = welcomePacksQuery.ToList()
                };
            }
            else
            {
                result.WelcomePacks = new CustomerCommercialContractDocumentsResult
                {
                    CurrentPage = 0,
                    TotalRecord = 0,
                    Items = new List<CustomerFlexCommercialContractProductSheet>()
                };
            }
            return result;
        }

        private List<CommercialContractWelcomePacks> GetCommercialContractWelcomePacks(int? contractId)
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

    }
}