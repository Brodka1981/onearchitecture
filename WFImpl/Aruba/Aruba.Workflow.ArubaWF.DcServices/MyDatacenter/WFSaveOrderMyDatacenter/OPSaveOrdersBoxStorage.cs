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
    public class OPSaveOrdersBoxStorage : OperationBase<List<DTO.MyDatacenterBoxStorageOrderInternal>, List<DTO.MyDatacenterStepResult>, NullWorkflowOperationValidator<List<DTO.MyDatacenterBoxStorageOrderInternal>>>
    {
        private const string SERVICE_TABLE_NAME = "ServerDedicatiBoxStorage";
        private readonly string productFamilyCode = ConfigurationManager.AppSettings["MYDC.BoxStorage.ProductFamilyCode"];
        private const int ORDER_ARTICLE_ID = 6866;
        private const int ORDER_RIVANA_ID = 230;

        private readonly TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private readonly TECHNO_SERV_ModelInterface _technoServModelInterface;

        private readonly COMM_ReadModelInterface _commReadModelInterface;
        private readonly TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;

        private readonly string _salesAreaName = ConfigurationManager.AppSettings["MYDC.SalesAreaName"];
        private int _salesAreaId;
        private MyDatacenterOrderHelper _orderHelper;
        DbContextTransaction _currentTransaction;

        private List<ReadModel.Discount> currentPricelistAllDiscounts;

        /// <summary>
        /// Constructor used for standalone transaction. Use the other constructor if the operation is part of multiple transaction.
        /// </summary>
        //public OPSaveOrdersBoxStorage(List<DTO.MyDatacenterBoxStorageOrderInternal> parameter) : base(parameter)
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
        public OPSaveOrdersBoxStorage(List<DTO.MyDatacenterBoxStorageOrderInternal> parameter, TECHNO_COMM_ModelInterface technoCommModelInterface, TECHNO_SERV_ModelInterface technoServModelInterface,
                                                                                        TECHNO_COMM_ReadModelInterface technoCommReadModelInterface, TECHNO_SERV_ReadModelInterface technoServReadModelInterface,
                                                                                        DbContextTransaction currentTransaction = null) : base(parameter)
        {
            _technoCommModelInterface = technoCommModelInterface;
            _technoServModelInterface = technoServModelInterface;

            _commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            _technoCommReadModelInterface = technoCommReadModelInterface;
            _technoServReadModelInterface = technoServReadModelInterface;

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
                //Get VatRate
                string vatRateCode = _orderHelper.GetVatRateCode(UserContext);

                //Cycling through orders
                foreach (DTO.MyDatacenterBoxStorageOrderInternal order in Parameter)
                {
                    var orderResult = new DTO.MyDatacenterStepResult();
                    DTO.OrderElement logProduct = null; //used only for log purposes
                    DTO.OrderElement requestedProduct = null;
                    DTO.ArubaOrderItem itemToInsert = null;

                    ReadModel.TechnorailArticleInfo article = null;
                    ReadModel.TechnorailArticleInfo requestedArticle = null;
                    ReadModel.DedicatedServerBoxStorageDetailsInfo currentService = null;

                    List<ReadModel.DiscountApplied> discountsApplied = null;

                    int newOrderDuration = order.Duration;
                    decimal totalPrice = 0;
                    decimal totActivation = 0;
                    decimal totConguaglio = 0;
                    decimal oneMonthCost = 0;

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
                        //mapping product to technorail article:
                        article = _orderHelper.GetTechnorailArticle(requestedProduct.ProductCode);
                    }
                    else
                    {
                        //automatically getting the current article (renew as is)
                        currentService = _technoServReadModelInterface.GetDedicatedServerBoxStorageDetails(order.ServiceID.Value);
                        if (currentService == null)
                        {
                            throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_INACTIVE.AddPar(order.ServiceID.Value, ReadModel.Enums.MyDatacenterModuleType.BoxStorage));
                        }

                        //for invoice purpose
                        orderResult.ServiceName = currentService.Name;

                        //product is needed only in case of throwing error
                        logProduct = new DTO.OrderElement()
                        {
                            ProductCode = currentService.ProductCode
                        };

                        //mapping product to technorail article:
                        article = _orderHelper.GetTechnorailArticle(currentService.ArticleID);

                    }


                    if (article != null)
                    {
                        if (!article.RentPrice.HasValue)
                        {
                            throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_RENT_PRICE_MISSING.AddPar(article.ArticleId));
                        }

                        //inserting order:
                        string paymentType = (order.PaymentID != null) ? order.PaymentID.ToString() : null;
                        var orderID = _orderHelper.InsertOrder(ORDER_ARTICLE_ID, anagraphicID.Value, paymentType, null, ClientIP, DateTime.Now, ORDER_RIVANA_ID, vatRateCode);

                        orderResult.OrderID = orderID;
                        orderResult.ModuleType = DTO.Enums.MyDatacenterModuleType.BoxStorage;


                        //Defining if first purchase, upgrade, renewal or renewal+upgrade
                        if (order.IsExistingService)
                        {
                            //currentService must be already populated
                            orderResult.ServiceID = order.ServiceID.Value;
                            orderResult.ServiceName = currentService.Name;
                            orderResult.IDLogin = currentService.LoginID;
                            if(order.OrderElements != null)
                            {
                                //if passed an element: the requested product is different (upgrade)
                                requestedProduct = order.OrderElements.FirstOrDefault();
                            }

                            if (requestedProduct == null || requestedProduct.ProductCode == currentService.ProductCode)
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
                                            totConguaglio = _orderHelper.CalculateTotalPriceWithAdjustment(article.RentPrice.Value, currentService.UnitPrice.Value, currentService.ExpiringDate.Value, 0);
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

                                    //enqueue a provisioning request to upgrade switch
                                    _technoServModelInterface.EnqueueMyDatacenterBoxStorageProvisioningRequest(order.ServiceID.Value, itemToInsert.ItemsID, DTO.Enums.DedicatedServerBoxStorageProvisioningType.RenewOrder);
                                }
                                else
                                {
                                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_INVALID_DURATION);
                                }
                            }
                            else
                            {
                                //renew + upgrade & only upgrade: check requested article
                                requestedArticle = _orderHelper.GetTechnorailArticle(requestedProduct.ProductCode);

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

                                    //avoids upgrade-only order for expired services. Renew + upgrade orders are allowed
                                    //TODO 10 ciro: SaveOrderWFs - ExpiringDate - occorre aggiungere in tutti i servizi MyDC il check per bloccare gli ordini di upgrade per servizi scaduti
                                    if (order.Duration <= 0 && currentService.ExpiringDate.Value.Date < DateTime.Now.Date) {
                                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SERVICE_EXPIRED_ORDER_NOT_ALLOWED.AddPar(order.ServiceID.Value, ReadModel.Enums.MyDatacenterModuleType.BoxStorage));
                                    }

                                    //avoids every upgrade orders if another valid upgrade order is pending (valid: paid, not cancelled, etc..)
                                    //TODO 10 ciro: SaveOrderWFs - HasPendingUpgrade - occorre aggiungere in tutti i servizi MyDC il check per bloccare gli ordini di upgrade in caso di altri ordini di upgrade non evasi
                                    if (currentService.HasUnevadedItems) {
                                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_UPGRADE_ORDER_NOT_ALLOWED.AddPar(order.ServiceID.Value, ReadModel.Enums.MyDatacenterModuleType.BoxStorage));
                                    }

                                    //avoids downgrade orders
                                    var bsf = new OPMyDatacenterBoxStorageProvisioning.BoxStorageFeatures(requestedArticle.ArticleId, _commReadModelInterface);
                                    var pfs = _commReadModelInterface.GetProductFeatures(currentService.ProductCode);
                                    var pfOldMaxAvailability = bsf.GetMaxAvailableStorageGB(pfs);
                                    var pfOldIncludeReplicaStatus = int.Parse(pfs.FirstOrDefault(pf => pf.ProductFeatureCode == OPMyDatacenterBoxStorageProvisioning.BoxStorageFeatures.INCLUDE_REPLICA)?.Value ?? "0") == 1 ? true : false;
                                    if (bsf.MaxAvailableStorageGB < pfOldMaxAvailability)
                                    {
                                        throw new Exception($"Invalid upgrade order - Size downgrade not allowed: new size value [{bsf.MaxAvailableStorageGB}] is lower than old one [{pfOldMaxAvailability}].");
                                    }
                                    else if (bsf.MaxAvailableStorageGB == pfOldMaxAvailability && bsf.IncludeReplica != pfOldIncludeReplicaStatus && bsf.IncludeReplica == false)
                                    {
                                        throw new Exception($"Invalid upgrade order - Replica downgrade not allowed.");
                                    }

                                    // CALCOLO DEL CONGUAGLIO:
                                    totalPrice = _orderHelper.CalculateTotalPriceWithAdjustment(requestedArticle.RentPrice.Value, article.RentPrice.Value, currentService.ExpiringDate.Value, order.Duration);
                                    //chiamato senza durata, mi restituisce solo il conguaglio
                                    totConguaglio = _orderHelper.CalculateTotalPriceWithAdjustment(requestedArticle.RentPrice.Value, article.RentPrice.Value, currentService.ExpiringDate.Value, 0);
                                    
                                    // montly total price
                                    oneMonthCost = requestedArticle.RentPrice.Value;

                                    var mounthToExpiration = _orderHelper.GetMissingMonthsToExpirationDate(currentService.ExpiringDate.Value);
                                    var insertedDuration = order.Duration + mounthToExpiration;

                                    //inserting order Item:
                                    itemToInsert = _orderHelper.GenerateItem(requestedArticle.ArticleId, totalPrice, insertedDuration, orderID, order.ServiceID.Value, UserContext.IDAnagraficaTechnorail, _salesAreaId, SERVICE_TABLE_NAME, order.PaymentID, false, null);
                                    itemToInsert.ItemsID = _orderHelper.InsertOrderItem(itemToInsert);

                                    //enqueue a provisioning request to renew and/or upgrade switch
                                    _technoServModelInterface.EnqueueMyDatacenterBoxStorageProvisioningRequest(order.ServiceID.Value, itemToInsert.ItemsID, (order.Duration > 0 ? DTO.Enums.DedicatedServerBoxStorageProvisioningType.RenewUpgradeOrder : DTO.Enums.DedicatedServerBoxStorageProvisioningType.UpgradeOrder), boxStorageCurrentExpiryDate: currentService.ExpiringDate);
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
                            string itemName = string.Format("SSU{0}", orderID);
                            var urlDomain = ConfigurationManager.AppSettings["BoxStorage.Provisioning.UrlDomain"];
                            string serviceUrl = string.Format("{0}.{1}", itemName, urlDomain ?? "");
                            int newServiceID = _technoServModelInterface.InsertNewMyDatacenterBoxStorage(article.ArticleId, itemName, null, UserContext.IDLoginTechnorail.Value, serviceUrl);

                            //if this smart storage first purchase order cames from a custom pricelist then we store the pricelist code into just created service db record
                            if (order.FirstOrderPriceList != null && order.FirstOrderPriceList.IsCustom)
                            {
                                _technoServModelInterface.SetCustomPriceListConfigurationCodeToMyDatacenterService(newServiceID, order.FirstOrderPriceList.CustomConfigurationCode, DTO.Enums.MyDatacenterModuleType.BoxStorage);
                            }

                            //if the user who has purchased the service cames from Cloud then link his/her Cloud username to the service
                            var technorailReadInterface = new TECHNO_CLOUD_ReadModelInterface(null);
                            var aruUsername = UserContext.IsCloudUser() ? UserContext.ProviderLogin : technorailReadInterface.GetAruUsernameByLogin(UserContext.IDLoginTechnorail.Value);
                            if (!string.IsNullOrEmpty(aruUsername))
                            {
                                //REPLACE EMPTY CLOUDDCSUSERNAME
                                _technoServModelInterface.MyDatacenterUpdateServiceCloudDcsUsername(DTO.Enums.MyDatacenterModuleType.BoxStorage, newServiceID, aruUsername);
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

                            //enqueue provisioning request
                            _technoServModelInterface.EnqueueMyDatacenterBoxStorageProvisioningRequest(orderResult.ServiceID.Value, itemToInsert.ItemsID, DTO.Enums.DedicatedServerBoxStorageProvisioningType.FirstOrder);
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

                        //var myDatacenterServiceCommercialInfo = _technoServReadModelInterface.GetMyDatacenterServiceCommercialInfo(orderResult.ServiceID.Value, ReadModel.Enums.MyDatacenterModuleType.BoxStorage);
                        var description = _commReadModelInterface.GetProductDescriptionFromTechnorailArticleId(requestedArticle?.ArticleId ?? article.ArticleId);
                        orderResult.Duration = order.Duration;

                        //valorizing isRenewal
                        orderResult.IsRenewal = false;
                        if (order.ServiceID.HasValue) { orderResult.IsRenewal = order.ServiceID > 0; };
                        
                        orderResult.ActivationAmount = totActivation;
                        orderResult.OrderVatValue = _commReadModelInterface.GetVatRateByCode(vatRateCode).Rate;
                        orderResult.TotalAmount = oneMonthCost;
                        orderResult.ConguaglioAmount = totConguaglio;
                        orderResult.ServiceArticleName = description; //myDatacenterServiceCommercialInfo.ServiceDescription;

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
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SAVEORDER_FAILED)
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
