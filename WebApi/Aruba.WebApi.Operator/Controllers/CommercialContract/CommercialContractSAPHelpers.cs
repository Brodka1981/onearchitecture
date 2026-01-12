using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using ReadModel=Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using Enums = Aruba.Business.ReadModel.Enums;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract
{
    public class SAPHelpers :Interfaces.Helpers.CCSAPHelpers
    {
        public string[] _tipiAttivitaUpdate = new string[] { "C", "M", "D" };
        public string[] _tipiAttivitaEvasion = new string[] { "C", "M", "D", "A" };
        public string[] _tipoAttivitaInsert = new string[] { "C" };
        public string[] _tipoAttivitaUpdate = new string[] { "M" };
        public string[] _tipoAttivitaDowngrade = new string[] { "D" };
        public string[] _tipoAttivitaEvasion = new string[] { "A" };
        public Enums.CommercialContractFromSAPModalita GetModalitaSAP(int modalita)
        {
            Enums.CommercialContractFromSAPModalita result = Enums.CommercialContractFromSAPModalita.NonDefinita;

            switch ((Enums.CommercialContractFromSAPModalita)modalita)
            {
                case Enums.CommercialContractFromSAPModalita.Inserimento:
                    result = Enums.CommercialContractFromSAPModalita.Inserimento;
                    break;
                case Enums.CommercialContractFromSAPModalita.Modifica:
                    //result = idContratto.GetValueOrDefault(0) > 0 ? Enums.CommercialContractFromSAPModalita.Modifica : Enums.CommercialContractFromSAPModalita.Inserimento;
                    result = Enums.CommercialContractFromSAPModalita.Modifica;
                    break;
                case Enums.CommercialContractFromSAPModalita.Disdetta:
                    result = Enums.CommercialContractFromSAPModalita.Disdetta;
                    break;
                case Enums.CommercialContractFromSAPModalita.Estensione:
                    result = Enums.CommercialContractFromSAPModalita.Estensione;
                    break;
                case Enums.CommercialContractFromSAPModalita.Subentro:
                    result = Enums.CommercialContractFromSAPModalita.Subentro;
                    break;
                case Enums.CommercialContractFromSAPModalita.Evasione:
                    //da gestire con modifica
                    result = Enums.CommercialContractFromSAPModalita.Evasione;
                    break;
                default:
                    break;
            }

            return result;
        }
        public Enums.CommercialContractFromSAPModalita GetModalitaSAP(int modalita, string parametriRichiesta)
        {
            Enums.CommercialContractFromSAPModalita result = Enums.CommercialContractFromSAPModalita.NonDefinita;
            result = GetModalitaSAP(modalita);
            if(result.Equals(Enums.CommercialContractFromSAPModalita.Modifica) && !string.IsNullOrWhiteSpace(parametriRichiesta))
            { /* devo controllare che non sia solo evasione */
                DTO.ServicesActivity servicesActivity = SetServicesActivity(parametriRichiesta);
                if(servicesActivity.isToEvade && !servicesActivity.isToUpdate)
                {
                    result = Enums.CommercialContractFromSAPModalita.Evasione;
                }
            }
            return result;
        }
        public Enums.CommercialContractFromSAPTipoMateriale GetTipoArticolo(string tipoMateriale)
        {
            Enums.CommercialContractFromSAPTipoMateriale result = Enums.CommercialContractFromSAPTipoMateriale.undefined;

            if (!String.IsNullOrWhiteSpace(tipoMateriale))
            {
                string strTipo = tipoMateriale.ToLower();
                Enums.CommercialContractFromSAPTipoMateriale enumTipo;
                if (Enum.TryParse(strTipo, out enumTipo))
                {
                    switch (enumTipo)
                    {
                        case Enums.CommercialContractFromSAPTipoMateriale.package:
                            result = Enums.CommercialContractFromSAPTipoMateriale.package;
                            break;
                        case Enums.CommercialContractFromSAPTipoMateriale.master:
                            result = Enums.CommercialContractFromSAPTipoMateriale.master;
                            break;
                        case Enums.CommercialContractFromSAPTipoMateriale.item:
                            result = Enums.CommercialContractFromSAPTipoMateriale.item;
                            break;
                        default:
                            break;
                    }
                }
            }
            return result;
        }
        public DTO.ServicesActivity SetServicesActivity(string parametriRichiesta)
        {
            DTO.ServicesActivity result = new DTO.ServicesActivity();
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            SAPDataMappingHelper SAPDataMappingHelper = new SAPDataMappingHelper(readModelInterface);
            DTO.CommercialContractFromSAP_Request contract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractFromSAP_Request, DTO.CommercialContractFromSAP_Request>(parametriRichiesta);
            result = SetServicesActivity(contract.modalita, contract.serviziContratto);
            return result;
        }

        public DTO.ServicesActivity SetServicesActivity(int modalita,List<ServizioContrattoDettaglio> serviziContratto)
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            SAPDataMappingHelper SAPDataMappingHelper = new SAPDataMappingHelper(readModelInterface);
            Enums.CommercialContractFromSAPModalita metodoSAP = GetModalitaSAP(modalita);
            DTO.ServicesActivity result = new DTO.ServicesActivity
            {
                serviceToInsert = SAPDataMappingHelper.separaServiziPerTipoAttivita(serviziContratto, _tipiAttivitaUpdate, _tipoAttivitaInsert),
                serviceToUpdate = SAPDataMappingHelper.separaServiziPerTipoAttivita(serviziContratto, _tipiAttivitaUpdate, _tipoAttivitaUpdate),
                serviceToDowngrade = SAPDataMappingHelper.separaServiziPerTipoAttivita(serviziContratto, _tipiAttivitaUpdate, _tipoAttivitaDowngrade),
                serviceToDowngradePerService = SAPDataMappingHelper.separaServiziPerTipoAttivitaPerService(serviziContratto, _tipoAttivitaDowngrade),

                serviceToEvade = SAPDataMappingHelper.separaServiziPerTipoAttivita(serviziContratto, _tipiAttivitaEvasion, _tipoAttivitaEvasion),
                isToUpdate = false,
                isToEvade = false
            };
            if (metodoSAP == Enums.CommercialContractFromSAPModalita.Modifica)
            {
                
                if ((result.serviceToInsert != null && result.serviceToInsert.Count>0) || 
                    (result.serviceToUpdate != null && result.serviceToUpdate.Count>0) || 
                    (result.serviceToDowngrade != null && result.serviceToDowngrade.Count>0))
                    result.isToUpdate = true;
                if ((result.serviceToDowngrade != null && result.serviceToDowngrade.Count > 0) || (result.serviceToEvade != null && result.serviceToEvade.Count>0))
                    result.isToEvade = true;
            }
            if (metodoSAP == Enums.CommercialContractFromSAPModalita.Inserimento)
                result.isToUpdate = true;
            return result;
        }
        public ReadModel.CommercialContractSAPValidationResult SetValidationResult(MessageCode validationMessage, bool? hasPar = false, object[] optionalPar = null)
        {
            ReadModel.CommercialContractSAPValidationResult validationResult = new ReadModel.CommercialContractSAPValidationResult();

            validationResult.errorCode = validationMessage.Code;

            if (hasPar.GetValueOrDefault(false))
            {
                validationResult.errorMessage = validationMessage.AddPar(optionalPar).Message;                                   
            }
            else {
                validationResult.errorMessage = validationMessage.Message;
            }          

            return validationResult;
        }

        public DateTime GetContractExpirationDateForSAP(DateTime contractEffectiveDate, int contractDuration)
        {
            DateTime expirationDate;

            expirationDate = contractEffectiveDate.Date.AddMonths(contractDuration);
           
            return expirationDate;
        }
        public ReadModel.CommercialContractsSAPOrigin GetCommercialContractsSAPOrigin(int contractId, int? versionId = null)
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            SAPDataMappingHelper SAPDataMappingHelper = new SAPDataMappingHelper(readModelInterface);
            ReadModel.CommercialContractsSAPOrigin contractSAP = SAPDataMappingHelper.GetParsedData<ReadModel.CommercialContract, ReadModel.CommercialContractsSAPOrigin>(JsonSerializer.ObjectToString<ReadModel.CommercialContract>(new ReadModel.CommercialContract { ContractId = contractId, ContractVersionId = versionId }));
            return contractSAP;
        }

        public ReadModel.CommContractSAPSequenzaOperazioni GetSequenzaOperazioni(Enums.CommercialContractFromSAPModalita metodoSAP)
        {
            ReadModel.CommContractSAPSequenzaOperazioni result = new ReadModel.CommContractSAPSequenzaOperazioni();
            List<ReadModel.CommContractSAPOperazione> operazioni = new List<ReadModel.CommContractSAPOperazione>();
            switch (metodoSAP)
            {
                case Enums.CommercialContractFromSAPModalita.Inserimento:
                    operazioni = ((Enums.CommercialContractFromSAPSequenzaOperazioni.SequenzaInserimento[])Enum.GetValues(typeof(Enums.CommercialContractFromSAPSequenzaOperazioni.SequenzaInserimento))).Select(c => new ReadModel.CommContractSAPOperazione() { IDSequenza = (int)c, NomeSequenza = c.ToString() }).ToList();
                    break;
                case Enums.CommercialContractFromSAPModalita.Modifica:
                    operazioni = ((Enums.CommercialContractFromSAPSequenzaOperazioni.SequenzaModifica[])Enum.GetValues(typeof(Enums.CommercialContractFromSAPSequenzaOperazioni.SequenzaModifica))).Select(c => new ReadModel.CommContractSAPOperazione() { IDSequenza = (int)c, NomeSequenza = c.ToString() }).ToList();
                    break;
                case Enums.CommercialContractFromSAPModalita.Disdetta:
                    operazioni = ((Enums.CommercialContractFromSAPSequenzaOperazioni.SequenzaDisdetta[])Enum.GetValues(typeof(Enums.CommercialContractFromSAPSequenzaOperazioni.SequenzaDisdetta))).Select(c => new ReadModel.CommContractSAPOperazione() { IDSequenza = (int)c, NomeSequenza = c.ToString() }).ToList();
                    break;
                case Enums.CommercialContractFromSAPModalita.Estensione:
                    operazioni = ((Enums.CommercialContractFromSAPSequenzaOperazioni.SequenzaEstensione[])Enum.GetValues(typeof(Enums.CommercialContractFromSAPSequenzaOperazioni.SequenzaEstensione))).Select(c => new ReadModel.CommContractSAPOperazione() { IDSequenza = (int)c, NomeSequenza = c.ToString() }).ToList();
                    break;
                case Enums.CommercialContractFromSAPModalita.Subentro:
                    operazioni = ((Enums.CommercialContractFromSAPSequenzaOperazioni.SequenzaSubentro[])Enum.GetValues(typeof(Enums.CommercialContractFromSAPSequenzaOperazioni.SequenzaSubentro))).Select(c => new ReadModel.CommContractSAPOperazione() { IDSequenza = (int)c, NomeSequenza = c.ToString() }).ToList();
                    break;
                case Enums.CommercialContractFromSAPModalita.Evasione:
                    operazioni = ((Enums.CommercialContractFromSAPSequenzaOperazioni.SequenzaEvasione[])Enum.GetValues(typeof(Enums.CommercialContractFromSAPSequenzaOperazioni.SequenzaEvasione))).Select(c => new ReadModel.CommContractSAPOperazione() { IDSequenza = (int)c, NomeSequenza = c.ToString() }).ToList();
                    break;
                default:
                    break;
            }
            result.Operazioni = operazioni;
            result.TotaleOperazioni = result.Operazioni.Count;
            return result;
        }
        public ReadModel.CommContractSAPSequenzaOperazioni GetSequenzaOperazioniPreparazione(Enums.CommercialContractSAPPreparaExportAzioni azione)
        {
            ReadModel.CommContractSAPSequenzaOperazioni result = new ReadModel.CommContractSAPSequenzaOperazioni();
            List<ReadModel.CommContractSAPOperazione> operazioni = new List<ReadModel.CommContractSAPOperazione>();
            switch (azione)
            {
                case Enums.CommercialContractSAPPreparaExportAzioni.Prepara:
                    operazioni = ((Enums.CommercialContractSAPOperazioniPreparazione.SequenzaPreparazione[])Enum.GetValues(typeof(Enums.CommercialContractSAPOperazioniPreparazione.SequenzaPreparazione))).Select(c => new ReadModel.CommContractSAPOperazione() { IDSequenza = (int)c, NomeSequenza = c.ToString() }).ToList();
                    break;
                case Enums.CommercialContractSAPPreparaExportAzioni.Normalizza:
                    operazioni = ((Enums.CommercialContractSAPOperazioniPreparazione.SequenzaNormalizzazione[])Enum.GetValues(typeof(Enums.CommercialContractSAPOperazioniPreparazione.SequenzaNormalizzazione))).Select(c => new ReadModel.CommContractSAPOperazione() { IDSequenza = (int)c, NomeSequenza = c.ToString() }).ToList();
                    break;
                default:
                    break;
            }
            result.Operazioni = operazioni;
            result.TotaleOperazioni = result.Operazioni.Count;
            return result;
        }
        public ReadModel.CommercialContractSAPStatiRichieste GetStatoRichiesta(int idStatoRichiesta)
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            var stati = readModelInterface.GetCommercialContractSAPStatiRichieste(idStatoRichiesta: idStatoRichiesta);
            if (stati.Count > 0)
            {
                return stati.FirstOrDefault();
            }
            else
            {
                switch (idStatoRichiesta)
                {
                    case -1:
                        return GetStatoRichiestaFallita();
                    case 0:
                        return GetStatoRichiestaAperta();
                    case 1:
                        return GetStatoRichiestaChiusa();
                    default:
                        return new ReadModel.CommercialContractSAPStatiRichieste();
                }
            }
        }
        public ReadModel.CommercialContractSAPStatiRichieste GetStatoRichiestaAperta()
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            var stati = readModelInterface.GetCommercialContractSAPStatiRichieste(isOpen: true);
            if (stati.Count > 0)
            {
                return stati.FirstOrDefault();
            }
            else
            {
                return new ReadModel.CommercialContractSAPStatiRichieste()
                {
                    IDStatoRichiesta = 0,
                    StatoRichiesta = "Aperta",
                    IsOpen = true
                };
            }
        }
        public ReadModel.CommercialContractSAPStatiRichieste GetStatoRichiestaChiusa()
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            var stati = readModelInterface.GetCommercialContractSAPStatiRichieste(isClosed: true, isFailed: false);
            if (stati.Count > 0)
            {
                return stati.FirstOrDefault();
            }
            else
            {
                return new ReadModel.CommercialContractSAPStatiRichieste()
                {
                    IDStatoRichiesta = 1,
                    StatoRichiesta = "Eseguita",
                    IsClosed = true,
                    IsFailed = false
                };
            }
        }
        public ReadModel.CommercialContractSAPStatiRichieste GetStatoRichiestaFallita()
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            var stati = readModelInterface.GetCommercialContractSAPStatiRichieste(isFailed: true);
            if (stati.Count > 0)
            {
                return stati.FirstOrDefault();
            }
            else
            {
                return new ReadModel.CommercialContractSAPStatiRichieste()
                {
                    IDStatoRichiesta = -1,
                    StatoRichiesta = "Errore",
                    IsClosed = true,
                    IsFailed = true
                };
            }
        }
        public Dictionary<int, string> SplitStringToLengthOrWhiteSpace(string originalText, int maxLength)
        {
            Dictionary<int, string> result = new Dictionary<int, string>();

            string textToSplit = originalText.Trim();

            int splitLen = textToSplit.Length > maxLength ? maxLength : textToSplit.Length;
            while (splitLen > 0)
            {
                int splitEnd = splitLen;
                splitEnd = (textToSplit.Substring(0, splitLen).LastIndexOf(" "));

                if (splitEnd <= 0 || splitLen<=maxLength)
                    splitEnd = splitLen;

                result.Add(result.Count + 1, textToSplit.Substring(0, splitEnd));
                textToSplit = textToSplit.Length > splitEnd ? textToSplit.Substring(splitEnd + 1) : string.Empty;

                splitLen = textToSplit.Length > maxLength ? maxLength : textToSplit.Length;
            }
            return result;
        }
        public DTO.CommercialContractSAPServiceItem CopyItemForSplit(ReadModel.CommercialContractServiceItem serviceItem)
        {
            DTO.CommercialContractSAPServiceItem copiedItem = new DTO.CommercialContractSAPServiceItem
            {
                OriginalServiceItemID=serviceItem.ServiceItemId,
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
            };

            return copiedItem;
        }

        public DTO.CommercialContractSAPService CopyServiceForSplit(ReadModel.CommercialContractService service)
        {
            DTO.CommercialContractSAPService copiedService = new DTO.CommercialContractSAPService
            {
                ServiceId = service.ServiceId,
                ServiceArticleId = service.ServiceArticleId,
                Description = service.Description,
                PriceOneTime = service.PriceOneTime,
                PriceMonthly = service.PriceMonthly,
                Note = service.Note,
                Quantity = service.Quantity,
                HasPricesInItemsDetail = service.HasPricesInItemsDetail,
                IsMetadataReady = service.IsMetadataReady,
                ServiceType = (DTO.CommercialContractServiceType)service.ServiceType,
                IdPosizioneSAP = service.IdPosizioneSAP,
                Items = new List<DTO.CommercialContractSAPServiceItem>()
            };

            copiedService.ServiceMetadataCollection = new List<DTO.CommercialContractServiceMetadataItem>();
            if (service.ServiceMetadataCollection != null)
            {
                List<DTO.CommercialContractServiceMetadataItem> metadataCollection = new List<DTO.CommercialContractServiceMetadataItem>();
                metadataCollection = service.ServiceMetadataCollection.Select(meta => new DTO.CommercialContractServiceMetadataItem
                {
                    ContractServicesMetadataDefinitionId = meta.ContractServicesMetadataDefinitionId,
                    Key = meta.Key,
                    Value = meta.Value
                }).ToList();

                copiedService.ServiceMetadataCollection.AddRange(metadataCollection);
            }


            return copiedService;
        }

        public bool GetCommContractSAPServiceItemsDowngradeToEvade(int idContratto, bool getCloudServiceItem)
        {
            bool result =  false;

            var readModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            List<ReadModel.CommContractSAPServiceItemDowngradeToEvade> itemsDowngradeToEvade = readModelInterface.GetCommContractsSAPServiceItemDowngradeToEvade(idContratto, null, null, getCloudServiceItem);
            if (itemsDowngradeToEvade != null) {
                if (itemsDowngradeToEvade.Count > 0 && itemsDowngradeToEvade.Any(x => x.IsFullyEvaded == false && ((x.IsDowngraded == true && x.CommContractsServicesItemsID.HasValue) || ((x.IsDowngraded ==true || x.IsUpgraded==true) && x.ContractExpirationDate.HasValue && x.ContractExpirationDate < DateTime.Now))))
                {
                    result = true;
                }
            }

            return result;
        }

        public List<ReadModel.CommContractSAPServiceItemDowngradeToEvade> GetCommContractSAPServiceItemsDowngradeToEvade(int? idContratto = null, int? commContractsServiceItem = null, DateTime? dataRiferimento = null, bool getCloudServiceItem = false)
        {
            List<ReadModel.CommContractSAPServiceItemDowngradeToEvade> result = new List<ReadModel.CommContractSAPServiceItemDowngradeToEvade>();

            var readModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            List<ReadModel.CommContractSAPServiceItemDowngradeToEvade> itemsDowngradeToEvade = readModelInterface.GetCommContractsSAPServiceItemDowngradeToEvade(idContratto, commContractsServiceItem, dataRiferimento, getCloudServiceItem);
            if (itemsDowngradeToEvade != null && itemsDowngradeToEvade.Count > 0)
            {
                result = itemsDowngradeToEvade.Where(x => x.IsFullyEvaded == false && ((x.IsDowngraded == true && x.CommContractsServicesItemsID.HasValue) || ((x.IsDowngraded == true || x.IsUpgraded == true) && x.ContractExpirationDate.HasValue && x.ContractExpirationDate < DateTime.Now))).ToList();
            }

            return result;
        }

        public bool hasCommContractSAPDowngradeToEvade(List<ReadModel.CommContractSAPServiceItemDowngradeToEvade> contractList, int idContratto) {

            return contractList.Any(x => x.CommContractsID == idContratto);            
        
        }
        public List<ReadModel.CommercialContractServiceEvasionDataDetail> GetCommercialContractServiceItemPreviousEvasionDetail(string contractCode, int versionId)
        {
            var readModelInterface = new TECHNO_COMM_ReadModelInterface(null);
            SAPDataMappingHelper SAPDataMappingHelper = new SAPDataMappingHelper(readModelInterface);

            List<ReadModel.CommercialContractServiceEvasionData> currentContractServices = readModelInterface.GetCommercialContractSAPEvasionDataMapped(contractCode, versionId);

            List<ReadModel.CommercialContractServiceEvasionDataDetail> currentContractServicesDetail = new List<ReadModel.CommercialContractServiceEvasionDataDetail>();

            currentContractServicesDetail =SAPDataMappingHelper.GetParsedDataEvasionDetail(currentContractServices);

            
            var previousContractServices = new List<ReadModel.CommercialContractServiceEvasionData>();
            for (int previousVersionId = versionId - 1; previousVersionId > 0; --previousVersionId)
            {
                previousContractServices.AddRange(readModelInterface.GetCommercialContractSAPEvasionDataMapped(contractCode, previousVersionId));
            }

            int s = -1;

            foreach (ReadModel.CommercialContractServiceEvasionData contractService in currentContractServices)
            {
                int i = -1;
                s++;

                foreach (ReadModel.CommercialContractServiceItemEvasionData serviceItem in contractService.Items)
                {
                    //TODO: da verificare
                    ReadModel.CommercialContractServiceItemEvasionData previousItemEvaded = new ReadModel.CommercialContractServiceItemEvasionData();

                    i++;

                    IEnumerable<ReadModel.CommercialContractServiceItemEvasionData> contractItems = previousContractServices.SelectMany(service => service.Items);

                    int? previousItemId = serviceItem.PreviousServiceItemId;

                    while (previousItemId.HasValue)
                    {
                        ReadModel.CommercialContractServiceItemEvasionData previousItem = contractItems.SingleOrDefault(item => item.CurrentServiceItemId.HasValue && item.CurrentServiceItemId.Value == previousItemId);
                        previousItemId = null;

                        if (previousItem != null)
                        {

                            //tolto EvasionDate e aggiunto IsEvaded perchè i downgrade evasi non hanno data di evasione
                            if (previousItem.IsEvaded)
                            {

                                previousItemEvaded = previousItem;

                            }
                            else
                            {
                                previousItemId = previousItem.PreviousServiceItemId;
                            }
                        }
                    }

                    if (!serviceItem.IsEvaded && !serviceItem.IsChanged)
                    {
                        serviceItem.IsEvaded = readModelInterface.IsCommercialContractSAPServiceItemStrictEvadible(serviceItem, previousContractServices);
                    }

                    if (serviceItem.IsEvaded)
                    {
                        serviceItem.CanEvadeItem = false;
                    }
                    else if (serviceItem.IsAdded)
                    {
                        serviceItem.CanEvadeItem = contractService.IsAdded || contractService.EvadedQuantity > 0
                            && (serviceItem.IsDiscountArticle || contractService.ServiceType != ReadModel.CommercialContractServiceType.Cloud || contractService.ServiceType != ReadModel.CommercialContractServiceType.ManagedServices || readModelInterface.IsCommercialContractSAPServiceItemEvadible(serviceItem, contractService, previousContractServices));
                    }
                    else
                    {
                        serviceItem.CanEvadeItem = readModelInterface.IsCommercialContractSAPServiceItemEvadible(serviceItem, contractService, previousContractServices);
                    }

                    currentContractServicesDetail[s].Items[i].LastItemEvaded = previousItemEvaded;
                }

                if (contractService.IsDeleted && contractService.Items.Any(item => !item.CanEvadeItem))
                {
                    foreach (ReadModel.CommercialContractServiceItemEvasionData serviceItem in contractService.Items)
                    {
                        serviceItem.CanEvadeItem = false;
                    }
                }
            }

            return currentContractServicesDetail;
        }
        public ReadModel.CommercialContractCalendarSpan DifferenceInMonthsAndDays(DateTime startDate, DateTime endDate)
        {
            //Ensuring that the larger of two dates is the latter argument 
            if (startDate > endDate)
                return DifferenceInMonthsAndDays(endDate, startDate);

            //Start with getting the difference in months
            var months = 12 * (endDate.Year - startDate.Year) + endDate.Month - startDate.Month;

            int days;
            //Add the difference in months to the smaller of the two dates
            var addedMonths = startDate.AddMonths(months);
            if (addedMonths <= endDate)
                //So long as we can avoid negative numbers, just do the simple math
                days = endDate.Day - addedMonths.Day;
            else
            {
                //Otherwise, backoff by 1 months, and use the built in Subtract logic to get the number of days between the two dates
                months--;
                addedMonths = startDate.AddMonths(months);
                days = endDate.Subtract(addedMonths).Days;
            }

            ReadModel.CommercialContractCalendarSpan result = new ReadModel.CommercialContractCalendarSpan();
            result.Months = months;
            result.Days = days;

            return result;
        }

    }
}