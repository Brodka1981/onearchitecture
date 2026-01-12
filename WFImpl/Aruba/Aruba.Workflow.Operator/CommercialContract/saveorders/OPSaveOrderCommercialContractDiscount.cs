using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using System.Transactions;
using Aruba.Business.DTO;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPSaveOrderCommercialContractDiscount : OperationBase<DTO.CommercialContractOrdersToProcess, DTO.CommercialContractOrderFinalize, NullWorkflowOperationValidator<DTO.CommercialContractOrdersToProcess>>
    {

        private readonly CommercialContractHelpers commercialContractHelpers = new CommercialContractHelpers();

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSaveOrderCommercialContractDiscount(DTO.CommercialContractOrdersToProcess parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var result = new DTO.CommercialContractOrderFinalize();
                result.AssignedServices = new List<CommercialContractAssignedService>();
                result.OrderItems = new List<CommercialContractOrderItem>();
                result.OrderPayments = new List<CommercialContractOrderPayment>();
                result.ContractCode = Parameter.ContractCode;
                result.VersionId = Parameter.VersionId;
                result.Duration = Parameter.Duration;

                int customerId = Parameter.CustomerId;
                int loginId = Parameter.LoginId;

                var technorailModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                var technorailReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

                int? salesAreaId = commercialContractHelpers.GetCommercialContractSalesAreaId();

                using (var transation = new TransactionScope())
                {                    

                    var contractCurrentVersion = technorailReadModelInterface.GetCommercialContract(Parameter.ContractId, Parameter.VersionId);
                    Business.ReadModel.CommercialContractCalendarSpan ordersDuration = commercialContractHelpers.GetOrderDurationDay(contractCurrentVersion);


                    foreach (var order in Parameter.Orders.Where(o => o.Articles.Any()))
                    {
                        //Get master ArticleId
                        decimal? OrderIDArticle = GetOrderIDArticle(order);

                        //Insert Order
                        var paymentTypeId = !order.PaymentIsAnticipated ? order.PaymentTypeId.ToStringEx() : null;

                        var orderInsertedRes = technorailModelInterface.InsertOrder(new DTO.ArubaOrder()
                        {
                            ArticleID = OrderIDArticle.Value.ToInt(),
                            CustomerID = customerId,
                            IpAddress = (!string.IsNullOrEmpty(ClientIP)) ? ClientIP : "0.0.0.0",
                            OrderDate = DateTime.Now,
                            PaymentType = paymentTypeId,
                            RivAna = 230,
                            VatRateCode = Parameter.VatRateCode
                        });

                        var orderId = Convert.ToInt32(orderInsertedRes.ReturnValue);
                        if (orderId > 0)
                        {
                            order.OrderInserted = orderId;

                            foreach (var article in order.Articles)
                            {
                                //Set FuturePrice = Price as request
                                article.FuturePrice = article.Price;

                                var itemInsertedRes = technorailModelInterface.InsertItem(new ArubaOrderItem()
                                {
                                    AnagraphicCode = Parameter.AnagraphicCode,
                                    OrderID = orderId,
                                    ArticleID = article.ArticleID,
                                    SaleAreaID = salesAreaId,
                                    AnagFatID = customerId,
                                    Price = article.Price,
                                    FuturePrice = article.FuturePrice,
                                    Duration = article.Duration,
                                    Quantity = article.Quantity,
                                    LinkID = 0,
                                    Renew = article.IsRenew ? 1 : 0,
                                    OrderedPackageID = null,
                                    SaleTypeID = article.SalesTypeId,
                                    Description = article.ItemDescription,
                                    DismissFlag = false,
                                    EvadedFlag = false,
                                    InvoiceClosedFlag = false,
                                    LooseCreditFlag = false
                                });

                                if (itemInsertedRes.ReturnValue <= 0)
                                {
                                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_INSERT_ITEM_ORDER_FAILED.AddPar(itemInsertedRes.DescErrore));
                                }

                                result.OrderItems.Add(new CommercialContractOrderItem()
                                {
                                    CommContractsServicesItemsID = article.ServicesItemsId,
                                    IdItem = itemInsertedRes.ReturnValue,
                                    OrderId = orderId
                                });
                            }

                            //Set result
                            AddResult(result, orderId, order, ordersDuration);
                        }
                        else
                        {
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_INSERT_ORDER_FAILED.AddPar(orderInsertedRes.DescErrore));
                        }
                    }

                    transation.Complete();
                }
                
                Result = result;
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

        private DateTime? GetExpirationDate(DTO.CommercialContractServiceOrder order, Business.ReadModel.CommercialContractCalendarSpan ordersDuration)
        {
            DateTime? expirationDate = null;
            if (order.ServicesAssigned.Count() > 0)
            {
                if (!order.ServicesAssigned[0].ExpirationDate.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_DISCOUNT_ASSIGNEDSERVICE_EXPIRATIONDATE_NULL.AddPar(0));
                }

                //Renew or Upgrade
                expirationDate = order.ServicesAssigned[0].ExpirationDate;

                if (order.OrderType == DTO.Enums.CommContractsOrderType.Renew)
                {
                    if (ordersDuration.Days > 0)
                    {                        
                        if (ordersDuration.Months > 0) expirationDate = expirationDate.Value.AddMonths(ordersDuration.Months);
                        expirationDate = expirationDate.Value.AddDays(ordersDuration.Days);
                    }
                    else
                    {
                        expirationDate = expirationDate.Value.AddMonths(Parameter.Duration);
                    }
                }
            }
            else
            {
                //FirstPurchase
                expirationDate = DateTime.Now;
                expirationDate = expirationDate.Value.AddMonths(Parameter.Duration);
            }

            return expirationDate;
        }

        private void AddResult(CommercialContractOrderFinalize resultCollection, int result, DTO.CommercialContractServiceOrder order, Business.ReadModel.CommercialContractCalendarSpan ordersDuration)
        {
            CommercialContractAssignedService assignedService = resultCollection.AssignedServices.SingleOrDefault(service => service.CommContractServiceId == order.CommContractServiceId);

            if (assignedService == null)
            {
                resultCollection.AssignedServices.Add(new CommercialContractAssignedService()
                {
                    CommContractServiceId = order.CommContractServiceId,
                    ServiceType = order.ServiceType,
                    ServiceDescription = order.ServiceDescription,
                    ServiceId = 0,
                    ExpirationDate = GetExpirationDate(order, ordersDuration),
                    StatusId = 1,
                    OrdersInserted = new List<int> { result }
                });
            }
            else
            {
                assignedService.OrdersInserted.Add(result);
            }

            resultCollection.OrderPayments.Add(new CommercialContractOrderPayment
            {
                OrderId = result,
                PaymentTypeId = order.PaymentTypeId,
                IsAnticipated = order.PaymentIsAnticipated,
                TotalPrice = order.Articles.Sum(article => article.Price)
            });
        }

        private int? GetOrderIDArticle(DTO.CommercialContractServiceOrder order)
        {
            return order.ServiceArticleID;
        }

        public override void Reverse()
        {
            if (Result.AssignedServices != null)
            {
                var tecnorailInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                foreach (var orderId in Result.AssignedServices.SelectMany(s => s.OrdersInserted).Where(o => o > 0))
                {
                    tecnorailInterface.CancelOrderOperator(orderId);
                }
            }
        }
    }
}
