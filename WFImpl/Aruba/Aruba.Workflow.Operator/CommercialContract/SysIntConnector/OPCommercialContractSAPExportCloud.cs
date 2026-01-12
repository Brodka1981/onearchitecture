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
    public class OPCommercialContractSAPExportCloud : OperationBase<DTO.CommercialContractSAPPreparaExportRequest, ReadModel.CommercialContractSAPPreparaExportResponse, NullWorkflowOperationValidator<DTO.CommercialContractSAPPreparaExportRequest>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }
        public OPCommercialContractSAPExportCloud(DTO.CommercialContractSAPPreparaExportRequest parameter) : base(parameter) { }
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
        static OPCommercialContractSAPExportCloud()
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
            string fileName = string.Empty;
            getFilename(ref fileName);
            string filePath = string.Empty;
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
            List<CommContractsSAPContractsCloudComputingData> commContractsCloud = new List<CommContractsSAPContractsCloudComputingData>();
            
            try
            {
                /* faccio il Mapping prima di iniziare perchè sarà tutto in un solo materiale  */
                List<ReadModel.CommContractsSAPMaterialMappings> listaArticoliMappati = new List<ReadModel.CommContractsSAPMaterialMappings>();
                List<ArticoliMappatiCloud> listaArticoliNonMappati = new List<ArticoliMappatiCloud>();
                List<ArticoliMappatiCloud> listaArticoliCloud = new List<ArticoliMappatiCloud>();
                var resultStep= GetAndCheckMappaArticoliMaterialiCloud(ref listaArticoliMappati, ref listaArticoliNonMappati, ref listaArticoliCloud);
                if (!resultStep.Success)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_MAPPING_MATERIAL_DOES_NOT_EXIST);
                }
              
                /* al primo giro inserisce i contratti da elaborare */
                List<ReadModel.CommContractsSAPExportContractsData> dataToProcess = GetDataToProcess(paramData, maxDataToProcess,false);
                // se ho 1 solo risultato faccio la chiamata diretta altrimenti li carico tutti insieme

                if (dataToProcess.Count>0) 
                {
                    commContractsCloud = readModelInterface.GetCommContractsSAPContractsCloudComputing(idCloudComputing: (dataToProcess.Count > 1 ? null : dataToProcess[0].IDCloudComputing));
                }
                opResult = ProcessData(dataToProcess, maxDataToProcess, paramData,commContractsCloud);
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
                        opResult = ExportData(dataToProcess, maxDataToProcess, paramData, commContractsCloud, listaArticoliMappati, listaArticoliCloud, ref listOfContract);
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
                    else //non c'è nulla da elaborare è comunque ok
                    {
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
                fileName=string.Format("ExportCloud_{0}{1}{2}.txt", Today.ToString("yyyyMMdd-HHmmss"), Today.Ticks.ToString(), (new Random()).Next().ToString());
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
            // non posso usare la lista contratti per il cloud oppure la validazione la faccio nella fase precedente
            return new DTO.CommercialContractSAPPreparaExportRequest
            {
                IsToPrepare = false,
                IsToExport = true,
                IsToValidate = false,
                IsCloudServices=true,
                ProcessByCondition = true,
               // ContractsIDToProcess = dataToProcess.Select(contract => contract.IDContratto).ToList(),
                SearchConditionToProcess = new DTO.CommercialContractSAPSearchCondition
                {
                    IsCloudServices = true,
                    IDStatiExport = azioneAperta.IDStatoRichiesta.ToString()
                }
            };
        }

        private CommercialContractSAPPreparaExportResponse ExportData(List<CommContractsSAPExportContractsData> dataToProcess, int? maxDataToProcess, CommercialContractSAPPreparaExportRequest paramData, List<CommContractsSAPContractsCloudComputingData> commContractsCloud, List<ReadModel.CommContractsSAPMaterialMappings> listaArticoliMappati, List<ArticoliMappatiCloud> listaArticoliCloud, ref List<ReadModel.CommContractsSAPExportSD> listOfContract)
        {
            int limitDatToCheck = maxDataToProcess.GetValueOrDefault(0) <= 0 ? dataToProcess.Count : (maxDataToProcess.Value > dataToProcess.Count ? dataToProcess.Count : maxDataToProcess.Value);
            CommercialContractSAPPreparaExportResponse_DataProcessed dataProcessingResult = new CommercialContractSAPPreparaExportResponse_DataProcessed();
            ReadModel.CommercialContractSAPPreparaExportResponse opResult = new ReadModel.CommercialContractSAPPreparaExportResponse();
            opResult.ContractProcessed = new List<CommercialContractSAPPreparaExportResponse_DataProcessed>();
            ReadModel.CommContractsSAPExportSD contractData = new CommContractsSAPExportSD();
            var articoloMappato = SAPDataMappingHelper.DecodificaArticoloCloud(listaArticoliMappati, listaArticoliCloud[0].idArticolo);
            List<PosizioneCaratteristiche> listaCaratteristiche = SAPDataMappingHelper.DecodificaCaratteristiche((articoloMappato != null ? articoloMappato.sap_characteristics : null));


            foreach (ReadModel.CommContractsSAPExportContractsData data in dataToProcess)
            {
                dataProcessingResult = initOperationResult(data,false);
                try
                {
                    
                    ReadModel.CommercialContractSAPPreparaExport_DataProcessed result = new ReadModel.CommercialContractSAPPreparaExport_DataProcessed();
                    result = setDataForExport(data, commContractsCloud, articoloMappato,listaCaratteristiche,listaArticoliCloud[0], ref contractData);
                    dataProcessingResult = setOperationResult(data, result);
                    if (result.Success)
                    {
                        listOfContract.Add(contractData);
                        //writeFileToExport(contractData);
                        /* chiudo l'esportazione */
                        modelInterface.InsertOrUpdateCommContractsSAPExportContracts(data.IDContratto, data.IDVersione, data.IDCloudComputing, Parameter.IsCloudServices, false, true, azioneChiusa.IDStatoRichiesta, string.Empty);
                    }
                }
                catch (Exception ex)
                {
                    dataProcessingResult.Success = false;
                    dataProcessingResult.Error = ex.ToString();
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


        private CommercialContractSAPPreparaExport_DataProcessed setDataForExport(CommContractsSAPExportContractsData data, List<CommContractsSAPContractsCloudComputingData> commContractsCloud, ReadModel.CommContractsSAPMaterialMappings articoloMappato, List<PosizioneCaratteristiche> listaCaratteristiche, ArticoliMappatiCloud articoloCloud, ref CommContractsSAPExportSD contractData)
        {
            var resultStep = initResult(data,false);
            bool isBillingLockedContract = false;
            bool isNegotiationInProgressExpired = false;
            int posizioneSAPCloud = 10;
            int quantityCloud = 1;
            int rateCloud = 0;
            int contractID = 0;//da assegnare 
            int versionID = 0;
            decimal monthlyCommitment = 0;
            List<ReadModel.CommercialContractAttachmentInfo> contractAttachments = new List<ReadModel.CommercialContractAttachmentInfo>();
            List<CommercialContractNoteInfo> contractNotes = new List<CommercialContractNoteInfo>();
            CommContractsSAPContractsCloudComputingData contract = new CommContractsSAPContractsCloudComputingData();

            try
            {
                //leggo i dati del contratto -> se sono arrivato qui il contratto in lista è soltanto 1
                contract = commContractsCloud.Where(contr => contr.IDCloudComputing == data.IDCloudComputing).FirstOrDefault();
                if (contract != null)
                {
                    contractID = contract.CommContractsID.GetValueOrDefault(0);
                    versionID = contract.idVersione;

                    isNegotiationInProgressExpired = SAPHelpers.IsNegotiationInProgressExpired(contract);
                    isBillingLockedContract = contract.BloccoFatturazione;
                    monthlyCommitment = (contract.MonthlyCommitment.GetValueOrDefault(0) * divisore);
                    contractAttachments = getContractAttachments(contractID);
                    contractNotes = getContractNotes(contractID,contract);

                    contractData = new CommContractsSAPExportSD
                    {
                        SistemaIntegrato = "CLOUD",
                        Attivita = "C",
                        TipoDocumento = "ZFLE",
                        Organizzazionecommerciale = "ARUB",
                        Canaledistributivo = "20",
                        Settoremerceologico = "99",
                        CodiceEsternoBP = contract.CustomerID.ToString(),
                        IDLogin = contract.Login,
                        ARU = contract.CloudLogin,
                        CodiceContratto = contract.CodiceContratto,
                        idContratto = contract.FlexibleContractID.ToString(),
                        idVersioneContratto = contract.idVersione.ToString(),
                        DataContratto = (contract.DataContratto.HasValue ? contract.DataContratto.Value.ToString("yyyyMMdd"): string.Empty),
                        DataDecorrenza = (contract.DataDecorrenza.HasValue ? contract.DataDecorrenza.Value.ToString("yyyyMMdd"): string.Empty),
                        DataScadenza = (contract.DataScadenza.HasValue ? contract.DataScadenza.Value.ToString("yyyyMMdd"): string.Empty),
                        mesiDurataContratto = contract.MesiDurataContratto.GetValueOrDefault(0).ToString(),
                        autoRinnovabile = contract.AutoRinnovabile ? "T" : "F",
                        mesiDurataRinnovo = contract.AutoRinnovabile ? contract.MesiDurataRinnovo.ToString() : "0",
                        idTerminiPagamento = contract.idTerminiPagamento.ToString(),
                        idTerminiPagamentoOneTime = contract.idTerminiPagamentoOneTime.GetValueOrDefault().ToString(),
                        idTipoFatturazione = contract.idTipoFatturazione.GetValueOrDefault().ToString(),
                        commitment = string.Format("{0:0.00}", monthlyCommitment),
                        ValutaContratto = "EUR",
                        emailBP = contract.Cli_email,
                        TelefonoBP = contract.Cli_Telefono,
                        TimestampInvio = DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
                        TimestampModifica = string.Empty,
                        CodiceOfferta = contract.CodiceOfferta,
                        PurchaseOrder = contract.PurchaseOrder,
                        CodiceCIG = contract.CodiceCIG,
                        CodiceOffertaCorrente = contract.CodiceOffertaCorrente,
                        Posizioni = new List<PosizioneN>(),
                        Testi = new List<TestataTesto>(),
                        Note = new List<TestataNote>(),
                        Documenti = new List<TestataDocumenti>()
                    };
                    var serviceSAP = new PosizioneN();
                   

                    bool isServiceToEvade = false;

                    bool serviceIsActive = contract.DataDecorrenza.HasValue ? true : false;

                    serviceSAP = new PosizioneN
                    {
                        Tipooperazione = isBillingLockedContract ? "B" : (isServiceToEvade ? "C" : "A"), //"C"  se da evadere //"B" se ha fatturazione bloccata
                        Posizione = posizioneSAPCloud.ToString(),
                        PosizioneParent = "",
                        PosizioneRiferimento = "",
                        CodiceMateriale = articoloMappato.sap_material_no, // da decodificare
                        CodiceMaterialePrecedente = "",
                        IdPacchetto = null, // articoloMappato.package_id,
                        IdArticoloOrdine = null,//articoloMappato.order_article_id,
                        IdArticoloItem = null,//articoloMappato.item_article_id
                        IdOSA = null,
                        Descrizione = (articoloCloud.articleName.Trim().Length <= 40 ? articoloCloud.articleName.Trim() : articoloCloud.articleName.Trim().Substring(0, 40)), //Descrizione articolo (da 100 a 150 caratteri) passa come testo esteso – vedi Testi – IDTesto da definire e numero posizione = posizione di riferimento
                        NuovoRinnovo = "N",
                        UnaTantumRicorsivo = "ZPAT",// Valore fisso Una Tantum - ZPAT
                        FineValidita = (serviceIsActive ? "20991231" : string.Empty), //valore fisso 31-12-2099	
                        Iniziovalidita = (serviceIsActive ? contract.DataDecorrenza.Value.ToString("yyyyMMdd") : string.Empty),
                        QuantitaContratto = quantityCloud.ToString(),
                        Unitadimisuradiriferimento = "PZ",
                        PrezzoNettoUnitarioUnaTantum = string.Format("{0:0.00}", monthlyCommitment),
                        ResiduodafatturareUnaTantum = string.Format("{0:0.00}", 0),
                        PrezzoNettoUnitarioricorsivo = string.Format("{0:0.00}", 0),
                        ResiduodafatturareRicorsivo = string.Format("{0:0.00}", 0),
                        RatedafatturareRicorsivo = rateCloud.ToString(),
                        prezziSulDettaglioPresenti = "T" ,
                        Divisore = divisore.ToString(),
                        tipoServizio = ((int)ReadModel.CommercialContractServiceType.Cloud).ToString(),
                        Caratteristiche = listaCaratteristiche
                    };
                    if (articoloCloud.articleName.Trim().Length > 40)
                    {
                        contractData.Testi.AddRange(SAPHelpers.SplitStringToLengthOrWhiteSpace(articoloCloud.articleName, maxTextLength).Select(dict => new TestataTesto
                        {
                            IDTesto = "Z9MA",
                            NumeroPosizione = posizioneSAPCloud.ToString(),
                            Progressivotesto = dict.Key.ToString(),
                            Testo = dict.Value.Trim()
                        }).ToList());
                    } 
                    contractData.Posizioni.Add(serviceSAP);
                    
                    if (!String.IsNullOrWhiteSpace(contract.Contr_BillingNote))
                    {
                        contractData.Testi.AddRange(SAPHelpers.SplitStringToLengthOrWhiteSpace(contract.Contr_BillingNote, maxTextLength).Select(dict => new TestataTesto
                        {
                            IDTesto = "0002", 
                            NumeroPosizione = "000000",
                            Progressivotesto = dict.Key.ToString(),
                            Testo = dict.Value.Trim()
                        }).ToList());
                    }
                    
                    if (contractNotes!=null && contractNotes.Count > 0)
                    {
                        int progNota = 0;

                        foreach (var nota in contractNotes)
                        {
                            progNota++;
                            contractData.Note.AddRange(SAPHelpers.SplitStringToLengthOrWhiteSpace(nota.Content, maxTextLength).Select(dict => new TestataNote
                            {
                                ProgressivoNota =progNota.ToString(), //nota.NoteId.ToString(),
                                Utente = nota.LastChangeAuthor,
                                Timestamp = nota.LastChangeDate.ToString("yyyyMMddHHmmss"),
                                Progressivotesto=dict.Key.ToString(),
                                Testo=dict.Value
                            }).ToList()); 
                        }
                    }

                    if (contractAttachments != null && contractAttachments.Count>0)
                    {
                        contractData.Documenti.AddRange(contractAttachments.Select(attachment => new TestataDocumenti { 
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
                    resultStep = setResult(data, false,false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTINITIALIZED.Message);

                }
            }
            catch (WorkflowOperationException )
            {
                throw;
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, false,false, azioneFallita, ex.HResult, CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTINITIALIZED, ex).Message);

                aggiornaDettagli(data,false, azioneFallita, ex.Message);
            }

            return resultStep;
        }

       
        private CommercialContractSAPPreparaExport_DataProcessed GetAndCheckMappaArticoliMaterialiCloud(ref List<ReadModel.CommContractsSAPMaterialMappings> listaArticoliMappati, ref List<ArticoliMappatiCloud> listaArticoliNonMappati, ref List<ArticoliMappatiCloud> listaArticoli)
        {

            CommContractsSAPExportContractsData fakeData = new CommContractsSAPExportContractsData();

            ReadModel.CommercialContractSAPPreparaExport_DataProcessed resultStep = initResult(fakeData, true);
           
            bool isDiscount = false;
            int articoloPacchettoCloud = ConfigurationManager.AppSettings["SAPMaterial_CloudArticleId"].ToInt(0);
            List<int> idArticoliSconto= new List<int>();
            List<int> idArticoliPacchetto = new List<int>();
            List<int> idArticoliExtra = new List<int>();
            List<int> idArticoliExtraServizio = new List<int>();
            var cloudArticleInfo= readModelInterface.GetArticleInfo(articoloPacchettoCloud);

            listaArticoli.Add(new ArticoliMappatiCloud { strIdArticolo= articoloPacchettoCloud.ToString(), idArticolo= articoloPacchettoCloud, articleName= (cloudArticleInfo != null ? cloudArticleInfo.DescriptionArt : string.Empty)});
            //listaArticoliMappati=SAPDataMappingHelper.MappaArticoliMaterialiCloudFake(articoloPacchettoCloud, idArticoliPacchetto, idArticoliExtraServizio, idArticoliSconto, isDiscount);
            listaArticoliMappati =SAPDataMappingHelper.MappaArticoliMaterialiCloud(articoloPacchettoCloud, idArticoliPacchetto, idArticoliExtraServizio,idArticoliSconto,isDiscount);
           // non ho trovato gli articoli
           if (listaArticoliMappati.Count <= 0)
            {
                listaArticoliNonMappati.AddRange(listaArticoli);

                // errore su mapping 
                string errorMsg = string.Format("{0}: {1}", MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_MAPPING_MATERIAL_DOES_NOT_EXIST.Message, String.Join(",", listaArticoliNonMappati.Select(x => String.Format("({0}-{1})", x.strIdArticolo, x.articleName)).ToList()));
                resultStep = setResult(fakeData, true, false, azioneFallita, 0, errorMsg);
           }
            else
            {
                resultStep.Success= true;
            }
          
            return resultStep;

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
        private ReadModel.CommercialContractSAPPreparaExportResponse ProcessData(List<CommContractsSAPExportContractsData> dataToProcess, int? maxDataToProcess, CommercialContractSAPPreparaExportRequest paramData, List<CommContractsSAPContractsCloudComputingData> commContractsCloud)
        {
            int limitDatToCheck = maxDataToProcess.GetValueOrDefault(0) <= 0 ? dataToProcess.Count : (maxDataToProcess.Value > dataToProcess.Count ? dataToProcess.Count : maxDataToProcess.Value);
            CommercialContractSAPPreparaExportResponse_DataProcessed dataProcessingResult = new CommercialContractSAPPreparaExportResponse_DataProcessed();
            ReadModel.CommercialContractSAPPreparaExportResponse opResult = new ReadModel.CommercialContractSAPPreparaExportResponse();
            opResult.ContractProcessed = new List<CommercialContractSAPPreparaExportResponse_DataProcessed>();
            bool isInitializationOk = false;
            foreach (ReadModel.CommContractsSAPExportContractsData data in dataToProcess)
            {
                dataProcessingResult = initOperationResult(data,true);
                ReadModel.CommContractsSAPExportContractsData dataInProcess = data;
                try
                {
                    ReadModel.CommercialContractSAPPreparaExport_DataProcessed result = new ReadModel.CommercialContractSAPPreparaExport_DataProcessed();
                    result = inizializzaEsportazione(ref dataInProcess);
                    dataProcessingResult = setOperationResult(dataInProcess, result);
                    isInitializationOk = dataProcessingResult.Success;
                    if (result.Success)
                    {
                        /* inserire la validazione dei dati */
                        /* se valido procedo e blocco la preparazione */
                        /* se non valido non inserisco la preparazione ma l'errore */
                        result = validaDatiContratto(ref dataInProcess,commContractsCloud);
                    }
                    dataProcessingResult = setOperationResult(dataInProcess, result);
                }
                catch (Exception ex)
                {
                    dataProcessingResult.Success = false;
                    dataProcessingResult.Error = ex.ToString();
                }
                opResult.ContractProcessed.Add(dataProcessingResult);
                AddOperationResult(dataProcessingResult, isInitializationOk, false, false);
            }

            return opResult;
        }

        private CommercialContractSAPPreparaExport_DataProcessed validaDatiContratto(ref CommContractsSAPExportContractsData data, List<CommContractsSAPContractsCloudComputingData> commContractsCloud)
        {
            var resultStep = initResult(data, true);
            var validator = new CommercialContractSAPPreparaExportValidator(UserContext);
            List<CommercialContractSAPValidationResult> validationResult = new List<CommercialContractSAPValidationResult>();
            string errorMsg = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_CONTRACT_NOT_READY_FOR_EXPORT.Message;
            string additionalMsg1 = string.Empty;
            string additionalMsg2 = string.Empty;
            string contractCode = data.CodiceContratto;
            string login = string.Empty;
            int? idCloudComputing = data.IDCloudComputing;
            int IDContratto = data.IDContratto;
            try
            {
                /* inserire la validazione dei dati */
                /* se valido procedo e blocco la preparazione */
                /* se non valido non inserisco la preparazione ma l'errore */
                // inserire l'opzione per i dati non bloccanti 
                validationResult = validator.ValidateExportCloud(Parameter, data, commContractsCloud);

                if (validationResult.Count > 0)
                {
                    //Errore validazione
                    /* il codice contratto porebbe non esistere usare la login*/

                    var cloudContractList = commContractsCloud.Where(contr => contr.IDCloudComputing == idCloudComputing).ToList();
                    if (cloudContractList.Count > 0)
                     login =cloudContractList.FirstOrDefault().Login;
                    

                    additionalMsg1 = String.Format("{0} - Codice {1} - Login {2} - IDCloud: {3}", errorMsg, contractCode, login, idCloudComputing.Value.ToString());
                    additionalMsg2 =JsonSerializer.ObjectToString(validationResult);
                    resultStep = setResult(data, true, false, azioneFallita, 0, (additionalMsg1+ additionalMsg1));
                    aggiornaDettagli(data, true, azioneFallita, (additionalMsg1 + additionalMsg2));
                    
                }
                else
                {
                    resultStep.Success = true;
                }

            }
            catch (Exception ex)
            {
                resultStep = setResult(data, true, false, azioneFallita, ex.HResult, CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_CONTRACT_NOT_READY_FOR_EXPORT, ex).Message);

                aggiornaDettagli(data, true, azioneFallita, ex.Message);
            }
            return resultStep;
        }

        private CommercialContractSAPPreparaExport_DataProcessed inizializzaEsportazione(ref CommContractsSAPExportContractsData data)
        {

            var resultStep = initResult(data,true);
            string parametriRisposta = string.Empty;
            int idExport = 0;
            try
            {
                /* inserire la validazione dei dati */
                /* se valido procedo e blocco la preparazione */
                /* se non valido non inserisco la preparazione ma l'errore */

                // Richiamo l'insert per la fase successiva
                idExport = modelInterface.InsertOrUpdateCommContractsSAPExportContracts(data.IDContratto, data.IDVersione,data.IDCloudComputing,Parameter.IsCloudServices, false, true, azioneAperta.IDStatoRichiesta, null);
                    if (idExport > 0)
                    {
                        resultStep.Success = true;
                        resultStep.IDExport = idExport;
                    }
                    else
                    {
                        //Errore inizializzazione 
                        resultStep = setResult(data, true, false, azioneFallita, 0, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTINITIALIZED.Message);
                        aggiornaDettagli(data,true, azioneFallita, MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_OPERATION_NOTINITIALIZED.Message);
                    }
               
            }
            catch (Exception ex)
            {
                resultStep = setResult(data,true, false, azioneFallita, ex.HResult, CC.ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_ELABORARICHIESTE_OPERATION_NOTINITIALIZED, ex).Message);

                aggiornaDettagli(data,true, azioneFallita, ex.Message);
            }

            return resultStep;
        }
        private List<ReadModel.CommercialContractAttachmentInfo> getContractAttachments(int contractID)
        {
            List<ReadModel.CommercialContractAttachmentInfo> contractAttachments = new List<ReadModel.CommercialContractAttachmentInfo>();
            try
            {
                contractAttachments = readModelInterface.GetCommercialContractAttachments(contractID);
                return contractAttachments;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_CONTRACT_ATTACHMENT_DATANOTFOUND, ex))
                {
                    SystemException = ex
                };
            }
           
        }
        private List<ReadModel.CommercialContractNoteInfo> getContractNotes(int contractID, CommContractsSAPContractsCloudComputingData contract)
        {
            List<ReadModel.CommercialContractNoteInfo> allNotes = new List<ReadModel.CommercialContractNoteInfo>();
            List<ReadModel.CommercialContractNoteInfo> contractNotes = new List<ReadModel.CommercialContractNoteInfo>();
            try
            {
                if (!String.IsNullOrWhiteSpace(contract.Cloud_Note_NotaInterna))
                {
                    allNotes.Add( new CommercialContractNoteInfo
                    {
                        Content = contract.Cloud_Note_NotaInterna,
                        LastChangeAuthor = contract.Cloud_Note_Utente,
                        LastChangeDate = contract.Cloud_Note_Timestamp,
                        NoteId = -1
                    });
                }

                contractNotes = readModelInterface.GetCommercialContractNotes(contractID);

                if (contractNotes != null && contractNotes.Count > 0)
                    allNotes.AddRange(contractNotes);


               return allNotes;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_CONTRACT_NOTES_DATANOTFOUND, ex))
                {
                    SystemException = ex
                };
            }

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
                IsInitialized = isInitPhase ? false : true,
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
                IsToPrepare = true,
                IsToExport = false,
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
                modelInterface.InsertOrUpdateCommContractsSAPExportContracts(data.IDContratto, data.IDVersione, data.IDCloudComputing, Parameter.IsCloudServices, false, true, statoAzione.IDStatoRichiesta, messaggioElaborazione);
                resultStep.Success = true;
            }
            catch (Exception ex)
            {
                resultStep = setResult(data, isPhaseInit, false, azioneFallita, ex.HResult, ex.Message);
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
       
        private class ArticoliMappatiCloud
        {
            public string strIdArticolo { get; set; }
            public int idArticolo { get; set; }
            public string articleName { get; set; }
        }
        public override void Reverse()
        {

        }
    }
}

