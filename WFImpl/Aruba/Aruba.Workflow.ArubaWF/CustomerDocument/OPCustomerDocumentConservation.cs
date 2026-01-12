using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    public class OPCustomerDocumentConservation : OperationBase<DTO.ProcessDocumentConservationRequest, ReadModel.ProcessDocumentConservationResult, NullWorkflowOperationValidator<DTO.ProcessDocumentConservationRequest>>
    {
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_CUST_ReadModelInterface technoReadModelInterface;
        private string logUserName = "system";
        List<ReadModel.CustomerDocumentForConservationContainer> conservationContainers;

        public OPCustomerDocumentConservation(DTO.ProcessDocumentConservationRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
        }

        public override bool CanRetry
        {
            get
            {
                return true;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return true;
            }
        }

        public override void Run()
        {
            Result = new ReadModel.ProcessDocumentConservationResult();

            PrepareDocumentsForConservation();
            
            foreach (var conservationContainer in conservationContainers)
            {
                Result.Picked++;                
                ProcessDocument(conservationContainer);
            }

            if (Result.Details.Any(result => result.ProcessingError != null))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_CONSERVATION_PROCESSEDWITHERRORS);
            }
        }



        private void ProcessDocument(ReadModel.CustomerDocumentForConservationContainer customerDocumentContainer)
        {
            DocFlyDocument docFlyDocument = new DocFlyDocument();
            ReadModel.DocumentConservationResultDetail documentConservationResultDetail = new ReadModel.DocumentConservationResultDetail
            {
                CustomerDocumentId = customerDocumentContainer.CustomerDocument.CustomerDocumentId
            };
            try
            {                
                docFlyDocument.Create(customerDocumentContainer);
                DocFlyResult docFlyResult = UploadFiles(docFlyDocument, customerDocumentContainer.Files);

                if (docFlyResult.ResponseStatus == DocFlyResponseStatus.Success)
                {
                    UpdateStatus(customerDocumentContainer.CustomerDocument.CustomerDocumentId, docFlyDocument, docFlyResult, DTO.Enums.CustomerDocumentConservationStatus.InProgress);                    
                    Result.Processed++;
                }
                else
                {
                    UpdateStatus(customerDocumentContainer.CustomerDocument.CustomerDocumentId, docFlyDocument, docFlyResult, DTO.Enums.CustomerDocumentConservationStatus.PreserveFailed);                    
                    documentConservationResultDetail.ProcessingError = ProcessingErrorUtility.GetDescription(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_CONSERVATION_INITPROCESS_FAILED, docFlyResult);
                    Result.ProcessedWithError++;
                }
                documentConservationResultDetail.IsProcessed = true;
            }
            catch (Exception ex)
            {
                documentConservationResultDetail.IsProcessed = false;
                documentConservationResultDetail.ProcessingError = ProcessingErrorUtility.GetDescription(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_UPDATE_STATUS_FAILED, ex);
                Result.Failed++;
            }
            Result.Details.Add(documentConservationResultDetail);
        }

        private void PrepareDocumentsForConservation()
        {
            conservationContainers = new List<ReadModel.CustomerDocumentForConservationContainer>();
            var customerDocuments = deliveryReadModelInterface.GetCustomerDocumentsForConservation();
            foreach (var customerDocument in customerDocuments)
            {
                Result.Picked++;
                try
                {
                    var conservationContainer = new ReadModel.CustomerDocumentForConservationContainer()
                    { 
                        CustomerDocument = customerDocument
                    }; 

                    var login = technoReadModelInterface.GetLoginByLoginId(customerDocument.LoginId);
                    if (login != null && login.IDAnagrafica.HasValue)
                    {
                        conservationContainer.CustomerInfo = technoReadModelInterface.GetAnagraficaDetails(login.IDAnagrafica.Value);
                    }

                    conservationContainer.Files = deliveryReadModelInterface.GetCustomerDocumentInternalFiles(customerDocument.CustomerDocumentId, 
                                                                        ConfigurationManager.AppSettings["CustomerDocumentPath"], ReadModel.Enums.CustomerDocumentFileStatus.Valid);

                    conservationContainers.Add(conservationContainer);                    
                }
                catch (Exception ex)
                {
                    ReadModel.DocumentConservationResultDetail documentConservationResultDetail = new ReadModel.DocumentConservationResultDetail
                    {
                        CustomerDocumentId = customerDocument.CustomerDocumentId,
                        IsProcessed = false,
                        ProcessingError = ProcessingErrorUtility.GetDescription(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_CONSERVATION_INITPROCESS_FAILED, ex)
                    };
                    Result.Failed++;
                    Result.Details.Add(documentConservationResultDetail);
                }                
            }
        }

        private DocFlyResult UploadFiles(DocFlyDocument docFlyDocument, List<ReadModel.CustomerDocumentFileInternal> files)
        {
            DocFlyProcessingHelper docFlyHelper = new DocFlyProcessingHelper();
            DocFlyResult docFlyResult = new DocFlyResult
            {
                ResponseStatus = DocFlyResponseStatus.Unknown
            };

            docFlyResult = docFlyHelper.UploadDocument(docFlyDocument.PdaId, "IPDV-generated.xml", docFlyDocument.Serialize());
            if (docFlyResult.ResponseStatus != DocFlyResponseStatus.Success)
                return docFlyResult;

            foreach (var file in files)
            {
                docFlyResult = docFlyHelper.UploadDocument(docFlyDocument.PdaId, file.RepositoryFileName, file.Content.GetClearValue());
                if (docFlyResult.ResponseStatus != DocFlyResponseStatus.Success)
                    return docFlyResult;
            }

            return docFlyResult;
        }

        private void UpdateStatus(int customerDocumentId, DocFlyDocument docFlyDocument, DocFlyResult docFlyResult, DTO.Enums.CustomerDocumentConservationStatus status)
        {
            try
            {
                DateTime processingDateTime = DateTime.UtcNow;
                deliveryModelInterface.BeginTransaction();
                string extendMessage = string.Empty;
                if (status == DTO.Enums.CustomerDocumentConservationStatus.InProgress)
                    extendMessage = $"PdvId: {docFlyDocument.DocFlyPackageMetadata.PdvId}";
                else if (status == DTO.Enums.CustomerDocumentConservationStatus.PreserveFailed)
                    extendMessage = $"ErrorMessage: {docFlyResult.ErrorMessage}";

                deliveryModelInterface.SetCustomerDocumentConservation(customerDocumentId, status, docFlyDocument.DocFlyPackageMetadata.PdvId, docFlyDocument.PdaId, logUserName, processingDateTime);
                
                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception e)
            {
                deliveryModelInterface.RollbackTransaction();
                throw e;                
            }
        }

        public override void Reverse()
        {
        }
    }
}