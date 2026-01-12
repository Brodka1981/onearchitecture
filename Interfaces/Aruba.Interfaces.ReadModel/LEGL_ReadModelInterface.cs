using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel;
using Aruba.Managment.DAL.Contexts;
using Aruba.Managment.DAL.ReadDAL;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.ServiceReferences;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel.GDPR;
using Aruba.ServiceReferences.GDPRService;
using Contract = Aruba.ServiceReferences.GDPRService.Contract;

namespace Aruba.Interfaces.ReadModel
{
    public class LEGL_ReadModelInterface : ModelInterfaceBase
    {
        ArubaCommSysReadDAL dalCommSys = new ArubaCommSysReadDAL();

        public LEGL_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public List<GdprContractSignature> GetGdprLegalContractsForCustomer(string languageIsoCode, string serviceCode, int idLogin, string customerCode)
        {
            //if (IsMigratedCloudWithoutSignLogin(idLogin))
            //{
            //    ServiceManager sm = new ServiceManager();
            //    var gDPRService = sm.GetGDPRService();
                
            //    var readModel = new CUST_ReadModelInterface(UserContext);
            //    var custReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);

            //    var login = custReadModel.GetLoginByLoginId(idLogin);
            //    var anagraphicData = readModel.GetCustomer(login.Login, customerCode);

            //    SubjectLegalType? subjectLegalType = anagraphicData.ContactData.SubjectLegalTypeID.HasValue ? (SubjectLegalType?)anagraphicData.ContactData.SubjectLegalTypeID.Value : null;
            //    string countryCode = anagraphicData.ContactData.CountryCode;

            //    return GetGdprLegalContracts(languageIsoCode, serviceCode, subjectLegalType, countryCode);
            //}

            return new List<GdprContractSignature>();
        }

        public List<GdprContractSignature> GetGdprLegalContracts(string languageIsoCode, string serviceCode, SubjectLegalType? subjectTypeId = null, string countryCode = null)
        {
            ServiceManager sm = new ServiceManager();
            var gDPRService = sm.GetGDPRService();

            var getContractResponse = gDPRService.GetContracts(languageIsoCode, serviceCode);

            if (!getContractResponse.Success)
            {
                throw new WorkflowOperationException(MessageCodesContract.ERR_GET_GDPR_LEGAL_CONTRACTS_FAILED.AddPar(getContractResponse.ResultCode));
            }

            bool isPhisicalPerson = subjectTypeId.HasValue && subjectTypeId.Value == SubjectLegalType.Individual;

            var response = getContractResponse
                .Value
                .Where(c => (!subjectTypeId.HasValue || 
                             isPhisicalPerson || 
                            (!isPhisicalPerson && c.ContractTypeCode != GdprContractTypeCodes.MAJOR_AGE_CONTRACT_TYPE_CODE)))
                .Select(c => new GdprContractSignature()
                {
                    ContractId = c.ContractId,
                    ContractTypeCode = c.ContractTypeCode,
                    LanguageIsoCode = c.LanguageIsoCode,
                    FrontEndUri = c.FrontEndUri,
                    BackEndUri = c.BackEndUri,
                    Text = c.Text,
                    Version = c.Version,
                    IsMandatory = c.IsMandatory,
                    OrderIndex = c.OrderIndex,
                    ImplicitConsensus = c.ImplicitConsensus,
                    TextDetail = c.TextDetail,
                    HiddenText = c.HiddenText
                })
                .ToList();

            if (isPhisicalPerson && countryCode == "IT")
            {
                response.RemoveAll(c => c.ContractTypeCode == GdprContractTypeCodes.MAJOR_AGE_CONTRACT_TYPE_CODE);                
            }

            return response;
        }

