using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
//using Aruba.Business.Entities;
using Aruba.Managment.DAL.FullDAL;
using Aruba.Business.ReadModel;
using Aruba.Business;
using System.Data.Entity.Core.Objects;
using Aruba.Interfaces.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.GDPRService;

namespace Aruba.Interfaces.Model
{
    public class LEGL_ModelInterface : ModelInterfaceBase
    {
        private static IReadOnlyDictionary<string, string> ContractCodesMappings = new Dictionary<string, string>()
        {
            {"T", "PRV-INFO" }, //Privacy
            {"M", "PRV-CONS" } //Enlarged consent
        };

        //FullDAL dal = new FullDAL();
        ArubaCommSysFullDAL dalCommSys = new ArubaCommSysFullDAL();
        private System.Data.Entity.DbContextTransaction _commSysTransaction;

        //public LEGL_ModelInterface(int companyID)
        //    : base(companyID)
        //{
        //}

        public LEGL_ModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public void BeginTransaction()
        {
            _commSysTransaction = dalCommSys.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void RollbackTransaction()
        {
            if (_commSysTransaction != null)
            {
                _commSysTransaction.Rollback();
                _commSysTransaction.Dispose();
                _commSysTransaction = null;
            }
        }

        public void CommitTransaction()
        {
            if (_commSysTransaction != null)
            {
                _commSysTransaction.Commit();
                _commSysTransaction.Dispose();
                _commSysTransaction = null;
            }
        }

        public List<DTO.LegalContractSignature> MapGdprContractSignaturesToLegalContractSignatures(DTO.GdprParameters parameters)
        {
            List<DTO.LegalContractSignature> legalContractSignatures = new List<DTO.LegalContractSignature>();

            if (parameters != null && parameters.GdprContractSignatures != null)
            {                
                var contractCulture = new System.Globalization.CultureInfo(parameters.GdprContractsRequestParameters.LanguageIsoCode);

                foreach(var contractMapping in ContractCodesMappings)
                {
                    var gdprContract = parameters
                        .GdprContractSignatures
                        .FirstOrDefault(c => c.ContractTypeCode == contractMapping.Key);

                    if (gdprContract != null)
                    {
                        legalContractSignatures.Add(new DTO.LegalContractSignature()
                        {
                            ContractCode = contractMapping.Value,
                            IsSigned = gdprContract.IsSigned,
                            Language = contractCulture.TwoLetterISOLanguageName,
                            Version = 1,
                        });
                    }
                }
            }

            return legalContractSignatures;
        }


        public Aruba.Business.ReadModel.LegalContractSignature AddContractSignature(Aruba.Business.DTO.LegalContractSignatureInternal contractSignature, string createdBy)
        {
            var utcNow = DateTime.UtcNow;

            var contractSignatureIDPar = new ObjectParameter("ContractSignatureID", typeof(int));

            dalCommSys.Context.InsertContractSignature(
                contractSignature.ContractCode,
                contractSignature.CustomerCode,
                contractSignature.OrderCode,
                contractSignature.SignedOnUTC,
                contractSignature.IsSigned,
                contractSignature.SignatureIPAddress,
                contractSignature.SignatureName,
                contractSignature.SignatureEmail,
                contractSignature.Language,
                utcNow,
                createdBy,
                contractSignatureIDPar);

            return new Aruba.Business.ReadModel.LegalContractSignature()
            {
                //ContractSignatureID = (int)contractSignatureID.Value,
                ContractCode = contractSignature.ContractCode,
                CustomerCode = contractSignature.CustomerCode,
                SignedOnUtc = utcNow,
                IsSigned = contractSignature.IsSigned,
                SignatureIPAddress = contractSignature.SignatureIPAddress,
                SignatureName = contractSignature.SignatureName,
                OrderCode = contractSignature.OrderCode
            };
        }

        public void SetGDPRContractsConsensus(SetGDPRContractsConsensusRequest request)
        {
            ServiceManager sm = new ServiceManager();
            var gDPRService = sm.GetGDPRService();

            var requestDto = new ContractsConsensus()
            {
                IPAddress = request.IPAddress,
                Operator = request.Operator, 
                ReferenceId = request.ReferenceId, 
                ServiceCode = request.ServiceCode,  
                Details = request.Details == null ? null :
                    request.Details.Select(d => new ContractsConsensusDetail()
                    {
                        ChannelType = (ContractsConsensusChannelType)Enum.Parse(typeof(ContractsConsensusChannelType), d.ChannelType.ToString()),
                        Consensus = d.Consensus, 
                        ContractId = d.ContractId, 
                    }).ToArray(),
                ReferenceType = (ContractsConsensusReferenceType)Enum.Parse(typeof(ContractsConsensusReferenceType), request.ReferenceType.ToString())
            };

            var setContractResponse = gDPRService.SetContractsConsensus(requestDto);

            if (!setContractResponse.Success)
            {
                throw new WorkflowOperationException(MessageCodesContract.ERR_SET_GDPR_LEGAL_CONTRACTS_CONSENSUS_FAILED.AddPar(setContractResponse.ResultCode), new Exception(setContractResponse.ResultMessage));
            }
        }

        public Aruba.Business.ReadModel.LegalContractSignature AddContractSignature(Aruba.Business.DTO.LegalContractSignatureInternal contractSignature, string createdBy, out int contractSignatureID)
        {
            var utcNow = DateTime.UtcNow;

            var contractSignatureIDPar = new ObjectParameter("ContractSignatureID", typeof(int));

            dalCommSys.Context.InsertContractSignature(
                contractSignature.ContractCode,
                contractSignature.CustomerCode,
                contractSignature.OrderCode,
                contractSignature.SignedOnUTC,
                contractSignature.IsSigned,
                contractSignature.SignatureIPAddress,
                contractSignature.SignatureName,
                contractSignature.SignatureEmail,
                contractSignature.Language,
                utcNow,
                createdBy,
                contractSignatureIDPar);

            contractSignatureID = (int)contractSignatureIDPar.Value;

            return new Aruba.Business.ReadModel.LegalContractSignature()
            {
                //ContractSignatureID = (int)contractSignatureID.Value,
                ContractCode = contractSignature.ContractCode,
                CustomerCode = contractSignature.CustomerCode,
                SignedOnUtc = utcNow,
                IsSigned = contractSignature.IsSigned,
                SignatureIPAddress = contractSignature.SignatureIPAddress,
                SignatureName = contractSignature.SignatureName,
                OrderCode = contractSignature.OrderCode
            };
        }


        public List<Aruba.Business.ReadModel.LegalContractSignature> AddContractSignatures(List<DTO.LegalContractSignatureInternal> contractSignatures, out List<int> contractSignatureIDs)
        {
            contractSignatureIDs = new List<int>();
            List<Aruba.Business.ReadModel.LegalContractSignature> result = new List<Aruba.Business.ReadModel.LegalContractSignature>();

            if (contractSignatures == null || contractSignatures.Count == 0)
                return null;

            using (var dbContextTransaction = dalCommSys.Context.Database.BeginTransaction())
            {
                List<string> requiredContractCodes = new List<string>();

                List<string> products = new List<string>();
                List<string> operations = new List<string>();
                foreach (var contractSignature in contractSignatures)
                {
                    if (contractSignature.OrderProducts != null && contractSignature.OrderProducts.Count > 0)
                        products.AddRange(contractSignature.OrderProducts);

                    if (contractSignature.Operations != null && contractSignature.Operations.Count > 0)
                        operations.AddRange(contractSignature.Operations);
                }

                if (products.Count > 0)
                    requiredContractCodes.AddRange(
                        GetLegalContractsForProducts(contractSignatures.First().CompanyCode, products.Distinct().ToList())
                        .Select(c => c.ContractCode));

                if (operations.Count > 0)
                    requiredContractCodes.AddRange(
                        GetLegalContractsForOperations(contractSignatures.First().CompanyCode, operations.Distinct().ToList())
                        .Select(c => c.ContractCode));

                var signaturesToAdd = contractSignatures.Where(c => requiredContractCodes.Contains(c.ContractCode)) // check there are no unrequired contract
                    .GroupBy(c => c.ContractCode) // Check there are no duplicated contracts
                    .Select(g => g.Any(c => c.IsSigned) ? g.First(c => c.IsSigned) : g.First());

                foreach (var item in signaturesToAdd)
                {

                    int contractSignatureID = 0;
                    result.Add(AddContractSignature(item, UserContext.UserName, out contractSignatureID));
                    contractSignatureIDs.Add(contractSignatureID);

                    if (item.OrderProducts != null && item.OrderProducts.Count > 0)
                    {
                        var productContractIDs = GetLegalContractProductIDs(item.CompanyCode, item.OrderProducts);
                        foreach (var productContractID in productContractIDs)
                        {
                            InsertContractSignatureRelation(contractSignatureID, productContractID, null);
                        }
                    }
                    else if (item.Operations != null && item.Operations.Count > 0)
                    {
                        var operationContractIDs = GetLegalContractOperationIDs(item.CompanyCode, item.Operations);
                        foreach (var operationContractID in operationContractIDs)
                        {
                            InsertContractSignatureRelation(contractSignatureID, operationContractID, null);
                        }
                    }
                }

                dbContextTransaction.Commit();
                return result;
            }
        }

        public void InsertContractSignatureRelation(int contractSignatureID, int? productContractID, int? operationContractID)
        {
            dalCommSys.Context.InsertContractSignatureRelations(contractSignatureID, productContractID, operationContractID);
        }


        public void DeleteContractSignature(int contractSignatureID)
        {
            dalCommSys.Context.DeleteContractSignature(contractSignatureID);
        }

        private List<int> GetLegalContractProductIDs(string companyCode, List<string> productCodes = null)
        {
            string products = String.Join(",", productCodes);

            return dalCommSys.Context.GetLegalContractsForProducts(companyCode, products)
                .GroupBy(p => p.ProductContractID)
                .Select(p => p.FirstOrDefault().ProductContractID).ToList();
        }


        private List<int> GetLegalContractOperationIDs(string companyCode, List<string> operationCodes = null)
        {
            string operations = String.Join(",", operationCodes);

            return dalCommSys.Context.GetLegalContractsForOperations(companyCode, operations)
                .GroupBy(p => p.OperationContractID)
                .Select(p => p.FirstOrDefault().OperationContractID).ToList();
        }


        private List<LegalContract> GetLegalContractsForProducts(string companyCode, List<string> productCodes = null)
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

        public void AddLegalContractSignature(LegalContractSignatureInternal contractSignature)
        {
            dalCommSys.Context.AddLegalContractSignature(
                contractSignature.IdLoginTechnorail,
                contractSignature.IdAnagraficaTechnorail,
                contractSignature.ContractCode,
                contractSignature.Language,
                contractSignature.Version,
                contractSignature.IsSigned,
                contractSignature.SignatureIPAddress,
                contractSignature.SignatureName,
                contractSignature.SignatureEmail,
                UserContext.UserName);
        }

    }
}
