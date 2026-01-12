using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Enums = Aruba.Business.ReadModel.Enums;
using System;
using Aruba.Business.ReadModel;
using Aruba.Config.Entities;
using System.Collections.Generic;
using Aruba.Config;
using Aruba.Technorail.DAL;
using System.Linq;
using Aruba.Interfaces.Common;
using Aruba.Business.ReadModel.Enums;
using System.Data.SqlClient;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract
{
    public class CommercialContractSAPValidator
    {
        private readonly TECHNO_COMM_ReadModelInterface readModelInterface;

        private readonly CUST_ReadModelInterface custReadModelInterface;

        private ArubaTechnorailDAL technorailDal = new ArubaTechnorailDAL();

        private readonly SAPHelpers SAPHelpers = new SAPHelpers();

        private SAPDataMappingHelper SAPDataMappingHelper;

        private DTO.CommercialContractFromSAPDefaultValues SAPDefaultValues = new DTO.CommercialContractFromSAPDefaultValues();

        public CommercialContractSAPValidator(UserContext userContext)
        {
            readModelInterface = new TECHNO_COMM_ReadModelInterface(userContext);
            custReadModelInterface = new CUST_ReadModelInterface(userContext);
            SAPDefaultValues = CommercialContractController.GetCommercialContractSAPDefaultValues(userContext);
            SAPDataMappingHelper = new SAPDataMappingHelper(readModelInterface);
        }

        public List<CommercialContractSAPValidationResult> Validate(DTO.CommercialContractFromSAP_Request data, int? idRichiesta = null)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (data == null)
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_GENERIC_INVALIDREQUEST));
                return validationResults;
            }
            string ParametriRichiesta = JsonSerializer.ObjectToString<DTO.CommercialContractFromSAP_Request>(data);

            Enums.CommercialContractFromSAPModalita metodo = SAPHelpers.GetModalitaSAP(data.modalita, ParametriRichiesta);

            ReadModel.CommercialContract contract = new ReadModel.CommercialContract();
            CommercialContractBasicInfo contractInfo = new CommercialContractBasicInfo();
            CommercialContractEvasion contractEvasionData = new CommercialContractEvasion();
            List<CommContractsSAPExportContractsData> contractSapExportData = new List<CommContractsSAPExportContractsData>();
            bool isContractExported = false;


            if (!checkModalitaSAP((int)metodo))
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_OPERAZIONE_NOT_EXIST));
                return validationResults;
            }

            if (checkContractSAPPendingRequests(data, metodo, idRichiesta))
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_HAS_PENDING_REQUESTS, true, (new object[] { data.codiceContratto })));
                return validationResults;
            }

            if (data.idContratto.GetValueOrDefault(0) == 0)
            {
                int? contractID = 0;
                if (metodo != Enums.CommercialContractFromSAPModalita.Inserimento)
                    contractID = readModelInterface.GetCommercialContractBasicInfo(SAPDataMappingHelper.getListaContrattiDiRiferimento(data.serviziContratto).FirstOrDefault()).ContractId;
                contract = readModelInterface.GetCommercialContract(contractID.GetValueOrDefault(0));
                contractInfo = readModelInterface.GetCommercialContractBasicInfo(contractID.GetValueOrDefault(0));
            }
            else
            {
                contract = readModelInterface.GetCommercialContract(data.idContratto.GetValueOrDefault(0));
                contractInfo = readModelInterface.GetCommercialContractBasicInfo(data.idContratto.GetValueOrDefault(0));

                contractSapExportData = readModelInterface.GetCommContractSAPExportContracts(idContratto: data.idContratto, isCloudServices: false);
                isContractExported = contractSapExportData != null && contractSapExportData.Count > 0;

            }

            DTO.CommercialContractFromSAP_Request contractComparison = CreateComparisonDTO(data, metodo, contract, contractInfo);

            switch ((Enums.CommercialContractFromSAPModalita)metodo)
            {
                case Enums.CommercialContractFromSAPModalita.Inserimento:
                    validationResults = addValidationResult(validationResults, checkContract(data, metodo, contract, contractInfo));
                    validationResults = addValidationResult(validationResults, checkAnagrafica(data, metodo));

                    validationResults = addValidationResult(validationResults, checkArticles(data, metodo, contract));
                    //validationResults = addValidationResult(validationResults, checkTipoAttivita(data, metodo));
                    validationResults = addValidationResult(validationResults, checkPriceService(data, metodo));
                    //validationResults = addValidationResult(validationResults, checkDurationMonth(data, metodo));
                    validationResults = addValidationResult(validationResults, checkExpirationDate(data, metodo));
                    validationResults = addValidationResult(validationResults, checkDataContratto(data, metodo));
                    validationResults = addValidationResult(validationResults, checkMesiDurataContratto(data, metodo));
                    validationResults = addValidationResult(validationResults, checkRinnovoTacito(data, metodo));

                    validationResults = addValidationResult(validationResults, checkPositonValidityDate(data, metodo));
                    break;
                case Enums.CommercialContractFromSAPModalita.Modifica:
                    validationResults = addValidationResult(validationResults, checkContractVersionsInvoicingOk(data));
                    validationResults = addValidationResult(validationResults, checkContract(data, metodo, contract, contractInfo));
                    validationResults = addValidationResult(validationResults, checkContractDifferences(data, contract, ParametriRichiesta));
                    
                    validationResults = addValidationResult(validationResults, checkAnagrafica(data, metodo));
                    validationResults = addValidationResult(validationResults, checkPriceService(data, metodo));
                    validationResults = addValidationResult(validationResults, checkPendigMigration(data, metodo, contractInfo));
                    validationResults = addValidationResult(validationResults, checkContractDisabled(data, metodo, contractInfo));
                    validationResults = addValidationResult(validationResults, checkIfCustomerIsChanged(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkExtendDuration(data, metodo, contractComparison));
                    validationResults = addValidationResult(validationResults, checkArticles(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkServicesItems(data, metodo, contract));
                    //validationResults = addValidationResult(validationResults, checkDurationMonth(data, metodo));
                    // validationResults = addValidationResult(validationResults, checkTipoAttivita(data, metodo));

                    validationResults = addValidationResult(validationResults, checkPositonValidityDate(data, metodo));
                    validationResults = addValidationResult(validationResults, checkExpirationDate(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkDataContratto(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkDataInizioCompetenza(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkDataScadenzaContratto(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkMesiDurataContratto(data, metodo));
                    validationResults = addValidationResult(validationResults, checkRinnovoTacito(data, metodo));
                    break;
                case Enums.CommercialContractFromSAPModalita.Disdetta:
                    validationResults = addValidationResult(validationResults, checkContract(data, metodo, contract, contractInfo));
                    validationResults = addValidationResult(validationResults, checkAnagrafica(data, metodo));
                    validationResults = addValidationResult(validationResults, checkContractDisabled(data, metodo, contractInfo));
                    validationResults = addValidationResult(validationResults, checkDataContratto(data, metodo));
                    validationResults = addValidationResult(validationResults, checkPendigMigration(data, metodo, contractInfo));
                    validationResults = addValidationResult(validationResults, checkPositonValidityDate(data, metodo));
                    break;
                case Enums.CommercialContractFromSAPModalita.Estensione:
                    validationResults = addValidationResult(validationResults, checkContract(data, metodo, contract, contractInfo));
                    validationResults = addValidationResult(validationResults, checkAnagrafica(data, metodo));
                    validationResults = addValidationResult(validationResults, checkContractDisabled(data, metodo, contractInfo));
                    validationResults = addValidationResult(validationResults, checkPendigMigration(data, metodo, contractInfo));
                    validationResults = addValidationResult(validationResults, checkActiveVersion(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkLastEvadedConfiguration(data, metodo, contract));
                    //validationResults = addValidationResult(validationResults, checkSaveOrderExpiredDate(data, metodo, contract));                    
                    //SaveOrderCommercialContractValidator Check expired date
                    validationResults = addValidationResult(validationResults, checkRenewEvasionPending(data, metodo, contractInfo));
                    validationResults = addValidationResult(validationResults, checkDataContratto(data, metodo));
                    validationResults = addValidationResult(validationResults, checkDataInizioCompetenza(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkDataScadenzaContratto(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkMesiDurataContratto(data, metodo));
                    validationResults = addValidationResult(validationResults, checkPositonValidityDate(data, metodo));
                    break;
                case Enums.CommercialContractFromSAPModalita.Subentro:
                    validationResults = addValidationResult(validationResults, checkContract(data, metodo, contract, contractInfo));
                    validationResults = addValidationResult(validationResults, checkAnagrafica(data, metodo));
                    validationResults = addValidationResult(validationResults, checkDataContratto(data, metodo));
                    validationResults = addValidationResult(validationResults, checkDataContrattoMigration(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkIDloginMigration(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkConditionsMigration(data, metodo, contractInfo));
                    validationResults = addValidationResult(validationResults, checkPendigMigration(data, metodo, contractInfo));
                    validationResults = addValidationResult(validationResults, checkPositonValidityDate(data, metodo));
                    validationResults = addValidationResult(validationResults, checkServicesItemsMigration(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkContractHeaderMigration(data, metodo, contract));
                    break;
                case Enums.CommercialContractFromSAPModalita.Evasione:

                    int? versionToEvade = (contract == null ? null : contract.ContractVersionId);
                    contractEvasionData = readModelInterface.GetCommercialContractEvasion(data.idContratto.GetValueOrDefault(0), versionToEvade);
                    validationResults = addValidationResult(validationResults, checkContract(data, metodo, contract, contractInfo));
                    validationResults = addValidationResult(validationResults, checkAnagrafica(data, metodo));

                    //validationResults = addValidationResult(validationResults, checkTipoAttivita(data, metodo));
                    validationResults = addValidationResult(validationResults, checkPositonValidityDate(data, metodo));
                    validationResults = addValidationResult(validationResults, checkEvasionVersionNotSpecified(data, metodo, contract));
                    //validationResults = addValidationResult(validationResults, checkEvasionServiceItems(data, metodo, dataEvasion));
                    validationResults = addValidationResult(validationResults, checkEvasionContractExist(data, metodo, contractEvasionData));
                    validationResults = addValidationResult(validationResults, checkEvasionArticles(data, metodo, contract));
                    //validationResults = addValidationResult(validationResults, checkEvasionServiceAllowed(data, metodo, dataEvasion, contractEvasionData));
                    //validationResults = addValidationResult(validationResults, checkEvasionPartialEvasionAllowed(data, metodo, dataEvasion, contractEvasionData));
                    validationResults = addValidationResult(validationResults, checkEvasionRenewEvasionPending(data, metodo));
                    validationResults = addValidationResult(validationResults, checkDataContratto(data, metodo));
                    validationResults = addValidationResult(validationResults, checkDataInizioCompetenza(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkArticles(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkDataScadenzaContratto(data, metodo, contract));
                    validationResults = addValidationResult(validationResults, checkMesiDurataContratto(data, metodo));
                    break;
                default:
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_IS_NULL, true, (new object[] { "modalità" })));
                    break;
            }

            return validationResults;

        }

        private List<CommercialContractSAPValidationResult> checkContractDifferences(DTO.CommercialContractFromSAP_Request data, ReadModel.CommercialContract oldContract, string parametriRichiesta)
        {
            DTO.CommercialContractUpdate newContract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractUpdate>(parametriRichiesta);

            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();
            var isEqual = false;
            if (data.serviziContratto.Any(x => x.tipoAttivita == "A") || data.serviziContratto.Any(x => x.tipoAttivita == "C"))
                return validationResults;

            if (data.serviziContratto.Any(x => x.items.Any(i => i.tipoAttivita == "A"))|| data.serviziContratto.Any(x => x.items.Any(i => i.tipoAttivita == "C")))
                return validationResults;

            isEqual =
                oldContract.CompanyId == newContract.CompanyId &&
                oldContract.BrandId == newContract.BrandId &&
                oldContract.LoginId == newContract.LoginId &&
                oldContract.ContractId == newContract.ContractId &&
                oldContract.ContractCode == newContract.ContractCode &&
                oldContract.IsDraft == newContract.IsDraft &&
                oldContract.IsDummy == newContract.IsDummy &&
                oldContract.ContractDate == newContract.ContractDate &&
                oldContract.ContractDurationMonth == newContract.ContractDurationMonth &&
                oldContract.ContractExpirationDate == newContract.ContractExpirationDate &&
                oldContract.IsAutoRenew == newContract.IsAutoRenew &&
                oldContract.RenewDurationMonth == newContract.RenewDurationMonth &&
                oldContract.PaymentTermId == newContract.PaymentTermId &&
                oldContract.OneTimePaymentTermId == newContract.OneTimePaymentTermId &&
                oldContract.BillingTypeId == newContract.BillingTypeId &&
                oldContract.SendMailToCustomer == newContract.SendMailToCustomer &&
                oldContract.IsBillingBody == newContract.IsBillingBody &&
                oldContract.BillingNote == newContract.BillingNote &&
                oldContract.IsBillingLocked == newContract.IsBillingLocked &&
                oldContract.AccountingCode == newContract.AccountingCode &&
                oldContract.SalesOperatorAddressId == newContract.SalesOperatorAddressId &&
                oldContract.OfferCode == newContract.OfferCode &&
                oldContract.ContractEmail == newContract.ContractEmail &&
                oldContract.NegotiationInProgress == newContract.NegotiationInProgress &&
                oldContract.RenewalFromCustomerArea == newContract.RenewalFromCustomerArea &&
                oldContract.IsBillingPostponed == newContract.IsBillingPostponed &&
                oldContract.IsFlexible == newContract.IsFlexible &&
                oldContract.OfferCodeCurrent == newContract.OfferCodeCurrent &&
                oldContract.IdDocumento == newContract.IdDocumento &&
                oldContract.CodiceCIG == newContract.CodiceCIG &&
                oldContract.ForcedActivationDate == newContract.ForcedActivationDate &&
                oldContract.IsBillingManually == newContract.IsBillingManually;

            if (isEqual)
            {

                foreach (var service in oldContract.ContractServices)
                {
                    var newService = newContract.ContractServices.Where(x => x.ServiceId == service.ServiceId).FirstOrDefault();
                    if (newService != null)
                    {
                        isEqual =
                            (int)service.ServiceType == (int)newService.ServiceType &&
                            service.ServiceArticleId == newService.ServiceArticleId &&
                            service.Description == newService.Description &&
                            service.PriceOneTime == newService.PriceOneTime &&
                            service.PriceMonthly == newService.PriceMonthly &&
                            service.Note == newService.Note &&
                            service.Quantity == newService.Quantity &&
                            service.HasPricesInItemsDetail == service.HasPricesInItemsDetail &&
                            service.IdPosizioneSAP == newService.IdPosizioneSAP;


                        if (isEqual)
                        {
                            foreach (var serviceItem in service.Items)
                            {
                                var newItem = newService.Items.Where(y => y.ServiceItemId == serviceItem.ServiceItemId).FirstOrDefault();
                                if (newItem != null)
                                {
                                    isEqual =
                                        serviceItem.ArticleId == newItem.ArticleId &&
                                        serviceItem.Description == newItem.Description &&
                                        serviceItem.Quantity == newItem.Quantity &&
                                        serviceItem.ProductCode == newItem.ProductCode &&
                                        serviceItem.IsBaseConfig == newItem.IsBaseConfig &&
                                        serviceItem.IsMasterServiceArticle == newItem.IsMasterServiceArticle &&
                                        serviceItem.IsDiscountArticle == newItem.IsDiscountArticle &&
                                        serviceItem.PriceOneTime == newItem.PriceOneTime &&
                                        serviceItem.PriceMonthly == newItem.PriceMonthly &&
                                        serviceItem.IdPosizioneSAP == newItem.IdPosizioneSAP &&
                                        serviceItem.ActivationDate == newItem.ActivationDate &&
                                        serviceItem.ExpirationDate == newItem.ExpirationDate &&
                                        serviceItem.IdPosizioneSAPRif == newItem.IdPosizioneSAPRif;
                                    if (!isEqual)
                                    {
                                        //if at least 1 service item is not equal, exit the loop and return false
                                        isEqual = false;
                                        break;
                                    }
                                }
                                else
                                {
                                    //if the item is new, stop the cycle and return false
                                    isEqual = false;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            isEqual = false;
                            //if at least 1 service is not equal, exit the loop and return false
                            break;
                        }
                    }
                    else
                    {
                        //if the service is new, stop the cycle and return false
                        isEqual = false;
                        break;
                    }
                }
            }
            if (isEqual)
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_CONTRACTS_CONTRACT_SAME_VERSIONS));

            return validationResults;
        }



        private List<CommercialContractSAPValidationResult> checkSaveOrderExpiredDate(DTO.CommercialContractFromSAP_Request data, CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            throw new NotImplementedException();
        }

        private List<CommercialContractSAPValidationResult> addValidationResult(List<CommercialContractSAPValidationResult> validationResultsOriginal, List<CommercialContractSAPValidationResult> validationResults)
        {
            if (validationResults.Count() > 0)
                validationResultsOriginal.AddRange(validationResults);

            return validationResultsOriginal;
        }

        private List<CommercialContractSAPValidationResult> checkAnagrafica(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (!readModelInterface.IsCustomerValid(data.idLogin))
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_CONTRACTS_CUSTOMER_DOES_NOT_HAVE_REQUIRED_DATA));
            }

            Anagrafica anagraficaByIDAnagrafica = custReadModelInterface.GetAnagraficaByIDAnagrafica(data.idAnagrafica);
            if (anagraficaByIDAnagrafica == null)
            {
                //id anagrafica non esiste
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_IDANAGRAFICA_DOES_NOT_EXIST, true, (new object[] { data.idAnagrafica })));
            }

            GetAnagraficaByLoginIdResult anagraficaByLoginId = custReadModelInterface.GetAnagraficaByLoginId(data.idLogin);
            if (anagraficaByLoginId == null)
            {
                //id login non esiste
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_IDLOGIN_DOES_NOT_EXIST, true, (new object[] { data.login })));
            }
            else
            {
                if (data.idAnagrafica != anagraficaByLoginId.IDAnagrafica)
                {
                    //idAnagrafica passato dal json(legacyRegistryId) non corrisponde con idAnagrafica preso dal usp GetAnagraficaByLoginId(che prende con il legacyLogin)
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_LOGIN_IDANAGRAFICA_DOES_NOT_MATCH, true, (new object[] { data.login })));
                }
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkRinnovoTacito(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (data.rinnovoTacito.GetValueOrDefault(false) && data.durataRinnovoTacito.GetValueOrDefault(0) <= 0)
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_AUTORENEW_DATA_NOT_MATCH, true, (new object[] { data.rinnovoTacito, data.durataRinnovoTacito })));
            }

            if (!data.rinnovoTacito.GetValueOrDefault(false) && data.durataRinnovoTacito.GetValueOrDefault(0) > 0)
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_AUTORENEW_DATA_NOT_MATCH, true, (new object[] { data.rinnovoTacito, data.durataRinnovoTacito })));
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkExtendDuration(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, DTO.CommercialContractFromSAP_Request contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (SameVersions(contract, data) && contract.mesiDurataContratto != data.mesiDurataContratto)
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_CONTRACTS_COMMCONTRACT_USE_EXTEND_DURATION));
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkContract(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract, CommercialContractBasicInfo contractInfo)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (String.IsNullOrEmpty(data.codiceContratto))
            {
                //non esiste il codice contratto 
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_IS_NULL, true, (new object[] { "codiceContratto" })));
            }
            else if (metodo == Enums.CommercialContractFromSAPModalita.Inserimento)
            {
                if (!readModelInterface.IsCommercialContractCodeUnique(data.codiceContratto, data.idContratto))
                    //esite già un nome contratto uguale al codiceContratto
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_CONTRACTS_CONTRACT_CODE_IS_NOT_UNIQUE));
            }

            if (data.idContratto.GetValueOrDefault(0) > 0 && metodo != Enums.CommercialContractFromSAPModalita.Inserimento && metodo != Enums.CommercialContractFromSAPModalita.Subentro)
            {
                //ReadModel.CommercialContract contract = readModelInterface.GetCommercialContract((int)data.idContratto);
                //CommercialContractBasicInfo contractInfo = readModelInterface.GetCommercialContractBasicInfo(data.idContratto.Value);
                if (contractInfo != null)
                {
                    if (contractInfo.ContractCode != data.codiceContratto)
                    {
                        //coppia idContratto e codiceContratto non corrispondono
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_IDCONTRATTO_CODICECONTRATTO_DATA_NOT_MATCH, true, (new object[] { contractInfo.ContractCode })));
                    }
                }
                else
                {
                    //idcontratto non esiste
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_IDCONTRATTO_DOES_NOT_EXIST, true, (new object[] { data.idContratto.ToString() })));
                }
            }
            else if (data.idContratto.GetValueOrDefault(0) > 0 && metodo == Enums.CommercialContractFromSAPModalita.Inserimento)
            {
                //in inserimento idContratto is not allowed 
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_NOT_ALLOWED_FOR_MODE, true, (new object[] { "idContratto", metodo.ToString() })));
            }
            else if (data.idContratto.GetValueOrDefault(0) == 0 && metodo != Enums.CommercialContractFromSAPModalita.Inserimento && metodo != Enums.CommercialContractFromSAPModalita.Subentro)
            {
                //idcontratto vuoto
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_IS_NULL, true, (new object[] { "idContratto" })));
            }
            else if (metodo == Enums.CommercialContractFromSAPModalita.Subentro && (contract == null || contractInfo == null))
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_IS_NULL, true, (new object[] { "codiceContratto" })));
            }

            return validationResults;
        }
   
        private List<CommercialContractSAPValidationResult> checkContractVersionsInvoicingOk(DTO.CommercialContractFromSAP_Request data)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();
            List<CommercialContractInvoicingOkVersion> invoicingOkVersions = readModelInterface.GetCommercialContractInvoicingOkVersions(data.idContratto.Value);
            if (invoicingOkVersions != null && invoicingOkVersions.Count > 0)
            {
                //non tutte le versioni hanno il flag IsInvoicingDepartmentOK a 1
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_VERSIONS_INVOICING_DEP, true, (new object[] { string.Join(",", invoicingOkVersions.Select(v => v.VersionId.ToString())) })));
            }
            
            return validationResults;
        }
        private List<CommercialContractSAPValidationResult> checkConditionsMigration(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContractBasicInfo contractInfo)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (contractInfo != null)
            {
                if (!contractInfo.IsDisabled)
                {
                    ReadModel.CommercialContractMigrationConditions migrationConditions = readModelInterface.GetCommercialContractMigrationConditions(contractInfo.ContractId);

                    if (migrationConditions != null)
                    {
                        if (migrationConditions.ContractsToEvade.Any())
                        {
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_NOTFULLYEVADED, true, (new object[] { string.Join(", ", migrationConditions.ContractsToEvade) })));
                        }
                    }
                }
                else
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTDISABLED));
                }
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkIDloginMigration(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (contract != null)
            {
                if (data.idLogin == contract.LoginId)
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_LOGINNOTCHANGED));
                }
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkServicesItemsMigration(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (contract != null)
            {
                var serviceDescription = "";
                var itemDescription = "";

                foreach (DTO.ServizioContrattoDettaglio servizio in data.serviziContratto)
                {
                    serviceDescription = String.Format("( idArticolo:{0}) - posizioneContrattoDiRiferimento:{1}", servizio.idArticolo.ToString(), servizio.posizioneContrattoDiRiferimento);

                    if (contract.ContractCode == servizio.contrattoDiRiferimento)
                    {
                        if (!contract.ContractServices.Any(x => x.IdPosizioneSAP == servizio.posizioneContrattoDiRiferimento) || contract.ContractCode != servizio.contrattoDiRiferimento)
                        {
                            //il servizio non esiste nel contratto originale
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_DOES_NOT_EXIST, true, (new object[] { "In orginal contract service ", serviceDescription })));
                        }

                        //ciclo per item
                        foreach (DTO.ItemDettaglio item in servizio.items)
                        {
                            itemDescription = String.Format("( idArticolo:{0}) - posizioneContrattoDiRiferimento:{1}", item.idArticolo.ToString(), item.posizioneContrattoDiRiferimento);

                            if (contract.ContractCode == item.contrattoDiRiferimento)
                            {
                                if (!contract.ContractServices.Any(x => x.Items.Any(i => i.IdPosizioneSAP == item.posizioneContrattoDiRiferimento)))
                                {
                                    //l'item non esiste nel contratto originale
                                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_DOES_NOT_EXIST, true, (new object[] { "in original contract, item ", itemDescription })));
                                }
                            }
                            else
                            {
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_DOES_NOT_EXIST, true, (new object[] { "contract(" + contract.ContractCode + ") not match, item ", itemDescription })));
                            }
                        }
                    }
                    else
                    {
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_DOES_NOT_EXIST, true, (new object[] { "contract(" + contract.ContractCode + ") not macth, service ", serviceDescription })));
                    }
                }

                foreach (CommercialContractService servizio in contract.ContractServices.Where(x => x.ServiceType != CommercialContractServiceType.Sconto))
                {
                    serviceDescription = String.Format("( idArticolo:{0}) - posizioneContrattoDiRiferimento:{1}", servizio.ServiceArticleId.ToString(), servizio.IdPosizioneSAP);

                    if (data.serviziContratto.Any(x => x.posizioneContrattoDiRiferimento == servizio.IdPosizioneSAP && x.contrattoDiRiferimento == contract.ContractCode))
                    {
                        if (!data.serviziContratto.Any(x => x.posizioneContrattoDiRiferimento == servizio.IdPosizioneSAP && x.prezzoMensile.GetValueOrDefault(0) == servizio.PriceMonthly.GetValueOrDefault(0) && x.prezzoUnaTantum.GetValueOrDefault(0) == servizio.PriceOneTime.GetValueOrDefault(0)))
                        {
                            //il servizio ha i prezzi variati dall'utima revisione del contratto
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_PRICE_MUST_BE_EQUAL_LAST_CONTRACT_VERSION, true, (new object[] { "Service ", serviceDescription })));
                        }
                    }
                    else
                    {
                        //servizio inesistente su tracciato SAP
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_DOES_NOT_EXIST, true, (new object[] { "in data request from SAP, service ", serviceDescription })));
                    }

                    //ciclo per item
                    foreach (CommercialContractServiceItem item in servizio.Items.Where(i => i.ArticleId.HasValue && i.IsDiscountArticle == false))
                    {

                        itemDescription = String.Format("( idArticolo:{0}) - posizioneContrattoDiRiferimento:{1}", item.ArticleId.ToString(), item.IdPosizioneSAP);

                        if (data.serviziContratto.Any(x => x.items.Any(i => i.posizioneContrattoDiRiferimento == item.IdPosizioneSAP && i.contrattoDiRiferimento == contract.ContractCode)))
                        {

                            if (!data.serviziContratto.Any(x => x.items.Any(i => i.posizioneContrattoDiRiferimento == item.IdPosizioneSAP && i.prezzoMensile.GetValueOrDefault(0) == item.PriceMonthly.GetValueOrDefault(0) && i.prezzoUnaTantum.GetValueOrDefault(0) == item.PriceOneTime.GetValueOrDefault(0))))
                            {
                                //item ha i prezzi variati dall'utima revisione del contratto
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_PRICE_MUST_BE_EQUAL_LAST_CONTRACT_VERSION, true, (new object[] { "Item ", itemDescription })));
                            }
                        }
                        else
                        {
                            //item inesistente su tracciato SAP
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_DOES_NOT_EXIST, true, (new object[] { "in data request from SAP, item ", itemDescription })));
                        }
                    }
                }
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkServicesItems(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (contract != null)
            {
                var serviceDescription = "";
                var itemDescription = "";

                foreach (DTO.ServizioContrattoDettaglio servizio in data.serviziContratto.Where(x => x.tipoAttivita != "C")) //escludo quelli nuovi
                {
                    serviceDescription = String.Format("( idArticolo:{0}) - posizioneSAP:{1}", servizio.idArticolo.ToString(), servizio.posizioneSAP);

                    if (!contract.ContractServices.Any(x => x.IdPosizioneSAP == servizio.posizioneSAP))
                    {
                        //il servizio non esiste nel contratto originale
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_DOES_NOT_EXIST, true, (new object[] { "in original contract, service ", serviceDescription })));
                    }
                    else
                    {
                        if (contract.ContractServices.Any(x => x.IdPosizioneSAP == servizio.posizioneSAP && servizio.tipoAttivita == "D" && !servizio.dataFineValidita.HasValue))
                        {
                            //errore downgrade senza data fine validità
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_TIPOATTIVITA_DATA_NOT_VALID, true, (new object[] { "Service ", serviceDescription, "D", "dataFineValidita" })));
                        }
                        else if (contract.ContractServices.Any(x => x.IdPosizioneSAP == servizio.posizioneSAP && servizio.tipoAttivita == "A" && !servizio.dataInizioValidita.HasValue))
                        {
                            //errore attivazione senza data inizio validità
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_TIPOATTIVITA_DATA_NOT_VALID, true, (new object[] { "Service ", serviceDescription, "D", "dataInizioValidita" })));
                        }
                    }

                    //ciclo per item
                    foreach (DTO.ItemDettaglio item in servizio.items.Where(x => x.tipoAttivita != "C"))
                    {
                        itemDescription = String.Format("( idArticolo:{0}) - posizioneSAP:{1}", item.idArticolo.ToString(), item.posizioneSAP);

                        //TODO DA VERIFICARE PER IL SERVIZIO
                        if (contract.ContractServices.Any(x => x.Items.Any(i => i.IdPosizioneSAP == item.posizioneSAP && (item.prezzoMensile.GetValueOrDefault(0) != i.PriceMonthly.GetValueOrDefault(0) || item.prezzoUnaTantum.GetValueOrDefault(0) != i.PriceOneTime.GetValueOrDefault(0)) && item.tipoAttivita != "M" && item.tipoAttivita != "D")))
                        {
                            //item ha i prezzi variati dall'utima revisione del contratto
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_PRICE_MUST_BE_EQUAL_LAST_CONTRACT_VERSION, true, (new object[] { "Item ", itemDescription })));
                        }


                        if (!contract.ContractServices.Any(x => x.Items.Any(i => i.Quantity == item.quantita)) && item.tipoAttivita != "M" && item.tipoAttivita != "D")
                        {
                            //item ha quantità diversa dall'ultima revisione del contratto
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_QUANTITY_MUST_BE_EQUAL_LAST_CONTRACT_VERSION, true, (new object[] { "Item ", itemDescription })));
                        }


                        if (!contract.ContractServices.Any(x => x.Items.Any(i => i.IdPosizioneSAP == item.posizioneSAP)))
                        {
                            //l'item non esiste nel contratto originale
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_DOES_NOT_EXIST, true, (new object[] { "in original contract, item ", itemDescription })));
                        }
                        else if (contract.ContractServices.Any(x => x.Items.Any(i => i.IdPosizioneSAP == item.posizioneSAP && item.tipoAttivita == "D" && !item.dataFineValidita.HasValue)))
                        {
                            //errore downgrade senza data fine validità
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_TIPOATTIVITA_DATA_NOT_VALID, true, (new object[] { "Item ", itemDescription, "D", "dataFineValidita" })));
                        }
                        else if (contract.ContractServices.Any(x => x.Items.Any(i => i.IdPosizioneSAP == item.posizioneSAP && item.tipoAttivita == "A" && !item.dataInizioValidita.HasValue)))
                        {
                            //errore attivazione senza data inizio validità
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_TIPOATTIVITA_DATA_NOT_VALID, true, (new object[] { "Item ", itemDescription, "A", "dataInizioValidita" })));
                        }
                    }
                }

                foreach (CommercialContractService servizio in contract.ContractServices.Where(x => x.ServiceType != CommercialContractServiceType.Sconto))
                {
                    serviceDescription = String.Format("( idArticolo:{0}) - posizioneSAP:{1}", servizio.ServiceArticleId.ToString(), servizio.IdPosizioneSAP);

                    if (!data.serviziContratto.Any(x => x.posizioneSAP == servizio.IdPosizioneSAP))
                    {
                        //servizio inesistente su tracciato SAP
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_DOES_NOT_EXIST, true, (new object[] { "in request data from SAP, service ", serviceDescription })));
                    }

                    //ciclo per item
                    foreach (CommercialContractServiceItem item in servizio.Items.Where(i => i.ArticleId.HasValue && i.IsDiscountArticle == false))
                    {

                        itemDescription = String.Format("( idArticolo:{0}) - posizioneSAP:{1}", item.ArticleId.ToString(), item.IdPosizioneSAP);

                        if (!data.serviziContratto.Any(x => x.items.Any(i => i.posizioneSAP == item.IdPosizioneSAP)))
                        {
                            //item inesistente su tracciato SAP
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_DOES_NOT_EXIST, true, (new object[] { "in request data from SAP, item ", itemDescription })));
                        }
                    }
                }
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkContractHeaderMigration(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (contract != null)
            {
                /* if (data.dataInizioCompetenza != contract.ContractEffectiveDate)
                 {
                     validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_MUST_BE_EQUAL_LAST_CONTRACT_VERSION, true, (new object[] { "dataInizioCompetenza", contract.ContractEffectiveDate })));
                 }

                 if (data.dataScadenzaContratto != contract.ContractExpirationDate)
                 {
                     validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_MUST_BE_EQUAL_LAST_CONTRACT_VERSION, true, (new object[] { "dataScadenzaContratto", contract.ContractExpirationDate })));
                 }
                */

                if (data.mesiDurataContratto != contract.ContractDurationMonth)
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_MUST_BE_EQUAL_LAST_CONTRACT_VERSION, true, (new object[] { "mesiDurataContratto", contract.ContractDurationMonth })));
                }

                if (data.rinnovoTacito.GetValueOrDefault(false) != contract.IsAutoRenew.GetValueOrDefault(false))
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_MUST_BE_EQUAL_LAST_CONTRACT_VERSION, true, (new object[] { "rinnovoTacito", contract.IsAutoRenew })));
                }

                if (data.durataRinnovoTacito.GetValueOrDefault(0) != contract.RenewDurationMonth.GetValueOrDefault(0))
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_MUST_BE_EQUAL_LAST_CONTRACT_VERSION, true, (new object[] { "durataRinnovoTacito", contract.RenewDurationMonth })));
                }
            }
            else
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_CONTRACT_DOES_NOT_EXIST, true, (new object[] { "" })));
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkDataContrattoMigration(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            var descriptionError = "";
            if (contract != null && data.dataContratto.HasValue)
            {
                if (data.dataContratto < contract.ContractEffectiveDate)
                {
                    descriptionError = String.Format("is less than ContractEffectiveDate({0})", contract.ContractEffectiveDate);
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_CONTRACTDATE_NOT_VALID, true, (new object[] { data.dataContratto, descriptionError })));
                }
                //if (data.dataContratto > contract.ContractExpirationDate.Value.AddDays(1) && contract.IsAutoRenew.GetValueOrDefault(false))
                //{
                //    descriptionError = String.Format("is greater than ContractExpirationDate+1({0})", contract.ContractExpirationDate.Value.AddDays(1));
                //    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_CONTRACTDATE_NOT_VALID, true, (new object[] { data.dataContratto, descriptionError })));
                //}
                //else if (data.dataContratto > contract.ContractExpirationDate && !contract.IsAutoRenew.GetValueOrDefault(false))
                //{
                //    descriptionError = String.Format("is greater than ContractExpirationDate({0})", contract.ContractExpirationDate);
                //    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_CONTRACTDATE_NOT_VALID, true, (new object[] { data.dataContratto, descriptionError })));
                //}
            }
            else if (contract != null && !data.dataContratto.HasValue)
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_IS_NULL, true, (new object[] { "dataContratto" })));
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkPendigMigration(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContractBasicInfo contractInfo)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (contractInfo != null)
            {
                if (contractInfo.HasPendingMigration)
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTMIGRATIONPENDING));
                }
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkContractDisabled(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContractBasicInfo contractInfo)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (contractInfo != null)
            {
                if (contractInfo.IsDisabled)
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTDISABLED));
                }
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkIfCustomerIsChanged(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            //var contract = readModelInterface.GetCommercialContract(data.idContratto.Value);
            if (contract != null)
            {

                if (!contract.IsHeaderModificable && (contract.LoginId != data.idLogin || contract.ContractCode != data.codiceContratto))
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_CONTRACTS_COMMCONTRACT_IS_ACTIVE));
                }
            }

            return validationResults;

        }

        private List<CommercialContractSAPValidationResult> checkArticles(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {

            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            DateTime? DataInizioContratto = null;
            DateTime? DataFineContratto = null;

            if (contract != null)
            {

                if (contract.ContractEffectiveDate.HasValue)
                    DataInizioContratto = (contract.ContractEffectiveDate.Value <= data.dataInizioCompetenza) ? contract.ContractEffectiveDate.Value : data.dataInizioCompetenza;

                if (contract.ContractExpirationDate.HasValue)
                    DataFineContratto = (contract.ContractExpirationDate.Value >= data.dataScadenzaContratto) ? contract.ContractExpirationDate.Value : data.dataScadenzaContratto;
            }

            if (data.testi != null && data.testi.Count > 0)
            {

                foreach (DTO.TestiContrattoDettaglio testo in data.testi)
                {
                    var testiDescription = "";
                    var idxService = 0;
                    testiDescription = String.Format("({0}) - {1}", idxService, String.IsNullOrWhiteSpace(testo.idTesto) ? String.Empty : testo.idTesto);
                    if (String.IsNullOrWhiteSpace(testo.idTesto) && !testo.idTesto.Contains("Z9MA"))
                    {
                        //se non vuoto e esiste id="Z9MA" 
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "idTesto", "Testi", testiDescription })));
                    }
                    if (String.IsNullOrWhiteSpace(testo.numeroPosizione))
                    {
                        //la position non esiste nel modello
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "numeroPosizione", "Testi", testiDescription })));
                    }
                }
            }
            if (data.serviziContratto != null && data.serviziContratto.Count > 0)
            {
                var servicesArticleID = String.Join(",", data.serviziContratto.Select(x => x.idArticolo).Distinct().OrderBy(x => x).ToList());
                var itemsArticleID = String.Join(",", data.serviziContratto.Where(s => s.idArticolo > 0 && s.items != null && s.items.Count > 0).SelectMany(x => x.items.Select(itemx => new { Itemy = itemx })).Select(itemp => itemp.Itemy.idArticolo).Distinct().OrderBy(x => x).ToList());
                var listOfArticleID = servicesArticleID + "," + itemsArticleID;
                var listArticles = technorailDal.ArubaTechnorailContext.USP_Articoli_GetDescrizione(listOfArticleID.ToString()).ToList();

                var serviceDescription = "";
                var itemDescription = "";
                var idxService = 0;
                var idxItem = 0;
                //"{0} position: {1} - Validity Date value not admitted for requested OperationType ({2} {3})"
                // "Field {0} not exists for {1} -> {2}
                foreach (DTO.ServizioContrattoDettaglio servizio in data.serviziContratto)
                {
                    //"{0} position: {1} - Validity Date value not admitted for requested OperationType ({2} {3})
                    serviceDescription = String.Format("Servizio Position ({0}) - Articolo ({1}) - Descrizione: ({2})", servizio.posizioneSAP, servizio.idArticolo.ToString(), String.IsNullOrWhiteSpace(servizio.descrizione) ? String.Empty : servizio.descrizione);

                    if (!listArticles.Any(x => x.IDArticolo == servizio.idArticolo))
                        //servizio non esiste "{0} {1} does not exist."
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_DOES_NOT_EXIST, true, (new object[] { "serviziContratto", serviceDescription })));

                    if (servizio.posizioneSAP <= 0)
                    {
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "posizioneSAP", "Service", serviceDescription })));
                    }

                    if (servizio.quantita != 1)
                    {
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_QUANTITY_VALUE_NOT_VALID, true, (new object[] { serviceDescription, servizio.quantita.ToString() })));
                    }

                    if (servizio.idArticolo <= 0)
                    {
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "idArticolo", "Service", serviceDescription })));
                    }
                    if (servizio.tipoServizio != 1 && servizio.tipoServizio != 4 && servizio.tipoServizio != 3)// verificare 1-4-sconto
                    {
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "tipoServizio", "Service", serviceDescription })));
                    }
                    if (String.IsNullOrWhiteSpace(servizio.codiceMaterialeSAP))
                    {
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "codiceMaterialeSAP", "Service", serviceDescription })));
                    }
                    if (String.IsNullOrWhiteSpace(servizio.descrizione))
                    {
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "descrizione", "Service", serviceDescription })));
                    }

                    /*if (metodo == Enums.CommercialContractFromSAPModalita.Evasione && !servizio.dataInizioValidita.HasValue) 
                    {
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "dataInizioValidita", "Service", serviceDescription })));
                    }*/

                    if (metodo == Enums.CommercialContractFromSAPModalita.Modifica && servizio.dataInizioValidita.HasValue && DataInizioContratto.HasValue && DataFineContratto.HasValue && (servizio.dataInizioValidita < DataInizioContratto || servizio.dataInizioValidita > DataFineContratto))
                    {
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_VALUE_NOT_VALID, true, (new object[] { "dataInizioValidita", "Service", serviceDescription })));
                    }

                    if (metodo == Enums.CommercialContractFromSAPModalita.Modifica && servizio.dataFineValidita.HasValue && DataInizioContratto.HasValue && DataFineContratto.HasValue && (servizio.dataFineValidita < DataInizioContratto || servizio.dataFineValidita > DataFineContratto))
                    {
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_VALUE_NOT_VALID, true, (new object[] { "dataFineValidita", "Service", serviceDescription })));
                    }

                    if (servizio.items != null && servizio.items.Count() > 0)
                    {

                        idxItem = 0;

                        foreach (DTO.ItemDettaglio item in servizio.items)
                        {
                            itemDescription = String.Format("({0}) - {1} - {2} - Posizione {3}", idxItem, item.idArticolo.ToString(), String.IsNullOrWhiteSpace(item.descrizione) ? String.Empty : item.descrizione, item.posizioneSAP);

                            if (!listArticles.Any(x => x.IDArticolo == item.idArticolo))
                                //validationResults.Add(new ValidationResult(data.GetType().UnderlyingSystemType.FullName, "item " + item.idArticolo.ToString() + " non esiste", -1, 5));
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_DOES_NOT_EXIST, true, (new object[] { "items ", itemDescription })));

                            if (String.IsNullOrWhiteSpace(item.codiceMaterialeSAP))
                            {
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "codiceMaterialeSAP", "Item", itemDescription })));
                            }
                            if (item.posizioneSAP <= 0)
                            {
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "posizioneSAP", "Item", itemDescription })));
                            }
                            if (item.idArticolo <= 0)
                            {
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "idArticolo", "Item", itemDescription })));
                            }

                            if (item.quantita <= 0)
                            {
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "quantità", "Item", itemDescription })));
                            }

                            if (String.IsNullOrWhiteSpace(item.descrizione))
                            {
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_DOES_NOT_EXIST, true, (new object[] { "descrizione", "Item", itemDescription })));
                            }

                            if (metodo == Enums.CommercialContractFromSAPModalita.Modifica && item.dataInizioValidita.HasValue && DataInizioContratto.HasValue && DataFineContratto.HasValue && (item.dataInizioValidita < DataInizioContratto || item.dataInizioValidita > DataFineContratto))
                            {
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_VALUE_NOT_VALID, true, (new object[] { "dataInizioValidita", "Item", itemDescription })));
                            }

                            if (metodo == Enums.CommercialContractFromSAPModalita.Modifica && item.dataFineValidita.HasValue && DataInizioContratto.HasValue && DataFineContratto.HasValue && (item.dataFineValidita < DataInizioContratto || item.dataFineValidita > DataFineContratto))
                            {
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_OR_ITEM_FIELD_VALUE_NOT_VALID, true, (new object[] { "dataFineValidita", "Item", itemDescription })));
                            }

                            idxItem++;
                        }
                    }
                    else
                    {
                        //non esistono gli items del servizio
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_ITEMS_LIST_IS_EMPTY, true, (new object[] { serviceDescription })));
                    }

                    idxService++;
                }
            }
            else
            {
                //non esistono i servizi
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_LIST_IS_EMPTY));
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkPriceService(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo)
        {

            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            //-Aggiunere riferimento a Posizione su errore
            //-Rivedere il caso: !servizio.prezziSulDettaglioPresenti

            foreach (DTO.ServizioContrattoDettaglio servizio in data.serviziContratto)
            {
                if (servizio.tipoAttivita != "D")
                {
                    string serviceDescription = String.Format("{0} - {1} - {2}", servizio.idArticolo.ToString(), String.IsNullOrWhiteSpace(servizio.descrizione) ? String.Empty : servizio.descrizione, servizio.posizioneSAP);

                    //if (servizio.prezzoUnaTantum.GetValueOrDefault(0) <= 0 && servizio.prezzoMensile.GetValueOrDefault(0) <= 0)
                    //{
                    //    //((helpers.isEmpty(service.PriceOneTime) && helpers.isEmpty(service.PriceMonthly)) || (!((!helpers.isEmpty(service.PriceOneTime) && servicePriceOneTime > 0) || (!helpers.isEmpty(service.PriceMonthly) && servicePriceMonthly > 0)))))
                    //    //"Il prezzo (ricorrente o una tantum) del servizo " + servizio.descrizione + " deve essere maggiore di 0"
                    //    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_PRICE_MUST_BE_POSITIVE, true, (new object[] { serviceDescription })));
                    //}
                    //else
                    if (servizio.prezziSulDettaglioPresenti)
                    {
                        decimal? przServiceUnaTantum = servizio.prezzoUnaTantum.GetValueOrDefault(0);
                        decimal? przServiceMensile = servizio.prezzoMensile.GetValueOrDefault(0);

                        //se parliamo di uno sconto,  i prezzi devono essere negativi!
                        if (servizio.tipoServizio == 3)
                        {
                            przServiceUnaTantum = -(przServiceUnaTantum);
                            przServiceMensile = -(przServiceMensile);
                        }
                        /*decimal? totalePrzItemsUnaTantum = servizio.items.Select(t => t.prezzoUnaTantum.GetValueOrDefault(0) * t.quantita).Sum();
                        decimal? totalePrzItemsMensile = servizio.items.Select(t => t.prezzoMensile.GetValueOrDefault(0) * t.quantita).Sum();*/

                        decimal? totalePrzItemsUnaTantum = 0;
                        decimal? totalePrzItemsMensile = 0;

                        //var articleDiscount = new List<int>{ 2307,3255,3256,3257,3738,3754,3769,4396,4808,4833};



                        foreach (var item in servizio.items)
                        {
                            var isDiscount = technorailDal.ArubaTechnorailContext.Database.SqlQuery<int?>(
                                    @"Select COUNT(*) 
                                from Articoli
                                Where IDCategoria = 39 and IDArticolo = @idArticolo",
                            new SqlParameter("idArticolo", item.idArticolo)
                            ).SingleOrDefault() ?? 0;

                            if (isDiscount == 0)
                            {
                                totalePrzItemsUnaTantum += item.prezzoUnaTantum.GetValueOrDefault(0);
                                totalePrzItemsMensile += item.prezzoMensile.GetValueOrDefault(0);
                            }
                            else
                            {
                                totalePrzItemsUnaTantum -= item.prezzoUnaTantum.GetValueOrDefault(0);
                                totalePrzItemsMensile -= item.prezzoMensile.GetValueOrDefault(0);
                            }
                        }

                        //totalePrzItemsUnaTantum = servizio.items.Select(t => t.prezzoUnaTantum).Sum();
                        //totalePrzItemsMensile = servizio.items.Select(t => t.prezzoMensile.GetValueOrDefault(0)).Sum();


                        if (przServiceUnaTantum != totalePrzItemsUnaTantum || przServiceMensile != totalePrzItemsMensile)
                        {
                            //c'è differenza tra il totale dei prezzi degli items con i prezzi del servizio
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_PRICE_MUST_BE_EQUAL_ITEMS_PRICE, true, (new object[] { serviceDescription })));
                        }
                    }
                    else if (!servizio.prezziSulDettaglioPresenti && (servizio.items.Any(t => t.prezzoUnaTantum.GetValueOrDefault(0) != 0) || servizio.items.Any(t => t.prezzoMensile.GetValueOrDefault(0) != 0)))
                    {
                        //non devono essere presenti i prezzi negli items
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_PRICE_IN_ITEMS_NOTADMITTED, true, (new object[] { serviceDescription })));
                    }
                }
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkPriceItem(DTO.ItemDettaglio item)
        {
            string itemDescription = String.Format("{0} - {1}", item.idArticolo.ToString(), String.IsNullOrWhiteSpace(item.descrizione) ? String.Empty : item.descrizione);

            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            //servizio.prezziSulDettaglioPresenti &&
            if (item.prezzoMensile.GetValueOrDefault(-1) < 0 || item.prezzoUnaTantum.GetValueOrDefault(-1) < 0)
            {    /*if (!contract.IsDraft
                && ((service.HasPricesInItemsDetail
                && ((!helpers.isEmpty(serviceItem.PriceMonthly) && serviceItem.PriceMonthly < 0)
                    || (!helpers.isEmpty(serviceItem.PriceOneTime) && serviceItem.PriceOneTime < 0)))
                    || (((!service.HasPricesInItemsDetail && serviceItem.IsBaseConfig)
                    || (serviceItem.IsDiscountArticle && service.ServiceType !== dictionaryData.ServiceTypes.Discount))
                && ((!helpers.isEmpty(serviceItem.PriceMonthly) && serviceItem.PriceMonthly < 0)
                    || (!helpers.isEmpty(serviceItem.PriceOneTime) && serviceItem.PriceOneTime < 0)))))*/

                //TODO: da verificare la configurazione base dell'item per il controllo dei prezzi, se IsBaseConfig=true IdArticolo=null prezzoMensile=null prezzoUnaTantum=null
                //validationResults.Add(new ValidationResult(data.GetType().UnderlyingSystemType.FullName, "I prezzi (ricorrente o una tantum) dell' item " + item.descrizione.ToString() + " deve essere maggiore o uguale a 0", -1, 5));
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_ITEM_PRICE_NEGATIVE_OR_ZERO, true, (new object[] { itemDescription })));
            }

            return validationResults;
        }

        bool SameVersions(DTO.CommercialContractFromSAP_Request previousVersion, DTO.CommercialContractFromSAP_Request currentVersion)
        {
            if (previousVersion.dataContratto != currentVersion.dataContratto || previousVersion.mesiDurataContratto != currentVersion.mesiDurataContratto)
                return false;

            if (!SameServices(previousVersion.serviziContratto, currentVersion.serviziContratto) || !SameServices(currentVersion.serviziContratto, previousVersion.serviziContratto))
                return false;

            return true;
        }

        bool SameServices(List<DTO.ServizioContrattoDettaglio> services1, List<DTO.ServizioContrattoDettaglio> services2)
        {
            var excludedServices = new List<DTO.ServizioContrattoDettaglio>();

            foreach (var service1 in services1)
            {
                bool serviceOk = false;

                var matchedServices = services2.Where(service2 =>
                    !excludedServices.Contains(service2)
                    && service1.idArticolo == service2.idArticolo
                    && service1.descrizione == service2.descrizione
                    && service1.prezzoUnaTantum == service2.prezzoUnaTantum
                    && service1.prezzoMensile == service2.prezzoMensile
                    && service1.quantita == service2.quantita
                    && service1.prezziSulDettaglioPresenti == service2.prezziSulDettaglioPresenti
                    && service1.posizioneSAP == service2.posizioneSAP
                );

                foreach (var matchedService in matchedServices)
                {
                    if (SameItems(service1.items, matchedService.items) && SameItems(matchedService.items, service1.items))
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

        bool SameItems(List<DTO.ItemDettaglio> items1, List<DTO.ItemDettaglio> items2)
        {
            var excludedItems = new List<DTO.ItemDettaglio>();

            foreach (var item1 in items1)
            {
                var matchedItem = items2.FirstOrDefault(item2 =>
                    !excludedItems.Contains(item2)
                    && item2.idArticolo == item1.idArticolo
                    && item2.descrizione == item1.descrizione
                    && item2.quantita == item1.quantita
                    && item2.posizioneSAP == item1.posizioneSAP
                    && item2.prezzoUnaTantum == item1.prezzoUnaTantum
                    && item2.prezzoMensile == item1.prezzoMensile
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

        DTO.CommercialContractFromSAP_Request CreateComparisonDTO(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract, CommercialContractBasicInfo contractInfo)
        {
            var output = new DTO.CommercialContractFromSAP_Request();

            if (contract != null && contractInfo != null)
            {
                output.idContratto = contract.ContractId;
                output.login = contract.Customer.UserName;
                output.idLogin = contract.LoginId;
                output.idAnagrafica = contractInfo.CustomerId;
                output.codiceContratto = contract.ContractCode;
                output.dataContratto = contract.ContractDate;
                output.dataInizioCompetenza = contract.ContractEffectiveDate;
                output.dataScadenzaContratto = contract.ContractExpirationDate;
                output.mesiDurataContratto = contract.ContractDurationMonth.Value;
                output.serviziContratto = new List<DTO.ServizioContrattoDettaglio>();

                foreach (var inputService in contract.ContractServices)
                {
                    var outputService = new DTO.ServizioContrattoDettaglio();

                    outputService.idArticolo = inputService.ServiceArticleId;
                    outputService.posizioneSAP = inputService.IdPosizioneSAP.GetValueOrDefault(0);
                    outputService.descrizione = inputService.Description;
                    outputService.prezzoUnaTantum = inputService.PriceOneTime;
                    outputService.prezzoMensile = inputService.PriceMonthly;
                    outputService.quantita = inputService.Quantity.Value;
                    outputService.prezziSulDettaglioPresenti = inputService.HasPricesInItemsDetail;
                    outputService.items = new List<DTO.ItemDettaglio>();

                    foreach (var inputItem in inputService.Items)
                    {
                        var outputItem = new DTO.ItemDettaglio();
                        if (inputItem.ArticleId.HasValue)
                        {
                            outputItem.idArticolo = inputItem.ArticleId.Value;
                            outputItem.descrizione = inputItem.Description;
                            outputItem.quantita = inputItem.Quantity.Value;
                            outputItem.posizioneSAP = inputItem.IdPosizioneSAP.GetValueOrDefault(0);
                            outputItem.prezzoUnaTantum = inputItem.PriceOneTime;
                            outputItem.prezzoMensile = inputItem.PriceMonthly;

                            outputService.items.Add(outputItem);
                        }
                    }

                    output.serviziContratto.Add(outputService);
                }
            }

            return output;
        }

        private List<CommercialContractSAPValidationResult> checkActiveVersion(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();
            if (contract != null)
            {
                if (!contract.ActiveCommContractsVersionId.HasValue)
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_CONTRACTS_COMMCONTRACT_IS_NOT_ACTIVE));
                }
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkLastEvadedConfiguration(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();
            if (contract != null)
            {
                if (!contract.HasLastEvadedConfiguration)
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_CONTRACTS_COMMCONTRACT_IS_NOT_EVADED));
                }
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkRenewEvasionPending(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContractBasicInfo contractInfo)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (contractInfo != null)
            {
                IEnumerable<ReadModel.CommercialContractMultiOrderInfo> renewMultiOrders = readModelInterface.GetCommercialContractMultiOrders(contractInfo.ContractId).MultiOrders.Where(multiOrder => multiOrder.RequestSavingTypeId.HasValue
                    && (multiOrder.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.Renew || multiOrder.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.ForcedRenew));

                // prevent generation of renew version if contract has renew order unpaid (and therefore unevaded)
                // if in such case renew version would be generated then it would cause problem with service expiration date progression between versions
                if (renewMultiOrders.Any(multiOrder => !multiOrder.Canceled && !multiOrder.IsFullyEvaded))
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTRENEW_RENEWEVASIONPENDING));
                }
            }

            return validationResults;
        }

        /*private List<CommercialContractSAPValidationResult> checkDurationMonth(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo)
        { 
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();     
            
            if (data.mesiDurataContratto<=0)
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CONTRACTCODE_HASNT_DURATION_OR_DATE, true, (new object[] { data.codiceContratto })));
            }

            return validationResults;
        }*/

        private List<CommercialContractSAPValidationResult> checkExpirationDate(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract = null)
        {

            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();


            if (data.dataContratto.HasValue)
            {
                //se è un nuovo inserimento prendiamo data contratto + mesi durata
                //se è una modifica controlliamo se è un rinnovo dall'esistenza della datascadenza contratto
                //se non è un rinnovo prendiamo la contract expiration date dal db
                var expiredDate =
                   (metodo == CommercialContractFromSAPModalita.Inserimento ?
                   SAPHelpers.GetContractExpirationDateForSAP(data.dataContratto.Value, data.mesiDurataContratto.Value) :
                   (data.dataScadenzaContratto.HasValue && data.dataScadenzaContratto > contract.ContractExpirationDate) ?
                        data.dataScadenzaContratto :
                        contract.ContractExpirationDate);
                if (DateTime.Now > expiredDate)
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CONTRACT_EXPIRED, true, (new object[] { data.codiceContratto, expiredDate.ToString() })));
                }
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkEvasionVersionNotSpecified(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();
            int? versionToEvade = SAPDataMappingHelper.ConvertStringToInt(data.versioneContratto);
            int? versionId = (contract == null ? null : contract.ContractVersionId);
            if (String.IsNullOrWhiteSpace(data.versioneContratto))
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEVASION_VERSIONNOTSPECIFIED));
            }
            /* viene evaso sempre il contratto attuale 
            rivedere se vale per la validazione da Elaborazione 
             * else if (versionToEvade != versionId)
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_VERSIONNOTMATCH));

            }*/
            return validationResults;
        }
        private List<CommercialContractSAPValidationResult> checkEvasionServiceItems(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, DataEvasion dataEvasion)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (dataEvasion.ServiceItemsToEvadeSAP == null)
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEVASION_SERVICEITEMSNOTSPECIFIED));

            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkDataContratto(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract = null)
        {

            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();


            if (!data.dataContratto.HasValue)
            {
                bool isContractExported = false;

                List<ReadModel.CommContractsSAPExportContractsData> contractExported = readModelInterface.GetCommContractSAPExportContracts(idContratto: contract.ContractId, isCloudServices: false);
                if (contractExported != null && contractExported.Count > 0)
                {
                    /* se è un contratto preparato e ho provato ad esportarlo almeno 1 volta */
                    if (contractExported.Any(contr => contr.IDStatoPreparazione > 0 && contr.NumeroTentativiExport > 0))
                        isContractExported = true;
                }

                if (metodo == CommercialContractFromSAPModalita.Modifica && isContractExported && !contract.IsEvaded)
                    return validationResults;

                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_IS_NULL, true, (new object[] { "dataContratto" })));
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkDataInizioCompetenza(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (!data.dataInizioCompetenza.HasValue && contract.HasLastEvadedConfiguration)
            {
                if (metodo == CommercialContractFromSAPModalita.Modifica && contract.MigrationDate != null && !contract.IsEvaded)
                    return validationResults;

                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_IS_NULL, true, (new object[] { "dataInizioCompetenza" })));
            }
            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkDataScadenzaContratto(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (!data.dataScadenzaContratto.HasValue && contract.HasLastEvadedConfiguration)
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_IS_NULL, true, (new object[] { "dataScandenzaContratto" })));
            }
            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkMesiDurataContratto(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (!data.mesiDurataContratto.HasValue || data.mesiDurataContratto.GetValueOrDefault(0) <= 0)
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_FIELD_NOT_ALLOWED_FOR_MODE, true, (new object[] { "mesiDurataContratto", metodo.ToString() })));
            }
            return validationResults;
        }
        private List<CommercialContractSAPValidationResult> checkServiceTipoAttivita(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();
            string parametriRichiesta = JsonSerializer.ObjectToString<DTO.CommercialContractFromSAP_Request>(data);
            DTO.ServicesActivity servicesActivity = SAPHelpers.SetServicesActivity(parametriRichiesta);
            switch (metodo)
            {
                case Enums.CommercialContractFromSAPModalita.Inserimento:
                case Enums.CommercialContractFromSAPModalita.Modifica:
                case Enums.CommercialContractFromSAPModalita.Evasione:
                    break;
                default:
                    //servicesActivity.serviceToUpdate.Count>0 

                    break;

            }

            return validationResults;
        }
        private List<CommercialContractSAPValidationResult> checkPositonValidityDate(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();
            string objectType = string.Empty;
            data.serviziContratto.ForEach(service =>
            {
                objectType = "Service";

                if (metodo == Enums.CommercialContractFromSAPModalita.Modifica || metodo == Enums.CommercialContractFromSAPModalita.Evasione)
                {

                    if ((service.tipoAttivita == "A" && !service.dataInizioValidita.HasValue)
                      || (service.tipoAttivita == "D" && service.dataInizioValidita.HasValue)
                      || (service.tipoAttivita != "A" && service.tipoAttivita != "D" && service.dataInizioValidita.HasValue))
                    {
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, service.posizioneSAP, "StartDate",
                               (service.dataInizioValidita.HasValue? service.dataInizioValidita.Value.ToString("yyyy-MM-dd") : string.Empty)})));
                    }
                    if ((service.tipoAttivita == "A" && service.dataFineValidita.HasValue)
                        || (service.tipoAttivita == "D" && !service.dataFineValidita.HasValue)
                        || (service.tipoAttivita != "A" && service.tipoAttivita != "D" && service.dataFineValidita.HasValue))
                    {
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, service.posizioneSAP, "EndDate",
                               (service.dataFineValidita.HasValue? service.dataFineValidita.Value.ToString("yyyy-MM-dd") : string.Empty)})));
                    }
                    /* se Attivazione o Downgrade tutti gli item devono avere avere lo stesso tipo e la stessa data o per evasione vuoto */
                    if (service.tipoAttivita == "A" || service.tipoAttivita == "D")
                    {
                        bool isServiceDateOk = (service.tipoAttivita == "A" ? (service.dataInizioValidita.HasValue ? true : false) : (service.dataFineValidita.HasValue ? true : false));
                        /* controllo che negli items le date e il tipo concordino con quelle del servizio */
                        string[] tipoAttivitaConsentita = new string[] { service.tipoAttivita, string.Empty };
                        DateTime? dataConsentita = (isServiceDateOk ? (service.tipoAttivita == "A" ? service.dataInizioValidita.Value : service.dataFineValidita) : null);
                        service.items.ForEach(serviceItem =>
                        {
                            objectType = "Item";
                            if ((!tipoAttivitaConsentita.Contains(serviceItem.tipoAttivita ?? string.Empty)))
                            {
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_OPERATIONTYPE_NOTALLOWED, true, (new object[] { objectType,
                                    serviceItem.posizioneSAP, (service.tipoAttivita+"- string.empty") })));

                                if ((serviceItem.tipoAttivita == "A" && !serviceItem.dataInizioValidita.HasValue)
                                   || (serviceItem.tipoAttivita != "A" && service.dataInizioValidita.HasValue))
                                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, serviceItem.posizioneSAP, "StartDate",
                                    (serviceItem.dataInizioValidita.HasValue? serviceItem.dataInizioValidita.Value.ToString("yyyy-MM-dd") : string.Empty)})));

                                if ((serviceItem.tipoAttivita == "D" && !serviceItem.dataFineValidita.HasValue)
                                    || (serviceItem.tipoAttivita != "D" && serviceItem.dataFineValidita.HasValue))

                                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, serviceItem.posizioneSAP, "EndDate",
                               (serviceItem.dataFineValidita.HasValue? serviceItem.dataFineValidita.Value.ToString("yyyy-MM-dd") : string.Empty)})));

                            }
                            else
                            {
                                if (String.IsNullOrEmpty(serviceItem.tipoAttivita))
                                {
                                    if (serviceItem.dataInizioValidita.HasValue)
                                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, serviceItem.posizioneSAP, "StartDate",
                                        serviceItem.dataInizioValidita.Value.ToString("yyyy-MM-dd") })));

                                    if (serviceItem.dataFineValidita.HasValue)
                                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, serviceItem.posizioneSAP, "EndDate",
                                        serviceItem.dataFineValidita.Value.ToString("yyyy-MM-dd") })));
                                }
                                else
                                {
                                    if (serviceItem.tipoAttivita == "A")
                                    {
                                        if ((isServiceDateOk && serviceItem.dataInizioValidita != dataConsentita)
                                            || (!isServiceDateOk && !serviceItem.dataInizioValidita.HasValue))
                                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_NOTMATCH, true, (new object[] { objectType, serviceItem.posizioneSAP, "StartDate", dataConsentita.HasValue ? dataConsentita.Value.ToString("yyyy-MM-dd") : "Any Date" })));

                                        if (serviceItem.dataFineValidita.HasValue)
                                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, serviceItem.posizioneSAP, "EndDate", serviceItem.dataFineValidita.Value.ToString("yyyy-MM-dd") })));
                                    }

                                    if (serviceItem.tipoAttivita == "D")
                                    {

                                        if ((isServiceDateOk && serviceItem.dataFineValidita != dataConsentita)
                                        || (!isServiceDateOk && !serviceItem.dataFineValidita.HasValue))
                                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_NOTMATCH, true, (new object[] { objectType, serviceItem.posizioneSAP, "EndDate", dataConsentita.HasValue ? dataConsentita.Value.ToString("yyyy-MM-dd") : "Any Date" })));

                                        if (serviceItem.dataInizioValidita.HasValue)
                                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, serviceItem.posizioneSAP, "StartDate", serviceItem.dataInizioValidita.Value.ToString("yyyy-MM-dd") })));

                                    }
                                }
                            }

                        });
                    }
                    else
                    {
                        service.items.ForEach(serviceItem =>
                        {
                            objectType = "Item";
                            if ((serviceItem.tipoAttivita == "A" && !serviceItem.dataInizioValidita.HasValue)
                                || (serviceItem.tipoAttivita == "D" && serviceItem.dataInizioValidita.HasValue)
                                || (serviceItem.tipoAttivita != "A" && serviceItem.tipoAttivita != "D" && serviceItem.dataInizioValidita.HasValue))
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, serviceItem.posizioneSAP, "StartDate",
                               (serviceItem.dataInizioValidita.HasValue? serviceItem.dataInizioValidita.Value.ToString("yyyy-MM-dd") :string.Empty)})));

                            if ((serviceItem.tipoAttivita == "A" && serviceItem.dataFineValidita.HasValue)
                                || (serviceItem.tipoAttivita == "D" && !serviceItem.dataFineValidita.HasValue)
                                || (serviceItem.tipoAttivita != "A" && serviceItem.tipoAttivita != "D" && serviceItem.dataFineValidita.HasValue))
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, serviceItem.posizioneSAP, "EndDate",
                               (serviceItem.dataFineValidita.HasValue? serviceItem.dataFineValidita.Value.ToString("yyyy-MM-dd") :string.Empty)})));

                        });
                    }
                }
                else
                {
                    /* se metodo sap è diverso da modifica o evasione le date non ci possono essere */
                    if (service.dataInizioValidita.HasValue)
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, service.posizioneSAP, "StartDate", service.dataInizioValidita.Value.ToString("yyyy-MM-dd") })));
                    if (service.dataFineValidita.HasValue)
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, service.posizioneSAP, "EndDate", service.dataFineValidita.Value.ToString("yyyy-MM-dd") })));

                    if (service.items.Any(item => item.dataInizioValidita.HasValue || item.dataFineValidita.HasValue))
                    {
                        service.items.Where(item => item.dataInizioValidita.HasValue || item.dataFineValidita.HasValue).ToList().ForEach(serviceItem =>
                        {
                            objectType = "Item";
                            if (serviceItem.dataInizioValidita.HasValue)
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, serviceItem.posizioneSAP, "StartDate", serviceItem.dataInizioValidita.Value.ToString("yyyy-MM-dd") })));
                            if (serviceItem.dataFineValidita.HasValue)
                                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_POSITION_VALIDITYDATE_VALUE_ERROR, true, (new object[] { objectType, serviceItem.posizioneSAP, "EndDate", serviceItem.dataFineValidita.Value.ToString("yyyy-MM-dd") })));

                        });
                    }
                }
            });
            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkEvasionArticles(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContract contract)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (contract != null)
            {
                var serviceDescription = "";
                var itemDescription = "";

                foreach (DTO.ServizioContrattoDettaglio servizio in data.serviziContratto.Where(x => x.tipoAttivita == "A" || x.tipoAttivita == "D")) // EVASIONE
                {
                    serviceDescription = String.Format("( idArticolo:{0}) - posizioneSAP:{1}", servizio.idArticolo.ToString(), servizio.posizioneSAP);

                    if (contract.ContractServices.Any(x => x.PriceOneTime.GetValueOrDefault(0) != servizio.prezzoUnaTantum.GetValueOrDefault(0)
                    && x.PriceMonthly.GetValueOrDefault(0) != servizio.prezzoMensile.GetValueOrDefault(0)
                    && x.ServiceArticleId != servizio.idArticolo
                    && x.Quantity != servizio.quantita
                    && x.IdPosizioneSAP == servizio.posizioneSAP))
                    {
                        //alcuni campi NON CORRISPONDONO
                        validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_FIELDNOTMATCH, true, (new object[] { "CONTRACT FIELD NOT MATCH WITH DATABASE, service ", serviceDescription })));
                    }
                    //ciclo per item
                    foreach (DTO.ItemDettaglio item in servizio.items.Where(x => x.tipoAttivita == "A" || x.tipoAttivita == "D"))
                    {
                        itemDescription = String.Format("( idArticolo:{0}) - posizioneSAP:{1}", item.idArticolo.ToString(), item.posizioneSAP);
                        if (contract.ContractServices.Any(i => i.Items.Any(x => x.IdPosizioneSAP == item.posizioneSAP
                           && x.PriceOneTime.GetValueOrDefault(0) != item.prezzoUnaTantum.GetValueOrDefault(0)
                           && x.PriceMonthly.GetValueOrDefault(0) != item.prezzoMensile.GetValueOrDefault(0)
                           && x.ServiceItemId != item.idArticolo
                           && x.Quantity != item.quantita
                           && x.IdPosizioneSAP == item.posizioneSAP)))
                        {
                            //alcuni campi NON CORRISPONDONO
                            validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_FIELDNOTMATCH, true, (new object[] { "CONTRACT FIELD NOT MATCH WITH DATABASE, item ", itemDescription })));
                        }
                    }
                }
            }
            return validationResults;
        }
        private List<CommercialContractSAPValidationResult> checkEvasionContractExist(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, ReadModel.CommercialContractEvasion contractEvasionData)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (contractEvasionData == null)
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTEVASION_DOES_NOT_EXIST));
            }

            return validationResults;
        }
        private List<CommercialContractSAPValidationResult> checkEvasionServiceAllowed(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, DataEvasion dataEvasion, ReadModel.CommercialContractEvasion contractEvasionData)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            if (dataEvasion.ServiceItemsToEvadeSAP.Any(itemToEvade => !contractEvasionData.ContractServices.Where(contractService => contractService.ServiceId == itemToEvade.ServiceId).SelectMany(contractService => contractService.Items).Any(contractItem => contractItem.ServiceItemId == itemToEvade.ServiceItemId)
                || contractEvasionData.ContractServices.Where(contractService => contractService.ServiceId == itemToEvade.ServiceId).SelectMany(contractService => contractService.Items).Any(contractItem => contractItem.ServiceItemId == itemToEvade.ServiceItemId && !contractItem.CanEvade)))
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEVASION_SERVICEITEMNOTALLOWED));
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkEvasionPartialEvasionAllowed(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, DataEvasion dataEvasion, CommercialContractEvasion contractEvasionData)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();

            foreach (ReadModel.CommercialContractEvasionService deletedService in contractEvasionData.ContractServices.Where(contractService => contractService.IsDeleted && dataEvasion.ServiceItemsToEvadeSAP.Any(itemToEvade => itemToEvade.ServiceId == contractService.ServiceId)))
            {
                if (deletedService.Items.Any(deletedItem => !dataEvasion.ServiceItemsToEvadeSAP.Any(itemToEvade => itemToEvade.ServiceItemId == deletedItem.ServiceItemId)))
                {
                    validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEVASION_PARTIALEVASIONNOTALLOWED));
                }
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkEvasionRenewEvasionPending(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo)
        {
            List<CommercialContractSAPValidationResult> validationResults = new List<CommercialContractSAPValidationResult>();
            //
            IEnumerable<ReadModel.CommercialContractMultiOrderInfo> renewMultiOrders = readModelInterface.GetCommercialContractMultiOrders(data.idContratto.GetValueOrDefault(0)).MultiOrders.Where(multiOrder => multiOrder.RequestSavingTypeId.HasValue
                && (multiOrder.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.Renew || multiOrder.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.ForcedRenew));

            // prevent evasion of upgrade if contract has renew order unpaid (and therefore unevaded)
            // if in such case upgrade would be evaded then it would cause problem with future renews (causing wrong competenza dates in Items table)
            if (renewMultiOrders.Any(multiOrder => !multiOrder.Canceled && !multiOrder.IsFullyEvaded))
            {
                validationResults.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEVASION_RENEWEVASIONPENDING));
            }

            return validationResults;
        }

        private List<CommercialContractSAPValidationResult> checkValidateDedicatedServers(ReadModel.CommercialContractEvasion contract, DataEvasion dataEvasion, ReadModel.CommercialContractServiceType serviceType)
        {
            var result = new List<CommercialContractSAPValidationResult>();

            var dedicatedServerServices = contract.ContractServices.Where(service => service.ServiceType == serviceType
                && (service.IsAdded || service.IsUpgraded) && dataEvasion.ServiceItemsToEvadeSAP.Any(serviceItem => serviceItem.ServiceId == service.ServiceId));
            if (dedicatedServerServices.Any())
            {
                var dedicatedServerChecks = readModelInterface.GetCommercialContractEvasionDedicatedServerCheck(contract, dataEvasion.ServiceItemsToEvadeSAP.Select(item => item.ServiceItemId).ToList(), serviceType);

                foreach (var service in dedicatedServerServices)
                {
                    foreach (var dedicatedServer in service.AssignedServices)
                    {
                        var primaryCheck = readModelInterface.GetCommercialContractEvasionServiceValidationInfo(dedicatedServer.ServiceId);
                        //var secondaryCheck = dedicatedServerChecks.SingleOrDefault(check => check.ContractServiceId == service.ServiceId && check.AssignedServiceId == dedicatedServer.ServiceId);

                        //bool isReady = !(string.IsNullOrWhiteSpace(primaryCheck.ServerDedicatiPosizioneArmadio) || !primaryCheck.AssegnazioneIPIDTabServizio.HasValue);
                        bool isReady = !string.IsNullOrWhiteSpace(primaryCheck.ServerName);
                        //bool isValid = (secondaryCheck != null && secondaryCheck.IsActivationReady && secondaryCheck.IsServerValid
                        //&& secondaryCheck.IsSystemValid && secondaryCheck.IsBandwidthValid);

                        //if (!isReady || !isValid)
                        if (!isReady)
                        {
                            result.Add(SAPHelpers.SetValidationResult(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMCONTRACTSAP_SERVICE_EVASION_NOT_READY, true, (new object[] { service.Description, dedicatedServer.Name })));
                        }
                    }
                }
            }

            return result;
        }

        private bool checkContractSAPPendingRequests(DTO.CommercialContractFromSAP_Request data, Enums.CommercialContractFromSAPModalita metodo, int? idRichiesta)
        {
            bool result = false;

            var statoRichiesta = readModelInterface.GetCommercialContractSAPStatiRichieste(isOpen: true).FirstOrDefault();
            string idStatoAperto = statoRichiesta.IDStatoRichiesta.ToString();

            List<CommContractSAPRichiesteData> commContractSAPRequestsContract = readModelInterface.GetCommercialContractSAPRichieste(codiceContratto: data.codiceContratto, idStatiRichiesta: idStatoAperto);

            if (commContractSAPRequestsContract != null && commContractSAPRequestsContract.Count > 0)
            {
                if (commContractSAPRequestsContract.Any(id => id.IDRichiesta != idRichiesta.GetValueOrDefault(0)))
                {
                    result = true;
                }
            }
            return result;
        }

        private bool checkModalitaSAP(int metodo)
        {
            bool result = false;

            var modalitaSAP = readModelInterface.GetCommercialContractSAPOperazioni(codiceOperazione: metodo);

            if (modalitaSAP != null && modalitaSAP.Count > 0 && modalitaSAP[0].CodiceOperazione >= 0)
                result = true;

            return result;
        }

        class DataEvasion
        {
            public int VersionId { get; set; }
            public List<ServiceItemToEvade> ServiceItemsToEvadeSAP { get; set; }
        }

        class ServiceItemToEvade
        {
            public int ServiceVersionId { get; set; }
            public int ServiceId { get; set; }
            public int? ServiceIDPosizioneSAP { get; set; }
            public int ServiceItemId { get; set; }
            public int? ItemIDPosizioneSAP { get; set; }

        }
    }
}