        public GdprContractSignature GetGdprPrivacyContract(string languageIsoCode, string serviceCode, string serviceType)
        {
            ServiceManager sm = new ServiceManager();
            var gdprService = sm.GetGDPRService();

            var getContractResponse = gdprService.GetContracts(languageIsoCode, serviceCode);

            if (!getContractResponse.Success)
            {
                throw new WorkflowOperationException(MessageCodesContract.ERR_GET_GDPR_GET_PRIVACY.AddPar(getContractResponse.ResultCode));
            }

            var response = getContractResponse
                .Value
                .Where(c => c.ContractTypeCode == serviceType)
                .Select(c => new GdprContractSignature()
                {
                    ContractId = c.ContractId,
                    ContractTypeCode = c.ContractTypeCode,
                    LanguageIsoCode = c.LanguageIsoCode,
                    FrontEndUri = c.FrontEndUri,
                    BackEndUri = c.BackEndUri,
                    Text = c.Text,
                    Version = c.Version,
                    IsMandatory = c.IsMandatory,
                    OrderIndex = c.OrderIndex,
                    ImplicitConsensus = c.ImplicitConsensus,
                    TextDetail = c.TextDetail,
                    HiddenText = c.HiddenText
                }).First();

            return response;
        }

        public List<GdprContractSignature> GetContractInfoByIds(int[] contractIds)
        {
            ServiceManager sm = new ServiceManager();
            var gDPRService = sm.GetGDPRService();

            var contractInfos = gDPRService.GetContractInfoByIds(contractIds);

            if (!contractInfos.Success)
            {
                throw new WorkflowOperationException(MessageCodesContract.ERR_GET_GDPR_LEGAL_CONTRACTS_FAILED.AddPar(contractInfos.ResultCode));
            }

            return contractInfos.Value
                 .Select(c => new GdprContractSignature()
                 {
                     ContractId = c.ContractId,
                     ContractTypeCode = c.ContractTypeCode,
                     LanguageIsoCode = c.LanguageIsoCode,
                     FrontEndUri = c.FrontEndUri,
                     BackEndUri = c.BackEndUri,
                     Text = c.Text,
                     Version = c.Version,
                     ImplicitConsensus = c.ImplicitConsensus,
                     TextDetail = c.TextDetail
                 }).ToList();
        }

        public List<LegalContract> GetLegalContractsForOperations(string companyCode, List<string> operationCodes = null)
        {
            string operations = String.Join(",", operationCodes);

            var lstBase = dalCommSys.Context.GetLegalContractsForOperations(companyCode, operations).ToList();

            var contracts = lstBase.Select(
                        c => new LegalContract()
                        {
                            AvailableOptions = c.AvailableOptions,
                            CompanyCode = c.CompanyCode,
                            ContractCode = c.ContractCode,
                            IsLinkOnly = c.IsLinkOnly,
                            IsMandatory = c.IsMandatory,
                            IsPreSelected = c.IsPreselected,
                            RelativeIndex = c.RelativeIndex,
                            Version = c.Version
                        })
                        .GroupBy(x => x.ContractCode)
                        .Select(x => x.First()).ToList();

            contracts.ForEach(m => m.Content =
                lstBase.Where(c => c.ContractCode == m.ContractCode)
                .Select(content => new LegalContractContent()
                {
                    DownloadUrl = content.Cont_DownloadUrl,
                    Language = content.Cont_Language,
                    Text = content.Cont_Text
                }).ToList()
            );

            return contracts;
        }


        public List<LegalContract> GetLegalContractsForProducts(string companyCode, List<string> productCodes = null)
        {
            string products = String.Join(",", productCodes);

            var lstBase = dalCommSys.Context.GetLegalContractsForProducts(companyCode, products).ToList();

            var contracts = lstBase.Select(
                        c => new LegalContract()
                        {
                            AvailableOptions = c.AvailableOptions,
                            CompanyCode = c.CompanyCode,
                            ContractCode = c.ContractCode,
                            IsLinkOnly = c.IsLinkOnly,
                            IsMandatory = c.IsMandatory,
                            IsPreSelected = c.IsPreselected,
                            RelativeIndex = c.RelativeIndex,
                            Version = c.Version
                        })
                        .GroupBy(x => x.ContractCode)
                        .Select(x => x.First()).ToList();

            contracts.ForEach(m => m.Content =
                lstBase.Where(c => c.ContractCode == m.ContractCode)
                .GroupBy(x => x.Cont_ContractContentID)
                .Select(x => x.First())
                .Select(content => new LegalContractContent()
                {
                    DownloadUrl = content.Cont_DownloadUrl,
                    Language = content.Cont_Language,
                    Text = content.Cont_Text
                }).ToList()
            );

            return contracts;
        }


