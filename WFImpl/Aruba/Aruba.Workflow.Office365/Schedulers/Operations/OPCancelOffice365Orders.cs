using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPCancelOffice365Orders : OperationBase<WFCancelOffice365OrdersRequest, WFCancelOffice365OrdersResponse, NullWorkflowOperationValidator<WFCancelOffice365OrdersRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPCancelOffice365Orders(WFCancelOffice365OrdersRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                this.Result = new WFCancelOffice365OrdersResponse() { ProcessedOrders = new List<WFCancelOffice365OrdersResponseDetail>() };

                var techoReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var techoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                var expiredOrders = techoReadModelInterface.GetOrdersCreatedFromDays("ArubaDelivery.Office365Services", Parameter.DaysFromOrder);

                foreach (var orderToCancel in expiredOrders)
                {
                    var responseOrderProcessed = new WFCancelOffice365OrdersResponseDetail();
                    responseOrderProcessed.OrderId = orderToCancel;

                    try
                    {
                        var result = techoCommModelInterface.CancelOrder(orderToCancel);

                        if (result.ReturnValue == 1)
                        {
                            responseOrderProcessed.Success = true;
                        }
                        else
                        {
                            responseOrderProcessed.Success = false;
                            responseOrderProcessed.ErrorMessage = result.DescErrore;
                        }
                    }
                    catch (Exception ex)
                    {
                        responseOrderProcessed.Success = false;
                        responseOrderProcessed.ErrorMessage = string.Format("Exception: {0}", ex.ToString());
                    }

                    Result.ProcessedOrders.Add(responseOrderProcessed);
                }

                Result.SuccessCount = Result.ProcessedOrders.Count(o => o.Success == true);
                Result.FailedCount = Result.ProcessedOrders.Count(o => o.Success == false);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_CANCEL_OFFICE365_ORDERS_FAILED, e);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}