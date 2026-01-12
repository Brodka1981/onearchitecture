using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Operator.Controllers.CommercialContract;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using CC = Aruba.Workflow.Operator.CommercialContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPCommercialContractSAPExport : OperationBase<DTO.CommercialContractSAPPreparaExportRequest, ReadModel.CommercialContractSAPPreparaExportResponse, NullWorkflowOperationValidator<DTO.CommercialContractSAPPreparaExportRequest>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }
        public OPCommercialContractSAPExport(DTO.CommercialContractSAPPreparaExportRequest parameter) : base(parameter) { }
        private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface modelInterface;
        private static CC.SAPHelpers SAPHelpers = new CC.SAPHelpers();
        private SAPDataMappingHelper SAPDataMappingHelper;
        private DTO.CommercialContractFromSAPDefaultValues SAPDefaultValues = new DTO.CommercialContractFromSAPDefaultValues();
        private static CommercialContractSAPStatiRichieste azioneAperta = new CommercialContractSAPStatiRichieste();
        private static CommercialContractSAPStatiRichieste azioneChiusa = new CommercialContractSAPStatiRichieste();
        private static CommercialContractSAPStatiRichieste azioneFallita = new CommercialContractSAPStatiRichieste();
        private DateTime Today = DateTime.Now;
        //private string filePath;// = Path.Combine(ConfigurationManager.AppSettings["ContractExportSAPTempStoragePath"], fileName);
        private const int maxTextLength = 132;
        private const int divisore = 100;
        //3257 - sconto su contratto
        //3255 - sconto su item
        //"\\\\95.110.151.239\\wsshare\\ContractExportSAPTempStoragePath"
        static OPCommercialContractSAPExport()
        {
            azioneAperta = SAPHelpers.GetStatoRichiestaAperta();
            azioneChiusa = SAPHelpers.GetStatoRichiestaChiusa();
            azioneFallita = SAPHelpers.GetStatoRichiestaFallita();
        }
    public override void Run()
        {

            DTO.CommercialContractSAPPreparaExportRequest paramData = Parameter;

            modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            SAPDataMappingHelper = new SAPDataMappingHelper(readModelInterface);
            MessageCode processingResult = new MessageCode();
            ReadModel.CommercialContractSAPPreparaExportResponse opResult = new ReadModel.CommercialContractSAPPreparaExportResponse();
            int? maxDataToProcess = null;
           // bool isFileOk = false;
            string fileName = string.Empty;
            getFilename(ref fileName);
            string filePath = string.Empty;// Path.Combine(ConfigurationManager.AppSettings["ContractExportSAPTempStoragePath"], fileName);
            List<ReadModel.CommContractsSAPExportSD> listOfContract = new List<CommContractsSAPExportSD>();
            Result = new ReadModel.CommercialContractSAPPreparaExportResponse()
            {
                IsValid = false,
                ContractsPrepared = new List<string>(),
                ContractsToPrepare = new List<string>(),
                ContractsExported = new List<string>(),
                ContractsDowngradeToEvade = new List<string>(),
                ContractProcessed = new List<CommercialContractSAPPreparaExportResponse_DataProcessed>(),
                ExportDataFile = new CommercialContractSAPExportData()
            };
            try
            {
                //isFileOk = manageExportFile(false, false, false, ref filePath, ref fileName);
                /* al primo giro inserisce i contratti da elaborare */
                List<ReadModel.CommContractsSAPExportContractsData> dataToProcess = GetDataToProcess(paramData, maxDataToProcess,false);
                opResult = ProcessData(dataToProcess, maxDataToProcess, paramData);
                /* al secondo giro esegue l'esportazione */
              
                if (opResult.ContractProcessed.Count > 0)
                {
                    if (opResult.ContractProcessed.Any(contract => !contract.Success))
                        Result.IsValid = false;
                    else
                        Result.IsValid = true;
                    if (opResult.ContractProcessed.Any(contract => contract.Success))
                    {
                        // se esiste almeno un contratto da elaborare procedo
                        dataToProcess = GetDataToProcess(setParamForExport(dataToProcess), maxDataToProcess, true);
                        opResult = ExportData(dataToProcess, maxDataToProcess, paramData, ref listOfContract);
                        Result.ExportDataFile.Filename = fileName;
                        
         
                        if(listOfContract.Count<=0)
                        {
                            Result.ExportDataFile.Filename = string.Empty;
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_ATTACHMENT_FILENOTFOUND);
                        }
                        Result.ExportDataFile.Content = getContentSerialized(listOfContract);

                        /* per unitTest riattivare questo */
                        //writeFileToExport(ref filePath, ref fileName,listOfContract);
                        
                        Result.IsValid = true;
                    }
                }
                else
                {
                    Result.IsValid = true;
                }        

            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_INSERTCONTRACT_FAILED, e))
                {
                    SystemException = e
                };
            }
            finally
            {
                // If file exist, delete it
                //isFileOk = manageExportFile(false, false, true, ref filePath, ref fileName);

                
            }
        }

        private void getFilename(ref string fileName)
        {
            if(string.IsNullOrEmpty(fileName))
                fileName=string.Format("ExportSD_{0}{1}{2}.txt", Today.ToString("yyyyMMdd-HHmmss"), Today.Ticks.ToString(), (new Random()).Next().ToString());
        }

        private byte[] getContentSerialized(List<CommContractsSAPExportSD> listOfContract)
        {
            // UTF-8 verificare i valori accentati 

            var exportDataSerialized = JsonSerializer.ObjectToString<List<ReadModel.CommContractsSAPExportSD>>(listOfContract);
            byte[] contentSerialized = ASCIIEncoding.UTF8.GetBytes(exportDataSerialized);

            //contentSerialized = File.ReadAllBytes(filePath);
            return contentSerialized;
        }

        private string getFolder()
        {
           return ConfigurationManager.AppSettings["ContractExportSAPTempStoragePath"];
        }
        private bool manageExportFile(bool createFolder, bool deleteFileinFolder,bool deleteFile, ref string filePath, ref string filename)
        {
            bool result = false;
            string folderName = getFolder();
            bool existFolder =string.IsNullOrWhiteSpace(folderName) ? false : Directory.Exists(folderName);
            createFolder = string.IsNullOrWhiteSpace(folderName) ? false : createFolder;
            try { 
                // If directory does not exist, create it
                if (!existFolder && createFolder)
                {
                    Directory.CreateDirectory(folderName);
                    existFolder = Directory.Exists(folderName);
                }
                /* cancellazione fisica dei file della cartella sul server */
                if (existFolder)        
                {
                    if(deleteFileinFolder)
                    {
                        DirectoryInfo di = new DirectoryInfo(folderName);
                        foreach (FileInfo file in di.GetFiles())
                        {
                            file.Delete();
                        }
                    }
                    if(string.IsNullOrWhiteSpace(filename))
                        getFilename(ref filename);

                    if (string.IsNullOrWhiteSpace(filePath) && !string.IsNullOrWhiteSpace(filename))
                    {
                        filePath = Path.Combine(folderName, filename);
                    }
                    // If file exist, delete it
                    if (deleteFile && !string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                    result = true;
                }
                return result;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_INSERTCONTRACT_FAILED, e))
                {
                    SystemException = e
                };
            }
        }
        private CommercialContractSAPPreparaExportRequest setParamForExport(List<CommContractsSAPExportContractsData> dataToProcess)
        {
            return new DTO.CommercialContractSAPPreparaExportRequest
            {
                IsToPrepare = false,
                IsToExport = true,
                IsToValidate = false,
                ProcessByCondition = false,
                ContractsIDToProcess = dataToProcess.Select(contract => contract.IDContratto).ToList(),
                SearchConditionToProcess = new DTO.CommercialContractSAPSearchCondition
                {
                    IDStatiExport = azioneAperta.IDStatoRichiesta.ToString()
                }
            };
        }

        private CommercialContractSAPPreparaExportResponse ExportData(List<CommContractsSAPExportContractsData> dataToProcess, int? maxDataToProcess, CommercialContractSAPPreparaExportRequest paramData, ref List<ReadModel.CommContractsSAPExportSD> listOfContract)
        {
            int limitDatToCheck = maxDataToProcess.GetValueOrDefault(0) <= 0 ? dataToProcess.Count : (maxDataToProcess.Value > dataToProcess.Count ? dataToProcess.Count : maxDataToProcess.Value);
            CommercialContractSAPPreparaExportResponse_DataProcessed dataProcessingResult = new CommercialContractSAPPreparaExportResponse_DataProcessed();
            ReadModel.CommercialContractSAPPreparaExportResponse opResult = new ReadModel.CommercialContractSAPPreparaExportResponse();
            opResult.ContractProcessed = new List<CommercialContractSAPPreparaExportResponse_DataProcessed>();
            ReadModel.CommContractsSAPExportSD contractData = new CommContractsSAPExportSD();
            foreach (ReadModel.CommContractsSAPExportContractsData data in dataToProcess)
            {
                // impostare l'initOperation e il setOperation
                dataProcessingResult = initOperationResult(data,false);
                try
                {
                    ReadModel.CommercialContractSAPPreparaExport_DataProcessed result = new ReadModel.CommercialContractSAPPreparaExport_DataProcessed();
                    result = setDataForExport(data, ref contractData);
                    dataProcessingResult = setOperationResult(data, result);
                    if (result.Success)
                    {
                        listOfContract.Add(contractData);
                        //writeFileToExport(contractData);
                        /* chiudo l'esportazione */
                        modelInterface.InsertOrUpdateCommContractsSAPExportContracts(data.IDContratto, data.IDVersione, data.IDCloudComputing,false,false, true, azioneChiusa.IDStatoRichiesta, string.Empty);
                    }
                    //ci sono stato errori, registro su DB
                    else
                    {       
                        modelInterface.InsertOrUpdateCommContractsSAPExportContracts(data.IDContratto, data.IDVersione, data.IDCloudComputing, false, false, true, azioneFallita.IDStatoRichiesta, result.ErrorCode + " "+ result.ErrorDescription);
                    }
                }
                catch (Exception ex)
                {
                    dataProcessingResult.Success = false;
                    dataProcessingResult.Error = ex.Message + " at " + ex.StackTrace  ;
                    modelInterface.InsertOrUpdateCommContractsSAPExportContracts(data.IDContratto, data.IDVersione, data.IDCloudComputing, false, false, true, azioneFallita.IDStatoRichiesta, dataProcessingResult.Error );
                }
                AddOperationResult(dataProcessingResult, true, dataProcessingResult.Success, true);
            }
            return opResult;
        }
        private void writeFileToExport(ref string filePath, ref string fileName, List<CommContractsSAPExportSD> listOfContract)
        {
            manageExportFile(true, false, false, ref filePath, ref fileName);
            File.WriteAllBytes(filePath, getContentSerialized(listOfContract));
        }
        private void writeFileToExport(ref string filePath, ref string fileName, CommContractsSAPExportSD contractData)
        {
            manageExportFile(false, false, false, ref filePath, ref fileName);
            using (System.IO.FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite))
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(fs))
                writer.WriteLine(JsonSerializer.ObjectToString<ReadModel.CommContractsSAPExportSD>(contractData));

        }


        private CommercialContractSAPPreparaExport_DataProcessed setDataForExport(CommContractsSAPExportContractsData data, ref CommContractsSAPExportSD contractData)
        {
            var resultStep = initResult(data,false);
            bool isBillingLockedContract = false;
            bool isNegotiationInProgressExpired = false;
            try
            {
                //leggo i dati del contratto
                var contract = readModelInterface.GetCommercialContract(data.IDContratto, data.IDVersione);
                var contractdetail = readModelInterface.GetCommercialContractDetail(data.CodiceContratto, data.IDVersione);
                List<CommContractsSAPContractTotalPriceByPosition> contractServiceTotalPrice = readModelInterface.GetCommContractsSAPContractTotalPriceByPosition(idContratto:data.IDContratto);
                
                isNegotiationInProgressExpired = SAPHelpers.IsNegotiationInProgressExpired(contract);

                if (contract != null && contractdetail != null)
                {
                    if (contract.ContractVersionId.GetValueOrDefault(0) > 1)
                    {
                        var previousVersionContract = readModelInterface.GetCommercialContract(data.IDContratto, (contract.ContractVersionId.Value - 1));
                        if (previousVersionContract != null && previousVersionContract.IsBillingLocked)
                            isBillingLockedContract = true;
                    }
                    else
                    {
                        isBillingLockedContract = contract.IsBillingLocked;
                    }


                    contractData = new CommContractsSAPExportSD
                    {
                        SistemaIntegrato = "CC",
                        Attivita = "C",
                        TipoDocumento = "ZCSD",
                        Organizzazionecommerciale = "ARUB",
                        Canaledistributivo = "20",
                        Settoremerceologico = "99",
                        CodiceEsternoBP = contractdetail.CustomerId.ToString(),
                        IDLogin = contract.Customer.UserName,//contract.LoginId.ToString(),
                        ARU = string.Empty,
                        CodiceContratto = contract.ContractCode,
                        idContratto = contract.ContractId.ToString(),
                        idVersioneContratto = contract.ContractVersionId.ToString(),
                        DataContratto = (contract.ContractDate.HasValue ? contract.ContractDate.Value.ToString("yyyyMMdd"): string.Empty),
                        //DataDecorrenza = (contract.ContractEffectiveDate.HasValue ? contract.ContractEffectiveDate.Value.ToString("yyyyMMdd") : string.Empty),
                        DataDecorrenza = (contract.ForcedActivationDate.HasValue? contract.ForcedActivationDate.Value.ToString("yyyyMMdd") : (contract.ContractEffectiveDate.HasValue? contract.ContractEffectiveDate.Value.ToString("yyyyMMdd") : string.Empty)),
                        DataScadenza = (contract.ContractExpirationDate.HasValue ? contract.ContractExpirationDate.Value.ToString("yyyyMMdd") : string.Empty),
                        mesiDurataContratto = contract.ContractDurationMonth.GetValueOrDefault(0).ToString(),
                        autoRinnovabile = contract.IsAutoRenew.GetValueOrDefault(false) ? "T" : "F",
                        mesiDurataRinnovo = contract.IsAutoRenew.GetValueOrDefault(false) ? contract.RenewDurationMonth.GetValueOrDefault(0).ToString() : "0",
                        idTerminiPagamento = contractdetail.PaymentTypeId.GetValueOrDefault().ToString(),
                        idTerminiPagamentoOneTime = contractdetail.OneTimePaymentTypeId.GetValueOrDefault().ToString(),
                        idTipoFatturazione = contract.BillingMonthlyFrequency.GetValueOrDefault().ToString(),
                        commitment = null,
                        ValutaContratto = "EUR",
                        emailBP = string.IsNullOrWhiteSpace(contract.ContractEmail) ? contract.Customer.Email : contract.ContractEmail,
                        TelefonoBP = string.IsNullOrWhiteSpace(contract.Customer.PhoneNumber.ToString()) ? contract.Customer.MobilePhoneNumber.ToString() : contract.Customer.PhoneNumber.ToString(),
                        TimestampInvio = DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
                        TimestampModifica = string.Empty,
                        CodiceOfferta = contract.OfferCode,
                        PurchaseOrder = contract.IdDocumento,
                        CodiceCIG = contract.CodiceCIG,
                        CodiceOffertaCorrente = contract.OfferCodeCurrent,
                        Posizioni = new List<PosizioneN>(),
                        Testi = new List<TestataTesto>(),
                        Note = new List<TestataNote>(),
                        Documenti = new List<TestataDocumenti>()
                    };
                    var serviceSAP = new PosizioneN();
                    var itemSAP = new PosizioneN();

                    foreach (var service in contract.ContractServices)
                    {

                        bool isServiceToEvade = false;
                        var prezziServizio = new RateCalcolate();
                        List<ReadModel.CommContractsSAPMaterialMappings> listaArticoliMappati = new List<ReadModel.CommContractsSAPMaterialMappings>();
                        List<ArticoliMappati> listaArticoliNonMappati = new List<ArticoliMappati>();
                        bool isAllMaterialMapped = CheckMappaArticoliMateriali(service,ref listaArticoliMappati,ref listaArticoliNonMappati);
                       
                        if (!isAllMaterialMapped) {

                            // errore su mapping specifico
                            string errorMsg= string.Format("{0}: {1}", MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_MAPPING_MATERIAL_DOES_NOT_EXIST.Message,String.Join(",", listaArticoliNonMappati.Select(x => String.Format("({0} / {1})", x.strIdArticoloServizio, x.strIdArticolo)).ToList()));

                            resultStep = setResult(data,false, false, azioneFallita, 0, errorMsg);
                            aggiornaDettagli(data,false, azioneFallita, errorMsg);
                            return resultStep;
                        }
                        bool isDiscountArticle = service.ServiceType.Equals(ReadModel.CommercialContractServiceType.Sconto) ? true : false;
                        
                        var articoloMappato = DecodificaArticolo(listaArticoliMappati, service.ServiceArticleId, null, isDiscountArticle, listaArticoliNonMappati);
                        List<PosizioneCaratteristiche> listaCaratteristiche = DecodificaCaratteristiche((articoloMappato !=null ? articoloMappato.sap_characteristics :null));

                        DateTime? serviceFineValidita = null;
                        DateTime? serviceIniziovalidita = null;
                        bool serviceIsActive = false; 

                        if (service.Items.Any(o => o.ActivationDate.HasValue))
                        {
                            serviceIsActive = true;
                            serviceIniziovalidita = service.Items.Where(o => o.ActivationDate.HasValue).Min(o => o.ActivationDate.Value);
                        }
                        if (service.Items.All(o => o.ExpirationDate.HasValue))
                            serviceFineValidita=service.Items.Where(o => o.ExpirationDate.HasValue).Max(o => o.ExpirationDate.Value);

                        /*
                         * if (contract.ContractExpirationDate.HasValue)
                            serviceFineValidita = contract.ContractExpirationDate.Value;
                        if(contract.ContractEffectiveDate.HasValue)
                            serviceIniziovalidita = contract.ContractEffectiveDate.GetValueOrDefault();//da  Min DataInizioCompetenza
                        */
                        serviceSAP = new PosizioneN
                        {
                            Tipooperazione = "A", //"C"  se da evadere //"B" se Fatturazione Bloccata
                            Posizione = service.IdPosizioneSAP.ToString(),
                            PosizioneParent = "",
                            PosizioneRiferimento = "",
                            CodiceMateriale = articoloMappato.sap_material_no, // da decodificare
                            CodiceMaterialePrecedente = "",
                            IdPacchetto = isDiscountArticle? null : articoloMappato.package_id,//null,
                            IdArticoloOrdine = isDiscountArticle ? null : articoloMappato.order_article_id,//null,
                            IdArticoloItem = isDiscountArticle ? null : articoloMappato.item_article_id,//null,
                            IdOSA = null,
                            Descrizione = (service.Description.Trim().Length <= 40 ? service.Description.Trim() : service.Description.Trim().Substring(0, 40)), //Descrizione di service / ServiceItems(da 100 a 150 caratteri) passa come testo esteso – vedi Testi – IDTesto da definire e numero posizione = posizione di riferimento
                            NuovoRinnovo = "N",
                            UnaTantumRicorsivo = string.Empty,
                            //FineValidita = (serviceFineValidita.HasValue ? serviceFineValidita.Value.ToString("yyyyMMdd") : string.Empty),
                            FineValidita = (serviceFineValidita.HasValue ? serviceFineValidita.Value.ToString("yyyyMMdd") : ((contract.ContractExpirationDate.HasValue && serviceIsActive) ? contract.ContractExpirationDate.Value.ToString("yyyyMMdd") : string.Empty)),
                            Iniziovalidita = (serviceIniziovalidita.HasValue ? serviceIniziovalidita.Value.ToString("yyyyMMdd") : string.Empty), 
                            QuantitaContratto = service.Quantity.GetValueOrDefault().ToString(),
                            Unitadimisuradiriferimento = "PZ",
                            PrezzoNettoUnitarioUnaTantum = string.Format("{0:0.00}", prezziServizio.PrezzoNettoUnitarioUnaTantum),
                            ResiduodafatturareUnaTantum = string.Format("{0:0.00}", prezziServizio.ResiduodafatturareUnaTantum),
                            PrezzoNettoUnitarioricorsivo = string.Format("{0:0.00}", prezziServizio.PrezzoNettoUnitarioRicorsivo),
                            ResiduodafatturareRicorsivo = string.Format("{0:0.00}", prezziServizio.ResiduodafatturareRicorsivo),
                            RatedafatturareRicorsivo = prezziServizio.RatedafatturareRicorsivo,
                            prezziSulDettaglioPresenti = service.HasPricesInItemsDetail ? "T" : "F",
                            Divisore = divisore.ToString(),
                            tipoServizio = service.ServiceType != ReadModel.CommercialContractServiceType.Sconto ? ((int)service.ServiceType).ToString() : string.Empty,
                            Caratteristiche = listaCaratteristiche
                        };
                       
                        if (service.Description.Trim().Length > 40)
                        {
                            contractData.Testi.AddRange(SAPHelpers.SplitStringToLengthOrWhiteSpace(service.Description, maxTextLength).Select(dict => new TestataTesto
                            {
                                IDTesto = "Z9MA", 
                                NumeroPosizione = service.IdPosizioneSAP.ToString(), 
                                Progressivotesto = dict.Key.ToString(),
                                Testo = dict.Value.Trim()
                            }).ToList());
                        }

                        CommercialContractServiceDetail detailService = contractdetail.Services.Where(ser => ser.Id == service.ServiceId).FirstOrDefault();
                        List<RateCalcolate> rateItemSAP = new List<RateCalcolate>();
                        List<PosizioneN> itemsSAP = new List<PosizioneN>();

                        //ordino gli items per IdPosizioneSAP

                        var serviceItemsOrder = service.Items.OrderBy(x => x.IdPosizioneSAP);

                        foreach (var item in serviceItemsOrder.Where(x => x.IdPosizioneSAP.HasValue))
                        {
                            int?  bundleArticle = null;
                            if (!item.IsDiscountArticle)
                            {
                                isDiscountArticle = false;
                                //if (item.IsBundle)
                                bundleArticle = service.ServiceArticleId;
                            }
                            else
                            {
                                isDiscountArticle = true;
                            }
                            CommercialContractServiceItemDetail itemDetail = detailService.ServiceItems.Where(x => x.Id == item.ServiceItemId).FirstOrDefault();
                            articoloMappato = DecodificaArticolo(listaArticoliMappati, bundleArticle, item.ArticleId,isDiscountArticle);

                            listaCaratteristiche = DecodificaCaratteristiche((articoloMappato!=null ? articoloMappato.sap_characteristics: null));
                            /* controllo se è stato evaso */
                            bool isToEvade = false;
                            if (itemDetail.EvadedQuantity != item.Quantity || itemDetail.EvadedPrice != Math.Round(itemDetail.PriceMonthly.GetValueOrDefault(0),4) || !item.ActivationDate.HasValue)
                            {
                                isToEvade = true;
                                isServiceToEvade = true;
                            }
                            DateTime? itemIniziovalidita = null;
                            DateTime? itemFineValidita = null;
                           
                            if (!isToEvade && (item.ActivationDate.HasValue || contract.ContractEffectiveDate.HasValue))
                            {
                                itemIniziovalidita = item.ActivationDate.GetValueOrDefault();//da  Min DataInizioCompetenza
                            }
                            // NOTA itemFineValidita è valorizzato solo per i downgrade da evadere 
                            if (!isToEvade && (item.ExpirationDate.HasValue))
                                itemFineValidita = item.ExpirationDate.GetValueOrDefault();

                            /* Nota: se il prezzo UnaTantum non è presente l'importo sarà sempre ricorrente anche se il suo valore è Zero (0) */
                            bool isOneTimePrice = (!item.PriceOneTime.GetValueOrDefault(0).Equals(0));// != 0 ? true : false;

                            var PrezziItem = CalcolaRate(contract, service, item, isToEvade, isOneTimePrice,isBillingLockedContract, isNegotiationInProgressExpired,itemFineValidita, itemIniziovalidita, contractServiceTotalPrice,ref rateItemSAP);
                            
                            itemSAP = new PosizioneN
                            {
                                Tipooperazione = isBillingLockedContract ? "B" :(isToEvade ?  "C" : "A"), //"C"  se da evadere "B" fatturazione bloccata
                                Posizione = item.IdPosizioneSAP.ToString(),
                                PosizioneParent = service.IdPosizioneSAP.ToString(),
                                PosizioneRiferimento = item.IdPosizioneSAPRif.GetValueOrDefault().ToString(),// da implementare
                                CodiceMateriale = articoloMappato.sap_material_no, 
                                CodiceMaterialePrecedente = "",
                                IdPacchetto = isDiscountArticle ? null : articoloMappato.package_id,//null,
                                IdArticoloOrdine = isDiscountArticle ? null : articoloMappato.order_article_id,//null,
                                IdArticoloItem = isDiscountArticle ? null : articoloMappato.item_article_id,//null,
                                IdOSA = null,
                                Descrizione = (item.Description.Trim().Length <= 40 ? item.Description.Trim() : item.Description.Trim().Substring(0, 40)), //Descrizione di service / ServiceItems(da 100 a 150 caratteri) passa come testo esteso – vedi Testi – IDTesto da definire e numero posizione = posizione di riferimento
                                NuovoRinnovo = "N",
                                UnaTantumRicorsivo = isOneTimePrice.Equals(true) ? "ZPAT" : "ZPR0" ,
                               // FineValidita = (itemFineValidita.HasValue ? itemFineValidita.Value.ToString("yyyyMMdd") : string.Empty), // da rivedere DataFineCompetenza o Scadenza Contratto
                                FineValidita = (itemFineValidita.HasValue ? itemFineValidita.Value.ToString("yyyyMMdd") : ((contract.ContractExpirationDate.HasValue && !isToEvade) ? contract.ContractExpirationDate.Value.ToString("yyyyMMdd") : string.Empty)),
                                Iniziovalidita = (itemIniziovalidita.HasValue ? itemIniziovalidita.Value.ToString("yyyyMMdd") : string.Empty), //da  Min DataInizioCompetenza
                                QuantitaContratto = item.Quantity.GetValueOrDefault(1).ToString(),
                                Unitadimisuradiriferimento = "PZ",
                                PrezzoNettoUnitarioUnaTantum = string.Format("{0:0.00}",PrezziItem.PrezzoNettoUnitarioUnaTantum),
                                ResiduodafatturareUnaTantum = string.Format("{0:0.00}", PrezziItem.ResiduodafatturareUnaTantum),
                                PrezzoNettoUnitarioricorsivo = string.Format("{0:0.00}", PrezziItem.PrezzoNettoUnitarioRicorsivo),
                                ResiduodafatturareRicorsivo = string.Format("{0:0.00}", PrezziItem.ResiduodafatturareRicorsivo),
                                RatedafatturareRicorsivo = string.Format("{0:0.00}", PrezziItem.RatedafatturareRicorsivo),
                                prezziSulDettaglioPresenti = service.HasPricesInItemsDetail ? "T" : "F",
                                Divisore = divisore.ToString(),
                                tipoServizio = service.ServiceType != ReadModel.CommercialContractServiceType.Sconto ? ((int)service.ServiceType).ToString() : string.Empty,
                                Caratteristiche = listaCaratteristiche
                            };
                            itemsSAP.Add(itemSAP);
                            

                            if (item.Description.Trim().Length > 40)
                            {
                                contractData.Testi.AddRange(SAPHelpers.SplitStringToLengthOrWhiteSpace(item.Description, maxTextLength).Select(dict => new TestataTesto{
                                    IDTesto = "Z9MA",
                                    NumeroPosizione = item.IdPosizioneSAP.ToString(), 
                                    Progressivotesto = dict.Key.ToString(),
                                    Testo = dict.Value.Trim()
                                }).ToList());
                            }
                        } 
                        //calcola rata
                        prezziServizio = CalcolaRateServizio(contract,  service,  rateItemSAP, isBillingLockedContract, isNegotiationInProgressExpired,serviceFineValidita,serviceIniziovalidita, contractServiceTotalPrice);
                        /* reimposta il tipo operazione e le rate solo dopo aver impostato tutti gli items */
                        serviceSAP.Tipooperazione = isBillingLockedContract ? "B" : (isServiceToEvade ? "C" : "A"); //"C"  se da evadere //"B" se ha fatturazione bloccata
                        serviceSAP.PrezzoNettoUnitarioUnaTantum = string.Format("{0:0.00}", prezziServizio.PrezzoNettoUnitarioUnaTantum);
                        serviceSAP.ResiduodafatturareUnaTantum = string.Format("{0:0.00}", prezziServizio.ResiduodafatturareUnaTantum);
                        serviceSAP.PrezzoNettoUnitarioricorsivo = string.Format("{0:0.00}", prezziServizio.PrezzoNettoUnitarioRicorsivo);
                        serviceSAP.ResiduodafatturareRicorsivo = string.Format("{0:0.00}", prezziServizio.ResiduodafatturareRicorsivo);
                        serviceSAP.RatedafatturareRicorsivo = prezziServizio.RatedafatturareRicorsivo;
                       
                        contractData.Posizioni.Add(serviceSAP);
                      
                        contractData.Posizioni.AddRange(itemsSAP);
                    }
                    if (!String.IsNullOrWhiteSpace(contract.BillingNote))
                    {
                        contractData.Testi.AddRange(SAPHelpers.SplitStringToLengthOrWhiteSpace(contract.BillingNote, maxTextLength).Select(dict => new TestataTesto
                        {
                            IDTesto = "0002", 
                            NumeroPosizione = "000000",
                            Progressivotesto = dict.Key.ToString(),
                            Testo = dict.Value.Trim()
                        }).ToList());
                    }
                    if(contract.Notes!=null && contract.Notes.Count > 0)
                    {
                        int progNota = 0;
                        foreach (var nota in contract.Notes)
                        {
                            progNota++;
                            contractData.Note.AddRange(SAPHelpers.SplitStringToLengthOrWhiteSpace(nota.Content, maxTextLength).Select(dict => new TestataNote
                            {
                                ProgressivoNota = nota.NoteId.ToString(),// progNota.ToString(),
                                Utente = nota.LastChangeAuthor,
                                Timestamp = nota.LastChangeDate.ToString("yyyyMMddHHmmss"),
                                Progressivotesto = dict.Key.ToString(),
                                Testo = dict.Value
                            }).ToList()); ; ; 
                        }
                    }

                    if (contract.Attachments != null && contract.Attachments.Count>0)
                    {
                        contractData.Documenti.AddRange(contract.Attachments.Select(attachment => new TestataDocumenti { 
                        ID = "0",//attachment.AttachmentId,
                        Filename= attachment.Filename,
                        InternalFilename=attachment.InternalFilename,
                        UploadDate= attachment.UploadDate.HasValue? attachment.UploadDate.Value.ToString("yyyyMMddHHmmss") : String.Empty
                        }).ToList());
                    }
                    resultStep.Success = true;
                    
                }
                else
                {
                    //contratto inesistente
                    resultStep = setResult(data,false, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTINITIALIZED.Message);

                }
            }
            catch (WorkflowOperationException )
            {
                throw;
            }
            catch (Exception ex)
            {
                resultStep = setResult(data,false, false, azioneFallita, ex.HResult, CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTINITIALIZED, ex).Message);

                aggiornaDettagli(data,false, azioneFallita, ex.Message);
            }

            return resultStep;
        }

        private List<PosizioneCaratteristiche> DecodificaCaratteristiche(string caratteristiche)
        {
            List<PosizioneCaratteristiche> listaCaratteristiche = new List<PosizioneCaratteristiche>();

            if (!string.IsNullOrWhiteSpace(caratteristiche))
            {
                listaCaratteristiche= (JsonSerializer.StringToObject<IEnumerable<KeyValuePair<string, string>>>(caratteristiche).ToDictionary(x => x.Key, x => x.Value))
                    .Select(x => new PosizioneCaratteristiche
                {
                    Caratteristica = x.Key,
                    Valorecaratteristica = x.Value
                }).ToList();
               
            }
            return listaCaratteristiche;
        }
        private bool CheckMappaArticoliMateriali(ReadModel.CommercialContractService service,ref List<ReadModel.CommContractsSAPMaterialMappings> listaArticoliMappati, ref List<ArticoliMappati> listaArticoliNonMappati)
        {
            bool isSuccess= false;
            bool isDiscount = false;
            
            int articoloPacchetto = service.ServiceArticleId;
            List<int> idArticoliSconto= service.Items.Where(x => x.ArticleId.HasValue && x.IsDiscountArticle).Select(x => x.ArticleId.Value).Distinct().ToList();
            List<int> idArticoliPacchetto = service.Items.Where(x => x.IsBundle && x.ArticleId.HasValue && !x.IsDiscountArticle).Select(x => x.ArticleId.Value).Distinct().ToList();
            List<int> idArticoliExtra = service.Items.Where(x => !x.IsBundle && x.ArticleId.HasValue && !x.IsDiscountArticle).Select(x => x.ArticleId.Value).Distinct().ToList();
            if (service.ServiceType == ReadModel.CommercialContractServiceType.Sconto)
            {
                isDiscount = true;
            }
            List<ArticoliMappati> listaArticoli = new List<ArticoliMappati>();
            listaArticoli.Add(new ArticoliMappati { strIdArticoloServizio= articoloPacchetto.ToString(), strIdArticolo = string.Empty, idArticolo=articoloPacchetto,isDiscount=isDiscount });
            listaArticoli.AddRange(
                idArticoliPacchetto.Select(x => new ArticoliMappati
                {
                    strIdArticoloServizio = articoloPacchetto.ToString(),
                    strIdArticolo = x.ToString(),
                    idArticolo = x,
                    isDiscount = false
                }).ToList()); ;
            listaArticoli.AddRange(
                idArticoliExtra.Select(x => new ArticoliMappati
                {
                    strIdArticoloServizio = string.Empty,
                    strIdArticolo = x.ToString(),
                    idArticolo = x,
                    isDiscount=false
                }).ToList());

            listaArticoli.AddRange(
                idArticoliSconto.Select(x => new ArticoliMappati
                {
                    strIdArticoloServizio = string.Empty,
                    strIdArticolo = x.ToString(),
                    idArticolo = x,
                    isDiscount=true
                }).ToList());
            List<int> idArticoliExtraServizio = idArticoliExtra;
            /*if (idArticoliSconto.Count > 0)
                idArticoliExtraServizio.AddRange(idArticoliSconto);
            */
            listaArticoliMappati = MappaArticoliMateriali(articoloPacchetto, idArticoliPacchetto, idArticoliExtraServizio,idArticoliSconto,isDiscount);
                // non ho trovato gli articoli 
                if (listaArticoliMappati.Count <= 0)
                {
                    
                    listaArticoliNonMappati.AddRange(listaArticoli);
                   // throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_MAPPING_MATERIAL_DOES_NOT_EXIST);
                }else{
                    // aggiungere errore su mapping specifico
                    bool isAllMapped = true;
                    foreach (ArticoliMappati articolo in listaArticoli)
                    {
                        var articoloMappato = listaArticoliMappati.Where(x => (x.package_id == articolo.strIdArticoloServizio  || x.package_id == articoloPacchetto.ToString()) && x.item_article_id == articolo.strIdArticolo).FirstOrDefault();
                        // non ho trovato l' articolo
                        if (articoloMappato == null || articoloMappato.mapping_id <= 0)
                        {
                            isAllMapped = false;
                            listaArticoliNonMappati.Add(articolo);

                         //   throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_MAPPING_MATERIAL_DOES_NOT_EXIST);
                        }
                    }
                    isSuccess = isAllMapped;
                }
            
            return isSuccess;

        }
        private List<ReadModel.CommContractsSAPMaterialMappings> MappaArticoliMateriali(int articoloPacchetto, List<int> idArticoliPacchetto, List<int> idArticoliExtra, List<int> idArticoliSconto, bool isDiscountService)
        {
            var result = new List<ReadModel.CommContractsSAPMaterialMappings>();
            /*int articoloPacchetto=service.ServiceArticleId;
             List<int> idArticoliPacchetto = service.Items.Where(x => x.IsBundle && x.ArticleId.HasValue ).Select(x => x.ArticleId.Value).ToList();
             List<int> idArticoliExtra=service.Items.Where(x => !x.IsBundle && x.ArticleId.HasValue).Select(x => x.ArticleId.Value).ToList();
            */
            var dbContext= new Aruba.WebApi.Operator.Controllers.CommercialContract.CommercialContractSysIntSapS4Migration.MappingMySqlDalBase();
            result= dbContext.GetSAPMaterialMappings(articoloPacchetto,idArticoliPacchetto,idArticoliExtra,idArticoliSconto,isDiscountService);
            return result;
        }
        private ReadModel.CommContractsSAPMaterialMappings DecodificaArticolo(List<ReadModel.CommContractsSAPMaterialMappings> listaArticoliMappati, int? iDArticoloServizio, int? iDArticolo, bool isDiscountArticle, List<ArticoliMappati> listaArticoliNonMappati = null)
        {
            ReadModel.CommContractsSAPMaterialMappings articoloMappato = new ReadModel.CommContractsSAPMaterialMappings();
          
            string strIdArticoloServizio = iDArticoloServizio.HasValue ? (((isDiscountArticle && !iDArticolo.HasValue) || !isDiscountArticle) ? iDArticoloServizio.ToString() : string.Empty) : string.Empty;

            string strIdArticolo = iDArticolo.HasValue ? iDArticolo.ToString() : string.Empty;
            

            articoloMappato = listaArticoliMappati.Where(x => (x.package_id == strIdArticoloServizio || x.package_id == iDArticoloServizio.ToString()) &&  x.item_article_id == strIdArticolo).FirstOrDefault();
            // non ho trovato l' articolo
            if (articoloMappato == null || articoloMappato.mapping_id <= 0)
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_MAPPING_MATERIAL_DOES_NOT_EXIST, articoloMappato != null ? string.Format("Id articolo servizio: {3} - Id articolo: {4} - ArticoloMappato is not null: ItemArticleId: {0} - ItemId {1} - MappingId {2} - PackageId {3} ", articoloMappato.item_article_id, articoloMappato.item_id, articoloMappato.mapping_id, articoloMappato.package_id, strIdArticoloServizio, strIdArticolo) : string.Format("Id articolo servizio: {0} - Id articolo: {1}, - Is discount article {2}", strIdArticoloServizio, strIdArticolo, isDiscountArticle));


           // , listaArticoliNonMappati != null ? String.Join(",", listaArticoliNonMappati.Select(x => String.Format("({0} / {1} / )", x.strIdArticoloServizio, x.strIdArticolo)).ToList()) : string.Empty

            return articoloMappato;
        }
        private RateCalcolate CalcolaRate(ReadModel.CommercialContract contract, ReadModel.CommercialContractService service,ReadModel.CommercialContractServiceItem item, bool isToEvade, bool isOneTimePrice, bool isBillingLockedContract, bool isNegotiationInProgressExpired, DateTime? itemFineValidita, DateTime? itemIniziovalidita, List<CommContractsSAPContractTotalPriceByPosition> contractServiceTotalPrice, ref List<RateCalcolate> rateItemSAP)
        {
            RateCalcolate result = new RateCalcolate();
            RateCalcolate rateCalcolate = new RateCalcolate();

            int? idPosizioneParent = service.IdPosizioneSAP;
            result.Segno = item.IsDiscountArticle ? -1 : 1;
            rateCalcolate.Segno = result.Segno;
            int mesiDurataContratto = contract.ContractDurationMonth.GetValueOrDefault(1);
            DateTime contractExpirationDate = contract.ContractExpirationDate.HasValue ? contract.ContractExpirationDate.Value : contract.ContractDate.Value.AddMonths(mesiDurataContratto);
            DateTime nextRenewServiceDate = contract.ContractEffectiveDate.HasValue ? contract.NextRenewServiceDate.Value : contract.ContractDate.Value;
            int mesiResidui = isNegotiationInProgressExpired? 0 : DateHelper.GetMounthDifference(nextRenewServiceDate, contractExpirationDate);
            int rateResidue = 0;
            bool hasPricesInItemsDetail = service.HasPricesInItemsDetail;
            decimal totaleFatturatoRicorsivo = (contractServiceTotalPrice.Where(serv => serv.ServiceIdPosizioneSAP == idPosizioneParent && serv.ItemIdPosizioneSAP == item.IdPosizioneSAP).FirstOrDefault()?? new CommContractsSAPContractTotalPriceByPosition()).TotalPriceMonthly * result.Segno;
            decimal totaleFatturatoUnaTantum = (contractServiceTotalPrice.Where(serv => serv.ServiceIdPosizioneSAP == idPosizioneParent && serv.ItemIdPosizioneSAP == item.IdPosizioneSAP).FirstOrDefault()?? new CommContractsSAPContractTotalPriceByPosition()).TotalPriceOneTime * result.Segno;

            if (contract.BillingMonthlyFrequency > 0 && item.PriceOneTime.GetValueOrDefault(0) > 0)
            {
                rateResidue = mesiResidui / contract.BillingMonthlyFrequency.Value;
                if (mesiResidui % contract.BillingMonthlyFrequency.Value > 0)
                    rateResidue++;
            } else if (contract.BillingMonthlyFrequency > 0) {
                if (itemIniziovalidita.HasValue) 
                    mesiDurataContratto = DateHelper.GetMounthDifference(itemIniziovalidita.Value, itemFineValidita.GetValueOrDefault(contractExpirationDate));
                rateResidue = mesiResidui / contract.BillingMonthlyFrequency.Value;
                if (mesiResidui % contract.BillingMonthlyFrequency.Value > 0)
                    rateResidue++;
            }
            if (isOneTimePrice || isBillingLockedContract || isNegotiationInProgressExpired)
                rateResidue = 0;
            
            result.isEvaded = !isToEvade;
            
            if (isBillingLockedContract)
            {
                result.PrezzoNettoUnitarioRicorsivo = ((item.PriceMonthly.GetValueOrDefault(0) * mesiDurataContratto)) * divisore;
                result.PrezzoNettoUnitarioUnaTantum = isNegotiationInProgressExpired ? 0 : ((item.PriceOneTime.GetValueOrDefault(0)) * divisore);
                result.ResiduodafatturareRicorsivo = 0;
                result.ResiduodafatturareUnaTantum = 0;
                result.RatedafatturareRicorsivo = rateResidue.ToString();

            }
            else
            {
                    result.PrezzoNettoUnitarioRicorsivo = ((item.PriceMonthly.GetValueOrDefault(0) * mesiResidui) + totaleFatturatoRicorsivo) * divisore;
                    result.PrezzoNettoUnitarioUnaTantum = isNegotiationInProgressExpired ? 0 : ((item.PriceOneTime.GetValueOrDefault(0)) * divisore);
                    result.ResiduodafatturareRicorsivo = (item.PriceMonthly.GetValueOrDefault(0) * mesiResidui) * divisore;
                    result.ResiduodafatturareUnaTantum = isNegotiationInProgressExpired ? 0 :((item.PriceOneTime.GetValueOrDefault(0) > 0 && isToEvade) ? item.PriceOneTime.GetValueOrDefault(0) * divisore : 0);
                    result.RatedafatturareRicorsivo = rateResidue.ToString();
            }
            rateCalcolate = new RateCalcolate {
                PrezzoNettoUnitarioRicorsivo = result.PrezzoNettoUnitarioRicorsivo,
                PrezzoNettoUnitarioUnaTantum= result.PrezzoNettoUnitarioUnaTantum,
                ResiduodafatturareRicorsivo = result.ResiduodafatturareRicorsivo,
                ResiduodafatturareUnaTantum= result.ResiduodafatturareUnaTantum,
                RatedafatturareRicorsivo= result.RatedafatturareRicorsivo,
                Segno=result.Segno,
                isEvaded = result.isEvaded
            };
            if (!hasPricesInItemsDetail)
            {
                /* se non ha i prezzi nel dettaglio devo 
                 * resettare i prezzi degli items e delle rate per il calcolo del prezzo sul service 
                 * tranne nel caso in cui l'item is uno sconto o il MasterServiceArticle perchè 
                 * l'importo del servizio viene registrato nel MasterServiceArticle
                 * lo sconto non viene incluso nel totale del service
                 */
                rateResidue = 0;
                result.PrezzoNettoUnitarioRicorsivo = 0;
                result.ResiduodafatturareUnaTantum = 0;
                result.PrezzoNettoUnitarioRicorsivo = 0;
                result.ResiduodafatturareRicorsivo = 0;
                result.RatedafatturareRicorsivo = rateResidue.ToString();

                if (!item.IsMasterServiceArticle && !item.IsDiscountArticle)
                {
                    rateCalcolate = new RateCalcolate
                    {
                        PrezzoNettoUnitarioRicorsivo = result.PrezzoNettoUnitarioRicorsivo,
                        PrezzoNettoUnitarioUnaTantum = result.PrezzoNettoUnitarioUnaTantum,
                        ResiduodafatturareRicorsivo = result.ResiduodafatturareRicorsivo,
                        ResiduodafatturareUnaTantum = result.ResiduodafatturareUnaTantum,
                        RatedafatturareRicorsivo = result.RatedafatturareRicorsivo,
                        Segno=result.Segno,
                        isEvaded = result.isEvaded
                    };
                }
            }
            
            rateItemSAP.Add(rateCalcolate);
            
            return result;
        }
        private RateCalcolate CalcolaRateServizio(ReadModel.CommercialContract contract, ReadModel.CommercialContractService service, List<RateCalcolate> rateItemSAP, bool isBillingLockedContract, bool isNegotiationInProgressExpired, DateTime? serviceFineValidita, DateTime? serviceIniziovalidita, List<CommContractsSAPContractTotalPriceByPosition> contractServiceTotalPrice)
        {
            RateCalcolate result = new RateCalcolate();
            int mesiDurataContratto = contract.ContractDurationMonth.GetValueOrDefault(1);
            DateTime contractExpirationDate = contract.ContractExpirationDate.HasValue ? contract.ContractExpirationDate.Value : contract.ContractDate.Value.AddMonths(mesiDurataContratto);
            DateTime nextRenewServiceDate = contract.ContractEffectiveDate.HasValue ? contract.NextRenewServiceDate.Value : contract.ContractDate.Value;
            int mesiResidui = isNegotiationInProgressExpired ? 0 : DateHelper.GetMounthDifference(nextRenewServiceDate, contractExpirationDate);
            int rateResidue = 0;
            /* Nota: se il prezzo UnaTantum non è presente l'importo sarà sempre ricorrente anche se il suo valore è Zero (0) */
            bool isOneTimePrice = (!service.PriceOneTime.GetValueOrDefault(0).Equals(0));
            bool isMonthlyPrice = (!service.PriceMonthly.GetValueOrDefault(0).Equals(0) || (service.PriceMonthly.GetValueOrDefault(0).Equals(0) && service.PriceOneTime.GetValueOrDefault(0).Equals(0)));
            // salvo il valore nelle rate perchè in caso di fatturazione bloccata il Tipooperazione ha sempre valore "B"
            bool isPartialEvaded = !(rateItemSAP.All(rata => rata.isEvaded));
            var isDiscountService = service.ServiceType.Equals(ReadModel.CommercialContractServiceType.Sconto) ? true : false;
            int segno = isDiscountService.Equals(true) ? -1 : 1;
            List<CommContractsSAPContractTotalPriceByPosition> serviceTotalPrice = contractServiceTotalPrice.Where(ser => ser.ServiceIdPosizioneSAP == service.IdPosizioneSAP && ser.ItemIdPosizioneSAP.GetValueOrDefault(-1)>0).ToList();
           
            decimal totaleFatturatoRicorsivo = serviceTotalPrice.Sum(ser => ser.TotalPriceMonthly);
            decimal totaleFatturatoUnaTantum = serviceTotalPrice.Sum(ser => ((ser.TotalPriceOneTime!=0 && ser.TotalPriceMonthly!=0) ? 0 : ser.TotalPriceOneTime));

            if (contract.BillingMonthlyFrequency > 0)
            {
                /* ricalcolo la durata del servizio a partire dalla sua attivazione */
                if (serviceIniziovalidita.HasValue)
                    mesiDurataContratto = DateHelper.GetMounthDifference(serviceIniziovalidita.Value, serviceFineValidita.GetValueOrDefault(contractExpirationDate));

                rateResidue = mesiResidui / contract.BillingMonthlyFrequency.Value;
                if (mesiResidui % contract.BillingMonthlyFrequency.Value > 0)
                    rateResidue++;
            }


            if ((isOneTimePrice && !isMonthlyPrice)|| isBillingLockedContract || isNegotiationInProgressExpired)
                rateResidue = 0;

            if (service.HasPricesInItemsDetail)
            {
                result.PrezzoNettoUnitarioRicorsivo = isDiscountService.Equals(true) ? rateItemSAP.Sum(i => i.PrezzoNettoUnitarioRicorsivo) : rateItemSAP.Sum(i=> i.PrezzoNettoUnitarioRicorsivo * i.Segno);
                result.PrezzoNettoUnitarioUnaTantum = isDiscountService.Equals(true) ? rateItemSAP.Sum(i => i.PrezzoNettoUnitarioUnaTantum) : rateItemSAP.Sum(i => i.PrezzoNettoUnitarioUnaTantum * i.Segno);
                result.ResiduodafatturareRicorsivo = isDiscountService.Equals(true) ? rateItemSAP.Sum(i => i.ResiduodafatturareRicorsivo) : rateItemSAP.Sum(i => i.ResiduodafatturareRicorsivo * i.Segno);
                result.ResiduodafatturareUnaTantum = isDiscountService.Equals(true) ? rateItemSAP.Sum(i => i.ResiduodafatturareUnaTantum) : rateItemSAP.Sum(i => i.ResiduodafatturareUnaTantum * i.Segno);
                result.RatedafatturareRicorsivo = rateResidue.ToString();
            }
            else
            {
               
                RateCalcolate rateSconto = new RateCalcolate{
                    PrezzoNettoUnitarioRicorsivo = isDiscountService.Equals(true) ? rateItemSAP.Sum(i => i.PrezzoNettoUnitarioRicorsivo) : rateItemSAP.Where(rata => rata.Segno<0).Sum(i => i.PrezzoNettoUnitarioRicorsivo * i.Segno),
                    PrezzoNettoUnitarioUnaTantum = isDiscountService.Equals(true) ? rateItemSAP.Sum(i => i.PrezzoNettoUnitarioUnaTantum) : rateItemSAP.Where(rata => rata.Segno < 0).Sum(i => i.PrezzoNettoUnitarioUnaTantum * i.Segno),
                    ResiduodafatturareRicorsivo = isDiscountService.Equals(true) ? rateItemSAP.Sum(i => i.ResiduodafatturareRicorsivo) : rateItemSAP.Where(rata => rata.Segno < 0).Sum(i => i.ResiduodafatturareRicorsivo * i.Segno),
                    ResiduodafatturareUnaTantum = isDiscountService.Equals(true) ? rateItemSAP.Sum(i => i.ResiduodafatturareUnaTantum) : rateItemSAP.Where(rata => rata.Segno < 0).Sum(i => i.ResiduodafatturareUnaTantum * i.Segno),
                    RatedafatturareRicorsivo = rateResidue.ToString(),
                    Segno=-1,
                    isEvaded = rateItemSAP.All(rate => rate.isEvaded)
                };

                //  verificare quando mettere il residuo da fatturare una tantum
                if (isBillingLockedContract)
                {
                    /* devo scorporare lo sconto */
                    result.PrezzoNettoUnitarioRicorsivo = ((service.PriceMonthly.GetValueOrDefault(0) * mesiDurataContratto) * divisore)+ (isDiscountService.Equals(true) ? 0 : rateSconto.PrezzoNettoUnitarioRicorsivo);
                    result.PrezzoNettoUnitarioUnaTantum = (service.PriceOneTime.GetValueOrDefault(0) * divisore) +(isDiscountService.Equals(true) ? 0 : rateSconto.PrezzoNettoUnitarioUnaTantum);
                    result.ResiduodafatturareRicorsivo = 0;
                    result.ResiduodafatturareUnaTantum = 0;
                    result.RatedafatturareRicorsivo = rateResidue.ToString();
                }
                else
                {

                    //result.PrezzoNettoUnitarioRicorsivo = (service.PriceMonthly.GetValueOrDefault(0) * mesiDurataContratto) * divisore;
                    //result.PrezzoNettoUnitarioUnaTantum = service.PriceOneTime.GetValueOrDefault(0) * divisore;

                    result.PrezzoNettoUnitarioRicorsivo = (((service.PriceMonthly.GetValueOrDefault(0) * mesiResidui) + (totaleFatturatoRicorsivo * segno)) * divisore)+ (isDiscountService.Equals(true) ? 0 : rateSconto.ResiduodafatturareRicorsivo);
                    //result.PrezzoNettoUnitarioUnaTantum = ((isPartialEvaded ? 0 : service.PriceOneTime.GetValueOrDefault(0)) + (totaleFatturatoUnaTantum * segno)) * divisore;
                    result.PrezzoNettoUnitarioUnaTantum = (((service.PriceOneTime.GetValueOrDefault(0) >= (totaleFatturatoUnaTantum * segno)) ? service.PriceOneTime.GetValueOrDefault(0) : (totaleFatturatoUnaTantum * segno)) * divisore)+(isDiscountService.Equals(true) ? 0 : rateSconto.ResiduodafatturareUnaTantum);
                    result.ResiduodafatturareRicorsivo = ((service.PriceMonthly.GetValueOrDefault(0) * mesiResidui) * divisore) + (isDiscountService.Equals(true) ? 0 : rateSconto.ResiduodafatturareRicorsivo);
                    result.ResiduodafatturareUnaTantum = ((result.PrezzoNettoUnitarioUnaTantum - (totaleFatturatoUnaTantum * segno)) * divisore) + (isDiscountService.Equals(true) ? 0 : rateSconto.ResiduodafatturareUnaTantum);
                    //result.ResiduodafatturareUnaTantum = isPartialEvaded ? 0 : service.PriceOneTime.GetValueOrDefault(0) * divisore;
                    result.RatedafatturareRicorsivo = rateResidue.ToString();
                

                }
            }

            return result;
        }

        private List<CommContractsSAPExportContractsData> GetDataToProcess(CommercialContractSAPPreparaExportRequest paramData, int? maxDataToProcess, bool isToExport)
        {

            List<ReadModel.CommContractsSAPExportContractsData> dataToProcess = new List<ReadModel.CommContractsSAPExportContractsData>();
            dataToProcess = SAPDataMappingHelper.GetParsedDataForPrepareExport(paramData, false, isToExport);
            if (maxDataToProcess.GetValueOrDefault(0) > 0)
            {
                return dataToProcess.Take(maxDataToProcess.Value).ToList();
            }
            else
            {
                return dataToProcess;
            }

        }
        private ReadModel.CommercialContractSAPPreparaExportResponse ProcessData(List<CommContractsSAPExportContractsData> dataToProcess, int? maxDataToProcess, CommercialContractSAPPreparaExportRequest paramData)
        {
            int limitDatToCheck = maxDataToProcess.GetValueOrDefault(0) <= 0 ? dataToProcess.Count : (maxDataToProcess.Value > dataToProcess.Count ? dataToProcess.Count : maxDataToProcess.Value);
            CommercialContractSAPPreparaExportResponse_DataProcessed dataProcessingResult = new CommercialContractSAPPreparaExportResponse_DataProcessed();
            ReadModel.CommercialContractSAPPreparaExportResponse opResult = new ReadModel.CommercialContractSAPPreparaExportResponse();
            opResult.ContractProcessed = new List<CommercialContractSAPPreparaExportResponse_DataProcessed>();
            foreach (ReadModel.CommContractsSAPExportContractsData data in dataToProcess)
            {
                dataProcessingResult = initOperationResult(data,true);
                ReadModel.CommContractsSAPExportContractsData dataInProcess = data;
                try
                {
                    ReadModel.CommercialContractSAPPreparaExport_DataProcessed result = new ReadModel.CommercialContractSAPPreparaExport_DataProcessed();
                    result = inizializzaEsportazione(ref dataInProcess);

                    dataProcessingResult = setOperationResult(dataInProcess, result);

                }
                catch (Exception ex)
                {
                    dataProcessingResult.Success = false;
                    dataProcessingResult.Error = ex.ToString();
                }
                opResult.ContractProcessed.Add(dataProcessingResult);
                AddOperationResult(dataProcessingResult, dataProcessingResult.Success, false, false);

            }

            return opResult;
        }

        private CommercialContractSAPPreparaExport_DataProcessed inizializzaEsportazione(ref CommContractsSAPExportContractsData data)
        {

            var resultStep = initResult(data,true);
            string parametriRisposta = string.Empty;
            int idExport = 0;
            try
            {
                // Verifico se è stato preparato e richiamo l'insert per la fase successiva
                if (data.IDStatoPreparazione == azioneChiusa.IDStatoRichiesta)
                {
                    idExport = modelInterface.InsertOrUpdateCommContractsSAPExportContracts(data.IDContratto, data.IDVersione, data.IDCloudComputing, false, false, true, azioneAperta.IDStatoRichiesta, null);
                    if (idExport > 0)
                    {
                        resultStep.Success = true;
                    }
                    else
                    {
                        //Errore inizializzazione 
                        resultStep = setResult(data,true, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTINITIALIZED.Message);
                        aggiornaDettagli(data,true, azioneFallita, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTINITIALIZED.Message);
                    }
                }
                else
                {
                    string msgError = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_CONTRACT_NOT_READY_FOR_EXPORT.Message;
                    if (data.IDExport <= 0)
                    {
                        idExport = modelInterface.InsertOrUpdateCommContractsSAPExportContracts(data.IDContratto, data.IDVersione, data.IDCloudComputing, false, false, true, azioneFallita.IDStatoRichiesta, msgError);
                        if (idExport > 0)
                        {
                            data.IDExport = idExport;
                            resultStep = setResult(data,true, false, azioneFallita, 0, msgError);
                            resultStep.IDExport = idExport;
                            
                        }
                        else
                        {
                            //Errore inizializzazione 
                            resultStep = setResult(data, true, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTINITIALIZED.Message);
                            aggiornaDettagli(data, true,azioneFallita, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTINITIALIZED.Message);
                        }
                    }
                    else
                    {

                        resultStep = setResult(data,true, false, azioneFallita, 0, msgError);
                        aggiornaDettagli(data,true, azioneFallita, msgError);
                    }
                }
            }
            catch (Exception ex)
            {
                resultStep = setResult(data,true, false, azioneFallita, ex.HResult, CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTINITIALIZED, ex).Message);

                aggiornaDettagli(data,true, azioneFallita, ex.Message);
            }

            return resultStep;
        }
        private CommercialContractSAPPreparaExportResponse_DataProcessed initOperationResult(CommContractsSAPExportContractsData data, bool isInitPhase)
        {
            var dataResult = new ReadModel.CommercialContractSAPPreparaExportResponse_DataProcessed
            {
                IDExport = data.IDExport,
                IDContratto = data.IDContratto,
                IDVersione = data.IDVersione,
                CodiceContratto = data.CodiceContratto,
                IDCloudComputing = data.IDCloudComputing,
                IsInitialized= isInitPhase ? false : true,
                IsActionDone = false,
                Success = false
            };
            return dataResult;
        }
        private CommercialContractSAPPreparaExportResponse_DataProcessed setOperationResult(CommContractsSAPExportContractsData data, CommercialContractSAPPreparaExport_DataProcessed operationResult)
        {
            var dataResult = new ReadModel.CommercialContractSAPPreparaExportResponse_DataProcessed
            {
                IDExport = data.IDExport,
                IDContratto = data.IDContratto,
                IDVersione = operationResult.IDVersione,
                CodiceContratto = data.CodiceContratto,
                IDCloudComputing = data.IDCloudComputing,
                IsInitialized = operationResult.IsInitialized,
                IsActionDone = operationResult.IsActionDone,
                Success = operationResult.Success,
                Error = operationResult.ErrorDescription
            };
            return dataResult;
        }
        private ReadModel.CommercialContractSAPPreparaExport_DataProcessed initResult(CommContractsSAPExportContractsData data, bool isInitPhase)
        {
            var result = new ReadModel.CommercialContractSAPPreparaExport_DataProcessed()
            {
                IDExport = data.IDExport,
                IDContratto = data.IDContratto,
                IDVersione = data.IDVersione,
                CodiceContratto = data.CodiceContratto,
                IDCloudComputing = data.IDCloudComputing,
                IsInitialized = isInitPhase ? false : true,
                IsActionDone = false,
                IsToPrepare = false,
                IsToExport = true,
                IdStatoOperazione = data.IDStatoPreparazione.GetValueOrDefault(),
                StatoOperazione = data.StatoPreparazione,
                Success = false,
                ErrorCode = null,
                ErrorDescription = null
            };
            return result;
        }
        private ReadModel.CommercialContractSAPPreparaExport_DataProcessed setResult(CommContractsSAPExportContractsData data, bool isInitPhase, bool isOperationOk, CommercialContractSAPStatiRichieste statoAzione, int? errorCode, string errorDescription)
        {
            var result = new ReadModel.CommercialContractSAPPreparaExport_DataProcessed()
            {
                IDContratto = data.IDContratto,
                IDVersione = data.IDVersione,
                CodiceContratto = data.CodiceContratto,
                IDCloudComputing = data.IDCloudComputing,
                IsInitialized = isInitPhase ? isOperationOk : true,
                IsActionDone = isInitPhase ? false : isOperationOk,
                IsToPrepare = true,
                IsToExport = false,
                IdStatoOperazione = statoAzione.IDStatoRichiesta,
                StatoOperazione = statoAzione.StatoRichiesta,
                Success = isOperationOk,
                ErrorCode = isOperationOk ? null : errorCode,
                ErrorDescription = isOperationOk ? null : errorDescription
            };
            return result;
        }
        private ReadModel.CommercialContractSAPPreparaExport_DataProcessed aggiornaDettagli(CommContractsSAPExportContractsData data, bool isPhaseInit, CommercialContractSAPStatiRichieste statoAzione, string messaggioElaborazione)
        {
            var resultStep = initResult(data, isPhaseInit);
            try
            {
                modelInterface.InsertOrUpdateCommContractsSAPExportContracts(data.IDContratto, data.IDVersione, data.IDCloudComputing, false, false, true, statoAzione.IDStatoRichiesta, messaggioElaborazione);
                resultStep.Success = true;
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, isPhaseInit,false, azioneFallita, ex.HResult, ex.Message);
            }

            return resultStep;
        }
        private void AddOperationResult(ReadModel.CommercialContractSAPPreparaExportResponse_DataProcessed result, bool? isInitialized,bool?isActionDone,bool isExport)
        {
            if (isExport)
            {
                CommercialContractSAPPreparaExportResponse_DataProcessed contractProcessed = Result.ContractProcessed.FirstOrDefault(x => x.IDExport == result.IDExport);
                if (contractProcessed != null)
                {
                    contractProcessed.IsActionDone = isActionDone;
                    contractProcessed.Success = result.Success;
                    contractProcessed.Error = result.Error;
                }
            }
            else
            {
                Result.ContractProcessed.Add(new CommercialContractSAPPreparaExportResponse_DataProcessed
                {
                    IDExport = result.IDExport,
                    IDContratto = result.IDContratto,
                    IDVersione = result.IDVersione,
                    CodiceContratto = result.CodiceContratto,
                    IDCloudComputing = result.IDCloudComputing,
                    IsInitialized = isInitialized,
                    IsActionDone = isActionDone,
                    Success = result.Success,
                    Error = result.Error
                });
            }

        }
        private class RateCalcolate
        {
            public decimal PrezzoNettoUnitarioUnaTantum { get; set; }
            public decimal ResiduodafatturareUnaTantum { get; set; }
            public decimal PrezzoNettoUnitarioRicorsivo { get; set; }
            public decimal ResiduodafatturareRicorsivo { get; set; }
            public string RatedafatturareRicorsivo { get; set; }
            public int Segno { get; set; }
            public bool isEvaded { get; set; }
        }
        private class ArticoliMappati
        {
            public string strIdArticoloServizio { get; set; }
            public string strIdArticolo { get; set; }
            public int idArticolo { get; set; }
            public bool isDiscount { get; set; }
        }
        public override void Reverse()
        {

        }
    }
}