        public List<int> GetLegalContractProductIDs(string companyCode, List<string> productCodes = null)
        {
            string products = String.Join(",", productCodes);

            return dalCommSys.Context.GetLegalContractsForProducts(companyCode, products)
                .GroupBy(p => p.ProductContractID)
                .Select(p => p.FirstOrDefault().ProductContractID).ToList();
        }


        public List<int> GetLegalContractOperationIDs(string companyCode, List<string> operationCodes = null)
        {
            string operations = String.Join(",", operationCodes);

            return dalCommSys.Context.GetLegalContractsForOperations(companyCode, operations)
                .GroupBy(p => p.OperationContractID)
                .Select(p => p.FirstOrDefault().OperationContractID).ToList();
        }



        public List<LegalContractSignature> GetLegalContractSignatures(string companyCode, string signatureEmail)
        {
            var lstBase = dalCommSys.Context.GetLegalContractSignatures(companyCode, signatureEmail).ToList();
            var contractSignatures = lstBase.Select(
                c => new LegalContractSignature()
                {
                    ContractCode = c.ContractCode,
                    CategoryCode = c.ContractCode,
                    CustomerCode = c.CustomerCode,
                    IsSigned = c.IsSigned,
                    OrderCode = c.OrderCode,
                    ProductCode = c.ProductCode,
                    SignatureEmail = c.SignatureEmail,
                    SignatureIPAddress = c.SignatureIPAddress,
                    SignatureName = c.SignatureName,
                    SignedOnUtc = c.SignedOnUtc
                })
                //.GroupBy(x => x.ContractCode)
                .GroupBy(x => new { x.ContractCode, x.ProductCode, x.OrderCode })
                .Select(x => x.First()).ToList();

            contractSignatures.ForEach(m => m.ContractContents =
                lstBase.Where(c => c.ContractCode == m.ContractCode)
                .GroupBy(x => x.cont_ContractContentID)
                .Select(x => x.First())
                .Select(content => new LegalContractContent()
                {
                    DownloadUrl = content.cont_DownloadUrl,
                    Language = content.cont_Language,
                    Text = content.cont_Text
                }).ToList()
            );

            return contractSignatures;
        }

        public List<LegalContractSignatureLogin> GetLegalContractSignaturesByIdLogin(int idLogin)
        {
            return dalCommSys.Context.GetLegalContractSignaturesByIdLogin(idLogin)
                .Select(lc => new LegalContractSignatureLogin()
                {
                    ContractCode = lc.ContractCode,
                    ContractVersion = lc.Version,
                    IdAnagraficaTechnorail = lc.IdAnagraficaTechnorail,
                    IdLoginTechnorail = lc.IdLoginTechnorail,
                    IsSigned = lc.IsSigned,
                    Language = lc.Language,
                    SignatureEmail = lc.SignatureEmail,
                    SignatureIPAddress = lc.SignatureIPAddress,
                    SignatureName = lc.SignatureName,
                    SignedOnUtc = lc.SignedOnUtc
                })
                .ToList();
        }


        public List<LegalContract> GetMandatoryContracts(int productId)
        {
            return dalCommSys.Context.GetMandatoryContractsFromProduct(productId).Select(p =>
                new LegalContract()
                {
                    ContractCode = p.ContractCode,
                    CompanyCode = p.CompanyCode,
                }).ToList();
        }

        public List<LegalContract> GetMandatoryContracts(string serviceName, string operationName)
        {
            return dalCommSys.Context.GetMandatoryContractsFromOperation(serviceName, operationName).Select(p =>
                new LegalContract()
                {
                    ContractCode = p.ContractCode,
                    CompanyCode = p.CompanyCode,
                }).ToList();
        }

