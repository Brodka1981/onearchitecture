using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Transactions;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud.WFOrder
{
    public class OPRephraseOrdersCloud : OperationBase<CloudRephraseOrdersRequest, RephraseOrdersCloudResponse, NullWorkflowOperationValidator<CloudRephraseOrdersRequest>>
    {
        private COMM_ReadModelInterface _commReadModel;
        private TECHNO_COMM_ModelInterface _technoCommModel;
        private TECHNO_CLOUD_ReadModelInterface _cloudReadModel;
        private TECHNO_CLOUD_ModelInterface _cloudModel;
        private TECHNO_COMM_ReadModelInterface _technoCommReadModel;
        private TECHNO_SERV_ReadModelInterface _technoServReadModel;


        public OPRephraseOrdersCloud(Business.DTO.CloudRephraseOrdersRequest parameter) : base(parameter)
        { }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        public override void Run()
        {
            RephraseOrdersCloudResponse response = new RephraseOrdersCloudResponse();

            try
            {
                _commReadModel = new COMM_ReadModelInterface(UserContext);
                _technoCommModel = new TECHNO_COMM_ModelInterface(UserContext);
                _technoCommReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                _cloudReadModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                _cloudModel = new TECHNO_CLOUD_ModelInterface(UserContext);
                _technoServReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);



                var tableNameLink = ConfigurationManager.AppSettings["Cloud.TableNameLink"];//  "CloudComputing"; 

                #region Init
                //Get VAT rate ID
                VatRateMOSS vat = _commReadModel.GetVatRateByCode(Parameter.VatRateCode);
                #endregion


                var orderResult = _cloudReadModel.GetOrdersIntranet(null, null, null, null, null, null, null, null, null, Parameter.VatNumber, null, null, null, null, null, null, null, null);

                // for each order rephrase if needed 
                // coupon paid orders should be skipped
                if (orderResult == null)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_REPHRASE_ORDERS_ADMIN_GET_CLOUD_ORDER.AddPar(Parameter.VatNumber));
                }

                if(orderResult.IntranetOrderList.Any())
                {
                    // a vat number may be associated to more than one login, same or different anagrafica
                    // hence ALL orders should be rephrased

                    var cloudComputings = orderResult.IntranetOrderList.Select(x => x.IDCloud).Distinct().ToList();
                    var anagraficaToUpdate = orderResult.IntranetOrderList.Select(x => x.IdAnagrafica).Distinct().ToList();
                    if (anagraficaToUpdate.Count > 1)
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_REPHRASE_ORDERS_ADMIN_INVALID_OPERATION.AddPar(String.Format("Multiple Anagrafica are involved [{0}]", string.Join(" - ", anagraficaToUpdate.Select(x => x.ToString().ToArray())))));
                    }

                    try
                    {
                        anagraficaToUpdate.ForEach(idAnagrafica =>
                        {
                            var res = _technoCommModel.UpdateOceanoAnagraficaVatRateValue(idAnagrafica, vat.VatRateCode);
                            response.LogInfo +=
                                string.Format(@"Call to OceanoTechnorailAnagrafica.AggiornaCustomerValidate for idAnagrafica '{3}' returned {{Value :{0}, ErrorNumebr : '{1}', ErrorDescription : {2}}} ",
                                    res.Value, res.ErrorNumber, res.ErrorDescription, idAnagrafica);
                        });
                    }
                    catch (Exception ex)
                    {
                        response.LogInfo +=
                            string.Format(@"Call to OceanoTechnorailAnagrafica.AggiornaCustomerValidate Exception {0} ", ex.ToString());
                    }


                    using (var transation = new TransactionScope())
                    {
                        cloudComputings.ForEach(cloudComputingId =>
                        {
                            var currentCloudComputingId = cloudComputingId;

                            var rephraseOrderEngine = new RephraseOrderEngine(_cloudModel, _cloudReadModel, _technoCommReadModel, _technoServReadModel, _technoCommModel, tableNameLink);

                            var cloudComputingService = _cloudReadModel.GetCloudComputingByServiceID(currentCloudComputingId);
                            
                          // NO COUPON
                          // ACTIVE
                          // NOT PROCESSED
                          // NOT WITH THE SAME VAT RATE (already rephrased)
                          var ordersToRephrase = orderResult.IntranetOrderList.Where(x => x.IDCloud == currentCloudComputingId && !x.IDCoupon.HasValue
                                                                     && x.StatoOrdine.HasValue && !new[] {12,21}.Contains(x.StatoOrdine.Value)
                                                                     && x.VatRate != vat.Rate).OrderBy(x => x.IDOrdine).ToList();


                            currentCloudComputingId = rephraseOrderEngine.GetCloudComputing(cloudComputingService);
                            
                            ordersToRephrase.ForEach(order =>
                            {
                                //Get the order 
                                var orderDetails = _cloudReadModel.GetOrderDetails(order.IDOrdine);
                                //Make new order

                                var newOrderID = rephraseOrderEngine.InsertOrder(orderDetails, vat.VatRateID);

                                var newAmount = order.ImportoRicarica - ExtractVAT(order.ImportoRicarica, vat.Rate);

                                rephraseOrderEngine.InsertCloudOrderDetails(orderDetails.OrderID, newOrderID, newAmount);

                                //Insert items and Recharge Details
                                rephraseOrderEngine.InsertOrderItemsAndRechargeDetails(orderDetails, newAmount, newOrderID, currentCloudComputingId);

                                rephraseOrderEngine.InsertCorrelationServiceData(cloudComputingService, currentCloudComputingId);

                                //Blank PaymentID on original order
                                rephraseOrderEngine.CleanUpRephrasedOrderPayment(orderDetails);

                                //Cancel original order
                                rephraseOrderEngine.CancelRephrasedOrder(orderDetails.OrderID);

                                // mapping cancelled order to rephrased order
                                rephraseOrderEngine.InsertCloudComputingRephrasedOrdersAssociation(order.IDOrdine, newOrderID, DateTime.Now, Parameter.Operator);

                                // adding final process descritption
                                rephraseOrderEngine.AddOrUpdateServiceNotes(currentCloudComputingId, order.IDOrdine, newOrderID, Parameter.Operator);

                                response.Orders.Add(new RephraseOrdersCloudResponseOrder
                                {
                                    CancelledOrder = order.IDOrdine,
                                    RephrasedOrder = newOrderID,
                                    Login = order.Login,
                                    ServiceID = order.IDCloud
                                });
                            });

                        });

                        transation.Complete();
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_POST_REPHRASE_ORDERS_ADMIN_GENERIC, e);
            }

            Result = response;
        }

        private decimal ExtractVAT(decimal amount, decimal vatRate)
        {
            return amount/(100 + vatRate)*vatRate;
        }

        public override void Reverse()
        { }
    }
}