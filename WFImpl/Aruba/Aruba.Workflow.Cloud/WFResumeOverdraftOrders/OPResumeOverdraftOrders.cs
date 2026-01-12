using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Cloud.SetOrderDetails;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.ReadModel.Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.Cloud.Common;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class OPResumeOverdraftOrders
        : OperationBase<DTO.ResumeOverdraftOrders, RM.ResumeOverdraftOrdersResult, NullWorkflowOperationValidator<DTO.ResumeOverdraftOrders>>
    {
        const string STATE_KEY = "RESUME_OVERDRAFT_ORDERS";
        const int DEFAULT_BATCH_SIZE = 10;
        const int DEFAULT_DAYS_TO_WAIT_FOR_DISCOUNTED_ORDERS = 2;

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public OPResumeOverdraftOrders(DTO.ResumeOverdraftOrders parameter) : base(parameter)
        {
        }

        public override void Reverse()
        { }

        public override void Run()
        {
            Result = new RM.ResumeOverdraftOrdersResult() { Success = false };
            var cloudRM = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var technoCommRM = new TECHNO_COMM_ReadModelInterface(UserContext);
            var cloudM = new TECHNO_CLOUD_ModelInterface(UserContext);
            var commRM = new COMM_ReadModelInterface(UserContext);

            int? totalItems = null;
            var count = 0u;
            var batchSize = Parameter.BatchSize ?? DEFAULT_BATCH_SIZE;
            var daysToWait = Parameter.DaysToWaitForDiscountedOrders ?? DEFAULT_DAYS_TO_WAIT_FOR_DISCOUNTED_ORDERS;

            using (var wsCloud = new ServiceManager().GetCloudComputingService())
            using (var cloudState = CloudStateManager.BeginWork(STATE_KEY, ParentWorkflow?.Message?.MessageId))
            {
                try
                {
                    DateTime? referenceDate = null;
                    while (true)
                    {
                        var orders = cloudRM.GetOverdraftOrdersToResume(referenceDate, batchSize);
                        if (!orders.Items.Any())
                            break;

                        referenceDate = orders.UsedDate;
                        if (totalItems == null)
                        {
                            totalItems = orders.TotalItems;
                        }

                        foreach (var order in orders.Items)
                        {
                            cloudState.SetInfoMessage($"ResumeOverdraftOrders: {(++count).ToString()} / {totalItems.ToString()}");

                            switch (order.Source)
                            {
                                case ConguagliOrdiniCommercialiSources.CommContracts:
                                case ConguagliOrdiniCommercialiSources.OrdineFido:
                                    if (order.Status == ConguagliOrdiniCommercialiStatuses.ToProcess)
                                    {
                                        wsCloud.ResumeSaveOverdraftRecharge(order.IDConguagliOrdiniCommerciali);
                                    }
                                    else
                                    {
                                        cloudM.UpdateConguagliOrdiniCommercialiStatus(
                                            order.IDConguagliOrdiniCommerciali,
                                            order.Status,
                                            $"Unexpected state: {order.Status.ToString()}");
                                    }
                                    break;

                                case ConguagliOrdiniCommercialiSources.Flexible:
                                    switch (order.Status)
                                    {
                                        case ConguagliOrdiniCommercialiStatuses.ToProcess:
                                        case ConguagliOrdiniCommercialiStatuses.OrderCreated:
                                            ConguagliOrdiniCommercialiStatuses newStatus;
                                            while (true)
                                            {
                                                var result = wsCloud.ResumeSaveOverdraftRecharge(order.IDConguagliOrdiniCommerciali);
                                                if (!result.Success)
                                                {
                                                    cloudM.UpdateConguagliOrdiniCommercialiStatus(order.IDConguagliOrdiniCommerciali, order.Status, result.ResultMessage);
                                                    break;
                                                }

                                                if (Enum.TryParse(result.Value, out newStatus))
                                                {
                                                    if (newStatus == order.Status)
                                                    {
                                                        // non è avanzato di stato quindi non c'è bisogno di ripetere la ResumeSaveOverdraftRecharge
                                                        break;
                                                    }
                                                    order.Status = newStatus;
                                                    if (newStatus == ConguagliOrdiniCommercialiStatuses.Completed || 
                                                        newStatus == ConguagliOrdiniCommercialiStatuses.Discounted)
                                                    {
                                                        // se stato Completed o Discounted ho finito
                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    break;
                                                }

                                            }
                                            break;

                                        case ConguagliOrdiniCommercialiStatuses.Discounted:
                                        case ConguagliOrdiniCommercialiStatuses.ToSendAgain:
                                            if ((DateTime.UtcNow - order.Data).Days >= daysToWait)
                                            {
                                                try
                                                {
                                                    // gestione blocco fatturazione.
                                                    var bloccoFatturazione = cloudRM.GetBloccoFatturazione(order.UserID, order.IDOrdineEccedenza);
                                                    if (bloccoFatturazione == true)
                                                    {
                                                        cloudM.UpdateConguagliOrdiniCommercialiStatus(
                                                                order.IDConguagliOrdiniCommerciali,
                                                                ConguagliOrdiniCommercialiStatuses.Completed,
                                                                null);
                                                        continue;
                                                    }

                                                    var billingNotesAndContractCode = cloudRM.GetBillingNotesAndContractCodes(order.UserID);

                                                    var setOrderDetailsRequest = new DTO.SetOrderDetailsRequest
                                                    {
                                                        BeginPeriod = order.InizioPeriodo,
                                                        EndPeriod = order.FinePeriodo,
                                                        ExpectedAmount = order.Eccedenza + order.Discount.GetValueOrDefault(),
                                                        OrderID = order.IDOrdineEccedenza.Value,
                                                        UserID = order.UserID,
                                                        BillingNotes = billingNotesAndContractCode?.BillingNotes ?? string.Empty,
                                                        ContractCode = billingNotesAndContractCode?.ContractCode ?? string.Empty
                                                    };

                                                    var tollerance = ConfigurationManager.AppSettings["SetOrderDetailsTollerance"].ToDecimal();

                                                    var setOrderDetailsResult = 
                                                        SetOrderDetailsHelper.SetOrderDetails(setOrderDetailsRequest, tollerance, 
                                                            cloudRM, technoCommRM, commRM);

                                                    string lastMsg = null;
                                                    if (setOrderDetailsResult.ExpectedAmount != null && 
                                                            setOrderDetailsResult.ExpectedAmount != setOrderDetailsResult.OrderTotalPrice)
                                                    {
                                                        lastMsg = $"WARNING: Ordine differs from Eccedenza: Order = {setOrderDetailsResult.OrderTotalPrice}, Eccedenza = {setOrderDetailsResult.ExpectedAmount}";
                                                    }

                                                    cloudM.SetFlagFatturaChiusura(order.IDOrdineEccedenza.Value,
                                                     flag: false);

                                                    cloudM.UpdateConguagliOrdiniCommercialiStatus(
                                                                order.IDConguagliOrdiniCommerciali,
                                                                ConguagliOrdiniCommercialiStatuses.Completed,
                                                                lastMsg);


                                                    cloudRM.SetCloudComputingC004(order.IDOrdineEccedenza.Value, setOrderDetailsResult.C004OrderDetails);

                                                }
                                                catch (WorkflowOperationException wex)
                                                    when (wex.MessageCode.Code == MessageCodesCloud.ERR_SETORDERDETAILS_EXPECTEDAMOUNT_DIFFERS_FROM_BILLINGREPORTSUM.Code)
                                                {
                                                    //SET Status Completed, LastMessage: Importo diverso dal consumi recuperate + dettagli di contesto
                                                    cloudM.UpdateConguagliOrdiniCommercialiStatus(
                                                        order.IDConguagliOrdiniCommerciali,
                                                        ConguagliOrdiniCommercialiStatuses.Completed,
                                                        wex.GetDescription());
                                                }
                                                catch (WorkflowOperationException wex)
                                                    when (wex.MessageCode.Code == MessageCodesCloud.ERR_SETORDERDETAILS_APIFATTURAZIONECLOUD_KO.Code)
                                                {
                                                    cloudM.UpdateConguagliOrdiniCommercialiStatus(
                                                                order.IDConguagliOrdiniCommerciali,
                                                                order.Status,
                                                                wex.GetDescription());
                                                }
                                                catch (Exception ex)
                                                {
                                                    //Se ERROR, SET LastMessage(NOT NULL)
                                                    cloudM.UpdateConguagliOrdiniCommercialiStatus(
                                                        order.IDConguagliOrdiniCommerciali,
                                                        order.Status,
                                                        ex.ToString());
                                                }

                                            }
                                            break;

                                    }
                                    break;
                            }

                            cloudM.UpdateConguagliOrdiniCommercialiLastUpdateDate(order.IDConguagliOrdiniCommerciali);
                        }
                    }

                    cloudState.SetInfoMessage(null);
                    cloudState.UpdateLastSyncDate(DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    cloudState.SetError(ex);
                    throw;
                }
            }
        }
    }
}

