using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Transactions;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;
using System.Configuration;
using Aruba.ServiceReferences.CloudComputing;
using Aruba.ServiceReferences;

namespace Aruba.Workflow.Operator
{
    public class OPSaveOrderFinalizeCommercialContract : OperationBase<DTO.CommercialContractOrderFinalize, ReadModel.CommercialContractOrdersResult, NullWorkflowOperationValidator<DTO.CommercialContractOrderFinalize>>
    {
        private readonly CommercialContractHelpers commercialContractHelpers = new CommercialContractHelpers();
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSaveOrderFinalizeCommercialContract(DTO.CommercialContractOrderFinalize parameter) : base(parameter) { }

        public override void Run()
        {

            int transactionTimeout = ConfigurationManager.AppSettings["CommercialContractsFinalizeOrderTransactionTimeoutSec"].ToInt(60);

            try
            {
                Result = new ReadModel.CommercialContractOrdersResult();
                Result.SendNotification = false;

                var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                var technorailReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var paymentModelInterface = new Payment_ModelInterface(UserContext);
                var ccHelper = new CommercialContractHelpers();
                DateTime? newDateItemFineCompetenza = null;

                var contractCurrentVersion = technorailReadModelInterface.GetCommercialContract(Parameter.ContractId, Parameter.VersionId);
                ReadModel.CommercialContractCalendarSpan ordersDuration = commercialContractHelpers.GetOrderDurationDay(contractCurrentVersion);

                using (var transaction = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(transactionTimeout)))
                {  

                    bool payed = false;
                    int processedPaymentCount = 0;
                    List<int?> paymentTypesInMo = Parameter.OrderPayments.Select(payment => payment.PaymentTypeId).Distinct().ToList();

                    foreach (int? paymentTypeId in paymentTypesInMo)
                    {
                        IEnumerable<CommercialContractOrderPayment> payments = Parameter.OrderPayments.Where(payment => payment.PaymentTypeId == paymentTypeId);
                        decimal totalPaymentPrice = ccHelper.VatValuePrice(payments.Sum(payment => payment.TotalPrice), Parameter.VatRate);
                        List<int> paymentOrderIds = payments.Select(payment => payment.OrderId).ToList();
                        bool paymentIsAnticipated = payments.First().IsAnticipated;

                        var arubaPayment = CheckIfShouldPayAndGetArubaPayment(paymentIsAnticipated, totalPaymentPrice, paymentOrderIds, paymentTypeId);
                        //Set Payment
                        if (arubaPayment != null)
                        {
                            var addArubaPaymentResult = paymentModelInterface.AddArubaPayment(arubaPayment.Price, arubaPayment.PaymentType, arubaPayment.PaymentSubType, arubaPayment.TransactionId, arubaPayment.CommissionsPrice);
                            SetCommercialContractArubaPayment(arubaPayment, addArubaPaymentResult);

                            ++processedPaymentCount;
                        }

                        if (totalPaymentPrice <= 0)
                        {
                            foreach (int itemId in Parameter.OrderItems.Where(item => paymentOrderIds.Contains(item.OrderId)).Select(item => item.IdItem))
                            {
                                technoCommModelInterface.SetCommercialContractOrderItemBillingLocked(itemId);
                            }
                        }
                    }

                    if (processedPaymentCount == paymentTypesInMo.Count)
                    {
                        payed = true;
                    }

                    //update fine competenza items ordine
                    if (ordersDuration.Days > 0 && Parameter.ActualNextRenewServiceDate.HasValue) {

                        newDateItemFineCompetenza = Parameter.ActualNextRenewServiceDate;                       

                        if (ordersDuration.Months > 0) newDateItemFineCompetenza = newDateItemFineCompetenza.Value.AddMonths(ordersDuration.Months);
                        newDateItemFineCompetenza = newDateItemFineCompetenza.Value.AddDays(ordersDuration.Days);

                        foreach (int idOrdine in Parameter.OrderIds)
                        {
                            technoCommModelInterface.UpdateCommercialContractItemsDataFineCompetenza(idOrdine, newDateItemFineCompetenza);
                        }

                    }

                    if (Parameter.AssignedServices.Any())
                    {
                        //Get all version after this to update assigned services
                        List<Aruba.Business.ReadModel.CommercialContractDetail> newerContractVersions = new List<ReadModel.CommercialContractDetail>();

                        if (Parameter.LastCommContractsVersionID > Parameter.VersionId)
                        {

                            for(int versionId = Parameter.VersionId+1 ; versionId <= Parameter.LastCommContractsVersionID ; versionId++){
                                var newerVersion = technorailReadModelInterface.GetCommercialContractDetail(Parameter.ContractCode, versionId);
                                newerContractVersions.Add(newerVersion);
                            }

                        }

                        //Save assigned services and order created to the service
                        foreach (var service in Parameter.AssignedServices)
                        {

                            foreach (int orderId in service.OrdersInserted)
                            {
                                technoCommModelInterface.InsertCommercialContractAssignedServiceOrder(service.CommContractServiceId, orderId, Parameter.MultiOrder);
                            }

                            //metto a posto la data scadenza assigned service e server dedicati
                            if (ordersDuration.Days > 0 && service.ExpirationDate.HasValue)
                            {
                                technoCommModelInterface.InsertOrUpdateCommercialContractAssignedService(service.CommContractServiceId, service.ServiceId, service.ExpirationDate, service.StatusId);

                                if (service.ServiceId > 0) technoCommModelInterface.UpdateCommercialContractDedicatedServerExpirationDate(service.ServiceId, service.ExpirationDate);
                            }

                            if (Parameter.SavingType != DTO.Enums.CommContractsRequestSavingType.Renew && Parameter.SavingType != DTO.Enums.CommContractsRequestSavingType.ForcedRenew)
                            {
                                technoCommModelInterface.InsertOrUpdateCommercialContractAssignedService(service.CommContractServiceId, service.ServiceId, service.ExpirationDate, service.StatusId);
                            }

                            int currentCommContractServiceId = service.CommContractServiceId;
                            foreach (var newerContractVersion in newerContractVersions)
                            {
                                var serviceToUpdate = newerContractVersion.Services.FirstOrDefault(s => s.PrevCommContractsServicesID == currentCommContractServiceId);

                                if (serviceToUpdate != null)
                                {
                                    currentCommContractServiceId = serviceToUpdate.Id;

                                    technoCommModelInterface.InsertOrUpdateCommercialContractAssignedService(serviceToUpdate.Id, service.ServiceId, service.ExpirationDate, service.StatusId);
                                }
                            }
                        }

                        //Save multiorder
                        technoCommModelInterface.InsertMultiorder(Parameter.AssignedServices.SelectMany(s => s.OrdersInserted).Distinct().ToList(), Parameter.MultiOrder);
                        technoCommModelInterface.InsertCommercialContractMultiorder(Parameter.ContractCode, Parameter.VersionId, Parameter.MultiOrder, Parameter.SavingType);
                        Result.MultiOrderId = Parameter.MultiOrder;

                        // Evalute if SendNotification
                        if (Parameter.TotalPrice > 0)
                            Result.SendNotification = Parameter.SendMailToCustomer;
                        else
                            Result.SendNotification = false;

                        //Update NextRenewdate (upgrade not update date)
                        DateTime? nextRenewServiceDate;
                        if (Parameter.SavingType == CommContractsRequestSavingType.FirstOrder)
                        {
                            /*if (contractCurrentVersion.IsFlexible)
                            {
                                nextRenewServiceDate = DateTime.Now.AddDays((Parameter.Duration*30));
                            }
                            else {*/
                                nextRenewServiceDate = DateTime.Now.AddMonths(Parameter.Duration);
                            //}
                            
                            technoCommModelInterface.UpdateCommercialContractNextRenewServiceDate(Parameter.ContractCode, nextRenewServiceDate);
                        }
                        else if (Parameter.SavingType == CommContractsRequestSavingType.Renew || Parameter.SavingType == CommContractsRequestSavingType.ForcedRenew)
                        {
                            if (Parameter.ActualNextRenewServiceDate.HasValue)
                            {

                                if (ordersDuration.Days > 0)
                                {
                                    DateTime? actualNextRenewServiceDate = Parameter.ActualNextRenewServiceDate;

                                    if (ordersDuration.Months > 0) actualNextRenewServiceDate = actualNextRenewServiceDate.Value.AddMonths(ordersDuration.Months);
                                    nextRenewServiceDate = actualNextRenewServiceDate.Value.AddDays(ordersDuration.Days);

                                }
                                else
                                {
                                    /*if (contractCurrentVersion.IsFlexible)
                                    {
                                        nextRenewServiceDate = Parameter.ActualNextRenewServiceDate.Value.AddDays((Parameter.Duration * 30));
                                    }
                                    else
                                    {*/
                                        nextRenewServiceDate = Parameter.ActualNextRenewServiceDate.Value.AddMonths(Parameter.Duration);
                                    //}
                                }

                                technoCommModelInterface.UpdateCommercialContractNextRenewServiceDate(Parameter.ContractCode, nextRenewServiceDate);
                            }
                        }
                    }

                    //Set EvasionStatus
                    CommContractsEvasionStatus? evasionStatus=null;

                    switch(Parameter.SavingType){
                        case CommContractsRequestSavingType.FirstOrder :
                            if (contractCurrentVersion.IsFlexible)
                                evasionStatus = CommContractsEvasionStatus.ToEvadeFlexible;
                            else if(payed){
                                evasionStatus = CommContractsEvasionStatus.ToEvadeFirstPurchase;
                            }else{
                                evasionStatus = CommContractsEvasionStatus.WaitingForPaymentFirstPurchase;
                            }
                            break;
                        case CommContractsRequestSavingType.Upgrade:
                            if (contractCurrentVersion.IsFlexible)
                                evasionStatus = CommContractsEvasionStatus.ToEvadeFlexible;
                            else if (Parameter.OrderIds == null || !Parameter.OrderIds.Any())
                            {
                                if (!Parameter.IsEvadedConfiguration)
                                {
                                    evasionStatus = CommContractsEvasionStatus.ToEvadeUpgrade;
                                }
                            }
                            else if (payed)
                            {
                                evasionStatus = CommContractsEvasionStatus.ToEvadeUpgrade;
                            }else{
                                evasionStatus = CommContractsEvasionStatus.WaitingForPaymentUpgrade;
                            }
                            break;
                        case CommContractsRequestSavingType.Renew:
                        case CommContractsRequestSavingType.ForcedRenew:
                            if (payed)
                            {
                                evasionStatus = CommContractsEvasionStatus.EvadedRenew;
                            }
                            else
                            {
                                evasionStatus = CommContractsEvasionStatus.WaitingForPaymentRenew;
                            }
                            break;
                    }

                    if (evasionStatus.HasValue)
                    {
                        technoCommModelInterface.SetCommercialContractEvasionStatus(Parameter.ContractCode, Parameter.VersionId, evasionStatus.Value);
                    }

                    //Upgrade IsUpgradeProcessed
                    technoCommModelInterface.SetCommercialContractHasPendingUpgrade(Parameter.ContractCode, Parameter.VersionId, false);

                    if (Parameter.IsDummyContract ||
                        Parameter.SavingType == CommContractsRequestSavingType.FirstOrder ||
                        Parameter.SavingType == CommContractsRequestSavingType.Upgrade )
                    {
                        technoCommModelInterface.SetCommercialContractInvoicingDepartmentState(Parameter.ContractId, Parameter.VersionId, true, UserContext.UserName);
                    }

                    //Check if is Auto evadible and mark it
                    if (technorailReadModelInterface.IsCommercialContractAutoEvadible(Parameter.ContractCode, Parameter.VersionId))
                    {
                        technoCommModelInterface.UpdateCommercialContractEvasionStatus(Parameter.ContractCode, Parameter.VersionId);
                    }

                    Result.LoginId = contractCurrentVersion.LoginId;
                    Result.OrderIds = Parameter.OrderIds;
                    Result.NewDateItemFineCompetenza = newDateItemFineCompetenza;
                    Result.OrdersDuration = ordersDuration;

                    transaction.Complete();
                    
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_SAVEORDER_FAILED, e))
                {
                    SystemException = e
                };
            }
        }

        private CommercialContractArubaPayment CheckIfShouldPayAndGetArubaPayment(bool isAnticipated,decimal totalPrice, List<int> orderIds, int? paymentTypeId)
        {
            CommercialContractArubaPayment arubaPayment = null;

            if ( (!isAnticipated && totalPrice >= 0 && orderIds != null && orderIds.Any()) ||
                 (isAnticipated && totalPrice <= 0 && orderIds != null && orderIds.Any())  )
            {
                //Find PaymentType Enum
                ArubaPaymentTypes? arubaPaymentType = null;

                if (totalPrice <= 0 && isAnticipated)
                {
                    arubaPaymentType = ArubaPaymentTypes.Omaggio;
                }
                else
                {
                    if (!paymentTypeId.HasValue || !Enum.IsDefined(typeof(ArubaPaymentTypes), paymentTypeId))
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_PAYMENTTYPE_NOT_FOUND.AddPar(paymentTypeId));
                    }
                    else
                    {
                        arubaPaymentType = (ArubaPaymentTypes)paymentTypeId;
                    }
                }

                arubaPayment = new CommercialContractArubaPayment()
                {
                    OrderIds = orderIds.Select(o => o.ToString()).ToList(),
                    Price = totalPrice,
                    PaymentType = arubaPaymentType.Value,
                    SendMail = false,
                    SetInvoicingClosedFlagForFreeDiscountArticles = true
                };
            }

            return arubaPayment;
        }

        private void SetCommercialContractArubaPayment(CommercialContractArubaPayment payment, TransationResult addArubaPaymentResult)
        {
            if (addArubaPaymentResult.ReturnValue <= 0)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_SET_ITEMS_PAYMENT_FAILED.AddPar(addArubaPaymentResult.DescErrore));
            }

            int paymentId = addArubaPaymentResult.ReturnValue;

            var gestionePagamentiService = new ServiceReferences.ServiceManager().GetGestionePagamentiService();
            string orderIdStringList = null;
            string itemIdStringList = null;

            if (payment.OrderIds != null && payment.OrderIds.Any())
            {
                orderIdStringList = string.Join(";", payment.OrderIds);
            }

            if (payment.ItemIds != null && payment.ItemIds.Any())
            {
                itemIdStringList = string.Join(";", payment.ItemIds);
            }

            var response = gestionePagamentiService.ImpostaPagato(paymentId.ToString(), orderIdStringList, itemIdStringList, (int)payment.PaymentType, payment.SendMail);
            if (response.ErrorNumber != "0")
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_SET_ITEMS_PAYMENT_FAILED.AddPar(response.ErrorDescription + ",paymentId:" + paymentId.ToString() + ",orderIdStringList:" + orderIdStringList + ",itemIdStringList:" + itemIdStringList));
            }
        }

        public override void Reverse()
        {
            
        }

    }
}
