using Aruba.Business.ReadModel.AUTH;
using Aruba.Interfaces.Common.Extensions;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPSaveOrdersFirewall : OperationBase<List<DTO.MyDatacenterFirewallOrderInternal>, List<DTO.MyDatacenterStepResult>, NullWorkflowOperationValidator<List<DTO.MyDatacenterFirewallOrderInternal>>>
    {
        private const string SERVICE_TABLE_NAME = "ServerDedicatiFirewall";
        private readonly string productFamilyCode = ConfigurationManager.AppSettings["MYDC.Firewall.ProductFamilyCode"];
        private const int ORDER_ARTICLE_ID = 6193;
        private const int ORDER_RIVANA_ID = 230;

        private readonly TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private readonly TECHNO_SERV_ModelInterface _technoServModelInterface;

        private readonly COMM_ReadModelInterface _commReadModelInterface;
        private readonly TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;
        private readonly TECHNO_CLOUD_ReadModelInterface _technoCloudReadModelInterface;

        private readonly string _salesAreaName = ConfigurationManager.AppSettings["MYDC.SalesAreaName"];
        private int _salesAreaId;
        private MyDatacenterOrderHelper _orderHelper;
        private DbContextTransaction _currentTransaction;

        private List<ReadModel.Discount> currentPricelistAllDiscounts;

        /// <summary>
        /// Constructor used for standalone transaction. Use the other constructor if the operation is part of multiple transaction.
        /// </summary>
        //public OPSaveOrdersFirewall(List<DTO.MyDatacenterFirewallOrderInternal> parameter) : base(parameter)
        //{
        //    _technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
        //    _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);

        //    _commReadModelInterface = new COMM_ReadModelInterface(UserContext);
        //    _technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
        //    _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

        //    StartupOperations();

        //}

        /// <summary>
        /// Constructor used for multi transactions. Use the other constructor if the operation is a stendalone transaction.
        /// </summary>
        public OPSaveOrdersFirewall(List<DTO.MyDatacenterFirewallOrderInternal> parameter, TECHNO_COMM_ModelInterface technoCommModelInterface, TECHNO_SERV_ModelInterface technoServModelInterface,
                                                                                        TECHNO_COMM_ReadModelInterface technoCommReadModelInterface, TECHNO_SERV_ReadModelInterface technoServReadModelInterface,
                                                                                   DbContextTransaction currentTransaction = null    ) : base(parameter)
        {
            _technoCommModelInterface = technoCommModelInterface;
            _technoServModelInterface = technoServModelInterface;

            _commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            _technoCommReadModelInterface = technoCommReadModelInterface;
            _technoServReadModelInterface = technoServReadModelInterface;

            _technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            _currentTransaction = currentTransaction;

            StartupOperations();
        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
            //Nothing to do because everything is rolled back by the first step. (OPSaveOrdersServer)
            //added to handle wf for renew
            if (_currentTransaction != null)
            {
                try
                {
                    _currentTransaction.Rollback();
                }
                catch
                {
                    //here if step OPSetInvoiceData fails but transaction already commited
                }
                _currentTransaction.Dispose();
            }
        }

        public override void Run()
        {
            List<DTO.MyDatacenterStepResult> result = new List<DTO.MyDatacenterStepResult>();

            try
            {
                string vatRateCode = _orderHelper.GetVatRateCode(UserContext);

                //Cycling through orders
                foreach (DTO.MyDatacenterFirewallOrderInternal order in Parameter)
                {
                    var orderResult = new DTO.MyDatacenterStepResult();
                    DTO.OrderElement logProduct = null; //used only for log purposes
                    DTO.OrderElement requestedProduct = null;
                    DTO.ArubaOrderItem itemToInsert = null;

                    ReadModel.TechnorailArticleInfo article = null;
                    ReadModel.DedicatedServerFirewallDetailsInfo currentService = null;

                    List<ReadModel.DiscountApplied> discountsApplied = null;

                    int? anagraphicID = null;

                    //Trying to retrieve the anagraphicID:
                    anagraphicID = _orderHelper.GetCustomerID(order.LoginID);

                    //validating input:
                    if (!anagraphicID.HasValue)
                    {
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDANAGRAFICA_MISSING);
                    }

                    //validating input:
                    if (!order.IsExistingService)
                    {
                        if (order.OrderElements == null || order.OrderElements.Count == 0)
                        {
                            throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_NO_ORDERELEMENTS);
                        }
                        else if (order.OrderElements.Count != 1 || (order.OrderElements.Count == 1 && order.OrderElements.First().ParentElementNumber != null))
                        {
                            throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_TOO_MANY_ORDERELEMENTS);
                        }
                        requestedProduct = order.OrderElements.FirstOrDefault();

                        logProduct = requestedProduct;
                        article = _orderHelper.GetTechnorailArticle(requestedProduct.ProductCode);
                    }
                    else
                    {
                        //automatically getting the current article (renew as is)
                        currentService = _technoServReadModelInterface.GetDedicatedServerFirewallDetails(order.ServiceID.Value);
                        if (currentService == null)
                        {
                            throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(order.ServiceID.Value, ReadModel.Enums.MyDatacenterModuleType.Firewall));
                        }

                        //for invoice purpose
                        orderResult.ServiceName = currentService.Name;

                        //product is needed only in case of throwing error
                        logProduct = new DTO.OrderElement()
                        {
                            ProductCode = currentService.ProductCode
                        };

                        article = _orderHelper.GetTechnorailArticle(currentService.ArticleID);

                    }

                    int newOrderDuration = order.Duration;
                    decimal totalPrice = 0;
                    decimal totActivation = 0;
                    decimal totConguaglio = 0;
                    decimal oneMonthCost = 0;
                    if (article != null)
                    {
                        if (!article.RentPrice.HasValue)
                        {
                            throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_RENT_PRICE_MISSING.AddPar(article.ArticleId));
                        }

                        //insert Order
                        string paymentType = (order.PaymentID != null) ? order.PaymentID.ToString() : null;
                        var orderID = _orderHelper.InsertOrder(ORDER_ARTICLE_ID, anagraphicID.Value, paymentType, null, ClientIP, DateTime.Now, ORDER_RIVANA_ID, vatRateCode);

                        orderResult.OrderID = orderID;
                        orderResult.ModuleType = DTO.Enums.MyDatacenterModuleType.Firewall;
                       

                        //Defining if first purchase, upgrade, renewal or renewal+upgrade
                        if (order.IsExistingService)
                        {
                            //currentService must be already populated
                            orderResult.ServiceID = order.ServiceID.Value;
                            orderResult.ServiceName = currentService.Name;
                            orderResult.IDLogin = currentService.LoginID;

                            if (order.OrderElements != null)
                            {
                                //if passed an element: the requested product is different (upgrade)
                                requestedProduct = order.OrderElements.FirstOrDefault();
                            }

                            if (requestedProduct == null)
                            {
                                //renew as is
                                if (order.Duration > 0)
                                {
                                    //renewal
                                    decimal? futurePrice = null;
                                    if (currentService.FutureUnitPrice.HasValue)
                                    {
                                        totalPrice = currentService.FutureUnitPrice.Value * order.Duration;
                                        oneMonthCost = currentService.FutureUnitPrice.Value;
                                        futurePrice = totalPrice;
                                    }
                                    else
                                    {
                                        // Check if price is raised:
                                        if (article.RentPrice > currentService.UnitPrice)
                                        {
                                            // *** REPRICING PRODOTTO ESISTENTE *** //
                                            totalPrice = _orderHelper.CalculateTotalPriceWithAdjustment(article.RentPrice.Value, currentService.UnitPrice.Value, currentService.ExpiringDate.Value, order.Duration);
                                            //chiamato senza durata, mi restituisce solo il conguaglio
                                            totConguaglio = _orderHelper.CalculateTotalPriceWithAdjustment(article.RentPrice.Value, currentService.UnitPrice.Value, currentService.ExpiringDate.Value,0);
                                            oneMonthCost = article.RentPrice.Value;
                                            futurePrice = totalPrice;
                                        }
                                        else
                                        {
                                            totalPrice = article.RentPrice.Value * order.Duration;
                                            oneMonthCost = article.RentPrice.Value;
                                        }
                                        
                                    }

                                    //inserting order Item:
                                    itemToInsert = _orderHelper.GenerateItem(article.ArticleId, totalPrice, order.Duration, orderID, order.ServiceID.Value, anagraphicID.Value, _salesAreaId, SERVICE_TABLE_NAME, order.PaymentID, true, futurePrice);
                                    itemToInsert.ItemsID = _orderHelper.InsertOrderItem(itemToInsert);

                                }
                                else
                                {
                                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_INVALID_DURATION);
                                }
                            }
                            else
                            {
                                //upgrade: NOT NEEDED FOR FIREWALL
                                var requestedArticle = _orderHelper.GetTechnorailArticle(requestedProduct.ProductCode);

                                if (requestedArticle != null)
                                {
                                    if (!requestedArticle.RentPrice.HasValue)
                                    {
                                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_RENT_PRICE_MISSING.AddPar(requestedArticle.ArticleId));
                                    }

                                    //calculating price adjustment (price difference between the already purchased article and new article)
                                    if (!currentService.ExpiringDate.HasValue)
                                    {
                                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_EXPIRING_DATE_MISSING);
                                    }

                                    // CALCOLO DEL CONGUAGLIO:
                                    totalPrice = _orderHelper.CalculateTotalPriceWithAdjustment(requestedArticle.RentPrice.Value, article.RentPrice.Value, currentService.ExpiringDate.Value, order.Duration);
                                    //chiamato senza durata, mi restituisce solo il conguaglio
                                    totConguaglio = _orderHelper.CalculateTotalPriceWithAdjustment(requestedArticle.RentPrice.Value, article.RentPrice.Value, currentService.ExpiringDate.Value, 0);
                                    
                                    // montly total price
                                    oneMonthCost = requestedArticle.RentPrice.Value;

                                    //inserting order Item:
                                    itemToInsert = _orderHelper.GenerateItem(requestedArticle.ArticleId, totalPrice, order.Duration, orderID, order.ServiceID.Value, UserContext.IDAnagraficaTechnorail, _salesAreaId, SERVICE_TABLE_NAME, order.PaymentID, false, null);
                                    itemToInsert.ItemsID = _orderHelper.InsertOrderItem(itemToInsert);
                                }
                                else
                                {
                                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_PRODUCT_CODE_MAPPING_NOT_FOUND.AddPar(currentService.ArticleID));
                                }
                            }
                        }
                        else
                        {
                            //first purchase: creating new service
                            string itemName = string.Format("FW{0}", orderID);

                            int newServiceID = _technoServModelInterface.InsertNewMyDatacenterFirewall(article.ArticleId, itemName, null, UserContext.IDLoginTechnorail.Value, order.ModeSetting);

                            //if this Firewall first purchase order cames from a custom pricelist then we store the custom configuration pricelist code into just created service db record
                            if (order.FirstOrderPriceList != null && order.FirstOrderPriceList.IsCustom)
                            {
                                _technoServModelInterface.SetCustomPriceListConfigurationCodeToMyDatacenterService(newServiceID, order.FirstOrderPriceList.CustomConfigurationCode, DTO.Enums.MyDatacenterModuleType.Firewall);
                            }

                            //if the user who has purchased the service cames from Cloud then link his/her Cloud username to the service
                            var technorailReadInterface = new TECHNO_CLOUD_ReadModelInterface(null);
                            var aruUsername = UserContext.IsCloudUser() ? UserContext.ProviderLogin : technorailReadInterface.GetAruUsernameByLogin(UserContext.IDLoginTechnorail.Value);
                            if (!string.IsNullOrEmpty(aruUsername))
                            {
                                //REPLACE EMPTY CLOUDDCSUSERNAME
                                _technoServModelInterface.MyDatacenterUpdateServiceCloudDcsUsername(DTO.Enums.MyDatacenterModuleType.Firewall, newServiceID, aruUsername);
                            }

                            //for invoice purpose
                            orderResult.ServiceID = newServiceID;
                            orderResult.IDLogin = UserContext.IDLoginTechnorail.Value;
                            orderResult.ServiceName = itemName;

                            //calculate total price: rentPrice * duration + eventual activation cost
                            if (article.ActivationRentPrice.HasValue) { totActivation += article.ActivationRentPrice.Value; };
                            totalPrice = (article.RentPrice.Value * order.Duration) + (article.ActivationRentPrice.HasValue ? article.ActivationRentPrice.Value : 0);
                            oneMonthCost = article.RentPrice.Value;

                            //inserting order Item:
                            itemToInsert = _orderHelper.GenerateItem(article.ArticleId, totalPrice, order.Duration, orderID, orderResult.ServiceID.Value, UserContext.IDAnagraficaTechnorail, _salesAreaId, SERVICE_TABLE_NAME, order.PaymentID, false, null);
                            itemToInsert.ItemsID = _orderHelper.InsertOrderItem(itemToInsert);
                        }

                        //Apply discounts defined in ArubaCommSys.COMM_Discounts
                        {
                            //retrieve all active discounts from ArubaCommSys
                            if (order.IsExistingService)
                            {
                                currentPricelistAllDiscounts = _commReadModelInterface.GetAllActiveDiscounts("Aruba", currentService.PriceListCode);
                            }
                            else
                            {
                                currentPricelistAllDiscounts = _commReadModelInterface.GetAllActiveDiscounts("Aruba", order.FirstOrderPriceList?.Code);
                            }

                            if (currentPricelistAllDiscounts != null && currentPricelistAllDiscounts.Any())
                            {
                                //retrieve if exists discount based on percentage
                                ReadModel.DiscountOrder maxDiscountRateOnOrder = null;
                                if (order.OrderElements != null)
                                {
                                    maxDiscountRateOnOrder = _orderHelper.GetMaxDiscountRateOnOrder(currentPricelistAllDiscounts, new List<string>(order.OrderElements.Select(el => el.ProductCode).ToList()), order.Duration, null, order.IsExistingService);
                                }
                                else
                                {
                                    maxDiscountRateOnOrder = _orderHelper.GetMaxDiscountRateOnOrder(currentPricelistAllDiscounts, new List<string> { currentService.ProductCode }, order.Duration, null, order.IsExistingService);
                                }

                                //check and insert percentage discount
                                if (maxDiscountRateOnOrder != null)
                                {
                                    decimal discRateDiscount = 0;

                                    discRateDiscount = Math.Round(oneMonthCost * order.Duration * maxDiscountRateOnOrder?.DiscountRate ?? 0, 2, MidpointRounding.AwayFromZero);

                                    //insert percentage discount
                                    if (discRateDiscount > 0)
                                    {
                                        _orderHelper.InsertItemForDiscountOnOrder(orderID, orderResult.ServiceID.Value, order.CustomerID.Value, ref discountsApplied, maxDiscountRateOnOrder, discRateDiscount, order.IsExistingService ? 2 : 1);
                                    }
                                }
                            }
                        }

                        //Apply voucher (voucher discount is evalutaed at the end of the save order flow (see OPFinalizeOrder))
                        if (!string.IsNullOrWhiteSpace(order.VoucherCode))
                        {
                            var applyVoucherResult = _orderHelper.ApplyVoucher(UserContext, order.VoucherCode, orderID, productFamilyCode, itemToInsert, null, "2");
                            var totalVoucherDiscount = applyVoucherResult.TotalDiscountOrder;
                            if (totalVoucherDiscount > 0)
                            {
                                orderResult.VoucherDetails = new DTO.VoucherUsedDetails()
                                {
                                    TotalDiscountAmount = totalVoucherDiscount,
                                    VoucherCode = order.VoucherCode
                                };

                                orderResult.VoucherUsed = applyVoucherResult.VoucherUsed;
                            }
                        }

                        //currentService è valorizzato solo se è un rinnovo
                        if (currentService != null) { orderResult.ExpiringDate = currentService.ExpiringDate; }
                        var myDatacenterServiceCommercialInfo = _technoServReadModelInterface.GetMyDatacenterServiceCommercialInfo(orderResult.ServiceID.Value, ReadModel.Enums.MyDatacenterModuleType.Firewall);
                        orderResult.Duration = order.Duration;

                        //valorizing isRenewal
                        orderResult.IsRenewal = false;
                        if (order.ServiceID.HasValue) { orderResult.IsRenewal = order.ServiceID > 0; };

                        orderResult.ActivationAmount = totActivation;
                        orderResult.OrderVatValue = _commReadModelInterface.GetVatRateByCode(vatRateCode).Rate;
                        orderResult.TotalAmount = oneMonthCost;
                        orderResult.ConguaglioAmount = totConguaglio;
                        orderResult.ServiceArticleName = myDatacenterServiceCommercialInfo.ServiceDescription;

                        if (discountsApplied != null)
                        {
                            foreach (var disc in discountsApplied)
                            {
                                orderResult.DiscountAmount = (orderResult.DiscountAmount ?? 0) + disc.DiscountAmount;
                            };
                        }

                        result.Add(orderResult);
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_ARTICLEID_MAPPING_NOT_FOUND.AddPar(logProduct.ProductCode));
                    }
                }

                Result = result;
            }

            catch (WorkflowOperationException wex)
            {
                throw wex;
            }

            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_FAILED)
                {
                    SystemException = e
                };
            }
        }

        #region Private Functions
        private void StartupOperations()
        {
            _salesAreaId = _technoCommReadModelInterface.GetSalesAreaIdByName(_salesAreaName);
            _orderHelper = new MyDatacenterOrderHelper(_technoCommModelInterface, _technoCommReadModelInterface, _commReadModelInterface, _technoServReadModelInterface);
        }
        #endregion

    }

}
