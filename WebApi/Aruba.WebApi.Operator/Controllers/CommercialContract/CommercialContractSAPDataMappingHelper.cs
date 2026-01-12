using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Enums = Aruba.Business.ReadModel.Enums;
using System;
using System.Linq;
using System.Collections.Generic;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract
{
    public class SAPDataMappingHelper
    {
        //private readonly TECHNO_COMM_ModelInterface modelInterface;
        private readonly TECHNO_COMM_ReadModelInterface readModelInterface;
        private readonly SAPHelpers SAPHelpers=new SAPHelpers();
        private DTO.CommercialContractFromSAPDefaultValues SAPDefaultValues = new DTO.CommercialContractFromSAPDefaultValues();

        private readonly Dictionary<Type, int> typeDict = new Dictionary<Type, int>
        {
            {typeof(DTO.CommercialContractFromSAP_Request),0},
            {typeof(DTO.CommercialContract),1},
            {typeof(DTO.CommercialContractUpdate),2 },
            {typeof(DTO.ChangeContractStatusRequest),3},
            {typeof(DTO.ContractRenewPar),4},
            {typeof(ReadModel.CommercialContract),5},
            {typeof(ReadModel.ContractRenewResult),6},
            {typeof(bool),7 },
            {typeof(string),8},
            {typeof(ReadModel.CommContractSAPRichiesteData),9},
            {typeof(DTO.CommercialContractFromSAP_Response),10},
            {typeof(ReadModel.CommercialContractFromSAP),11},
            {typeof(DTO.InsertCommercialContractMigrationSAPRequest),12},
            {typeof(ReadModel.CommercialContractNullWorkflowResult),13},
            {typeof(DTO.MigrateCommercialContractRequest),14 },
            {typeof(DTO.CommercialContractDeleteSubentriPosizioniSAP),15},
            {typeof(DTO.CommercialContractSAPPreparaUpdate),16 },
            {typeof(DTO.CommercialContractInsertServiceItemToEvadeSAPRequest),17},
            {typeof(DTO.CommercialContractToProcess),18 },
            {typeof(ReadModel.CommercialContractOrdersResult),19 },
            {typeof(ReadModel.CommercialContractsSAPOrigin),20 },
            {typeof(DTO.WFCommContractsSAPFixContractDate_Request),21 },
            {typeof(ReadModel.WFCommContractsSAPFixContractDate_Response),22 }
            
        };

        public SAPDataMappingHelper(TECHNO_COMM_ReadModelInterface readModelInterface)//, TECHNO_COMM_ModelInterface modelInterface)
        {
            // this.modelInterface = modelInterface;
            this.readModelInterface = readModelInterface;
            SAPDefaultValues = CommercialContractController.GetCommercialContractSAPDefaultValues(null);
        }

        public TOut GetParsedData<TIn, TOut>(string stringToParse) where TOut : new()
        {
            // il parametro deve essere un object e solo se il Type è stringa lo deserializzo 
            dynamic paramToParse = JsonSerializer.StringToObject<TIn>(stringToParse);
            dynamic objResult = new TOut();


            switch (typeDict[typeof(TOut)])
            {
                case 0:
                    //DTO.CommercialContractFromSAP_Request
                    objResult = (DTO.CommercialContractFromSAP_Request)paramToParse;
                    break;
                case 1:
                    //DTO.CommercialContract
                    objResult = (DTO.CommercialContract)GetParsedData(paramToParse as DTO.CommercialContractFromSAP_Request);
                    break;
                case 2://DTO.CommercialContractUpdate
                    if (typeDict[typeof(TIn)] == 0)//DTO.CommercialContractFromSAP_Request
                    {
                        objResult = (DTO.CommercialContractUpdate)GetParsedDataUpdate(paramToParse as DTO.CommercialContractFromSAP_Request);
                    }
                    else if (typeDict[typeof(TIn)] == 5) // ReadModel.CommercialContract
                    {
                        objResult = (DTO.CommercialContractUpdate)GetParsedData(paramToParse as ReadModel.CommercialContract);
                    } else if (typeDict[typeof(TIn)] == 16) //DTO.CommercialContractSAPPreparaUpdate
                    {
                        objResult = (DTO.CommercialContractUpdate)GetParsedDataPrepareUpdate(paramToParse as DTO.CommercialContractSAPPreparaUpdate);
                    }
                    break;
                case 3: //DTO.ChangeContractStatusRequest
                    objResult = (DTO.ChangeContractStatusRequest)GetParsedDataChangeStatus(paramToParse as DTO.CommercialContractFromSAP_Request);
                    break;
                case 4: //DTO.ContractRenewPar
                    objResult = (DTO.ContractRenewPar)GetParsedDataRenew(paramToParse as DTO.CommercialContractFromSAP_Request);
                    break;
                case 10://DTO.CommercialContractFromSAP_Response
                    objResult = (DTO.CommercialContractFromSAP_Response)GetParsedDataForCallback(paramToParse as ReadModel.CommContractSAPRichiesteData);
                    break;
                case 12://DTO.InsertCommercialContractMigrationSAPRequest
                    objResult = (DTO.InsertCommercialContractMigrationSAPRequest)GetParsedDataInsertMigration(paramToParse as DTO.CommercialContractFromSAP_Request);
                    break;
                case 14://DTO.MigrateCommercialContractRequest
                    objResult = (DTO.MigrateCommercialContractRequest)GetParsedDataMigrate(paramToParse as DTO.CommercialContractFromSAP_Request);
                    break;
                case 15://DTO.CommercialContractDeleteSubentriPosizioniSAP
                    objResult = (DTO.CommercialContractDeleteSubentriPosizioniSAP)GetParsedDataDeleteMigrationCorrelation(paramToParse as DTO.CommercialContractFromSAP_Request);
                    break;
                case 17://DTO.CommercialContractInsertServiceItemToEvadeSAPRequest
                    objResult = (DTO.CommercialContractInsertServiceItemToEvadeSAPRequest)GetParsedDataInsertServiceItemToEvade(paramToParse as DTO.CommercialContractFromSAP_Request);
                    break;
                case 18: //DTO.CommercialContractToProcess
                    objResult = (DTO.CommercialContractToProcess)GetParsedDataRenewOrder(paramToParse as DTO.CommercialContractFromSAP_Request);
                    break;
                case 20: // ReadModel.CommercialContractsSAPOrigin
                    objResult= (ReadModel.CommercialContractsSAPOrigin)GetParsedDataOrigin(paramToParse as ReadModel.CommercialContract);
                    break;
                case 21: //DTO.WFCommContractsSAPFixContractDate_Request
                    objResult = (DTO.WFCommContractsSAPFixContractDate_Request)GetParsedDataFixContractDate(paramToParse as DTO.CommercialContractFromSAP_Request);
                    break;
                default:
                    // return JsonSerializer.StringToObject<object>(valueToParse);
                    break;
            }
            return objResult;
        }

        public DTO.CommercialContract GetParsedData(DTO.CommercialContractFromSAP_Request paramIn)
        {//insert
            DTO.CommercialContract result = new DTO.CommercialContract
            {
                ContractId = null,
                ContractVersionId = 0,
                CompanyId = SAPDefaultValues.CompanyId,
                BrandId = SAPDefaultValues.BrandId,
                LoginId = paramIn.idLogin,
                ContractCode = paramIn.codiceContratto,
                SAPCode = paramIn.sapCode,
                OfferCode = SetParsedOfferCodeFromSAP(paramIn),
                ContractEmail = null,
                NegotiationInProgress = false,
                RenewalFromCustomerArea = false,
                IsDraft = true,
                IsDummy = false,
                ContractDate = paramIn.dataContratto,
                ContractDurationMonth = paramIn.mesiDurataContratto,
                IsAutoRenew = paramIn.rinnovoTacito,
                RenewDurationMonth = paramIn.durataRinnovoTacito,
                PaymentTermId = SAPDefaultValues.IdTerminiPagamento,
                OneTimePaymentTermId = SAPDefaultValues.IdTerminiPagamentoOneTime,
                BillingTypeId = SAPDefaultValues.IdTipoFatturazione,
                BillingMonthlyFrequency = SAPDefaultValues.IdTipoFatturazione,
                Notes = SetParsedNoteContrattoFromSAP(paramIn),// impostare le note 
                BillingNote = SetParsedBillingNoteContrattoFromSAP(paramIn),// impostare le note 
                SendMailToCustomer = SAPDefaultValues.SendMailToCustomer,
                IsBillingBody = SAPDefaultValues.IsBillingBody,
                IsBillingLocked = SAPDefaultValues.IsBillingLocked,
                AccountingCode = null,
                SalesOperatorAddressId = null,
                IsBillingPostponed = SAPDefaultValues.IsBillingPostponed,
                IsFlexible = false,
                OfferCodeCurrent = null,
                ContractServices = paramIn.serviziContratto.Select(contractService => new DTO.CommercialContractService
                {
                    ServiceArticleId = contractService.idArticolo,
                    Description = contractService.descrizione,
                    PriceOneTime = contractService.prezzoUnaTantum,
                    PriceMonthly = contractService.prezzoMensile,
                    Note = null,
                    Quantity = contractService.quantita,
                    HasPricesInItemsDetail = contractService.prezziSulDettaglioPresenti,
                    ServiceMetadataCollection = new List<DTO.CommercialContractServiceMetadataItem>(),
                    IsMetadataReady = false,
                    IdPosizioneSAP = contractService.posizioneSAP,
                    ServiceType = (DTO.CommercialContractServiceType)contractService.tipoServizio,
                    Items = contractService.items.Select(serviceItem => new DTO.CommercialContractServiceItem
                    {
                        ArticleId = serviceItem.idArticolo,
                        Description = serviceItem.descrizione,
                        Quantity = serviceItem.quantita,
                        ProductCode = null,
                        IsBaseConfig = false,
                        IsBundle = ((int)SAPHelpers.GetTipoArticolo(serviceItem.tipoMateriale)).Equals(Enums.CommercialContractFromSAPTipoMateriale.master) ? true : false,// true se nel pacchetto del ServiceArticle con categoria =20 e sottocategoria=1
                        IsMasterServiceArticle = ((int)SAPHelpers.GetTipoArticolo(serviceItem.tipoMateriale)).Equals(Enums.CommercialContractFromSAPTipoMateriale.master)?true:false,//false, // true se nel pacchetto del ServiceArticle e categoria =11 e sottocategoria=21
                        IsDiscountArticle = false,
                        PriceOneTime = serviceItem.prezzoUnaTantum,
                        PriceMonthly = serviceItem.prezzoMensile,
                        IdPosizioneSAP = serviceItem.posizioneSAP,
                        ActivationDate = serviceItem.dataInizioValidita,//serviceItem.ActivationDate,
                        ExpirationDate = serviceItem.dataFineValidita,//serviceItem.ExpiratinDate
                        IdPosizioneSAPRif = null//serviceItem.IdPosizioneSAPRif
                    }).ToList()
                }).ToList(),
                IdDocumento = null,
                CodiceCIG = null,
                IsBillingManually = SAPDefaultValues.IsBillingManually,
                ForcedActivationDate = null,
                ContractExpirationDate = paramIn.dataScadenzaContratto,
                Attachments = SAPDefaultValues.Attachments
            };

            return result;
        }

        public DTO.CommercialContractUpdate GetParsedData(ReadModel.CommercialContract paramIn)
        {//update da insert o per invoice  
            var contract = readModelInterface.GetCommercialContract(paramIn.ContractId);
            string contractStamp = readModelInterface.GetCommercialContractBasicInfo(paramIn.ContractId).ContractStamp;
            bool forceNewVersion = false;

            DTO.CommercialContractUpdate result = new DTO.CommercialContractUpdate
            {
                ContractId = paramIn.ContractId,
                ContractVersionId = paramIn.ContractVersionId,
                CompanyId = paramIn.CompanyId,
                BrandId = paramIn.BrandId,
                LoginId = paramIn.LoginId,
                ContractCode = paramIn.ContractCode,
                OfferCode = paramIn.OfferCode,
                ContractEmail = paramIn.ContractEmail,
                NegotiationInProgress = paramIn.NegotiationInProgress,
                RenewalFromCustomerArea = paramIn.RenewalFromCustomerArea,
                IsDraft = false,
                IsDummy = paramIn.IsDummy,
                ContractDate = paramIn.ContractDate,
                ContractDurationMonth = paramIn.ContractDurationMonth,
                IsAutoRenew = paramIn.IsAutoRenew.GetValueOrDefault(false),
                RenewDurationMonth = paramIn.RenewDurationMonth,
                PaymentTermId = paramIn.PaymentTermId,
                OneTimePaymentTermId = paramIn.OneTimePaymentTermId,
                BillingTypeId = paramIn.BillingTypeId,
                BillingMonthlyFrequency = paramIn.BillingMonthlyFrequency,
                Notes = contract.Notes.Select(nota => new CommercialContractNote { 
                    IsAdded=false,
                    IsChanged=false,
                    IsDeleted=false,
                    Content=nota.Content,
                    NoteId=nota.NoteId
                })?.ToList(),
                BillingNote = paramIn.BillingNote,
                SendMailToCustomer = paramIn.SendMailToCustomer,
                IsBillingBody = paramIn.IsBillingBody,
                IsBillingLocked = paramIn.IsBillingLocked,
                AccountingCode = paramIn.AccountingCode,
                SalesOperatorAddressId = paramIn.SalesOperatorAddressId,
                IsBillingPostponed = paramIn.IsBillingPostponed,
                IsFlexible = paramIn.IsFlexible,
                OfferCodeCurrent = paramIn.OfferCodeCurrent,
                ContractServices = paramIn.ContractServices.Select(contractService => new DTO.CommercialContractService
                {
                    ServiceArticleId = contractService.ServiceArticleId,
                    Description = contractService.Description,
                    PriceOneTime = contractService.PriceOneTime,
                    PriceMonthly = contractService.PriceMonthly,
                    Note = null,
                    Quantity = contractService.Quantity,
                    HasPricesInItemsDetail = contractService.HasPricesInItemsDetail,
                    ServiceMetadataCollection = new List<DTO.CommercialContractServiceMetadataItem>(),
                    IsMetadataReady = false,
                    IdPosizioneSAP = contractService.IdPosizioneSAP,
                    ServiceType = (DTO.CommercialContractServiceType)contractService.ServiceType,
                    Items = contractService.Items.Select(serviceItem => new DTO.CommercialContractServiceItem
                    {
                        ArticleId = serviceItem.ArticleId,
                        Description = serviceItem.Description,
                        Quantity = serviceItem.Quantity,
                        ProductCode = serviceItem.ProductCode,
                        IsBaseConfig = serviceItem.IsBaseConfig,
                        IsBundle = serviceItem.IsBundle,
                        IsMasterServiceArticle = serviceItem.IsMasterServiceArticle,
                        IsDiscountArticle = serviceItem.IsDiscountArticle,
                        PriceOneTime = serviceItem.PriceOneTime,
                        PriceMonthly = serviceItem.PriceMonthly,
                        IdPosizioneSAP = serviceItem.IdPosizioneSAP,
                        ActivationDate = serviceItem.ActivationDate,
                        ExpirationDate = serviceItem.ExpirationDate,
                        IdPosizioneSAPRif = serviceItem.IdPosizioneSAPRif
                    }).ToList()
                }).ToList(),
                IdDocumento = paramIn.IdDocumento,
                CodiceCIG = paramIn.CodiceCIG,
                IsBillingManually = paramIn.IsBillingManually,
                ForcedActivationDate = paramIn.ForcedActivationDate,
                ContractExpirationDate = paramIn.ContractExpirationDate,
                Attachments = SAPDefaultValues.Attachments,
                ForceNewVersion = forceNewVersion,
                ContractStamp = contractStamp
            };
            return result;
        }
        private ReadModel.CommercialContractsSAPOrigin GetParsedDataOrigin(ReadModel.CommercialContract paramIn)
        {
            // leggo il contratto 
            var contract = readModelInterface.GetCommercialContract(paramIn.ContractId, paramIn.ContractVersionId);
            ReadModel.CommercialContractsSAPOrigin result = new ReadModel.CommercialContractsSAPOrigin();

            if (contract != null)
            {
                //cerco se esiste nelle richieste di Integrazione per codice Contratto perchè se è stato generato da un Subentro non esiste la richiesta di creazione 
                // e nelle richieste l'idContratto fa riferimento al contratto di Origine
                List<ReadModel.CommContractSAPRichiesteData> richieste = readModelInterface.GetCommercialContractSAPRichieste(codiceContratto: contract.ContractCode);
                // cerco se è un contratto creato su PCC ed esportato su SAP
                List<ReadModel.CommContractsSAPExportContractsData> contractExported = readModelInterface.GetCommContractSAPExportContracts(idContratto: contract.ContractId, isCloudServices: false);

                bool isContractSAP = false;
                bool isContractExported = false;

                    // se esiste almeno 1 richiesta andata a buon fine
                if (richieste != null && richieste.Count > 0 && richieste.Any(rich => rich.Eseguita))
                {
                    isContractSAP = true;
                }
                if (contractExported != null && contractExported.Count > 0)
                { /* se è un contratto preparato e ho provato ad esportarlo almeno 1 volta */
                    if (contractExported.Any(contr => contr.IDStatoPreparazione > 0 && contr.NumeroTentativiExport > 0))
                        isContractExported = true;
                }
                result = new ReadModel.CommercialContractsSAPOrigin
                {
                    ContractId = contract.ContractId,
                    ContractVersionId = contract.ContractVersionId,
                    CompanyId = contract.CompanyId,
                    BrandId = contract.BrandId,
                    LoginId = contract.LoginId,
                    Customer = contract.Customer,
                    ContractCode = contract.ContractCode,
                    OfferCode = contract.OfferCode,
                    ContractEmail = contract.ContractEmail,
                    NegotiationInProgress = contract.NegotiationInProgress,
                    RenewalFromCustomerArea = contract.RenewalFromCustomerArea,
                    ContractStatusId = contract.ContractStatusId,
                    IsDraft = contract.IsDraft,
                    IsDummy = contract.IsDummy,
                    IsEvaded = contract.IsEvaded,
                    IsToEvade = contract.IsToEvade,
                    ContractEvasionStatusId = contract.ContractEvasionStatusId,
                    EvasionFlowStatus = contract.EvasionFlowStatus,
                    ContractDate = contract.ContractDate,
                    ContractDurationMonth = contract.ContractDurationMonth,
                    IsAutoRenew = contract.IsAutoRenew,
                    RenewDurationMonth = contract.RenewDurationMonth,
                    PaymentTermId = contract.PaymentTermId,
                    OneTimePaymentTermId = contract.OneTimePaymentTermId,
                    BillingTypeId = contract.BillingTypeId,
                    BillingMonthlyFrequency = contract.BillingMonthlyFrequency,
                    Notes = contract.Notes,
                    BillingNote = contract.BillingNote,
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
                    IsBillingLocked = contract.IsBillingLocked,
                    IsEvadedConfiguration = contract.IsEvadedConfiguration,
                    IsRenewable = contract.IsRenewable,
                    IsDeprovisioned = contract.IsDeprovisioned,
                    MinRenewMonthPossible = contract.MinRenewMonthPossible,
                    HasPartialEvadedVersions = contract.HasPartialEvadedVersions,
                    AccountingCode = contract.AccountingCode,
                    IsFullyEvaded = contract.IsFullyEvaded,
                    ContractServices = contract.ContractServices,
                    Attachments = contract.Attachments,
                    NumberOfVersions = contract.NumberOfVersions,
                    SalesOperatorAddressId = contract.SalesOperatorAddressId,
                    MigratedContractCode = contract.MigratedContractCode,
                    MigratedLoginId = contract.MigratedLoginId,
                    MigratedCloudComputingId = contract.MigratedCloudComputingId,
                    MigrationDate = contract.MigrationDate,
                    HasPendingMigration = contract.HasPendingMigration,
                    IsBillingPostponed = contract.IsBillingPostponed,
                    IsFlexible = contract.IsFlexible,
                    OfferCodeCurrent = contract.OfferCodeCurrent,
                    IdDocumento = contract.IdDocumento,
                    CodiceCIG = contract.CodiceCIG,
                    ForcedActivationDate = contract.ForcedActivationDate,
                    IsBillingManually = contract.IsBillingManually,
                    IsContractSAP = isContractSAP,
                    IsContractExported = isContractExported
                };
            }

            return result;
        }
        private WFCommContractsSAPFixContractDate_Request GetParsedDataFixContractDate(CommercialContractFromSAP_Request paramIn)
        {
            //DTO.CommercialContractFromSAP_Request, DTO.WFCommContractsSAPFixContractDate_Request >
            // leggo il contratto 
            var contract = readModelInterface.GetCommercialContract(paramIn.idContratto.GetValueOrDefault(0));
            DTO.WFCommContractsSAPFixContractDate_Request result = new DTO.WFCommContractsSAPFixContractDate_Request();
            if (contract != null)
            {
                result = new WFCommContractsSAPFixContractDate_Request
                {
                    ContractId = paramIn.idContratto,
                    ContractCode = contract.ContractCode,
                    NewContractExpirationDate = paramIn.dataScadenzaContratto,
                    FetchByKey = true,
                    FetchBySAPRequest = false,
                    MaxDataToProcess = null
                };
            }

            return result;
        }

        public DTO.CommercialContractFromSAP_Response GetParsedDataForCallback(ReadModel.CommContractSAPRichiesteData paramIn)
        {
            // recupera i dati per la callback
            int? versionID = null;
            if (paramIn.IDVersione > 0)
                versionID = paramIn.IDVersione;

            var contract = readModelInterface.GetCommercialContract(paramIn.IDContratto, versionID);
            SAPHelpers SAPHelpers = new SAPHelpers();
            ReadModel.CommercialContractSAPStatiRichieste statoRichiesta = SAPHelpers.GetStatoRichiesta(paramIn.IDStatoRichiesta);

            bool IsSuccess = statoRichiesta.IsFailed ? false : true;
            string errorCode = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_FAILED.Code;
            List<ValidationResult> validationResultData = new List<ValidationResult>();
            List<SAPPositionDetails> posizioniContratto = new List<SAPPositionDetails>();

            Enums.CommercialContractFromSAPModalita metodoSAP = (Enums.CommercialContractFromSAPModalita)Enum.Parse(typeof(Enums.CommercialContractFromSAPModalita), paramIn.Operazione, true);
            var sequenzaOperazioni = SAPHelpers.GetSequenzaOperazioni(metodoSAP);
            // se è fallita in fase di Validazione 
            if (statoRichiesta.IsFailed)
            {
                ReadModel.CommercialContractSAPSequenzaEsecuzione dettagliSequenzaElaborazione = readModelInterface.GetCommercialContractSAPSequenzaEsecuzione(paramIn.IDRichiesta, paramIn.IDSequenza);
                ReadModel.CommercialContractFromSAP parsedResult = new ReadModel.CommercialContractFromSAP();
                if (paramIn.IDSequenza == sequenzaOperazioni.Operazioni[0].IDSequenza)
                {
                    parsedResult = GetParsedValidationResult<ReadModel.CommercialContractFromSAP>(dettagliSequenzaElaborazione.ParametriRisposta, paramIn.IDContratto, versionID, paramIn.CodiceContratto);
                }
                else
                {
                    parsedResult = GetParsedValidationResult<ReadModel.CommContractSAPRichiesteData>(JsonSerializer.ObjectToString<ReadModel.CommContractSAPRichiesteData>(paramIn), paramIn.IDContratto, versionID, paramIn.CodiceContratto);
                }
                if (parsedResult != null)
                {
                    validationResultData = parsedResult.validationResult.Select(r => new ValidationResult
                    {
                        code = r.errorCode,
                        description = r.errorMessage
                    }).ToList();
                }
            }

            DTO.CommercialContractFromSAP_Request richiesta = JsonSerializer.StringToObject<DTO.CommercialContractFromSAP_Request>(paramIn.ParametriRichiesta);

            if (contract != null)
            {
                posizioniContratto = GetParsedServiziContrattoForCallback(richiesta, contract);
            }
            DTO.CommercialContractFromSAP_Response result = new DTO.CommercialContractFromSAP_Response
            {
                id = paramIn.IDContratto.ToString(),
                xCorrelationId = paramIn.xCorrelationId,
                validFrom = richiesta.dataInizioCompetenza,//contract.ContractEffectiveDate,
                validTo = richiesta.dataScadenzaContratto,//contract.ContractExpirationDate,
                login =richiesta.login.ToString(),// paramIn.IDLogin.ToString(),
                registryId =richiesta.idAnagrafica.ToString(),// paramIn.IDAnagrafica.ToString(),
                aru = richiesta.cloudUserName, 
                contractCode = richiesta.codiceContratto,//paramIn.CodiceContratto,
                contractVersion = richiesta.versioneContratto,
                success = !statoRichiesta.IsFailed,
                positions = posizioniContratto,
                errors = validationResultData
            };
            //errore contratto non trovato 
            //se il metodo è insert e non ha passato la validazione il contratto non esiste           

            return result;
        }
        public DTO.CommercialContractUpdate GetParsedDataUpdate(DTO.CommercialContractFromSAP_Request paramIn)
        {//update diretto
            var contract = readModelInterface.GetCommercialContract(paramIn.idContratto.GetValueOrDefault(0));
            string contractStamp = readModelInterface.GetCommercialContractBasicInfo(paramIn.idContratto.GetValueOrDefault(0)).ContractStamp;
            bool forceNewVersion = true;
            contract.Notes.ForEach(nota => { 
                
            });
            var dateScadenzaRettificata = paramIn.dataScadenzaContratto;

            if (paramIn.dataScadenzaContratto.HasValue && contract.ContractExpirationDate.HasValue &&
                paramIn.dataScadenzaContratto.Value < contract.ContractExpirationDate.Value)
            {
                ReadModel.CommercialContractCalendarSpan difference = new ReadModel.CommercialContractCalendarSpan();

               
                    difference = SAPHelpers.DifferenceInMonthsAndDays(contract.ContractExpirationDate.Value, paramIn.dataScadenzaContratto.Value);

                    if (difference.Months <= 0 && difference.Days == 1)
                    {
                    dateScadenzaRettificata = contract.ContractExpirationDate;
                    }
                
            }
            Enums.CommercialContractFromSAPModalita metodoSAP = (Enums.CommercialContractFromSAPModalita)Enum.Parse(typeof(Enums.CommercialContractFromSAPModalita), paramIn.modalita.ToString(), true);

            if (paramIn.dataScadenzaContratto.HasValue && metodoSAP!=Enums.CommercialContractFromSAPModalita.Inserimento)
            {
                    dateScadenzaRettificata = paramIn.dataScadenzaContratto;
            }







            DTO.CommercialContractUpdate result = new DTO.CommercialContractUpdate
            {
                ContractId = paramIn.idContratto,
                ContractVersionId = contract.ContractVersionId,
                CompanyId = contract.CompanyId,
                BrandId = contract.BrandId,
                LoginId = contract.LoginId,
                ContractCode = contract.ContractCode,
                OfferCode = SetParsedOfferCodeFromSAP(paramIn),//contract.OfferCode,
                ContractEmail = contract.ContractEmail,
                NegotiationInProgress = contract.NegotiationInProgress,
                RenewalFromCustomerArea = contract.RenewalFromCustomerArea,
                IsDraft = false,
                IsDummy = false,
                ContractDate = paramIn.dataContratto,
                ContractDurationMonth = paramIn.mesiDurataContratto,
                IsAutoRenew = paramIn.rinnovoTacito.GetValueOrDefault(false),
                RenewDurationMonth = paramIn.durataRinnovoTacito,
                PaymentTermId = contract.PaymentTermId,
                OneTimePaymentTermId = contract.OneTimePaymentTermId,
                BillingTypeId = contract.BillingTypeId,
                BillingMonthlyFrequency = contract.BillingMonthlyFrequency,
                Notes = SetParsedNoteContrattoFromSAP(paramIn,contract),// impostare le note 
                BillingNote = SetParsedBillingNoteContrattoFromSAP(paramIn),// impostare le note 
                SendMailToCustomer = contract.SendMailToCustomer,
                IsBillingBody = contract.IsBillingBody,
                IsBillingLocked = contract.IsBillingLocked,
                AccountingCode = contract.AccountingCode,
                SalesOperatorAddressId = contract.SalesOperatorAddressId,
                IsBillingPostponed = contract.IsBillingPostponed,
                IsFlexible = contract.IsFlexible,
                OfferCodeCurrent = contract.OfferCodeCurrent,
                ContractServices = GetParsedServiziContratto(paramIn, contract),
                IdDocumento = contract.IdDocumento,
                CodiceCIG = contract.CodiceCIG,
                IsBillingManually = contract.IsBillingManually,
                ForcedActivationDate = contract.ForcedActivationDate,
                ContractExpirationDate = dateScadenzaRettificata, //paramIn.dataScadenzaContratto,
                Attachments = SAPDefaultValues.Attachments,
                ForceNewVersion = forceNewVersion,
                ContractStamp = contractStamp
            };
            return result;
        }
        public DTO.ChangeContractStatusRequest GetParsedDataChangeStatus(DTO.CommercialContractFromSAP_Request paramIn)
        {
            //disdici
            var contract = readModelInterface.GetCommercialContract(paramIn.idContratto.GetValueOrDefault(0));
            DTO.ChangeContractStatusRequest result = new DTO.ChangeContractStatusRequest
            {
                ContractId = paramIn.idContratto.GetValueOrDefault(),
                StatusId = (int)Aruba.Business.ReadModel.Enums.CommercialContractStatus.Disabled,
                VersionId = contract.ContractVersionId,
                IsAutoRenew = contract.IsAutoRenew.GetValueOrDefault(false),
                ChangeStatusDate = paramIn.dataScadenzaContratto.GetValueOrDefault(DateTime.UtcNow.Date)
            };
            return result;
        }
        public DTO.ContractRenewPar GetParsedDataRenew(DTO.CommercialContractFromSAP_Request paramIn)
        {//estendi durata
         //rileggo il contratto
            var contract = readModelInterface.GetCommercialContract(paramIn.idContratto.GetValueOrDefault(0));
            // mesiEstensione differenza con la rev precedente
            int mesiDurataContratto = paramIn.mesiDurataContratto.Value - contract.ContractDurationMonth.GetValueOrDefault(0);

            DTO.ContractRenewPar result = new DTO.ContractRenewPar
            {
                ContractCode = paramIn.codiceContratto,
                RenewalMonths = mesiDurataContratto,//da fare la differenza con la rev precedente
                sendMailToCustomer = false,
                sendMailToSellers = false,
                sendMailToOperators = false,
                uniqueContextCode = string.Empty,
                IsAutoRenew = contract.IsAutoRenew.GetValueOrDefault(false),//dalla rev precedente
                MinContractDuration = null
            };
            return result;
        }
        
        public DTO.CommercialContractToProcess GetParsedDataRenewOrder(DTO.CommercialContractFromSAP_Request paramIn)
        {//estendi durata solo rinnovo ordine 
         //rileggo il contratto
            var contract = readModelInterface.GetCommercialContract(paramIn.idContratto.GetValueOrDefault(0));
           
            DTO.CommercialContractToProcess result = new DTO.CommercialContractToProcess
            {
                ContractCode = paramIn.codiceContratto,
                VersionId = contract.ContractVersionId,
                SavingType = DTO.Enums.CommContractsRequestSavingType.Renew
            };
            return result;
        }
        private InsertCommercialContractMigrationSAPRequest GetParsedDataInsertMigration(CommercialContractFromSAP_Request paramIn)
        {//subentro 
            string oldContractCode = getListaContrattiDiRiferimento(paramIn.serviziContratto).FirstOrDefault();

            var contract = readModelInterface.GetCommercialContractBasicInfo(oldContractCode);

            DTO.InsertCommercialContractMigrationSAPRequest result = new DTO.InsertCommercialContractMigrationSAPRequest
            {
                ContractId = contract.ContractId,
                NewLoginId = paramIn.idLogin,
                MigrationDate = paramIn.dataContratto,
                ContractCodeMappings = new List<InsertCommercialContractMigrationSAPRequest.ContractCodeMappingSAP>
                {
                    new InsertCommercialContractMigrationSAPRequest.ContractCodeMappingSAP{
                        CurrentContractCode = oldContractCode,
                        NewContractCode=paramIn.codiceContratto,
                        MigrationDate= paramIn.dataContratto,
                        ServiziContratto=paramIn.serviziContratto
                    }
                }
            };
            return result;
        }
        private MigrateCommercialContractRequest GetParsedDataMigrate(CommercialContractFromSAP_Request paramIn)
        {
            string codiceContratto = getListaContrattiDiRiferimento(paramIn.serviziContratto).FirstOrDefault();

            DTO.MigrateCommercialContractRequest result = new DTO.MigrateCommercialContractRequest
            {
                ContractCode = codiceContratto,
                MigrateWithAutoRenew = paramIn.rinnovoTacito.GetValueOrDefault(false),
                ExpirationDate = paramIn.dataScadenzaContratto
            };
            return result;
        }
        private CommercialContractDeleteSubentriPosizioniSAP GetParsedDataDeleteMigrationCorrelation(CommercialContractFromSAP_Request paramIn)
        {
            string oldContractCode = getListaContrattiDiRiferimento(paramIn.serviziContratto).FirstOrDefault();

            var contract = readModelInterface.GetCommercialContractBasicInfo(oldContractCode);
            var oldContract = readModelInterface.GetCommercialContract(contract.ContractId);

            DTO.CommercialContractDeleteSubentriPosizioniSAP result = new CommercialContractDeleteSubentriPosizioniSAP
            {
                IDContratto = oldContract.ContractId,
                IDVersione = oldContract.ContractVersionId
            };
            return result;
        }
       public DTO.CommercialContractSAPPreparaUpdate GetParsedDataPrepareUpdate(ReadModel.CommercialContract contract, bool forceNewVersion, bool isToNormalize, List<DTO.CommercialContractSAPService> newContractServices)
        {
            //update da prepara contratto 
            string contractStamp = readModelInterface.GetCommercialContractBasicInfo(contract.ContractId).ContractStamp;
            List<DTO.CommercialContractService> contractServices = new List<DTO.CommercialContractService>();
            if (isToNormalize)
            {
                contractServices = newContractServices.Select(contractService => new DTO.CommercialContractService
                {
                    ServiceId = contractService.ServiceId.GetValueOrDefault(0) > 0 ? contractService.ServiceId : null,
                    ServiceArticleId = contractService.ServiceArticleId,
                    Description = contractService.Description,
                    PriceOneTime = contractService.PriceOneTime,
                    PriceMonthly = contractService.PriceMonthly,
                    Note = null,
                    Quantity = contractService.Quantity,
                    HasPricesInItemsDetail = contractService.HasPricesInItemsDetail,
                    ServiceMetadataCollection = new List<DTO.CommercialContractServiceMetadataItem>(),
                    IsMetadataReady = false,
                    IdPosizioneSAP = contractService.IdPosizioneSAP,
                    ServiceType = (DTO.CommercialContractServiceType)contractService.ServiceType,
                    Items = contractService.Items.Select(serviceItem => new DTO.CommercialContractServiceItem
                    {
                        ServiceItemId = serviceItem.ServiceItemId.GetValueOrDefault(0) > 0 ? serviceItem.ServiceItemId : null,
                        ArticleId = serviceItem.ArticleId,
                        Description = serviceItem.Description,
                        Quantity = serviceItem.Quantity,
                        ProductCode = serviceItem.ProductCode,
                        IsBaseConfig = serviceItem.IsBaseConfig,
                        IsBundle = serviceItem.IsBundle,
                        IsMasterServiceArticle = serviceItem.IsMasterServiceArticle,
                        IsDiscountArticle = serviceItem.IsDiscountArticle,
                        PriceOneTime = serviceItem.PriceOneTime,
                        PriceMonthly = serviceItem.PriceMonthly,
                        IdPosizioneSAP = serviceItem.IdPosizioneSAP,
                        ActivationDate = serviceItem.ServiceItemId.GetValueOrDefault(0) > 0 ? contract.ContractServices.Where(s => s.ServiceId==contractService.ServiceId).SingleOrDefault().Items.Where(i => i.ServiceItemId==serviceItem.ServiceItemId).SingleOrDefault().ActivationDate : serviceItem.ActivationDate,
                        ExpirationDate = serviceItem.ServiceItemId.GetValueOrDefault(0) > 0 ? contract.ContractServices.Where(s => s.ServiceId == contractService.ServiceId).SingleOrDefault().Items.Where(i => i.ServiceItemId == serviceItem.ServiceItemId).SingleOrDefault().ExpirationDate : serviceItem.ExpirationDate,
                        IdPosizioneSAPRif = serviceItem.IdPosizioneSAPRif
                    }).ToList()
                }).ToList();
            }
            else
            {
                contractServices = contract.ContractServices.Select(contractService => new DTO.CommercialContractService
                {
                    ServiceId = contractService.ServiceId,
                    ServiceArticleId = contractService.ServiceArticleId,
                    Description = contractService.Description,
                    PriceOneTime = contractService.PriceOneTime,
                    PriceMonthly = contractService.PriceMonthly,
                    Note = null,
                    Quantity = contractService.Quantity,
                    HasPricesInItemsDetail = contractService.HasPricesInItemsDetail,
                    ServiceMetadataCollection = new List<DTO.CommercialContractServiceMetadataItem>(),
                    IsMetadataReady = false,
                    IdPosizioneSAP = contractService.IdPosizioneSAP,
                    ServiceType = (DTO.CommercialContractServiceType)contractService.ServiceType,
                    Items = contractService.Items.Select(serviceItem => new DTO.CommercialContractServiceItem
                    {
                        ServiceItemId = serviceItem.ServiceItemId,
                        ArticleId = serviceItem.ArticleId,
                        Description = serviceItem.Description,
                        Quantity = serviceItem.Quantity,
                        ProductCode = serviceItem.ProductCode,
                        IsBaseConfig = serviceItem.IsBaseConfig,
                        IsBundle = serviceItem.IsBundle,
                        IsMasterServiceArticle = serviceItem.IsMasterServiceArticle,
                        IsDiscountArticle = serviceItem.IsDiscountArticle,
                        PriceOneTime = serviceItem.PriceOneTime,
                        PriceMonthly = serviceItem.PriceMonthly,
                        IdPosizioneSAP = serviceItem.IdPosizioneSAP,
                        ActivationDate = serviceItem.ActivationDate,
                        ExpirationDate = serviceItem.ExpirationDate,
                        IdPosizioneSAPRif = serviceItem.IdPosizioneSAPRif
                    }).ToList()
                }).ToList();
            }

            DTO.CommercialContractSAPPreparaUpdate result = new DTO.CommercialContractSAPPreparaUpdate
            {
                ContractId = contract.ContractId,
                ContractVersionId = contract.ContractVersionId,
                CompanyId = contract.CompanyId,
                BrandId = contract.BrandId,
                LoginId = contract.LoginId,
                ContractCode = contract.ContractCode,
                OfferCode = contract.OfferCode,
                ContractEmail = contract.ContractEmail,
                NegotiationInProgress = contract.NegotiationInProgress,
                RenewalFromCustomerArea = contract.RenewalFromCustomerArea,
                IsDraft = false,
                IsDummy = contract.IsDummy,
                ContractDate = contract.ContractDate,
                ContractDurationMonth = contract.ContractDurationMonth,
                IsAutoRenew = contract.IsAutoRenew.GetValueOrDefault(false),
                RenewDurationMonth = contract.RenewDurationMonth,
                PaymentTermId = contract.PaymentTermId,
                OneTimePaymentTermId = contract.OneTimePaymentTermId,
                BillingTypeId = contract.BillingTypeId,
                BillingMonthlyFrequency = contract.BillingMonthlyFrequency,
                Notes = contract.Notes.Select(note => new DTO.CommercialContractNote {
                    IsAdded = false,
                    IsChanged = false,
                    IsDeleted = false,
                    Content = note.Content,
                    NoteId = note.NoteId
                }).ToList(),
                BillingNote = contract.BillingNote,
                SendMailToCustomer = contract.SendMailToCustomer,
                IsBillingBody = contract.IsBillingBody,
                IsBillingLocked = true,//contract.IsBillingLocked,
                AccountingCode = contract.AccountingCode,
                SalesOperatorAddressId = contract.SalesOperatorAddressId,
                IsBillingPostponed = contract.IsBillingPostponed,
                IsFlexible = contract.IsFlexible,
                OfferCodeCurrent = contract.OfferCodeCurrent,
                ContractServices = contractServices,
                IdDocumento = contract.IdDocumento,
                CodiceCIG = contract.CodiceCIG,
                IsBillingManually = contract.IsBillingManually,
                ForcedActivationDate = contract.ForcedActivationDate,
                ContractExpirationDate = contract.ContractExpirationDate,
                Attachments = contract.Attachments.Select(attachment => new DTO.CommercialContractAttachmentInfo {
                    InternalId = null,
                    AttachmentId = attachment.AttachmentId,
                    Filename = attachment.Filename,
                    InternalFilename = attachment.InternalFilename,
                    UploadDate = attachment.UploadDate
                }).ToList(),
                ForceNewVersion = forceNewVersion,
                ContractStamp = contractStamp,
                newContractServices = newContractServices
            };
            return result;
        }
        public CommercialContractUpdate GetParsedDataPrepareUpdate(CommercialContractSAPPreparaUpdate contract)
        {
            //update da prepara contratto 
            string contractStamp = readModelInterface.GetCommercialContractBasicInfo(contract.ContractId.Value).ContractStamp;
            List<DTO.CommercialContractService> contractServices = new List<DTO.CommercialContractService>();
            bool forceNewVersion = true;
            contractServices = contract.newContractServices.Select(contractService => new DTO.CommercialContractService
            {
                ServiceId = contractService.ServiceId.GetValueOrDefault(0) > 0 ? contractService.ServiceId : null,
                ServiceArticleId = contractService.ServiceArticleId,
                Description = contractService.Description,
                PriceOneTime = contractService.PriceOneTime,
                PriceMonthly = contractService.PriceMonthly,
                Note = null,
                Quantity = contractService.Quantity,
                HasPricesInItemsDetail = contractService.HasPricesInItemsDetail,
                ServiceMetadataCollection = new List<DTO.CommercialContractServiceMetadataItem>(),
                IsMetadataReady = false,
                IdPosizioneSAP = contractService.IdPosizioneSAP,
                ServiceType = (DTO.CommercialContractServiceType)contractService.ServiceType,
                Items = contractService.Items.Select(serviceItem => new DTO.CommercialContractServiceItem
                {
                    ServiceItemId = serviceItem.ServiceItemId.GetValueOrDefault(0) > 0 ? serviceItem.ServiceItemId : null,
                    ArticleId = serviceItem.ArticleId,
                    Description = serviceItem.Description,
                    Quantity = serviceItem.Quantity,
                    ProductCode = serviceItem.ProductCode,
                    IsBaseConfig = serviceItem.IsBaseConfig,
                    IsBundle = serviceItem.IsBundle,
                    IsMasterServiceArticle = serviceItem.IsMasterServiceArticle,
                    IsDiscountArticle = serviceItem.IsDiscountArticle,
                    PriceOneTime = serviceItem.PriceOneTime,
                    PriceMonthly = serviceItem.PriceMonthly,
                    IdPosizioneSAP = serviceItem.IdPosizioneSAP,
                    ActivationDate = serviceItem.ServiceItemId.GetValueOrDefault(0) > 0 ? contract.ContractServices.Where(s => s.ServiceId == contractService.ServiceId).SingleOrDefault().Items.Where(i => i.ServiceItemId == serviceItem.ServiceItemId).SingleOrDefault().ActivationDate : serviceItem.ActivationDate,
                    ExpirationDate = serviceItem.ServiceItemId.GetValueOrDefault(0) > 0 ? contract.ContractServices.Where(s => s.ServiceId == contractService.ServiceId).SingleOrDefault().Items.Where(i => i.ServiceItemId == serviceItem.ServiceItemId).SingleOrDefault().ExpirationDate : serviceItem.ExpirationDate,
                    IdPosizioneSAPRif = serviceItem.IdPosizioneSAPRif
                }).ToList()
            }).ToList();
            DTO.CommercialContractUpdate result = new DTO.CommercialContractUpdate
            {
                ContractId = contract.ContractId,
                ContractVersionId = contract.ContractVersionId,
                CompanyId = contract.CompanyId,
                BrandId = contract.BrandId,
                LoginId = contract.LoginId,
                ContractCode = contract.ContractCode,
                OfferCode = contract.OfferCode,
                ContractEmail = contract.ContractEmail,
                NegotiationInProgress = contract.NegotiationInProgress,
                RenewalFromCustomerArea = contract.RenewalFromCustomerArea,
                IsDraft = false,
                IsDummy = contract.IsDummy,
                ContractDate = contract.ContractDate,
                ContractDurationMonth = contract.ContractDurationMonth,
                IsAutoRenew = contract.IsAutoRenew.GetValueOrDefault(false),
                RenewDurationMonth = contract.RenewDurationMonth,
                PaymentTermId = contract.PaymentTermId,
                OneTimePaymentTermId = contract.OneTimePaymentTermId,
                BillingTypeId = contract.BillingTypeId,
                BillingMonthlyFrequency = contract.BillingMonthlyFrequency,
                Notes = contract.Notes.Select(note => new DTO.CommercialContractNote
                {
                    IsAdded = false,
                    IsChanged = false,
                    IsDeleted = false,
                    Content = note.Content,
                    NoteId = note.NoteId
                }).ToList(),
                BillingNote = contract.BillingNote,
                SendMailToCustomer = contract.SendMailToCustomer,
                IsBillingBody = contract.IsBillingBody,
                IsBillingLocked = contract.IsBillingLocked,
                AccountingCode = contract.AccountingCode,
                SalesOperatorAddressId = contract.SalesOperatorAddressId,
                IsBillingPostponed = contract.IsBillingPostponed,
                IsFlexible = contract.IsFlexible,
                OfferCodeCurrent = contract.OfferCodeCurrent,
                ContractServices = contractServices,
                IdDocumento = contract.IdDocumento,
                CodiceCIG = contract.CodiceCIG,
                IsBillingManually = contract.IsBillingManually,
                ForcedActivationDate = contract.ForcedActivationDate,
                ContractExpirationDate = contract.ContractExpirationDate,
                Attachments = contract.Attachments.Select(attachment => new DTO.CommercialContractAttachmentInfo
                {
                    InternalId = null,
                    AttachmentId = attachment.AttachmentId,
                    Filename = attachment.Filename,
                    InternalFilename = attachment.InternalFilename,
                    UploadDate = attachment.UploadDate
                }).ToList(),
                ForceNewVersion = forceNewVersion,
                ContractStamp = contractStamp
            };
            return result;
        }
        public DTO.CommercialContractUpdate GetParsedDataPrepareInvoicing(ReadModel.CommercialContract contract, bool forceNewVersion, List<DTO.CommercialContractSAPService> newContractServices)
        {
            //invoicing da prepara contratto 
            string contractStamp = readModelInterface.GetCommercialContractBasicInfo(contract.ContractId).ContractStamp;
            List<DTO.CommercialContractService> contractServices = new List<DTO.CommercialContractService>();
            contractServices = contract.ContractServices.Select(contractService => new DTO.CommercialContractService
            {
                ServiceId = contractService.ServiceId,
                ServiceArticleId = contractService.ServiceArticleId,
                Description = contractService.Description,
                PriceOneTime = contractService.PriceOneTime,
                PriceMonthly = contractService.PriceMonthly,
                Note = null,
                Quantity = contractService.Quantity,
                HasPricesInItemsDetail = contractService.HasPricesInItemsDetail,
                ServiceMetadataCollection = new List<DTO.CommercialContractServiceMetadataItem>(),
                IsMetadataReady = false,
                IdPosizioneSAP = contractService.IdPosizioneSAP,
                ServiceType = (DTO.CommercialContractServiceType)contractService.ServiceType,
                Items = contractService.Items.Select(serviceItem => new DTO.CommercialContractServiceItem
                {
                    ServiceItemId = serviceItem.ServiceItemId,
                    ArticleId = serviceItem.ArticleId,
                    Description = serviceItem.Description,
                    Quantity = serviceItem.Quantity,
                    ProductCode = serviceItem.ProductCode,
                    IsBaseConfig = serviceItem.IsBaseConfig,
                    IsBundle = serviceItem.IsBundle,
                    IsMasterServiceArticle = serviceItem.IsMasterServiceArticle,
                    IsDiscountArticle = serviceItem.IsDiscountArticle,
                    PriceOneTime = serviceItem.PriceOneTime,
                    PriceMonthly = serviceItem.PriceMonthly,
                    IdPosizioneSAP = serviceItem.IdPosizioneSAP,
                    ActivationDate = serviceItem.ActivationDate,
                    ExpirationDate = serviceItem.ExpirationDate,
                    IdPosizioneSAPRif = serviceItem.IdPosizioneSAPRif
                }).ToList()
            }).ToList();

            DTO.CommercialContractUpdate result = new DTO.CommercialContractUpdate
            {
                ContractId = contract.ContractId,
                ContractVersionId = contract.ContractVersionId,
                CompanyId = contract.CompanyId,
                BrandId = contract.BrandId,
                LoginId = contract.LoginId,
                ContractCode = contract.ContractCode,
                OfferCode = contract.OfferCode,
                ContractEmail = contract.ContractEmail,
                NegotiationInProgress = contract.NegotiationInProgress,
                RenewalFromCustomerArea = contract.RenewalFromCustomerArea,
                IsDraft = false,
                IsDummy = contract.IsDummy,
                ContractDate = contract.ContractDate,
                ContractDurationMonth = contract.ContractDurationMonth,
                IsAutoRenew = contract.IsAutoRenew.GetValueOrDefault(false),
                RenewDurationMonth = contract.RenewDurationMonth,
                PaymentTermId = contract.PaymentTermId,
                OneTimePaymentTermId = contract.OneTimePaymentTermId,
                BillingTypeId = contract.BillingTypeId,
                BillingMonthlyFrequency = contract.BillingMonthlyFrequency,
                Notes = contract.Notes.Select(note => new DTO.CommercialContractNote
                {
                    IsAdded = false,
                    IsChanged = false,
                    IsDeleted = false,
                    Content = note.Content,
                    NoteId = note.NoteId
                }).ToList(),
                BillingNote = contract.BillingNote,
                SendMailToCustomer = contract.SendMailToCustomer,
                IsBillingBody = contract.IsBillingBody,
                IsBillingLocked = contract.IsBillingLocked,
                AccountingCode = contract.AccountingCode,
                SalesOperatorAddressId = contract.SalesOperatorAddressId,
                IsBillingPostponed = contract.IsBillingPostponed,
                IsFlexible = contract.IsFlexible,
                OfferCodeCurrent = contract.OfferCodeCurrent,
                ContractServices = contractServices,
                IdDocumento = contract.IdDocumento,
                CodiceCIG = contract.CodiceCIG,
                IsBillingManually = contract.IsBillingManually,
                ForcedActivationDate = contract.ForcedActivationDate,
                ContractExpirationDate = contract.ContractExpirationDate,
                Attachments = contract.Attachments.Select(attachment => new DTO.CommercialContractAttachmentInfo
                {
                    InternalId = null,
                    AttachmentId = attachment.AttachmentId,
                    Filename = attachment.Filename,
                    InternalFilename = attachment.InternalFilename,
                    UploadDate = attachment.UploadDate
                }).ToList(),
                ForceNewVersion = forceNewVersion,
                ContractStamp = contractStamp
            };

            return result;
        }

        internal static CommercialContractFromSAP_Request GetParsedDataFromSap(CommercialContractFromSAP contractRequest)
        {
            
            CommercialContractFromSAP_Request result = new CommercialContractFromSAP_Request {
                modalita = ConvertStringToInt(contractRequest.changeType).GetValueOrDefault(-1),
                xCorrelationId = contractRequest.xCorrelationId,
                idContratto = ConvertStringToInt(contractRequest.id),
                login = contractRequest.legacyLogin,
                idLogin = GetLoginByID(contractRequest.legacyLogin).GetValueOrDefault(-1),
                idAnagrafica= ConvertStringToInt(contractRequest.legacyRegistryId).GetValueOrDefault(-1),
                cloudUserName=contractRequest.aru,
                codiceContratto=contractRequest.contractCode,
                versioneContratto=contractRequest.contractVersion,
                dataContratto = FixDateTimeErrorToNull(contractRequest.placedOn),
                dataInizioCompetenza=contractRequest.startsOn,
                dataScadenzaContratto=contractRequest.expiresOn,
                mesiDurataContratto=contractRequest.monthsContractDuration,
                rinnovoTacito=contractRequest.automaticRenewal,
                durataRinnovoTacito=contractRequest.monthsRenewalDuration,
                serviziContratto= GetParsedServiziContrattoDettaglioFromPositionDetails(contractRequest.positions,contractRequest.texts),
                testi= GetParsedTestiContrattoFromSAP(contractRequest.texts),
                note = GetParsedNoteContrattoFromSAP(contractRequest.notes),
                documenti= GetParsedDocumentiContrattoFromSAP(contractRequest.documents)
            };
            return result;
        }

        private static List<ServizioContrattoDettaglio> GetParsedServiziContrattoDettaglioFromPositionDetails(List<PositionDetails> positions, List<SAPTextDetails> objTexts)
        {
            string idTesto = "Z9MA";
            var listaTesti = (objTexts!= null && objTexts.Count > 0 && objTexts.Any(testo => testo.id.Contains(idTesto))) ? objTexts.Where(testo => testo.id.Contains(idTesto)).ToList() : new List<SAPTextDetails>();
            /*
             * var technorailServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);


             int? bundleId = technorailServReadModelInterface.GetBundleIdOfOfArticle(order.ServiceArticleID);
             */
            //var serverConfig = CommercialContractController.GetInitialServerConfiguration(1, 2);
            SAPHelpers SAPHelpers = new SAPHelpers();
            var serviziContratto = positions.Select(service => new DTO.ServizioContrattoDettaglio
            {
                tipoAttivita= service.operationType,
                idArticolo= service.packageId.GetValueOrDefault(service.itemArticleId.GetValueOrDefault(-1)),
                posizioneSAP=ConvertStringToInt(service.sapPosition).GetValueOrDefault(-1),
                descrizione= 
                (listaTesti.Any(testo => testo.position == service.sapPosition)
                ? 
                string.Concat(
                    listaTesti.Where(testo => testo.position==service.sapPosition).Select(testo => testo.text)?.ToArray<string>())
                : service.description), //recuperare il testo esteso da testi - verificare come viene passato il valore quando troncato
                prezzoUnaTantum= GetParsedPrice(service.unaTantumUnitPrice,service.qtyPriceRef), // verificare come viene passato il prezzo e se deve essere diviso per la quantità
                prezzoMensile = GetParsedPrice(service.monthlyPrice,service.qtyPriceRef),// verificare come viene passato il prezzo e se deve essere diviso per la quantità
                quantita=service.qty.ToInt(),
                prezziSulDettaglioPresenti=service.priceDetail,
                dataInizioValidita=service.startsOn,
                dataFineValidita=service.endsOn,
                contrattoDiRiferimento=service.contractReference,
                posizioneContrattoDiRiferimento = ConvertStringToInt(service.contractReferencePosition),
                tipoServizio= GetParsedServiceType(service.serviceType).GetValueOrDefault(3),
                idPacchetto=service.packageId,
                idArticoloOrdine =service.orderArticleId,
                idArticoloItem=service.itemArticleId,
                idOSA=service.osaId,
                tipoMateriale=service.materialType,
                codiceMaterialeSAP =service.sapMaterialNo,
                configurazioneMaterialeSAP= service.configuration.Select(conf=> new ConfigurazioneMateriale {caratteristica=conf.characteristic, valore=conf.value})?.ToList(),
                items= service.items.Select(serviceItem =>new DTO.ItemDettaglio {
                    tipoAttivita = serviceItem.operationType,
                    idArticolo = serviceItem.itemArticleId.GetValueOrDefault(-1),
                    posizioneSAP = ConvertStringToInt(serviceItem.sapPosition).GetValueOrDefault(-1),
                    descrizione =
                (listaTesti.Any(testo => testo.position == serviceItem.sapPosition)
                ?
                string.Concat(
                    listaTesti.Where(testo => testo.position == serviceItem.sapPosition).Select(testo => testo.text)?.ToArray<string>())
                : serviceItem.description), //recuperare il testo esteso da testi - verificare come viene passato il valore quando troncato
                    quantita = serviceItem.qty.ToInt(),
                    prezzoUnaTantum = GetParsedPrice(serviceItem.unaTantumUnitPrice ,serviceItem.qtyPriceRef), // verificare come viene passato il prezzo e se deve essere diviso per la quantità
                    prezzoMensile = GetParsedPrice(serviceItem.monthlyPrice ,serviceItem.qtyPriceRef),// verificare come viene passato il prezzo e se deve essere diviso per la quantità
                    dataInizioValidita = serviceItem.startsOn,
                    dataFineValidita = serviceItem.endsOn,
                    contrattoDiRiferimento = serviceItem.contractReference,
                    posizioneContrattoDiRiferimento = ConvertStringToInt(serviceItem.contractReferencePosition),
                    idPacchetto = serviceItem.packageId,
                    idArticoloOrdine = serviceItem.orderArticleId,
                    idArticoloItem = serviceItem.itemArticleId,
                    idOSA = serviceItem.osaId,
                    tipoMateriale=serviceItem.materialType,
                    codiceMaterialeSAP = serviceItem.sapMaterialNo,
                    configurazioneMaterialeSAP= serviceItem.configuration.Select(conf => new ConfigurazioneMateriale { caratteristica = conf.characteristic, valore = conf.value })?.ToList()
                }).ToList()
            }).ToList();

            return serviziContratto;
        }
        private static List<TestiContrattoDettaglio> GetParsedTestiContrattoFromSAP(List<SAPTextDetails> objTesti)
        {
            List<TestiContrattoDettaglio> testiContratto = objTesti.Select(testo => new TestiContrattoDettaglio {
                idTesto= testo.id,
                numeroPosizione=testo.position,
                progressivoTesto=testo.textProgressive,
                testo=testo.text
            }).ToList();
            return testiContratto;
        }
        private static List<NoteContrattoDettaglio> GetParsedNoteContrattoFromSAP(List<SAPNoteDetails> objNote)
        {
            List<NoteContrattoDettaglio> noteContratto = objNote.Select(nota => new NoteContrattoDettaglio {
                progressivoNota = nota.progressive,
                utente = nota.user,
                timestamp = nota.timestamp,
                progressivoTesto = nota.textProgressive,
                testo = nota.text
            }).ToList();
            return noteContratto;
        }

        private static List<DocumentiContrattoDettaglio> GetParsedDocumentiContrattoFromSAP(List<SAPDocumentDetails> objDocumenti)
        {
            List<DocumentiContrattoDettaglio> documentiContratto = objDocumenti.Select(documento => new DocumentiContrattoDettaglio {
                id= documento.id,
                fileName = documento.fileName,
                internalFileName = documento.internalFileName,
                uploadDate = documento.uploadedOn
            }).ToList();
            return documentiContratto;
        }



        private string SetParsedBillingNoteContrattoFromSAP(CommercialContractFromSAP_Request paramIn)
        {
            return SetParsedTestiFromSAP(paramIn, "0002");
        }
        private string SetParsedOfferCodeFromSAP(CommercialContractFromSAP_Request paramIn)
        {
            return SetParsedTestiFromSAP(paramIn, "ZC48");
        }
        private string SetParsedTestiFromSAP(CommercialContractFromSAP_Request paramIn, string refTesto)
        {
            string result = null;
            if(paramIn.testi != null)
            {
                if (paramIn.testi.Count > 0 && paramIn.testi.Any(testo => testo.idTesto == refTesto))
                {
                    result = string.Concat(paramIn.testi.Where(testo => testo.idTesto == refTesto).Select(testo => testo.testo).ToArray<string>());
                }
            }
            return result;
        }
        private List<CommercialContractNote> SetParsedNoteContrattoFromSAP(CommercialContractFromSAP_Request paramIn, ReadModel.CommercialContract contract=null)
        {
            List<CommercialContractNote> noteContratto = new List<CommercialContractNote>();
            List<string> contractNoteList = (contract != null && contract.Notes.Count > 0) ? contract.Notes.Select(nota => nota.NoteId.ToString()).ToList() : new List<string>();
            List<NotaGrouped> noteGroup = new List<NotaGrouped>();
            List<string> activeNoteList = new List<string>();

            if (paramIn.note != null && paramIn.note.Count > 0)
            {
                // se la nota esiste nel contratto è modificata
                // se la nota non esiste nel contratto è aggiunta
                noteGroup = paramIn.note.GroupBy(note => new { note.progressivoNota })
                          .Select(nota => new NotaGrouped
                          {
                              progressivoNota = nota.Key.progressivoNota,
                              testoNota = string.Join("", nota.Select(i => i.testo)),
                              utente =  nota.Select(i => i.utente).FirstOrDefault(),
                              isNew = (contractNoteList.Count > 0 ? !contractNoteList.Contains(nota.Key.progressivoNota) : true),
                              timestamp = (string.IsNullOrWhiteSpace(nota.Select(i => i.timestamp).FirstOrDefault()))? DateTime.UtcNow: DateTime.Parse(nota.Select(i => i.timestamp).FirstOrDefault(), System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime()
                           }).ToList();
                activeNoteList = noteGroup.Select(nota => nota.progressivoNota).ToList();

                noteContratto.AddRange(noteGroup.Select(nota => new CommercialContractNote
                {
                    IsAdded = nota.isNew,
                    IsChanged = !nota.isNew,
                    IsDeleted = false,
                    Content = nota.testoNota,
                    IsFromSAP = true,
                    User = nota.utente,
                    ModifiedOn = nota.timestamp,
                    NoteId = ConvertStringToInt(nota.progressivoNota).GetValueOrDefault()
                }).ToList()) ;            
            }
            // non ci sono note devo togliere quelle del contratto               
            // o la nota nel contratto non è stata passata deve essere eliminata
            if (contract != null)
            {
            
                noteContratto.AddRange(
                    contract.Notes.Where(nota => !activeNoteList.Contains(nota.NoteId.ToString())).Select(nota => new CommercialContractNote
                    {
                        IsAdded = false,
                        IsChanged = false,
                        IsDeleted = true,
                        Content = nota.Content,
                        NoteId = nota.NoteId
                    }).ToList());                
            }
            
            return noteContratto;
        }
        public static DateTime? FixDateTimeErrorToNull(DateTime date)
        {
            if (date == DateTime.MinValue)
                return null;

            return date;
        }
        public static int? ConvertStringToInt(string stringValue)
        {
            // aggiungere il controllo sul valore nullo e sul risultato 
            int? result;
            int _result;

            if(int.TryParse(stringValue, out _result))
            {
                result = _result;
            }
            else
            {
                result = null;

            }

            return result;
        }
        private static int? GetParsedServiceType(string stringValue)
        {
            int? result;
            //service.serviceType
            result=ConvertStringToInt(stringValue);
            if (!result.HasValue && stringValue.Trim().Equals(string.Empty))
                result = (int)Enums.CommContractsServiceType.Discount;

            return result;
        }
        private static decimal? GetParsedPrice(decimal? price, int? priceDivider = null)
        {
            decimal? result = null;
            if (price.HasValue)
                result = (price.Value / priceDivider.GetValueOrDefault(1));

            return result;
        }
        private static int? GetLoginByID(string login)
        {
            int? result;
            COMM_ReadModelInterface commReadModelInterface= new COMM_ReadModelInterface(null);
            try
            {
                result = commReadModelInterface.GetIDLoginByLogin(login);
            }
            catch
            {
                result = null;
            }
           
            return result;
 
        }

        public List<CommercialContractEvasion> GetParsedDataPrepareEvasion(ReadModel.CommercialContract contract, List<CommercialContractSAPService> newContractServices)
        {
            //evasione da prepara contratto 
            List<CommercialContractEvasion> result = new List<CommercialContractEvasion>();
            // leggo gli items da evadere salvati in fase di split 
            List<ReadModel.CommercialContractSAPServiceItemToEvade> serviceToEvade = readModelInterface.GetCommContractsSAPServiceItemToEvade(idContratto: contract.ContractId).Where(x => !x.IsEvaded).ToList();
            if (serviceToEvade.Count > 0)
            {
                // dividere le evasioni in base alle date controllare che siano ordinate correttamente
                /*var serviceItems = serviceToEvade.GroupBy(service => service.EvasionDate)
                     .ToDictionary(service => service.Key, groupedService => groupedService.Select(x => new ServiceItemToEvade
                     {
                         ServiceId = x.CommContractsServicesID,
                         ServiceItemId = x.CommContractsServicesItemsID
                     }).ToList());
                */

                var serviceItems = serviceToEvade.GroupBy(grp => new { grp.IDContratto, grp.IDVersione, grp.EvasionDate }).Select(service => new DTO.CommercialContractEvasion
                {
                    ContractId = service.Key.IDContratto,
                    VersionId = service.Key.IDVersione,
                    EvasionDate = (DateTime)service.Key.EvasionDate,
                    ResourceAssignmentDatesKind = CommercialContractEvasionResourceAssignmentDatesKind.NotSpecified,
                    ServiceItemsToEvade = service.Select(x => new ServiceItemToEvade
                    {
                        ServiceId = x.CommContractsServicesID,
                        ServiceItemId = x.CommContractsServicesItemsID
                    }).ToList(),
                    ServiceItemSubstitutions = new ServiceItemSubstitutions(),
                    SendMail = false
                });


                result = serviceItems.ToList();
                /*result = serviceItems.Select(services => new DTO.CommercialContractEvasion
                {
                    ContractId = contract.ContractId,
                    VersionId = contract.ContractVersionId.GetValueOrDefault(0),
                    EvasionDate = (DateTime)services.Key,
                    ResourceAssignmentDatesKind = CommercialContractEvasionResourceAssignmentDatesKind.NotSpecified,
                    ServiceItemsToEvade = services.Value,
                    ServiceItemSubstitutions = new ServiceItemSubstitutions(),
                    SendMail = false
                }).ToList();*/
            }
            return result;
        }
        public List<CommercialContractEvasion> GetParsedDataEvasion(ReadModel.CommercialContract contract, ServicesActivity servicesActivity)
        {
            //evasione da integrazione
            List<CommercialContractEvasion> result = new List<CommercialContractEvasion>();
            List<ReadModel.CommercialContractSAPServiceItemToEvade> serviceToEvade = readModelInterface.GetCommContractsSAPServiceItemToEvade(idContratto: contract.ContractId).Where(x => !x.IsEvaded).ToList();
            int previousVersion = contract.ContractVersionId.GetValueOrDefault(0) > 1 ? contract.ContractVersionId.GetValueOrDefault(0) - 1 : 1;
            List<ReadModel.CommercialContractSAPServiceItemToEvade> downgradeToEvade = new List<ReadModel.CommercialContractSAPServiceItemToEvade>();
            List<ReadModel.CommercialContractSAPServiceItemToEvade> upgradeToEvade = new List<ReadModel.CommercialContractSAPServiceItemToEvade>();

            List<ReadModel.CommercialContractSAPServiceItemToEvade> itemsToEvade = readModelInterface.GetCommContractsSAPServiceItemToEvade(idContratto: contract.ContractId).Where(x => !x.IsEvaded).ToList();

            if (servicesActivity.serviceToDowngrade.Count > 0)
            {
                List<ReadModel.CommercialContractService> servicesDowngraded = readModelInterface.GetCommercialContractServices(contract.ContractId, previousVersion);
                servicesActivity.serviceToDowngrade.ForEach(service =>
                {
                    foreach (var serviceItem in service.items)
                    {
                        foreach (var itemToEvade in itemsToEvade)
                        {
                            if (itemToEvade.IdPosizioneSAP == serviceItem.posizioneSAP && itemToEvade.IDVersione <= contract.ContractVersionId)
                            {
                                var contractService = servicesDowngraded.FirstOrDefault(s => s.IdPosizioneSAP == service.posizioneSAP);
                                if (contractService != null && contractService.Items != null && contractService.Items.Count > 0)
                                {
                                    var contractServiceItem = contractService.Items.Where(i => i.IdPosizioneSAP == serviceItem.posizioneSAP).FirstOrDefault();
                                    if (contractServiceItem != null)
                                    {
                                        downgradeToEvade.Add(new ReadModel.CommercialContractSAPServiceItemToEvade
                                        {
                                            IDContratto = contract.ContractId,
                                            IDVersione = contract.ContractVersionId.Value,
                                            CommContractsServicesID = contractService.ServiceId,
                                            CommContractsServicesItemsID = contractServiceItem.ServiceItemId,
                                            OriginalServiceItemID = 0,
                                            IdPosizioneSAP = serviceItem.posizioneSAP,
                                            IdPosizioneSAPRif = 0,
                                            EvasionDate = serviceItem.dataFineValidita,
                                            IsEvaded = false,
                                        });
                                    }
                                }
                            }
                        }
                    }

                    //service.items.ForEach(serviceItem => {
                    //    downgradeToEvade.AddRange(itemsToEvade.Where(x => x.IdPosizioneSAP == serviceItem.posizioneSAP && x.IDVersione <= contract.ContractVersionId).Select(item => new ReadModel.CommercialContractSAPServiceItemToEvade
                    //    {
                    //        IDContratto = contract.ContractId,
                    //        IDVersione = contract.ContractVersionId.Value,
                    //        CommContractsServicesID = servicesDowngraded.FirstOrDefault(s => s.IdPosizioneSAP == service.posizioneSAP).ServiceId,
                    //        CommContractsServicesItemsID = servicesDowngraded.Where(s => s.IdPosizioneSAP == service.posizioneSAP).FirstOrDefault().Items.Where(i => i.IdPosizioneSAP == serviceItem.posizioneSAP).FirstOrDefault().ServiceItemId,
                    //        OriginalServiceItemID = 0,
                    //        IdPosizioneSAP = serviceItem.posizioneSAP,
                    //        IdPosizioneSAPRif = 0,
                    //        EvasionDate = serviceItem.dataFineValidita,
                    //        IsEvaded = false,
                    //    }).ToList());
                    //});
                });
            }
            if (servicesActivity.serviceToEvade.Count > 0) {

                servicesActivity.serviceToEvade.ForEach(service =>
                {
                    service.items.ForEach(serviceItem => {
                        upgradeToEvade.AddRange(itemsToEvade.Where(x => x.IdPosizioneSAP == serviceItem.posizioneSAP && x.IDVersione <= contract.ContractVersionId).Select(item => new ReadModel.CommercialContractSAPServiceItemToEvade
                        {
                            IDContratto = contract.ContractId,
                            IDVersione = item.IDVersione,
                            CommContractsServicesID = item.CommContractsServicesID,
                            CommContractsServicesItemsID = item.CommContractsServicesItemsID,
                            OriginalServiceItemID = 0,
                            IdPosizioneSAP = serviceItem.posizioneSAP,
                            IdPosizioneSAPRif = item.IdPosizioneSAPRif,
                            EvasionDate = serviceItem.dataInizioValidita,
                            IsEvaded = false,
                        }).ToList());
                    });
                });
            }
            serviceToEvade = (downgradeToEvade ?? Enumerable.Empty<ReadModel.CommercialContractSAPServiceItemToEvade>())
            .Union(upgradeToEvade ?? Enumerable.Empty<ReadModel.CommercialContractSAPServiceItemToEvade>()).ToList();
            if (serviceToEvade.Count>0)
            {              
                var serviceItems = serviceToEvade.GroupBy(grp => new { grp.IDContratto, grp.IDVersione, grp.EvasionDate }).OrderBy(service => service.Key.EvasionDate).ThenBy(service => service.Key.IDVersione).Select(service => new DTO.CommercialContractEvasion
                {
                    ContractId = service.Key.IDContratto,
                    VersionId = service.Key.IDVersione,
                    EvasionDate = (DateTime)service.Key.EvasionDate,
                    ResourceAssignmentDatesKind = CommercialContractEvasionResourceAssignmentDatesKind.NotSpecified,
                    ServiceItemsToEvade = service.OrderBy(item => item.IdPosizioneSAP).Select(item => new ServiceItemToEvade
                    {
                        ServiceId = item.CommContractsServicesID,
                        ServiceItemId = item.CommContractsServicesItemsID
                    }).ToList(),
                    ServiceItemSubstitutions = new ServiceItemSubstitutions(),
                    SendMail = false,
                    ServiceToDowngrade = servicesActivity.serviceToDowngradePerService.Where(x=>x.items.Count>0).ToList()
                });
                result = serviceItems.ToList();
            }
            return result;
        }
        private CommercialContractInsertServiceItemToEvadeSAPRequest GetParsedDataInsertServiceItemToEvade(CommercialContractFromSAP_Request paramIn)
        {
            int contractID = paramIn.idContratto.GetValueOrDefault(0);

            if (contractID <= 0)
            {
                contractID = readModelInterface.GetCommercialContractBasicInfo(paramIn.codiceContratto).ContractId;
            }
            var contract = readModelInterface.GetCommercialContract(contractID);
            
            DTO.CommercialContractInsertServiceItemToEvadeSAPRequest result = new DTO.CommercialContractInsertServiceItemToEvadeSAPRequest
            {
                modalita = paramIn.modalita,
                ContractId = contract.ContractId,
                ContractVersionId = contract.ContractVersionId,
                ContractCode = paramIn.codiceContratto,
                serviziContratto = paramIn.serviziContratto
            };
            return result;
        }

        public T GetParsedResult<T>(string valueToParse) where T : new()
        {
            T objResult = JsonSerializer.StringToObject<T>(valueToParse);
            return objResult;
        }
        public ReadModel.CommercialContractFromSAP GetParsedValidationResult<T>(string valueToParse, int? contractID, int? versionID, string contractCode) where T : new()
        {
            T objResult = JsonSerializer.StringToObject<T>(valueToParse);
            int? _contractID = contractID;
            int? _versionID = versionID;
            string _contractCode = contractCode;
            ReadModel.CommercialContractFromSAP richiesta = new ReadModel.CommercialContractFromSAP();

            switch (typeDict[typeof(T)])
            {
                case 9: //ReadModel.CommContractSAPRichiesteData
                    ReadModel.CommContractSAPRichiesteData sequenza = new ReadModel.CommContractSAPRichiesteData();
                    sequenza = (objResult as ReadModel.CommContractSAPRichiesteData);
                    richiesta = new ReadModel.CommercialContractFromSAP{ 
                        xCorrelationId= sequenza.xCorrelationId,
                        idRichiesta= sequenza.IDRichiesta,
                        validationResult=new List<ReadModel.CommercialContractSAPValidationResult>()
                    };
                    richiesta.validationResult.Add(new ReadModel.CommercialContractSAPValidationResult { 
                        errorCode = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTEXECUTED.Code,
                        errorMessage= MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTEXECUTED.AddPar(sequenza.NomeSequenza).Message
                    });
                    break;
                case 11:
                    //ReadModel.CommercialContractFromSAP
                    richiesta = (objResult as ReadModel.CommercialContractFromSAP);
                    break;
                default:
                    //contract = readModelInterface.GetCommercialContract(_contractID.GetValueOrDefault());
                    // return JsonSerializer.StringToObject<object>(valueToParse);
                    break;
            }
            return richiesta;
        }

        public ReadModel.CommercialContract GetParsedResult<T>(string valueToParse, int? contractID, int? versionID, string contractCode) where T : new()
        {

            T objResult = JsonSerializer.StringToObject<T>(valueToParse);
            int? _contractID = contractID;
            int? _versionID = versionID;
            string _contractCode = contractCode;

            ReadModel.CommercialContract contract = new ReadModel.CommercialContract();
            switch (typeDict[typeof(T)])
            {
                case 0:
                    //DTO.CommercialContractFromSAP_Request
                    if (readModelInterface.GetCommercialContractBasicInfo(_contractCode) != null)
                    {
                        _contractID = readModelInterface.GetCommercialContractBasicInfo(_contractCode).ContractId;
                        contract = readModelInterface.GetCommercialContract(_contractID.GetValueOrDefault());
                    }
                    break;
                //     case 1:
                //return JsonSerializer.StringToObject<DTO.CommercialContract>(valueToParse);
                //    case 2:
                //return JsonSerializer.StringToObject<DTO.CommercialContractUpdate>(valueToParse);
                //    case 3:
                //return JsonSerializer.StringToObject<DTO.ChangeContractStatusRequest>(valueToParse);
                //    case 4:
                //return JsonSerializer.StringToObject<DTO.ContractRenewPar>(valueToParse);
                case 5:
                    _contractID = (objResult as ReadModel.CommercialContract).ContractId;
                    _versionID = (objResult as ReadModel.CommercialContract).ContractVersionId;
                    contract = readModelInterface.GetCommercialContract(_contractID.GetValueOrDefault());
                    break;
                case 6:
                    //return JsonSerializer.StringToObject<ReadModel.ContractRenewResult>(valueToParse);
                    _versionID = (objResult as ReadModel.ContractRenewResult).ContractVersion;
                    _contractCode = (objResult as ReadModel.ContractRenewResult).ContractCode;
                    _contractID = readModelInterface.GetCommercialContractBasicInfo(_contractCode).ContractId;
                    contract = readModelInterface.GetCommercialContract(_contractID.GetValueOrDefault());
                    break;
                case 7:
                    contract = readModelInterface.GetCommercialContract(_contractID.GetValueOrDefault());
                    // return JsonSerializer.StringToObject<bool>(valueToParse);
                    break;
                case 13:
                    contract = readModelInterface.GetCommercialContract(_contractID.GetValueOrDefault());
                    //ReadModel.CommercialContractNullWorkflowResult
                    break;
                case 19: //ReadModel.CommercialContractOrdersResult
                    //return JsonSerializer.StringToObject<ReadModel.CommercialContractOrdersResult>(valueToParse);
                    contract = readModelInterface.GetCommercialContract(_contractID.GetValueOrDefault());
                    break;
                case 22: //ReadModel.WFCommContractsSAPFixContractDate_Response
                    contract = readModelInterface.GetCommercialContract(_contractID.GetValueOrDefault());
                    break;
                default:
                    //contract = readModelInterface.GetCommercialContract(_contractID.GetValueOrDefault());
                    // return JsonSerializer.StringToObject<object>(valueToParse);
                    break;
            }
            return contract;

        }  

        public List<DTO.CommercialContractService> GetParsedServiziContratto(DTO.CommercialContractFromSAP_Request paramIn, ReadModel.CommercialContract contract)
        {
            SAPHelpers SAPHelpers = new SAPHelpers();
            var serviziContratto = paramIn.serviziContratto.Where(s => !SAPHelpers._tipoAttivitaDowngrade.Contains(s.tipoAttivita)).Select(contractService => new DTO.CommercialContractService
            {
                ServiceId = (contract != null ? contract.ContractServices.Where(s => s.IdPosizioneSAP == contractService.posizioneSAP).FirstOrDefault()?.ServiceId : null),
                ServiceArticleId = contractService.idArticolo,
                Description = contractService.descrizione,
                PriceOneTime = contractService.prezzoUnaTantum,
                PriceMonthly = contractService.prezzoMensile,
                Note = null,
                Quantity = contractService.quantita,
                HasPricesInItemsDetail = contractService.prezziSulDettaglioPresenti,
                ServiceMetadataCollection = new List<DTO.CommercialContractServiceMetadataItem>(),
                IsMetadataReady = false,
                IdPosizioneSAP = contractService.posizioneSAP,
                ServiceType = (DTO.CommercialContractServiceType)contractService.tipoServizio,
                Items = contractService.items.Where(i => !SAPHelpers._tipoAttivitaDowngrade.Contains(i.tipoAttivita)).Select(serviceItem => new DTO.CommercialContractServiceItem
                {
                    ServiceItemId = (contract != null ? contract.ContractServices.Where(s => s.IdPosizioneSAP == contractService.posizioneSAP).FirstOrDefault()?.Items.Where(item => item.IdPosizioneSAP == serviceItem.posizioneSAP).FirstOrDefault()?.ServiceItemId : null),
                    ArticleId = serviceItem.idArticolo,
                    Description = serviceItem.descrizione,
                    Quantity = serviceItem.quantita,
                    ProductCode = null,
                    IsBaseConfig = false,
                    IsBundle = ((int)SAPHelpers.GetTipoArticolo(serviceItem.tipoMateriale)).Equals(Enums.CommercialContractFromSAPTipoMateriale.master) ? true : false,// true se nel pacchetto del ServiceArticle con categoria =20 e sottocategoria=1
                    IsMasterServiceArticle = ((int)SAPHelpers.GetTipoArticolo(serviceItem.tipoMateriale)).Equals(Enums.CommercialContractFromSAPTipoMateriale.master) ? true : false,//false, // true se nel pacchetto del ServiceArticle e categoria =11 e sottocategoria=21
                    IsDiscountArticle = false,
                    PriceOneTime = serviceItem.prezzoUnaTantum,
                    PriceMonthly = serviceItem.prezzoMensile,
                    IdPosizioneSAP = serviceItem.posizioneSAP,
                    ActivationDate = serviceItem.dataInizioValidita,
                    ExpirationDate = serviceItem.dataFineValidita,
                    IdPosizioneSAPRif = null//serviceItem.IdPosizioneSAPRif
                }).ToList()
            }).ToList();

            return serviziContratto;
        }
        public List<DTO.SAPPositionDetails> GetParsedServiziContrattoForCallback(DTO.CommercialContractFromSAP_Request paramIn, ReadModel.CommercialContract contract)
        {
            /* TODO: verificare e gestire i casi di liste caratteristiche vuote */
            var posizioniContratto = new List<DTO.SAPPositionDetails>();
            // una lista di position : service + item
            contract.ContractServices.ForEach(service =>
            {
                if(paramIn.serviziContratto!= null)
                {
                    var servizioContratto = paramIn.serviziContratto.Where(s => s.posizioneSAP == service.IdPosizioneSAP)?.FirstOrDefault();

                    // Codice Materiale
                    //
                    //servizioContratto.codiceMaterialeSAP = "materiale1";

                    //servizioContratto.configurazioneMaterialeSAP = new List<ConfigurazioneMateriale>();


                    posizioniContratto.Add( // aggiunge un blocco di service
                        new DTO.SAPPositionDetails
                        {
                            sapPosition = service.IdPosizioneSAP.GetValueOrDefault(0).ToString().PadLeft(6, '0'),
                            packageId = servizioContratto.idPacchetto,
                            orderArticleId = servizioContratto.idArticoloOrdine,
                            itemArticleId = servizioContratto.idArticoloItem,
                            osaId = servizioContratto.idOSA,
                            sapMaterialNo = servizioContratto.codiceMaterialeSAP,
                            configuration = servizioContratto.configurazioneMaterialeSAP.Select(conf => new SAPMaterialConfigurationDetails { characteristic = conf.caratteristica, value = conf.valore })?.ToList(),
                            admin = (service.IdPosizioneSAP != null) ? readModelInterface.GetServerNameFromContractService(contract.ContractId, service.IdPosizioneSAP) : null

                        });
                    posizioniContratto.AddRange( // aggiungo una lista di item per ogni servizio
                        service.Items.Select(serviceItem => new DTO.SAPPositionDetails
                        {
                            sapPosition = serviceItem.IdPosizioneSAP.GetValueOrDefault(0).ToString().PadLeft(6, '0'),
                            packageId = servizioContratto.items.Where(item => item.posizioneSAP == serviceItem.IdPosizioneSAP).FirstOrDefault()?.idPacchetto,
                            orderArticleId = servizioContratto.items.Where(item => item.posizioneSAP == serviceItem.IdPosizioneSAP).FirstOrDefault()?.idArticoloOrdine,
                            itemArticleId = servizioContratto.items.Where(item => item.posizioneSAP == serviceItem.IdPosizioneSAP).FirstOrDefault()?.idArticoloItem,
                            osaId = servizioContratto.items.Where(item => item.posizioneSAP == serviceItem.IdPosizioneSAP).FirstOrDefault()?.idOSA,
                            sapMaterialNo = servizioContratto.items.Where(item => item.posizioneSAP == serviceItem.IdPosizioneSAP).FirstOrDefault()?.codiceMaterialeSAP,
                            configuration = servizioContratto.items.Where(item => item.posizioneSAP == serviceItem.IdPosizioneSAP).FirstOrDefault()?.configurazioneMaterialeSAP.Select(conf => new SAPMaterialConfigurationDetails { characteristic = conf.caratteristica, value = conf.valore })?.ToList()
                        }).ToList()
                        );
                } 
            });
            return posizioniContratto;
        }

        public List<CommercialContractFromSAPServices> GetParsedServiziContrattoDettaglio(DTO.CommercialContractFromSAP_Request paramIn, ReadModel.CommercialContract contract)
        {
            ReadModel.CommercialContractEvasionDetails contractEvasionDetail = DetailHelper.Create(null).GetEvasion(contract.ContractId, contract.ContractVersionId);

            var serviziContratto = paramIn.serviziContratto.Select(contractService => new DTO.CommercialContractFromSAPServices
            {
                ServiceId = (contract != null ? contract.ContractServices.Where(s => s.IdPosizioneSAP == contractService.posizioneSAP).FirstOrDefault()?.ServiceId : null),
                ServiceArticleId = contractService.idArticolo,
                Description = contractService.descrizione,
                PriceOneTime = contractService.prezzoUnaTantum,
                PriceMonthly = contractService.prezzoMensile,
                Note = null,
                Quantity = contractService.quantita,
                HasPricesInItemsDetail = contractService.prezziSulDettaglioPresenti,
                ServiceMetadataCollection = new List<DTO.CommercialContractServiceMetadataItem>(),
                IsMetadataReady = false,
                IdPosizioneSAP = contractService.posizioneSAP,
                ServiceType = (DTO.CommercialContractServiceType)contractService.tipoServizio,
                dataInizioValidita = contractService.dataInizioValidita,
                dataFineValidita = contractService.dataFineValidita,

                Items = contractService.items.Select(serviceItem => new DTO.CommercialContractServiceItem
                {
                    ServiceItemId = (contract != null ? contract.ContractServices.Where(s => s.IdPosizioneSAP == contractService.posizioneSAP).FirstOrDefault()?.Items.Where(item => item.IdPosizioneSAP == serviceItem.posizioneSAP).FirstOrDefault()?.ServiceItemId : null),
                    ArticleId = serviceItem.idArticolo,
                    Description = serviceItem.descrizione,
                    Quantity = serviceItem.quantita,
                    ProductCode = null,
                    IsBaseConfig = false,
                    IsBundle = false,// true se nel pacchetto del ServiceArticle con categoria =20 e sottocategoria=1
                    IsMasterServiceArticle = false, // true se nel pacchetto del ServiceArticle e categoria =11 e sottocategoria=21
                    IsDiscountArticle = false,
                    PriceOneTime = serviceItem.prezzoUnaTantum,
                    PriceMonthly = serviceItem.prezzoMensile,
                    IdPosizioneSAP = serviceItem.posizioneSAP,
                    ActivationDate = null,//serviceItem.ActivationDate,
                    ExpirationDate = null,//serviceItem.ExpirationDate
                    IdPosizioneSAPRif = null//serviceItem.IdposizioneSAPRif
                }).ToList(),
                ItemsDettaglio = contractService.items.Select(serviceItem => new DTO.CommercialContractFromSAPServiceItem
                {
                    ServiceItemId = (contract != null ? contract.ContractServices.Where(s => s.IdPosizioneSAP == contractService.posizioneSAP).FirstOrDefault()?.Items.Where(item => item.IdPosizioneSAP == serviceItem.posizioneSAP).FirstOrDefault()?.ServiceItemId : null),
                    ArticleId = serviceItem.idArticolo,
                    Description = serviceItem.descrizione,
                    Quantity = serviceItem.quantita,
                    ProductCode = null,
                    IsBaseConfig = false,
                    IsBundle = false,// true se nel pacchetto del ServiceArticle con categoria =20 e sottocategoria=1
                    IsMasterServiceArticle = false, // true se nel pacchetto del ServiceArticle e categoria =11 e sottocategoria=21
                    IsDiscountArticle = false,
                    PriceOneTime = serviceItem.prezzoUnaTantum,
                    PriceMonthly = serviceItem.prezzoMensile,
                    IdPosizioneSAP = serviceItem.posizioneSAP,
                    ActivationDate = null,//serviceItem.dataInizioValidita,
                    ExpirationDate = null,//serviceItem.dataFineValidita,
                    dataInizioValidita = serviceItem.dataInizioValidita,
                    dataFineValidita = serviceItem.dataFineValidita,
                    IdPosizioneSAPRif = null//serviceItem.IdPosizioneSAPRif
                }).ToList()
            }).ToList();

            return serviziContratto;
        }
        public List<string> getListaContrattiDiRiferimento(List<ServizioContrattoDettaglio> serviziContratto)
        {
            List<string> listaContratti = (serviziContratto.Select(x => x.contrattoDiRiferimento).ToList()).Union(serviziContratto.SelectMany(x => x.items?.Select(y => y.contrattoDiRiferimento)).ToList()).ToList();

            return listaContratti;
        }
 
        public List<ReadModel.CommContractsSAPExportContractsData> GetParsedDataForPrepareExport(DTO.CommercialContractSAPPreparaExportRequest paramIn, bool? isToPrepare, bool? isToExport)
        {
            List<ReadModel.CommContractsSAPExportContractsData> contracts = new List<ReadModel.CommContractsSAPExportContractsData>();
            DTO.CommercialContractSAPSearchCondition condition = new DTO.CommercialContractSAPSearchCondition();
            string listOfContractsID = string.Empty;
            //paramIn.ContractsIDToProcess = contractsList.CommercialContractsSAPExportContract.Select(x => x.CommContractsID).ToList();
            //listOfContractsID = String.Join(",", paramIn.ContractsIDToProcess);

            string sortBy = "IDExport";
            string sortMode = "ASC";
            if (isToPrepare.GetValueOrDefault(false))
            {
                condition = paramIn.SearchConditionToProcess;
                string statiPreparazione = paramIn.IsToPrepare.GetValueOrDefault(false) ? condition.IDStatiPreparazione : null;
                string statiExport = paramIn.IsToExport.GetValueOrDefault(false) ? condition.IDStatiExport : null;
                listOfContractsID = String.Join(",", paramIn.ContractsIDToProcess);
                contracts = readModelInterface.GetCommContractSAPExportContracts(contractsIDList: listOfContractsID, idStatiPreparazione: statiPreparazione, idStatiExport: statiExport, isCloudServices: false, sortBy: sortBy, sortMode: sortMode);
            }
            else
            {
                if (isToExport.GetValueOrDefault(false))
                {
                    condition = paramIn.SearchConditionToProcess;
                    string statiPreparazione = paramIn.IsToPrepare.GetValueOrDefault(false) ? condition.IDStatiPreparazione : null;
                    string statiExport = paramIn.IsToExport.GetValueOrDefault(false) ? condition.IDStatiExport : null;
                    bool isCloudServices= paramIn.IsToExport.GetValueOrDefault(false) ? condition.IsCloudServices.GetValueOrDefault(false) : false;

                    listOfContractsID = isCloudServices? null : String.Join(",", paramIn.ContractsIDToProcess);
                    contracts = readModelInterface.GetCommContractSAPExportContracts(contractsIDList: listOfContractsID, idStatiPreparazione: statiPreparazione, idStatiExport: statiExport, isCloudServices: isCloudServices, sortBy: sortBy, sortMode: sortMode);
                }
                else
                {
                    if (!paramIn.ProcessByCondition.GetValueOrDefault(false))
                    {
                        listOfContractsID = String.Join(",", paramIn.ContractsIDToProcess);
                        contracts = readModelInterface.GetCommContractSAPExportContracts(contractsIDList: listOfContractsID, isCloudServices: paramIn.IsCloudServices);
                    }
                    else
                    {
                        ReadModel.CommercialContractSAPExportContractsInfoResult contractsList = new ReadModel.CommercialContractSAPExportContractsInfoResult();
                        condition = paramIn.SearchConditionToProcess;
                        contractsList = readModelInterface.GetCommContractSAPExportContractsPaginato(condition.PartitaIva, condition.RagioneSociale, condition.Login,
                                condition.ContractCode, condition.ContractCodeList, condition.OrderId, condition.MultiOrderId, condition.SalesOperatorAddressId, condition.IsCloudServices,
                                condition.IDStatiPreparazione, condition.IDStatiExport, condition.ExportDateFrom, condition.ExportDateTo);
                        if (contractsList.TotalRecord > 0)
                        {
                            
                           // paramIn.ContractsIDToProcess = contractsList.CommercialContractsSAPExportContract.Select(x => x.CommContractsID).ToList();

                           // listOfContractsID = String.Join(",", paramIn.ContractsIDToProcess);

                            contracts = contractsList.CommercialContractsSAPExportContract.Select(item => new ReadModel.CommContractsSAPExportContractsData
                            {
                                IDExport = item.IDExport.GetValueOrDefault(0),
                                IDContratto = item.CommContractsID,
                                IDVersione = item.IDVersione,
                                IDCloudComputing=item.IDCloudComputing,
                                CodiceContratto = item.ContractCode,
                                IsCloudServices = item.IsCloudServices,
                                IsFlexible = item.IsFlexible,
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
                    }
                }
            }
            return contracts;
        }


        public List<ReadModel.CommercialContractServiceEvasionDataDetail> GetParsedDataEvasionDetail(List<ReadModel.CommercialContractServiceEvasionData> paramIn)
        {
            List<ReadModel.CommercialContractServiceEvasionDataDetail> services = new List<ReadModel.CommercialContractServiceEvasionDataDetail>();

            services = paramIn.Select(service => new ReadModel.CommercialContractServiceEvasionDataDetail
            {
                ServiceArticleId = service.ServiceArticleId,
                ServiceCategoryId = service.ServiceCategoryId,
                ServiceSubcategoryId = service.ServiceSubcategoryId,
                ServiceType = service.ServiceType,
                Description = service.Description,
                IsAdded = service.IsAdded,
                IsUpgraded = service.IsUpgraded,
                IsDowngraded = service.IsDowngraded,
                IsDeleted = service.IsDeleted,
                QuantityChange = service.QuantityChange,
                ResultQuantity = service.ResultQuantity,
                PreviousQuantity = service.PreviousQuantity,
                EvadedQuantity = service.EvadedQuantity,
                OneTimePriceChange = service.OneTimePriceChange,
                ResultOneTimePrice = service.ResultOneTimePrice,
                PreviousOneTimePrice = service.PreviousOneTimePrice,
                MonthlyPriceChange = service.MonthlyPriceChange,
                ResultMonthlyPrice = service.ResultMonthlyPrice,
                PreviousMonthlyPrice = service.PreviousMonthlyPrice,
                ServiceIsCustom = service.ServiceIsCustom,
                Items = service.Items.Select(item => new ReadModel.CommercialContractServiceItemEvasionDataDetail
                {
                    CurrentItem = item,
                    LastItemEvaded = new ReadModel.CommercialContractServiceItemEvasionData(),
                }).ToList(),
                PreviousServiceId = service.PreviousServiceId,
                HasPricesInItemsDetail = service.HasPricesInItemsDetail,
                CurrentServiceId = service.CurrentServiceId,
                IsMetadataReady = service.IsMetadataReady,
                IsPriceOnlyChange = service.IsPriceOnlyChange,
                ActivationDate = service.ActivationDate,
                IDPosizioneSAP = service.IDPosizioneSAP

            }).ToList();
            return services;
        }
        public List<ReadModel.CommContractSAPServiceEvasionDataDetail> GetParsedDataSAPEvasionDetail(List<ReadModel.CommercialContractServiceEvasionData> paramIn)
        {
            List<ReadModel.CommContractSAPServiceEvasionDataDetail> services = new List<ReadModel.CommContractSAPServiceEvasionDataDetail>();

            services = paramIn.Select(service => new ReadModel.CommContractSAPServiceEvasionDataDetail
            {
                ServiceArticleId = service.ServiceArticleId,
                ServiceCategoryId = service.ServiceCategoryId,
                ServiceSubcategoryId = service.ServiceSubcategoryId,
                ServiceType = service.ServiceType,
                Description = service.Description,
                IsAdded = service.IsAdded,
                IsUpgraded = service.IsUpgraded,
                IsDowngraded = service.IsDowngraded,
                IsDeleted = service.IsDeleted,
                QuantityChange = service.QuantityChange,
                ResultQuantity = service.ResultQuantity,
                PreviousQuantity = service.PreviousQuantity,
                EvadedQuantity = service.EvadedQuantity,
                OneTimePriceChange = service.OneTimePriceChange,
                ResultOneTimePrice = service.ResultOneTimePrice,
                PreviousOneTimePrice = service.PreviousOneTimePrice,
                MonthlyPriceChange = service.MonthlyPriceChange,
                ResultMonthlyPrice = service.ResultMonthlyPrice,
                PreviousMonthlyPrice = service.PreviousMonthlyPrice,
                ServiceIsCustom = service.ServiceIsCustom,
                Items = service.Items.Select(item => new ReadModel.CommContractSAPServiceItemEvasionDataDetail
                {
                    CurrentItem = item,
                    PreviousItem = new List<ReadModel.CommercialContractServiceItemEvasionData>(),
                }).ToList(),
                PreviousServiceId = service.PreviousServiceId,
                HasPricesInItemsDetail = service.HasPricesInItemsDetail,
                CurrentServiceId = service.CurrentServiceId,
                IsMetadataReady = service.IsMetadataReady,
                IsPriceOnlyChange = service.IsPriceOnlyChange,
                ActivationDate = service.ActivationDate,
                IDPosizioneSAP = service.IDPosizioneSAP

            }).ToList();
            return services;
        }
        public List<DTO.ServizioContrattoDettaglio> separaServiziPerTipoAttivita(List<ServizioContrattoDettaglio> serviziContratto, string[] serviziTipoAttivita, string[] itemTipoAttivita)
        {
            var servizi = serviziContratto.Where(ser => (serviziTipoAttivita.Contains(ser.tipoAttivita) || string.IsNullOrWhiteSpace(ser.tipoAttivita)) && ser.items.Any(item => itemTipoAttivita.Contains(item.tipoAttivita))).Select(service => new DTO.ServizioContrattoDettaglio
            {
                tipoAttivita = service.tipoAttivita,
                idArticolo = service.idArticolo,
                posizioneSAP = service.posizioneSAP,
                descrizione = service.descrizione,
                prezzoUnaTantum = service.prezzoUnaTantum,
                prezzoMensile = service.prezzoMensile,
                quantita = service.quantita,
                prezziSulDettaglioPresenti = service.prezziSulDettaglioPresenti,
                dataInizioValidita = service.dataInizioValidita,
                dataFineValidita = service.dataFineValidita,
                contrattoDiRiferimento = service.contrattoDiRiferimento,
                posizioneContrattoDiRiferimento = service.posizioneContrattoDiRiferimento,
                tipoServizio = service.tipoServizio,
                idPacchetto = service.idPacchetto,
                idArticoloOrdine = service.idArticoloOrdine,
                idArticoloItem = service.idArticoloItem,
                idOSA = service.idOSA,
                items = service.items.Where(item => itemTipoAttivita.Contains(item.tipoAttivita)).ToList()
            }).ToList();


            return servizi;
        }

        public List<DTO.ServizioContrattoDettaglio> separaServiziPerTipoAttivitaPerService(List<ServizioContrattoDettaglio> serviziContratto, string[] serviziTipoAttivita)
        {
            var servizi = serviziContratto.Where(ser => (serviziTipoAttivita.Contains(ser.tipoAttivita))).Select(service => new DTO.ServizioContrattoDettaglio
            {
                tipoAttivita = service.tipoAttivita,
                idArticolo = service.idArticolo,
                posizioneSAP = service.posizioneSAP,
                descrizione = service.descrizione,
                prezzoUnaTantum = service.prezzoUnaTantum,
                prezzoMensile = service.prezzoMensile,
                quantita = service.quantita,
                prezziSulDettaglioPresenti = service.prezziSulDettaglioPresenti,
                dataInizioValidita = service.dataInizioValidita,
                dataFineValidita = service.dataFineValidita,
                contrattoDiRiferimento = service.contrattoDiRiferimento,
                posizioneContrattoDiRiferimento = service.posizioneContrattoDiRiferimento,
                tipoServizio = service.tipoServizio,
                idPacchetto = service.idPacchetto,
                idArticoloOrdine = service.idArticoloOrdine,
                idArticoloItem = service.idArticoloItem,
                idOSA = service.idOSA,
                items = service.items
            }).ToList();


            return servizi;
        }
        public List<ReadModel.CommContractsSAPMaterialMappings> MappaArticoliMaterialiCloudFake(int articoloPacchetto, List<int> idArticoliPacchetto, List<int> idArticoliExtra, List<int> idArticoliSconto, bool isDiscountService)
        {
            List<ReadModel.CommContractsSAPMaterialMappings> result = new List<ReadModel.CommContractsSAPMaterialMappings>();
            result.Add(new ReadModel.CommContractsSAPMaterialMappings {
                //tabId = "6c7f25e7-1022-11ee-9e1c-005056b5460b",
                mapping_id =2700,
                package_id = "",
                order_article_id = "1643",
                item_article_id = "5192",
                osa_id = "",
                item_id = "5192",
                legacy_item_version = "1",
                sap_material_no = "CLO_CLO_MAT_SCC_001",
                sap_characteristics =  string.Empty
            });
            
             return result;

        }
        public List<ReadModel.CommContractsSAPMaterialMappings> MappaArticoliMaterialiCloud(int articoloPacchetto, List<int> idArticoliPacchetto, List<int> idArticoliExtra, List<int> idArticoliSconto, bool isDiscountService)
        {
            var result = new List<ReadModel.CommContractsSAPMaterialMappings>();
            bool isCloudServices = true;
            var dbContext = new CommercialContractSysIntSapS4Migration.MappingMySqlDalBase();
            result = dbContext.GetSAPMaterialMappings(articoloPacchetto, idArticoliPacchetto, idArticoliExtra, idArticoliSconto, isDiscountService,isCloudServices);
            return result;

        }
        public List<ReadModel.CommContractsSAPMaterialMappings> MappaArticoliMateriali(int articoloPacchetto, List<int> idArticoliPacchetto, List<int> idArticoliExtra, List<int> idArticoliSconto, bool isDiscountService)
        {
            var result = new List<ReadModel.CommContractsSAPMaterialMappings>();
            var dbContext = new CommercialContractSysIntSapS4Migration.MappingMySqlDalBase();
            result = dbContext.GetSAPMaterialMappings(articoloPacchetto, idArticoliPacchetto, idArticoliExtra, idArticoliSconto, isDiscountService);
            return result;
        }
        public ReadModel.CommContractsSAPMaterialMappings DecodificaArticoloCloud(List<ReadModel.CommContractsSAPMaterialMappings> listaArticoliMappati,  int? iDArticolo)
        {
            ReadModel.CommContractsSAPMaterialMappings articoloMappato = new ReadModel.CommContractsSAPMaterialMappings();
           
            string strIdArticolo = iDArticolo.HasValue ? iDArticolo.ToString() : string.Empty;


            articoloMappato = listaArticoliMappati.Where(x => x.package_id == strIdArticolo || x.item_article_id == strIdArticolo).FirstOrDefault();

            if (articoloMappato == null || articoloMappato.mapping_id <= 0)
                throw new MessageBrokerSystem.Entities.WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_MAPPING_MATERIAL_DOES_NOT_EXIST);

            return articoloMappato;
        }
        public ReadModel.CommContractsSAPMaterialMappings DecodificaArticolo(List<ReadModel.CommContractsSAPMaterialMappings> listaArticoliMappati, int? iDArticoloServizio, int? iDArticolo, bool isDiscountArticle)
        {
            ReadModel.CommContractsSAPMaterialMappings articoloMappato = new ReadModel.CommContractsSAPMaterialMappings();
            string strIdArticoloServizio = iDArticoloServizio.HasValue ? (((isDiscountArticle && !iDArticolo.HasValue) || !isDiscountArticle) ? iDArticoloServizio.ToString() : string.Empty) : string.Empty;

            string strIdArticolo = iDArticolo.HasValue ? iDArticolo.ToString() : string.Empty;


            articoloMappato = listaArticoliMappati.Where(x => (x.package_id == strIdArticoloServizio || x.package_id == iDArticoloServizio.ToString()) && x.item_article_id == strIdArticolo).FirstOrDefault();
            // non ho trovato l' articolo--> gestire l'errore nel codice del chiamante
            if (articoloMappato == null || articoloMappato.mapping_id <= 0)
                throw new MessageBrokerSystem.Entities.WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_MAPPING_MATERIAL_DOES_NOT_EXIST);

            return articoloMappato;
        }
        public List<ReadModel.PosizioneCaratteristiche> DecodificaCaratteristiche(string caratteristiche)
        {
            List<ReadModel.PosizioneCaratteristiche> listaCaratteristiche = new List<ReadModel.PosizioneCaratteristiche>();

            if (!string.IsNullOrWhiteSpace(caratteristiche))
            {
                listaCaratteristiche = (JsonSerializer.StringToObject<IEnumerable<KeyValuePair<string, string>>>(caratteristiche).ToDictionary(x => x.Key, x => x.Value))
                    .Select(x => new ReadModel.PosizioneCaratteristiche
                    {
                        Caratteristica = x.Key,
                        Valorecaratteristica = x.Value
                    }).ToList();

            }
            return listaCaratteristiche;
        }

    }
}