using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Configuration;
using System.Transactions;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Model;
using NTF = Aruba.WebApi.Client.Notifications;
using CC = Aruba.WebApi.Operator.Controllers.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class WFSaveOrderCommercialContract : WorkflowBase<DTO.CommercialContractToProcess, ReadModel.CommercialContractOrdersResult, SaveOrderCommercialContractValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSaveOrderCommercialContract(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            //Put lock contract
            steps.Add(new OPPickCommercialContract(operationPar));
            //Prepare orders
            steps.Add(new OPPrepareOrderCommercialContract(operationPar));
            //Services
            steps.Add(new OPSaveOrderCommercialContractDedicatedServer(new DTO.CommercialContractOrdersToProcess()));
            steps.Add(new OPSaveOrderCommercialContractCloud(new DTO.CommercialContractOrdersToProcess()));
            steps.Add(new OPSaveOrderCommercialContractDiscount(new DTO.CommercialContractOrdersToProcess()));
            //Finalize Orders
            steps.Add(new OPInsertOrderItemsCommercialContract(new DTO.CommercialContractOrderItems()));
            steps.Add(new OPSaveOrderFinalizeCommercialContract(new DTO.CommercialContractOrderFinalize()));
            //Unlock contract
            steps.Add(new OPUnpickCommercialContract(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

            if(operation is OPSaveOrderCommercialContractDedicatedServer)
            {
                //Service Dedicated Server
                var currentStep = operation as OPSaveOrderCommercialContractDedicatedServer;
                var prepareOrderStepResult = GetStepOperation<OPPrepareOrderCommercialContract>().Result;
                currentStep.Parameter.CustomerId = prepareOrderStepResult.CustomerId;
                currentStep.Parameter.AnagraphicCode = prepareOrderStepResult.AnagraphicCode;
                currentStep.Parameter.ContractCode = prepareOrderStepResult.ContractCode;
                currentStep.Parameter.ContractId = prepareOrderStepResult.ContractId;
                currentStep.Parameter.Duration = prepareOrderStepResult.Duration;
                currentStep.Parameter.VersionId = prepareOrderStepResult.VersionId;
                currentStep.Parameter.Login = prepareOrderStepResult.Login;
                currentStep.Parameter.LoginId = prepareOrderStepResult.LoginId;
                currentStep.Parameter.MultiOrder = prepareOrderStepResult.MultiOrder;
                currentStep.Parameter.FirstMultiOrder = prepareOrderStepResult.FirstMultiOrder;
                currentStep.Parameter.VatRate = prepareOrderStepResult.VatRate;
                currentStep.Parameter.VatRateCode = prepareOrderStepResult.VatRateCode;
                currentStep.Parameter.Orders = prepareOrderStepResult.Orders.Where(o => o.ServiceType == CommContractsServiceType.DedicatedServer || o.ServiceType == CommContractsServiceType.Colocation).ToList();
            }
            else if (operation is OPSaveOrderCommercialContractCloud)
            {
                //Service Cloud
                var currentStep = operation as OPSaveOrderCommercialContractCloud;
                var prepareOrderStepResult = GetStepOperation<OPPrepareOrderCommercialContract>().Result;
                currentStep.Parameter.CustomerId = prepareOrderStepResult.CustomerId;
                currentStep.Parameter.AnagraphicCode = prepareOrderStepResult.AnagraphicCode;
                currentStep.Parameter.ContractCode = prepareOrderStepResult.ContractCode;
                currentStep.Parameter.ContractId = prepareOrderStepResult.ContractId;
                currentStep.Parameter.Duration = prepareOrderStepResult.Duration;
                currentStep.Parameter.VersionId = prepareOrderStepResult.VersionId;
                currentStep.Parameter.Login = prepareOrderStepResult.Login;
                currentStep.Parameter.LoginId = prepareOrderStepResult.LoginId;
                currentStep.Parameter.MultiOrder = prepareOrderStepResult.MultiOrder;
                currentStep.Parameter.FirstMultiOrder = prepareOrderStepResult.FirstMultiOrder;
                currentStep.Parameter.VatRate = prepareOrderStepResult.VatRate;
                currentStep.Parameter.VatRateCode = prepareOrderStepResult.VatRateCode;
                currentStep.Parameter.Orders = prepareOrderStepResult.Orders.Where(o => o.ServiceType == CommContractsServiceType.CloudComputing || o.ServiceType == CommContractsServiceType.ManagedServices).ToList();

            }
            else if (operation is OPSaveOrderCommercialContractDiscount)
            {
                //Service Discount
                var currentStep = operation as OPSaveOrderCommercialContractDiscount;
                var prepareOrderStepResult = GetStepOperation<OPPrepareOrderCommercialContract>().Result;
                currentStep.Parameter.CustomerId = prepareOrderStepResult.CustomerId;
                currentStep.Parameter.AnagraphicCode = prepareOrderStepResult.AnagraphicCode;
                currentStep.Parameter.ContractCode = prepareOrderStepResult.ContractCode;
                currentStep.Parameter.ContractId = prepareOrderStepResult.ContractId;
                currentStep.Parameter.Duration = prepareOrderStepResult.Duration;
                currentStep.Parameter.VersionId = prepareOrderStepResult.VersionId;
                currentStep.Parameter.Login = prepareOrderStepResult.Login;
                currentStep.Parameter.LoginId = prepareOrderStepResult.LoginId;
                currentStep.Parameter.MultiOrder = prepareOrderStepResult.MultiOrder;
                currentStep.Parameter.FirstMultiOrder = prepareOrderStepResult.FirstMultiOrder;
                currentStep.Parameter.VatRate = prepareOrderStepResult.VatRate;
                currentStep.Parameter.VatRateCode = prepareOrderStepResult.VatRateCode;
                currentStep.Parameter.Orders = prepareOrderStepResult.Orders.Where(o => o.ServiceType == CommContractsServiceType.Discount).ToList();
            }
            else if (operation is OPInsertOrderItemsCommercialContract)
            {
                var currentStep = operation as OPInsertOrderItemsCommercialContract;
                currentStep.Parameter.OrderItems = new List<DTO.CommercialContractOrderItem>();

                //Add result of dedicated server
                var dedicatedServerResult = GetStepOperation<OPSaveOrderCommercialContractDedicatedServer>().Result;
                if (dedicatedServerResult != null && dedicatedServerResult.OrderItems != null && dedicatedServerResult.OrderItems.Any())
                {
                    if (dedicatedServerResult.OrderItems != null && dedicatedServerResult.OrderItems.Any())
                    {
                        currentStep.Parameter.OrderItems.AddRange(dedicatedServerResult.OrderItems);
                    }
                }

                //Add result of cloud
                var cloudResult = GetStepOperation<OPSaveOrderCommercialContractCloud>().Result;
                if (cloudResult != null && cloudResult.OrderItems != null && cloudResult.OrderItems.Any())
                {
                    if (cloudResult.OrderItems != null && cloudResult.OrderItems.Any())
                    {
                        currentStep.Parameter.OrderItems.AddRange(cloudResult.OrderItems);
                    }
                }

                //Add result of discounts
                var discountResult = GetStepOperation<OPSaveOrderCommercialContractDiscount>().Result;
                if (discountResult != null && discountResult.OrderItems != null && discountResult.OrderItems.Any())
                {
                    if (discountResult.OrderItems != null && discountResult.OrderItems.Any())
                    {
                        currentStep.Parameter.OrderItems.AddRange(discountResult.OrderItems);
                    }
                }
            }
            else if (operation is OPSaveOrderFinalizeCommercialContract)
            {
                //Finalize Operation
                var currentStep = operation as OPSaveOrderFinalizeCommercialContract;
                var input = GetStepOperation<OPPrepareOrderCommercialContract>().Result;

                //Set common properties
                var servicesInserted = new DTO.CommercialContractOrderFinalize();
                currentStep.Parameter.ActualNextRenewServiceDate = input.ActualNextRenewServiceDate;
                currentStep.Parameter.SavingType = Parameter.SavingType;
                currentStep.Parameter.ContractCode = input.ContractCode;
                currentStep.Parameter.ContractId = input.ContractId;
                currentStep.Parameter.VersionId = input.VersionId;
                currentStep.Parameter.Duration = input.Duration;
                currentStep.Parameter.AssignedServices = new List<DTO.CommercialContractAssignedService>();
                currentStep.Parameter.OrderItems = new List<DTO.CommercialContractOrderItem>();
                currentStep.Parameter.OrderPayments = new List<DTO.CommercialContractOrderPayment>();
                currentStep.Parameter.IsEvadedConfiguration = input.IsEvadedConfiguration;
                currentStep.Parameter.MultiOrder = input.MultiOrder;
                currentStep.Parameter.IsDummyContract = input.IsDummyContract;
                currentStep.Parameter.LastCommContractsVersionID = input.LastCommContractsVersionID;
                currentStep.Parameter.SendMailToCustomer = input.SendMailToCustomer;
                currentStep.Parameter.VatRate = input.VatRate;

                //Add result of dedicated server
                var dedicatedServerResult = GetStepOperation<OPSaveOrderCommercialContractDedicatedServer>().Result;
                if (dedicatedServerResult != null && dedicatedServerResult.AssignedServices != null && dedicatedServerResult.AssignedServices.Any())
                {
                    currentStep.Parameter.AssignedServices.AddRange(dedicatedServerResult.AssignedServices);
                    currentStep.Parameter.OrderPayments.AddRange(dedicatedServerResult.OrderPayments);
                }
                if (dedicatedServerResult != null && dedicatedServerResult.OrderItems != null && dedicatedServerResult.OrderItems.Any())
                {
                    currentStep.Parameter.OrderItems.AddRange(dedicatedServerResult.OrderItems);
                }

                //Add result of cloud
                var cloudResult = GetStepOperation<OPSaveOrderCommercialContractCloud>().Result;
                if (cloudResult != null && cloudResult.AssignedServices != null && cloudResult.AssignedServices.Any())
                {
                    currentStep.Parameter.AssignedServices.AddRange(cloudResult.AssignedServices);
                    currentStep.Parameter.OrderPayments.AddRange(cloudResult.OrderPayments);
                }
                if (cloudResult != null && cloudResult.OrderItems != null && cloudResult.OrderItems.Any())
                {
                    currentStep.Parameter.OrderItems.AddRange(cloudResult.OrderItems);
                }

                //Add result of discounts
                var discountResult = GetStepOperation<OPSaveOrderCommercialContractDiscount>().Result;
                if (discountResult != null && discountResult.AssignedServices != null && discountResult.AssignedServices.Any())
                {
                    currentStep.Parameter.AssignedServices.AddRange(discountResult.AssignedServices);
                    currentStep.Parameter.OrderPayments.AddRange(discountResult.OrderPayments);
                }
                if (discountResult != null && discountResult.OrderItems != null && discountResult.OrderItems.Any())
                {
                    currentStep.Parameter.OrderItems.AddRange(discountResult.OrderItems);
                }

                //Set total price
                var helper = new CommercialContractHelpers();
                currentStep.Parameter.TotalPrice = helper.VatValuePrice(input.Orders.Sum(o => o.Articles.Sum(a => a.Price)),input.VatRate);
                currentStep.Parameter.OrderIds = currentStep.Parameter.AssignedServices.SelectMany(o => o.OrdersInserted).Distinct().ToList();
            }
        }

        public override CommercialContractOrdersResult GetResult()
        {
            return GetStepOperation<OPSaveOrderFinalizeCommercialContract>().Result;
        }

        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        class OperatorsRecipient
        {
            public string Email { get; set; }
            public int RecipientType { get; set; }
        }

        public override void ExecuteNextWorkflowAsync()
        {
            //SendMailToCustomer();            

            try
            {
                //update data fine validità risorse esterne
                UpdateExternalResourcesValidityEndDate();
            }            
            finally
            {
                //Disabilitato vedi confluence Contratti Commerciali - Interfaccia SysInt
                //SendMailInternal();

                SendInvoicingData();
            }
                        
        }

        private void UpdateExternalResourcesValidityEndDate() {

            var tecnoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var stepResult = GetStepOperation<OPSaveOrderFinalizeCommercialContract>().Result;

            try
            {
                var technorailReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var serviceManager = new Aruba.ServiceReferences.ServiceManager();
                Aruba.ServiceReferences.CloudComputing.CloudComputingSoapClient cloudComputingService = serviceManager.GetCloudComputingService();

                if (stepResult.OrdersDuration.Days > 0 && stepResult.NewDateItemFineCompetenza.HasValue)
                {
                    foreach (int idOrdine in stepResult.OrderIds)
                    {
                        //update risorse esterne data fine validità
                        List<ReadModel.CommercialContractOrderResourcesDetail> orderResourcesDetail = technorailReadModelInterface.GetCommercialContractsOrderResourcesDetail(null, null, idOrdine);
                        if (orderResourcesDetail.Count > 0)
                        {
                            ServiceReferences.CloudComputing.ContractualResource[] contractualResourcesToReset = orderResourcesDetail.Select(item => new ServiceReferences.CloudComputing.ContractualResource
                            {
                                ArticleID = item.IDArticolo,
                                ResourceCode = item.ResourceCode,
                                TotalQuantity = item.Quantita,
                                ValidityBeginDate = item.DataInizioValidita,
                                ValidityEndDate = stepResult.NewDateItemFineCompetenza

                            }).ToArray();

                            Aruba.ServiceReferences.CloudComputing.WebServiceResult callResult = cloudComputingService.SetContractualResources(stepResult.LoginId, contractualResourcesToReset);
                            if (!callResult.Success)
                            {
                                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_RESOURCESASSIGN_CLOUDRESOURCESSET.AddPar(callResult.ResultCode, callResult.ResultMessage));
                            }
                        }
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_UPDATEEXTERNALRESOURCESVALIDITYENDDATE_FAILED, e))
                {
                    SystemException = e
                };
            }
        }

        private void SendMailToCustomer()
        {
            var finalizeOrderStepResult = GetStepOperation<OPSaveOrderFinalizeCommercialContract>().Result;
            //If Multiorder was created this is true
            if (finalizeOrderStepResult.SendNotification)
            {
                var prepareOrderStepResult = GetStepOperation<OPPrepareOrderCommercialContract>().Result;

                //Send mail to Customer
                if (prepareOrderStepResult.SendMailToCustomer)
                {
                    var par = new DTO.SendMailForCommercialContractsOrdersInfo();
                    par.ContractCode = prepareOrderStepResult.ContractCode;
                    par.CustomerID = prepareOrderStepResult.CustomerId;
                    par.Duration = prepareOrderStepResult.Duration;
                    par.IDMultiOrder = Result.MultiOrderId;
                    par.Orders = prepareOrderStepResult.Orders;
                    par.PaymentID = Result.PaymentId;
                    par.SavingType = Parameter.SavingType;
                    par.VatRate = prepareOrderStepResult.VatRate;
                    base.ExecuteWorkflowAsync("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFSendMailForCommercialContractsOrders", par);
                }
            }
        }

        private void SendMailInternal()
        {

            var finalizeOrderStepResult = GetStepOperation<OPSaveOrderFinalizeCommercialContract>().Result;

            //If Multiorder was created this is true
            if (finalizeOrderStepResult.SendNotification && (Parameter.SavingType == CommContractsRequestSavingType.FirstOrder || Parameter.SavingType == CommContractsRequestSavingType.Upgrade))
            {
                var prepareOrderStepResult = GetStepOperation<OPPrepareOrderCommercialContract>().Result;
                //send mail to sellers (amministrazione)
                technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);

                int transactionTimeout = ConfigurationManager.AppSettings["CommercialContractsEvasionTransactionTimeoutSec"].ToInt(60);

                try
                {

                    using (var transaction = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(transactionTimeout)))
                    {
                        DTO.CommercialContractCommunication communication = new DTO.CommercialContractCommunication();

                        int contractId = prepareOrderStepResult.ContractId;
                        int versionId = prepareOrderStepResult.VersionId;

                        /* parametri per NotificationV2 */
                        NTF.ServiceTypes serviceType = NTF.ServiceTypes.CommercialContract;
                        NTF.NotificationTypes notificationType = NTF.NotificationTypes.CommercialContractValidated;
                        List<NTF.Parameter> ntfParameters = new List<NTF.Parameter>();   /* Parametri della notifica */
                        NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo();  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                        List<NTF.Recipient> recipients = new List<NTF.Recipient>(); /* indirizzo email, numero di telefono o utente notifica push */
                        string uniqueContextCode = Guid.NewGuid().ToString();
                        DateTime dataSendUtc = DateTime.UtcNow;
                        string languageIsoCode = "it";
                        string contractCode = prepareOrderStepResult.ContractCode;
                        string multiOrderID = Result.MultiOrderId;
                        int loginId = prepareOrderStepResult.LoginId;
                        int companyId = UserContext.CompanyID;
                        int customerId = prepareOrderStepResult.CustomerId;
                        List<OperatorsRecipient> operatorsRecipient = new List<OperatorsRecipient>();
                        string subjectName = "";
                        string subjectCode = "";
                        string subjectUsername = "";

                        var CommContractsOperatorsAddresses = technoCommReadModelInterface.GetCommercialContractOperatorsAddresses(null, null, null, null, null);

                        foreach (var AddressesInfo in CommContractsOperatorsAddresses)
                        {
                            if (AddressesInfo.IsOperator)
                            {
                                var emailsList = AddressesInfo.Email.Split(';').ToList();
                                int recipientType = AddressesInfo.IsOperator ? 1 : (AddressesInfo.IsSeller ? 2 : (AddressesInfo.IsAccounting ? 3 : (AddressesInfo.IsCustomerCare ? 4 : -1)));
                                foreach (var email in emailsList)
                                {
                                    recipients.Add(new NTF.Recipient(email.Trim(), NTF.AddressTypes.Mail));
                                    operatorsRecipient.Add(new OperatorsRecipient
                                    {
                                        Email = email.Trim(),
                                        RecipientType = recipientType
                                    });
                                }
                            }
                        }

                        if (operatorsRecipient.Count < 1)
                        {
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_OPERATORADDRESSINFO_EXCEPTION);
                        }

                        var subject = technoCustReadModelInterface.GetSubjectInfo(loginId);
                        subjectName = subject.Name;
                        subjectCode = subject.Code;
                        subjectUsername = subject.Username;

                        ntfParameters.Add(new NTF.Parameter("CONTRACTCODE", contractCode));
                        ntfParameters.Add(new NTF.Parameter("LOGIN", subjectUsername));
                        ntfParameters.Add(new NTF.Parameter("PARTITAIVA", subjectCode));
                        ntfParameters.Add(new NTF.Parameter("RAGIONESOCIALE", subjectName));

                        additionalInfo.CustomerID = customerId;
                        additionalInfo.CompanyID = companyId;
                        additionalInfo.OrderID = 0.ToString();
                        additionalInfo.ServiceID = 0;
                        additionalInfo.ContractCode = contractCode;
                        additionalInfo.UniqueContextCode = uniqueContextCode;
                        /*****************/
                        communication.CommContractsId = contractId;
                        communication.CustomerId = customerId;
                        communication.LoginId = loginId;
                        communication.LanguageISOCode = languageIsoCode;
                        communication.ServiceTypeCode = serviceType.ToString();
                        communication.NotificationTypeCode = notificationType.ToString();
                        communication.CommunicationDataOnUtc = dataSendUtc;
                        communication.UniqueContextCode = uniqueContextCode;
                        communication.CommContractsVersionID = versionId;
                        communication.MultiOrdersID = multiOrderID.Trim();
                        /*****************/
                        NTF.NotificationsCaller.SendNotification(
                            serviceType,
                            notificationType,
                             recipients: recipients,
                             parameters: ntfParameters,  /* Parametri della notifica */
                             languageIsoCode: languageIsoCode,  /* lingua del template */
                             additionalInfo: additionalInfo,  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                             customInfo: null    /* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                             );

                        /* save commcontractscommunications for each email in email list */

                        foreach (OperatorsRecipient operatorRecipient in operatorsRecipient)
                        {
                            communication.Recipient = operatorRecipient.Email;
                            communication.RecipientType = operatorRecipient.RecipientType;
                            int communicationId = technoCommModelInterface.InsertCommContractsCommunications(communication.CommContractsId, communication.CustomerId, communication.LoginId, communication.LanguageISOCode, communication.ServiceTypeCode, communication.NotificationTypeCode, communication.Recipient, communication.Subject, communication.Content, communication.CommunicationDataOnUtc, communication.UniqueContextCode, communication.CommContractsVersionID, communication.MultiOrdersID, communication.RecipientType);

                        }

                        transaction.Complete();
                    }
                }
                catch (WorkflowOperationException)
                {
                    throw;
                }
                catch (Exception ex)
                {                           
                    throw new InvalidOperationException(string.Format("Error while send CommercialContractValidated: {0}", CC.ExceptionHelper.GetMessage(ex)), ex);
                }
            }
        }

        private DTO.SendCommercialContractOrderInvoicingDataRequest GetInvoicingData()
        {
            DTO.CommercialContractOrdersToProcess preparationStepResult = GetStepOperation<OPPrepareOrderCommercialContract>().Result;

            return new DTO.SendCommercialContractOrderInvoicingDataRequest
            {
                ContractCode = preparationStepResult.ContractCode,
                Login = preparationStepResult.Login,
                OrderServices = Enumerable.Empty<DTO.CommercialContractAssignedService>()
                    .Concat(GetStepOperation<OPSaveOrderCommercialContractDedicatedServer>().Result.AssignedServices)
                    .Concat(GetStepOperation<OPSaveOrderCommercialContractCloud>().Result.AssignedServices)
                    .Concat(GetStepOperation<OPSaveOrderCommercialContractDiscount>().Result.AssignedServices)
                    .ToList()
            };
        }

        private void SendInvoicingData()
        {
            DTO.SendCommercialContractOrderInvoicingDataRequest invoicingData = GetInvoicingData();

            if (invoicingData.OrderServices.Any())
            {
                base.ExecuteWorkflowAsync("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFSendCommercialContractOrderInvoicingData", invoicingData);
            }
        }
    }
}
