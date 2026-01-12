using System;
using System.Configuration;
using System.Transactions;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud.WFOrder
{
    public class OPRephraseOrderCloud : OperationBase<DTO.CloudRephraseOrder, int, NullWorkflowOperationValidator<DTO.CloudRephraseOrder>>
    {
        private COMM_ReadModelInterface _commReadModel;
        private TECHNO_CLOUD_ReadModelInterface _cloudReadModel;
        private TECHNO_CLOUD_ModelInterface _cloudModel;
        private TECHNO_COMM_ReadModelInterface _technoCommReadModel;
        private TECHNO_SERV_ReadModelInterface _technoServReadModel;
        private TECHNO_COMM_ModelInterface _technoCommModel;

        public OPRephraseOrderCloud(DTO.CloudRephraseOrder parameter) : base(parameter)
        { }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        public override void Run()
        {
            try
            {
                _commReadModel = new COMM_ReadModelInterface(UserContext);
                _technoCommReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                _cloudReadModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                _cloudModel = new TECHNO_CLOUD_ModelInterface(UserContext);
                _technoServReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                _technoCommModel = new TECHNO_COMM_ModelInterface(UserContext);

                var tableNameLink = ConfigurationManager.AppSettings["Cloud.TableNameLink"];//  "CloudComputing"; 

                using (var transation = new TransactionScope())
                {
                    //Get the order 
                    var orderDetails = _cloudReadModel.GetOrderDetails(Parameter.OrderID);

                    var vatRateID = _commReadModel.GetVatRateByCode(Parameter.VatRateCode).VatRateID;

                    var rephraseOrderEngine = new RephraseOrderEngine(_cloudModel, _cloudReadModel, _technoCommReadModel, _technoServReadModel, _technoCommModel, tableNameLink);

                    var cloudComputingService = _cloudReadModel.GetCloudComputingByOrderID(orderDetails.OrderID);

                    var cloudComputingID = rephraseOrderEngine.GetCloudComputing(cloudComputingService);

                    var newOrderID = rephraseOrderEngine.InsertOrder(orderDetails, vatRateID);

                    rephraseOrderEngine.InsertCloudOrderDetails(orderDetails.OrderID, newOrderID, Parameter.Amount);

                    rephraseOrderEngine.InsertOrderItemsAndRechargeDetails(orderDetails, Parameter.Amount, newOrderID, cloudComputingID);

                    rephraseOrderEngine.InsertCorrelationServiceData(cloudComputingService, cloudComputingID);

                    rephraseOrderEngine.CleanUpRephrasedOrderPayment(orderDetails);

                    //Cancel original order
                    rephraseOrderEngine.CancelRephrasedOrder(orderDetails.OrderID);

                    // mapping canceled order to rephrased order
                    rephraseOrderEngine.InsertCloudComputingRephrasedOrdersAssociation(Parameter.OrderID, newOrderID, DateTime.Now, Parameter.Operator);

                    // adding final process description
                    rephraseOrderEngine.AddOrUpdateServiceNotes(cloudComputingService.IDCloudComputing, Parameter.OrderID, newOrderID, Parameter.Operator);

                    transation.Complete();

                    Result = newOrderID;
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_ACTIVATE_INTERNAL_FAILURE, e);
            }
        }

        public override void Reverse()
        { }
    }
}
