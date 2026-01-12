using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using NTF = Aruba.WebApi.Client.Notifications;
using CC = Aruba.WebApi.Operator.Controllers.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class WFUpdateCommercialContract : WorkflowBase<DTO.CommercialContractUpdate, ReadModel.CommercialContract, NullWorkflowOperationValidator<DTO.CommercialContractUpdate>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFUpdateCommercialContract(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;
            steps.Add(new OPUpdateCommercialContract(operationPar));
            if (!operationPar.IsDraft)
                steps.Add(new OPCommercialContractInvoicing(new DTO.CommercialContractUpdate()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPCommercialContractInvoicing)
            {
                //Confirm Invoicing 

                var currentStep = operation as OPCommercialContractInvoicing;
                var updateCommercialContract = GetStepOperation<OPUpdateCommercialContract>().Result;
                //var contractVersion = (Parameter.IsFlexible && !Parameter.IsDraft && Parameter.ContractVersionId < updateCommercialContract.ContractVersionId) ? updateCommercialContract.ContractVersionId : Parameter.ContractVersionId;
                var contractVersion = (!Parameter.IsDraft && Parameter.ContractVersionId < updateCommercialContract.ContractVersionId) ? updateCommercialContract.ContractVersionId : Parameter.ContractVersionId;
                currentStep.Parameter.ContractId = updateCommercialContract.ContractId;
                currentStep.Parameter.ContractVersionId = contractVersion; //Parameter.ContractVersionId;
                currentStep.Parameter.CompanyId = Parameter.CompanyId;
                currentStep.Parameter.BrandId = Parameter.BrandId;
                currentStep.Parameter.LoginId = Parameter.LoginId;
                currentStep.Parameter.ContractCode = Parameter.ContractCode;
                currentStep.Parameter.OfferCode = Parameter.OfferCode;
                currentStep.Parameter.ContractEmail = Parameter.ContractEmail;
                currentStep.Parameter.NegotiationInProgress = Parameter.NegotiationInProgress;
                currentStep.Parameter.RenewalFromCustomerArea = Parameter.RenewalFromCustomerArea;
                currentStep.Parameter.IdDocumento = Parameter.IdDocumento;
                currentStep.Parameter.CodiceCIG = Parameter.CodiceCIG;
                currentStep.Parameter.IsBillingManually = Parameter.IsBillingManually;
                currentStep.Parameter.IsDraft = updateCommercialContract.IsDraft;
                currentStep.Parameter.IsDummy = Parameter.IsDummy;
                currentStep.Parameter.ContractDate = Parameter.ContractDate;
                currentStep.Parameter.ContractDurationMonth = Parameter.ContractDurationMonth;
                currentStep.Parameter.IsAutoRenew = Parameter.IsAutoRenew;
                currentStep.Parameter.RenewDurationMonth = Parameter.RenewDurationMonth;
                currentStep.Parameter.PaymentTermId = Parameter.PaymentTermId;
                currentStep.Parameter.OneTimePaymentTermId = Parameter.OneTimePaymentTermId;
                currentStep.Parameter.BillingTypeId = Parameter.BillingTypeId;
                currentStep.Parameter.Notes = Parameter.Notes;
                currentStep.Parameter.BillingNote = Parameter.BillingNote;
                currentStep.Parameter.SendMailToCustomer = Parameter.SendMailToCustomer;
                currentStep.Parameter.IsBillingBody = Parameter.IsBillingBody;
                currentStep.Parameter.IsBillingLocked = Parameter.IsBillingLocked;
                currentStep.Parameter.AccountingCode = Parameter.AccountingCode;
                currentStep.Parameter.SalesOperatorAddressId = Parameter.SalesOperatorAddressId;
                currentStep.Parameter.IsBillingPostponed = Parameter.IsBillingPostponed;
                currentStep.Parameter.IsFlexible = Parameter.IsFlexible;
                currentStep.Parameter.ContractServices = Parameter.ContractServices;
                currentStep.Parameter.Attachments = Parameter.Attachments;
                currentStep.Parameter.ForceNewVersion = Parameter.ForceNewVersion;
                currentStep.Parameter.ContractStamp = Parameter.ContractStamp;
            }

        }
        public override void ExecuteNextWorkflowAsync()
        {
            if(!Parameter.IsDraft)
            {
               try
                {
                    
                //send mail to sellers (amministrazione)
                //SendMailInternal();
                    
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(string.Format("Error while send CommercialContractConfirmed: {0}", CC.ExceptionHelper.GetMessage(ex)));
                }
            }
        }
        //public override ReadModel.CommercialContract GetResult()
        //{
        //    var opResult = GetStepOperation<OPCommercialContractInvoicing>().Result;
        //    return opResult;
        //}
        private void SendMailInternal()
        {
            if (Parameter.IsDraft)
                return;
            //send mail to sellers (amministrazione)
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var tecno_CUST_ReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            var emails = new List<NTF.Recipient>();

            var CommContractsOperatorsAddresses = technoCommReadModelInterface.GetCommercialContractOperatorsAddresses(null, true, null, null, null);
            foreach (var AddressesInfo in CommContractsOperatorsAddresses)
            {
                if (AddressesInfo.IsAccounting)
                {
                    var emailsList = AddressesInfo.Email.Split(';').ToList();
                    foreach (var email in emailsList)
                    {
                        emails.Add(new NTF.Recipient(email, NTF.AddressTypes.Mail));
                    }
                }
            }

            if (emails.Count == 0)
            {
                //throw new Exception("No operator email");
                return;
            }
            //send mail commercial contract confirmed           
            var subject = tecno_CUST_ReadModelInterface.GetSubjectInfo(Parameter.LoginId);
            int customerId = 0;

            NTF.ServiceTypes serviceType = NTF.ServiceTypes.CommercialContract;
            NTF.NotificationTypes notificationType = NTF.NotificationTypes.CommercialContractConfirmed;

            try
            {
                var modelAnagrafica = tecno_CUST_ReadModelInterface.GetAnagraficaByLoginId(Parameter.LoginId);
                customerId = modelAnagrafica.IDAnagrafica;

                String uniqueContextCode = Guid.NewGuid().ToString();
                DateTime dataSendUtc = DateTime.UtcNow;

                NTF.NotificationsCaller.SendNotification(
                    serviceType,
                    notificationType,
                    recipients: emails,
                    parameters: new List<NTF.Parameter>()   /* Parametri della notifica */
                    {
                            new NTF.Parameter("CONTRACTCODE", Parameter.ContractCode),
                            new NTF.Parameter("LOGIN", subject.Username),
                            new NTF.Parameter("PARTITAIVA", subject.Code),
                            new NTF.Parameter("RAGIONESOCIALE", subject.Name)
                    },
                    languageIsoCode: "it",  /* lingua del template */
                    additionalInfo: new NTF.AdditionalInfo  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                    {
                        CustomerID = customerId,
                        CompanyID = Parameter.CompanyId,
                        OrderID = 0.ToString(),
                        ServiceID = 0,
                        ContractCode = Parameter.ContractId.ToString(),
                        UniqueContextCode = uniqueContextCode  /* generalmente usato nei WorkFlow di reminder */
                    },
                    customInfo: null    /* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                );


                //insert into communication table       
                DTO.CommercialContractCommunication communication = new DTO.CommercialContractCommunication();

                var modelInterface = new Interfaces.Model.TECHNO_COMM_ModelInterface(UserContext);

                String languageIsoCode = "it";


                if (Parameter.ContractId.HasValue)
                {
                    ReadModel.CommercialContract contract = technoCommReadModelInterface.GetCommercialContract(Parameter.ContractId.ToInt(), Parameter.ContractVersionId);
                    if (contract != null)
                    {

                        communication.CommContractsId = contract.ContractId;
                        communication.CustomerId = customerId;
                        communication.LoginId = contract.LoginId;
                        communication.LanguageISOCode = languageIsoCode;
                        communication.ServiceTypeCode = serviceType.ToString();
                        communication.NotificationTypeCode = notificationType.ToString();
                        communication.Recipient = String.IsNullOrWhiteSpace(contract.ContractEmail) ? contract.Customer.Email : contract.ContractEmail;
                        communication.CommunicationDataOnUtc = dataSendUtc;
                        communication.UniqueContextCode = uniqueContextCode;
                        communication.CommContractsVersionID = Parameter.ContractVersionId;
                        communication.MultiOrdersID = "";
                        communication.RecipientType = 3;

                        foreach (var email in emails)
                        {

                            int communicationId = modelInterface.InsertCommContractsCommunications(communication.CommContractsId, communication.CustomerId, communication.LoginId, communication.LanguageISOCode, communication.ServiceTypeCode, communication.NotificationTypeCode, email.Address, communication.Subject, communication.Content, communication.CommunicationDataOnUtc, communication.UniqueContextCode, communication.CommContractsVersionID, communication.MultiOrdersID, communication.RecipientType);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(string.Format("Error while send CommercialContractConfirmed: {0}", CC.ExceptionHelper.GetMessage(ex)));
            }
        }
       

    }
}