        public bool IsMigratedCloudWithoutSignLogin(int loginId)
        {
            //Is a migrated cloud login if:
            //Have a service with company not equals to 1
            //havn't a signed contract PRV-INFO
            var technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var leglReadModelInterface = new LEGL_ReadModelInterface(UserContext);
            var cloudService = technoCloudReadModelInterface.GetActiveCloudComputing(loginId);
            //if (cloudService != null && cloudService.CompanyID != 1)
            //{
            //    var signatures = leglReadModelInterface.GetLegalContractSignaturesByIdLogin(loginId);
            //    if (signatures == null || !signatures.Any(s => s.ContractCode == "PRV-INFO"))
            //    {
            //        return true;
            //    }
            //}
            return false;
        }


        public List<Aruba.Business.ReadModel.CustomerAreaContractConsensus> GetContractConsensusForCustomerArea(int referenceId, string customerAreaServiceCode, string languageIsoCode)
        {
            ServiceManager sm = new ServiceManager();
            var gDPRService = sm.GetGDPRService();

            var getContractConsensusForCustomerAreaResponse = gDPRService.GetContractConsensusForCustomerArea((int)GdprContractsConsensusReferenceType.CustomerId, referenceId, customerAreaServiceCode, languageIsoCode);

            if (!getContractConsensusForCustomerAreaResponse.Success)
            {
                throw new WorkflowOperationException(MessageCodesContract.ERR_GET_GDPR_LEGAL_CONTRACTS_FAILED.AddPar(getContractConsensusForCustomerAreaResponse.ResultCode));
            }            

            return getContractConsensusForCustomerAreaResponse
                .Value                
                .Select(c => new Aruba.Business.ReadModel.CustomerAreaContractConsensus()
                {
                    ContractId = c.ContractId,
                    ContractTypeCode = c.ContractTypeCode,                    
                    FrontEndUri = c.FrontEndUri,
                    BackEndUri = c.BackEndUri,
                    Text = c.Text,
                    Version = c.Version,
                    IsMandatory = c.IsMandatory,
                    OrderIndex = c.OrderIndex,                    
                    TextDetail = c.TextDetail,
                    Consensus = c.Consensus,
                    ConsensusDate = c.ConsensusDate,
                    ContractTypeCategoryCode = c.ContractTypeCategoryCode,
                    FileDescription = c.FileDescription,
                    FileName = c.FileName,
                    IsExpired = c.IsExpired,
                    ServiceCode = c.ServiceCode,
                    ChannelType = (Aruba.Business.ReadModel.Enums.GdprContractsConsensusChannelType?)c.ChannelTypeId
                })
                .ToList();
        }

        public List<LegalContract> GetLegalContractsByContractCodes(string companyCode, List<string> contractCodes = null)
        {
            string codes = String.Join(",", contractCodes);

            var lstBase = dalCommSys.Context.GetLegalContractsByContractCodes(companyCode, codes).ToList();

            var contracts = lstBase.Select(
                        c => new LegalContract()
                        {
                            AvailableOptions = c.AvailableOptions,
                            CompanyCode = c.CompanyCode,
                            ContractCode = c.ContractCode,
                            IsLinkOnly = c.IsLinkOnly,
                            IsMandatory = c.IsMandatory,
                            IsPreSelected = c.IsPreselected,
                            RelativeIndex = c.RelativeIndex,
                            Version = c.Version
                        })
                        .GroupBy(x => x.ContractCode)
                        .Select(x => x.First()).ToList();

            contracts.ForEach(m => m.Content =
                lstBase.Where(c => c.ContractCode == m.ContractCode)
                .GroupBy(x => x.Cont_ContractContentID)
                .Select(x => x.First())
                .Select(content => new LegalContractContent()
                {
                    DownloadUrl = content.Cont_DownloadUrl,
                    Language = content.Cont_Language,
                    Text = content.Cont_Text
                }).ToList()
            );

            return contracts;
        }

    }
}