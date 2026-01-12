using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Data;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Business.DTO.Enums;

namespace Aruba.Workflow.Operator
{
    public class OPPrepareOrderCommercialContract : OperationBase<DTO.CommercialContractToProcess, DTO.CommercialContractOrdersToProcess, NullWorkflowOperationValidator<DTO.CommercialContractToProcess>>
    {
        private readonly CommercialContractHelpers commercialContractHelpers = new CommercialContractHelpers();
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPrepareOrderCommercialContract(DTO.CommercialContractToProcess parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var orders = new DTO.CommercialContractOrdersToProcess();
                orders.Orders = new List<DTO.CommercialContractServiceOrder>();

                //Get the complete detail of Contract
                var technorailReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var technorailCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                int minDaysToMonthRenew = ConfigurationManager.AppSettings.Get("order.minDaysToMounthRenew").ToInt(15);

                //Fix Contract
                technoCommModelInterface.FixCommercialContractInvalidData(Parameter.ContractCode);

                //Take version
                int? versionToTake = commercialContractHelpers.GetVersionOfContractForOrder(Parameter.ContractCode, Parameter.VersionId, Parameter.SavingType);

                //Take current version to process
                var currentContract = technorailReadModelInterface.GetCommercialContractDetail(Parameter.ContractCode, versionToTake);

                //Set root properties
                orders.CustomerId = currentContract.CustomerId;
                orders.ContractCode = currentContract.ContractCode;
                orders.ContractId = currentContract.Id;
                orders.LoginId = currentContract.LoginID;
                orders.Login = currentContract.Login;
                orders.VersionId = currentContract.VersionID;
                orders.Duration = commercialContractHelpers.GetOrderDuration(currentContract, minDaysToMonthRenew);
                orders.ActualNextRenewServiceDate = currentContract.NextRenewServiceDate;
                orders.IsEvadedConfiguration = currentContract.IsEvadedConfiguration;
                orders.FirstMultiOrder = !string.IsNullOrWhiteSpace(currentContract.FirstMultiorderCreated) ? currentContract.FirstMultiorderCreated.Trim() : "";
                orders.SendMailToCustomer = currentContract.SendMailToCustomer;
                orders.IsDummyContract = currentContract.IsDummyContract;
                orders.LastCommContractsVersionID = currentContract.LastCommContractsVersionID;

                //calcolo fatturazione parziale
                var contract = technorailReadModelInterface.GetCommercialContract(currentContract.Id, versionToTake);
                CommercialContractCalendarSpan ordersDuration = commercialContractHelpers.GetOrderDurationDay(contract);

                bool separateCosts = currentContract.PaymentTypeId != currentContract.OneTimePaymentTypeId;

                //Get VatRate
                var vatRateToUse = commReadModelInterface.GetVatRateForCustomer(currentContract.CustomerId.ToString());
                orders.VatRate = vatRateToUse.Rate;
                orders.VatRateCode = vatRateToUse.VatRateCode;

                //Assign new Multiorder
                orders.MultiOrder = technorailReadModelInterface.GetNewIdMultiOrdine();

                //Get and Set Anagraphic Code
                var anagraphicInfo = technorailCustReadModelInterface.GetAnagraficaDetails(orders.CustomerId);
                if (anagraphicInfo != null && anagraphicInfo.AnagraphicCode!=null)
                {
                    orders.AnagraphicCode = Convert.ToInt32(anagraphicInfo.AnagraphicCode);
                }

                //Set order by match upgrade with last version (last version could be null)
                foreach (var service in currentContract.Services)
                {
                    //Prepare the service order
                    if (Parameter.SavingType == CommContractsRequestSavingType.FirstOrder)
                    {
                        //First purchase
                        List<DTO.CommercialContractServiceOrder> filledOrders = FillOrderForNewService(service, currentContract, orders.Duration, service.Quantity.Value, CommContractsRequestSavingType.FirstOrder, separateCosts, ordersDuration);
                        orders.Orders.AddRange(filledOrders);
                    }
                    else if (Parameter.SavingType == CommContractsRequestSavingType.Upgrade)
                    {
                        var lastContract = technorailReadModelInterface.GetCommercialContractDetail(Parameter.ContractCode, currentContract.PrevCommContractsVersionID);

                        //Get missing months
                        int daysDelay = 1;
                        int adjustDuration = commercialContractHelpers.GetMissingMonthsToExpirationDate(currentContract.NextRenewServiceDate.Value, DateTime.Now, daysDelay);

                        //Upgrade
                        if (service.PrevCommContractsServicesID.HasValue)
                        {
                            //Service has changed, get differences and create the adjustment order
                            var oldService = lastContract.Services.FirstOrDefault(s => s.Id == service.PrevCommContractsServicesID.Value);
                            List<DTO.CommercialContractServiceOrder> filledOrders = FillOrderForChangedService(service, oldService, currentContract, adjustDuration, oldService.Quantity.Value, separateCosts, ordersDuration);
                            orders.Orders.AddRange(filledOrders);

                            //Service Quantity added
                            var serviceQuantityNew = service.Quantity.Value - oldService.Quantity.Value;
                            if (serviceQuantityNew > 0)
                            {
                                List<DTO.CommercialContractServiceOrder> filledOrdersNewAdded = FillOrderForNewService(service, currentContract, adjustDuration, serviceQuantityNew, CommContractsRequestSavingType.Upgrade, separateCosts, ordersDuration);
                                orders.Orders.AddRange(filledOrdersNewAdded);
                            }
                        }
                        else
                        {
                            //Service is new
                            List<DTO.CommercialContractServiceOrder> filledOrders = FillOrderForNewService(service, currentContract, adjustDuration, service.Quantity.Value, CommContractsRequestSavingType.Upgrade, separateCosts, ordersDuration);
                            orders.Orders.AddRange(filledOrders);
                        }
                    }
                    else if (Parameter.SavingType == CommContractsRequestSavingType.Renew || Parameter.SavingType == CommContractsRequestSavingType.ForcedRenew)
                    {
                        //Renew (the last evaded)
                        List<DTO.CommercialContractServiceOrder> filledOrders = FillOrderForExistingService(service, currentContract, orders.Duration, ordersDuration);
                        orders.Orders.AddRange(filledOrders);
                    }
                }

                //Set all SalesTypeId
                foreach (var order in orders.Orders)
                {
                    foreach (var article in order.Articles)
                    {
                        article.SalesTypeId = commercialContractHelpers.GetCommercialContractSalesTypeId(order.ServiceType, order.OrderType, article.IsUnaTantum);
                    }
                }

                //Only for Upgrade where total price is < 0
                //remove all discount articles
                //remains article set price to 0
                if (Parameter.SavingType == CommContractsRequestSavingType.Upgrade)
                {
                    FixOrdersForUpgrade(orders);
                }

                Result = orders;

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

        private void FixOrdersForUpgrade(DTO.CommercialContractOrdersToProcess orders)
        {
            var totalPrice = orders.Orders.Sum(o => o.Articles.Sum(a => a.Price));

            if (totalPrice < 0)
            {
                foreach (var order in orders.Orders)
                {
                    order.Articles.ForEach(a => a.Price = 0);
                }

                orders.Orders.RemoveAll(o => o.Articles.Count <= 0);
            }
        }

        //------------------------------------------------------------------------------------------------
        //--------------------------------Filler orders---------------------------------------------------
        //------------------------------------------------------------------------------------------------

        //Fill order for PurchaseWithAdjustment
        private List<DTO.CommercialContractServiceOrder> FillOrderForChangedService(CommercialContractServiceDetail service, CommercialContractServiceDetail oldService, CommercialContractDetail contract, int duration, int serviceQuantity, bool separateCosts, CommercialContractCalendarSpan ordersDuration)
        {
            var recurringCostsItems = new List<DTO.CommercialContractServiceOrderItem>();
            var oneTimeCostsItems = new List<DTO.CommercialContractServiceOrderItem>();

            var daysOfMonth = 0;
            if (contract.NextRenewServiceDate.HasValue)
            {
                DateTime newNextRenewServiceDate = contract.NextRenewServiceDate.Value.AddMonths(ordersDuration.Months);
                daysOfMonth = ordersDuration.Days <= 0 ? 0 : DateTime.DaysInMonth(newNextRenewServiceDate.Year, newNextRenewServiceDate.Month);
            }

            foreach (var item in service.ServiceItems.Where(si => si.IsBaseConfig == false))
            {
                //Try to find old item
                CommercialContractServiceItemDetail oldItem = null;
                if (item.PrevCommContractsServicesItemsID.HasValue)
                {
                    oldItem = oldService.ServiceItems.FirstOrDefault(si => si.Id == item.PrevCommContractsServicesItemsID);
                }

                //Make differences (handled oldItem=null)
                int quantity = item.Quantity - (oldItem!=null ? oldItem.Quantity : 0);
                decimal priceMontly = item.PriceMonthly.GetValueOrDefault(0) - (oldItem != null ? oldItem.PriceMonthly.GetValueOrDefault(0) : 0);
                decimal priceOneTime = item.PriceOneTime.GetValueOrDefault(0) - (oldItem != null ? oldItem.PriceOneTime.GetValueOrDefault(0) : 0);

                bool canProcessAdditionalOneTimeItem = true;

                if (oldItem == null)
                {
                    //If is a dicount article with MontlyPrice = 0 don't insert
                    if (!item.IsDiscountArticle || (item.IsDiscountArticle && priceMontly > 0))
                    {
                        //New item
                        var itemToInsert = new DTO.CommercialContractServiceOrderItem();
                        itemToInsert.ServicesItemsId = item.Id;
                        itemToInsert.Description = item.ArticleDes;

                        itemToInsert.FuturePrice = null;
                        itemToInsert.IsRenew = false;
                        itemToInsert.IsDiscount = item.IsDiscountArticle;

                        itemToInsert.IsBundle = item.IsBundle;
                        itemToInsert.ArticleID = item.ArticleID.Value;
                        itemToInsert.Quantity = quantity;
                        itemToInsert.IsMasterServiceArticle = item.IsMasterServiceArticle;
                        itemToInsert.CategoryID = item.CategoryId;
                        itemToInsert.SubCategoryID = item.SubcategoryId;
                        itemToInsert.IsUnaTantum = false;

                        // if has only one time price
                        if (priceOneTime > 0 && priceMontly == 0)
                        {
                            itemToInsert.Duration = 0;
                            itemToInsert.Price = priceOneTime * (item.IsDiscountArticle ? -1 : 1);
                            canProcessAdditionalOneTimeItem = false;

                            oneTimeCostsItems.Add(itemToInsert);
                        }
                        else
                        {
                            if(duration <= 0)
                            {
                                //If contract is expired
                                itemToInsert.Duration = 1;
                                itemToInsert.Price = 0;
                            }
                            else
                            {

                                if (ordersDuration.Days > 0 && daysOfMonth > 0)
                                {
                                    int newDuration = 0;
                                    decimal newPrice = 0;

                                    if (ordersDuration.Months > 0)
                                    {
                                        newDuration = ordersDuration.Months;
                                        newPrice = ((priceMontly * ordersDuration.Months) * (item.IsDiscountArticle ? -1 : 1));
                                    }

                                    itemToInsert.Duration = newDuration + 1;
                                    itemToInsert.Price = newPrice + ((priceMontly / daysOfMonth * (ordersDuration.Days)) * (item.IsDiscountArticle ? -1 : 1));
                                }
                                else
                                {
                                    itemToInsert.Duration = duration;
                                    itemToInsert.Price = (priceMontly) * (duration) * (item.IsDiscountArticle ? -1 : 1);
                                }
                            }

                            canProcessAdditionalOneTimeItem = true;

                            recurringCostsItems.Add(itemToInsert);
                        }
                    }
                }
                else
                {
                    //Differences with old, each create new Order Item
                    if (quantity > 0 || priceMontly > 0)
                    {
                        var itemToInsert = new DTO.CommercialContractServiceOrderItem();
                        itemToInsert.ServicesItemsId = item.Id;
                        itemToInsert.Description = item.ArticleDes;

                        itemToInsert.FuturePrice = null;
                        itemToInsert.IsRenew = false;
                        itemToInsert.IsDiscount = item.IsDiscountArticle;

                        itemToInsert.IsBundle = item.IsBundle;
                        itemToInsert.ArticleID = item.ArticleID.Value;
                        itemToInsert.Quantity = quantity;
                        itemToInsert.IsMasterServiceArticle = item.IsMasterServiceArticle;
                        itemToInsert.CategoryID = item.CategoryId;
                        itemToInsert.SubCategoryID = item.SubcategoryId;
                        itemToInsert.IsUnaTantum = false;

                        // if has only one time price
                        if (priceOneTime > 0 && priceMontly == 0)
                        {
                            itemToInsert.Duration = 0;
                            itemToInsert.Price = priceOneTime * (item.IsDiscountArticle ? -1 : 1);
                            canProcessAdditionalOneTimeItem = false;

                            oneTimeCostsItems.Add(itemToInsert);
                        }
                        else
                        {
                            if(duration <= 0)
                            {
                                //If contract is expired
                                itemToInsert.Duration = 1;
                                itemToInsert.Price = 0;
                            }
                            else
                            {
                                itemToInsert.Duration = duration;
                                itemToInsert.Price = (priceMontly) * (duration) * (item.IsDiscountArticle ? -1 : 1);
                            }
                            canProcessAdditionalOneTimeItem = true;

                            recurringCostsItems.Add(itemToInsert);
                        }
                    }
                }

                //insert article for OneTimeArticle
                if (canProcessAdditionalOneTimeItem && priceOneTime > 0)
                {
                    var oneTimePaymentArticle = commercialContractHelpers.FindCorrelationArticleOfType(item.ArticleID, item.CategoryId, item.SubcategoryId, item.IsDiscountArticle, (CommContractsServiceType)service.ServiceType, CommContractsArticleType.OneTimePayment);
                    var oneTimePaymentArticleId = oneTimePaymentArticle != null && oneTimePaymentArticle.CorrelationArticleID.HasValue ? oneTimePaymentArticle.CorrelationArticleID : item.ArticleID;
                    var oneTimePaymentArticleDes = oneTimePaymentArticle != null && !string.IsNullOrWhiteSpace(oneTimePaymentArticle.CorrelationArticleDes) ? oneTimePaymentArticle.CorrelationArticleDes : item.ArticleDes;
                    var descriptionOneTimeItem = oneTimePaymentArticleDes + " - " + item.ArticleDes;

                    var itemOneTimePaymentToInsert = new DTO.CommercialContractServiceOrderItem();
                    itemOneTimePaymentToInsert.ServicesItemsId = item.Id;
                    itemOneTimePaymentToInsert.Duration = 0;
                    itemOneTimePaymentToInsert.IsRenew = false;
                    itemOneTimePaymentToInsert.Price = priceOneTime * (item.IsDiscountArticle ? -1 : 1);
                    itemOneTimePaymentToInsert.IsDiscount = item.IsDiscountArticle;
                    itemOneTimePaymentToInsert.ArticleID = oneTimePaymentArticleId.Value ;
                    itemOneTimePaymentToInsert.Description = descriptionOneTimeItem;
                    itemOneTimePaymentToInsert.ItemDescription = descriptionOneTimeItem;
                    itemOneTimePaymentToInsert.Quantity = 1;
                    itemOneTimePaymentToInsert.CategoryID = null;
                    itemOneTimePaymentToInsert.SubCategoryID = null;
                    itemOneTimePaymentToInsert.IsUnaTantum = true;

                    oneTimeCostsItems.Add(itemOneTimePaymentToInsert);
                }
            }

            var orders = new List<DTO.CommercialContractServiceOrder>();

            if (!separateCosts || recurringCostsItems.Any())
            {
                var firstOrder = new DTO.CommercialContractServiceOrder(service.Id)
                {
                    ServiceArticleID = service.ServiceArticleID,
                    ServiceType = (CommContractsServiceType)service.ServiceType,
                    ServiceName = service.ServiceArticleDes,
                    ServiceDescription = service.Description,
                    ServiceQuantity = serviceQuantity,
                    IsCustom=service.IsCustom,
                    OrderType = CommContractsOrderType.Upgrade,
                    ServicesAssigned = service.ServicesAssigned.Select(s => new DTO.CommercialContractAssignedService()
                    {
                        CommContractServiceId = service.Id,
                        ServiceType = (CommContractsServiceType)service.ServiceType,
                        ServiceDescription = service.Description,
                        ExpirationDate = s.ExpirationDate,
                        ServiceId = s.ServiceID,
                        StatusId = s.StatusID ?? 0
                    }).ToList(),
                    PaymentTypeId = contract.PaymentTypeId,
                    PaymentIsAnticipated = contract.PaymentTermIsAnticipated ?? false
                };

                firstOrder.Articles.AddRange(recurringCostsItems);
                if (!separateCosts)
                {
                    firstOrder.Articles.AddRange(oneTimeCostsItems);
                }

                orders.Add(firstOrder);
            }

            if (separateCosts && oneTimeCostsItems.Any())
            {
                var secondOrder = new DTO.CommercialContractServiceOrder(service.Id)
                {
                    ServiceArticleID = service.ServiceArticleID,
                    ServiceType = (CommContractsServiceType)service.ServiceType,
                    ServiceName = service.ServiceArticleDes,
                    ServiceDescription = service.Description,
                    ServiceQuantity = serviceQuantity,
                    IsCustom=service.IsCustom,
                    OrderType = CommContractsOrderType.Upgrade,
                    ServicesAssigned = service.ServicesAssigned.Select(s => new DTO.CommercialContractAssignedService()
                    {
                        CommContractServiceId = service.Id,
                        ServiceType = (CommContractsServiceType)service.ServiceType,
                        ServiceDescription = service.Description,
                        ExpirationDate = s.ExpirationDate,
                        ServiceId = s.ServiceID,
                        StatusId = s.StatusID ?? 0
                    }).ToList(),
                    PaymentTypeId = contract.OneTimePaymentTypeId,
                    PaymentIsAnticipated = contract.OneTimePaymentTermIsAnticipated ?? false
                };

                secondOrder.Articles.AddRange(oneTimeCostsItems);

                orders.Add(secondOrder);
            }

            return orders;
        }

        //Fill order for FirstPurchase
        private List<DTO.CommercialContractServiceOrder> FillOrderForNewService(CommercialContractServiceDetail service, CommercialContractDetail contract, int duration, int serviceQuantity, CommContractsRequestSavingType orderSavingType, bool separateCosts, CommercialContractCalendarSpan ordersDuration)
        {
            var recurringCostsItems = new List<DTO.CommercialContractServiceOrderItem>();
            var oneTimeCostsItems = new List<DTO.CommercialContractServiceOrderItem>();

            var daysOfMonth = 0;
            if (contract.NextRenewServiceDate.HasValue)
            {
                DateTime newNextRenewServiceDate = contract.NextRenewServiceDate.Value.AddMonths(ordersDuration.Months);
                daysOfMonth = ordersDuration.Days <= 0 ? 0 : DateTime.DaysInMonth(newNextRenewServiceDate.Year, newNextRenewServiceDate.Month);
            }

            foreach (var item in service.ServiceItems.Where(si => si.IsBaseConfig == false))
            {
                bool canProcessAdditionalOneTimeItem = true;

                //If is a dicount article with MontlyPrice = 0 don't insert
                if (!item.IsDiscountArticle || (item.IsDiscountArticle && item.PriceMonthly > 0))
                {
                    var itemToInsert = new DTO.CommercialContractServiceOrderItem();
                    itemToInsert.ServicesItemsId = item.Id;
                    itemToInsert.Description = item.ArticleDes;

                    itemToInsert.FuturePrice = null;
                    itemToInsert.IsRenew = false;
                    itemToInsert.IsDiscount = item.IsDiscountArticle;

                    itemToInsert.IsBundle = item.IsBundle;
                    itemToInsert.ArticleID = item.ArticleID.Value;
                    itemToInsert.Quantity = item.Quantity;
                    itemToInsert.IsMasterServiceArticle = item.IsMasterServiceArticle;
                    itemToInsert.CategoryID = item.CategoryId;
                    itemToInsert.SubCategoryID = item.SubcategoryId;
                    itemToInsert.IsUnaTantum = false;

                    // if has only one time price
                    if (item.PriceOneTime.GetValueOrDefault() > 0 && item.PriceMonthly.GetValueOrDefault() == 0)
                    {
                        itemToInsert.Duration = 0;
                        itemToInsert.Price = ((item.PriceOneTime ?? 0) * (item.IsDiscountArticle ? -1 : 1));
                        canProcessAdditionalOneTimeItem = false;

                        oneTimeCostsItems.Add(itemToInsert);
                    }
                    else
                    {
                        if (ordersDuration.Days > 0 && daysOfMonth > 0)
                        {
                            int newDuration = 0;
                            decimal newPrice = 0;

                            if (ordersDuration.Months > 0) {
                                newDuration = ordersDuration.Months;
                                newPrice = (((item.PriceMonthly ?? 0) * ordersDuration.Months) * (item.IsDiscountArticle ? -1 : 1));
                            } 

                            itemToInsert.Duration = newDuration + 1;
                            itemToInsert.Price = newPrice + (((item.PriceMonthly ?? 0)/ daysOfMonth * (ordersDuration.Days)) * (item.IsDiscountArticle ? -1 : 1));

                        } else { 

                            if (orderSavingType == CommContractsRequestSavingType.Upgrade && duration <= 0)
                            {
                                //If contract is expired
                                itemToInsert.Duration = 1;
                                itemToInsert.Price = 0;
                            }
                            else
                            {
                                itemToInsert.Duration = duration;
                                itemToInsert.Price = ((item.PriceMonthly ?? 0) * (duration) * (item.IsDiscountArticle ? -1 : 1));
                            }
                        }

                        canProcessAdditionalOneTimeItem = true;

                        recurringCostsItems.Add(itemToInsert);
                    }
                }

                //insert article for OneTimeArticle
                if (canProcessAdditionalOneTimeItem && item.PriceOneTime.HasValue && item.PriceOneTime.Value>0) {

                    var oneTimePaymentArticle = commercialContractHelpers.FindCorrelationArticleOfType(item.ArticleID, item.CategoryId, item.SubcategoryId, item.IsDiscountArticle, (CommContractsServiceType)service.ServiceType, CommContractsArticleType.OneTimePayment);
                    var oneTimePaymentArticleId = oneTimePaymentArticle != null && oneTimePaymentArticle.CorrelationArticleID.HasValue ? oneTimePaymentArticle.CorrelationArticleID : item.ArticleID;
                    var oneTimePaymentArticleDes = oneTimePaymentArticle != null && !string.IsNullOrWhiteSpace(oneTimePaymentArticle.CorrelationArticleDes) ? oneTimePaymentArticle.CorrelationArticleDes : item.ArticleDes;
                    var descriptionOneTimeItem = oneTimePaymentArticleDes + " - " + item.ArticleDes;

                    var itemOneTimePaymentToInsert = new DTO.CommercialContractServiceOrderItem();
                    itemOneTimePaymentToInsert.ServicesItemsId = item.Id;
                    itemOneTimePaymentToInsert.Duration = 0;
                    itemOneTimePaymentToInsert.IsRenew = false;
                    itemOneTimePaymentToInsert.IsDiscount = item.IsDiscountArticle;
                    itemOneTimePaymentToInsert.Price = ((item.PriceOneTime ?? 0) * (item.IsDiscountArticle ? -1 : 1));
                    itemOneTimePaymentToInsert.ArticleID = oneTimePaymentArticleId.Value;
                    itemOneTimePaymentToInsert.Description = descriptionOneTimeItem;
                    itemOneTimePaymentToInsert.ItemDescription = descriptionOneTimeItem;
                    itemOneTimePaymentToInsert.Quantity = 1;
                    itemOneTimePaymentToInsert.CategoryID = null;
                    itemOneTimePaymentToInsert.SubCategoryID = null;
                    itemOneTimePaymentToInsert.IsUnaTantum = true;

                    oneTimeCostsItems.Add(itemOneTimePaymentToInsert);
                }
            }

            var orders = new List<DTO.CommercialContractServiceOrder>();

            if (!separateCosts || recurringCostsItems.Any())
            {
                var firstOrder = new DTO.CommercialContractServiceOrder(service.Id)
                {
                    ServiceArticleID = service.ServiceArticleID,
                    ServiceType = (CommContractsServiceType)service.ServiceType,
                    ServiceQuantity = serviceQuantity,
                    ServiceName = service.ServiceArticleDes,
                    ServiceDescription = service.Description,
                    IsCustom=service.IsCustom,
                    OrderType = CommContractsOrderType.FirstPurchase,
                    ServicesAssigned = service.ServicesAssigned.Select(s => new DTO.CommercialContractAssignedService()
                    {
                        CommContractServiceId = service.Id,
                        ServiceType = (CommContractsServiceType)service.ServiceType,
                        ServiceDescription = service.Description,
                        ExpirationDate = s.ExpirationDate,
                        ServiceId = s.ServiceID,
                        StatusId = s.StatusID ?? 0
                    }).ToList(),
                    PaymentTypeId = contract.PaymentTypeId,
                    PaymentIsAnticipated = contract.PaymentTermIsAnticipated ?? false
                };

                firstOrder.Articles.AddRange(recurringCostsItems);
                if (!separateCosts)
                {
                    firstOrder.Articles.AddRange(oneTimeCostsItems);
                }

                orders.Add(firstOrder);
            }

            if (separateCosts && oneTimeCostsItems.Any())
            {
                var secondOrder = new DTO.CommercialContractServiceOrder(service.Id)
                {
                    ServiceArticleID = service.ServiceArticleID,
                    ServiceType = (CommContractsServiceType)service.ServiceType,
                    ServiceQuantity = serviceQuantity,
                    ServiceName = service.ServiceArticleDes,
                    ServiceDescription = service.Description,
                    IsCustom=service.IsCustom,
                    OrderType = CommContractsOrderType.FirstPurchase,
                    ServicesAssigned = service.ServicesAssigned.Select(s => new DTO.CommercialContractAssignedService()
                    {
                        CommContractServiceId = service.Id,
                        ServiceType = (CommContractsServiceType)service.ServiceType,
                        ServiceDescription = service.Description,
                        ExpirationDate = s.ExpirationDate,
                        ServiceId = s.ServiceID,
                        StatusId = s.StatusID ?? 0
                    }).ToList(),
                    PaymentTypeId = contract.OneTimePaymentTypeId,
                    PaymentIsAnticipated = contract.OneTimePaymentTermIsAnticipated ?? false
                };

                secondOrder.Articles.AddRange(oneTimeCostsItems);

                orders.Add(secondOrder);
            }

            return orders;
        }

        //Fill order for Renew
        private List<DTO.CommercialContractServiceOrder> FillOrderForExistingService(CommercialContractServiceDetail service, CommercialContractDetail contract, int duration, CommercialContractCalendarSpan ordersDuration)
        {
            var orders = new List<DTO.CommercialContractServiceOrder>();

            var daysOfMonth = 0;
            if (contract.NextRenewServiceDate.HasValue)
            {
                DateTime newNextRenewServiceDate = contract.NextRenewServiceDate.Value.AddMonths(ordersDuration.Months);
                daysOfMonth = ordersDuration.Days <= 0 ? 0 : DateTime.DaysInMonth(newNextRenewServiceDate.Year, newNextRenewServiceDate.Month);
            }

            if (service.EvadedQuantity == 0)
                return orders;

            var order = new DTO.CommercialContractServiceOrder(service.Id);

            order.ServiceArticleID = service.ServiceArticleID;
            order.ServiceType = (DTO.Enums.CommContractsServiceType)service.ServiceType;
            order.ServiceQuantity = 1; // service.EvadedQuantity; per maggiore sicurezza si limita ad 1, tanto per ora il servizio se evaso ha qta 1
            order.ServiceName = service.ServiceArticleDes;
            order.ServiceDescription = service.Description;
            order.IsCustom = service.IsCustom;
            order.OrderType = CommContractsOrderType.Renew;

            order.ServicesAssigned = service.ServicesAssigned.Select(s => new DTO.CommercialContractAssignedService()
            {
                CommContractServiceId = service.Id,
                ServiceType = (CommContractsServiceType)service.ServiceType,
                ServiceDescription = service.Description,
                ExpirationDate = s.ExpirationDate,
                ServiceId = s.ServiceID,
                StatusId = s.StatusID ?? 0
            }).ToList();

            order.PaymentTypeId = contract.PaymentTypeId;
            order.PaymentIsAnticipated = contract.PaymentTermIsAnticipated ?? false;

            var items = new List<DTO.CommercialContractServiceOrderItem>();
            foreach (var item in service.ServiceItems.Where(si => si.IsBaseConfig == false && si.EvadedQuantity > 0))
            {

                if (item.IsDiscountArticle && item.PriceMonthly.GetValueOrDefault(0) == 0)
                {
                    continue;
                }

                // if has only one time price
                if (item.PriceOneTime.GetValueOrDefault() > 0 && item.PriceMonthly.GetValueOrDefault() == 0)
                {
                    continue;
                }

                var itemToInsert = new DTO.CommercialContractServiceOrderItem();
                itemToInsert.ServicesItemsId = item.Id;
                itemToInsert.Description = item.ArticleDes;
                itemToInsert.Duration = duration;
                itemToInsert.FuturePrice = null;
                itemToInsert.IsRenew = true;
                itemToInsert.IsDiscount = item.IsDiscountArticle;

                if (ordersDuration.Days > 0 && daysOfMonth > 0)
                {
                    int newDuration = 0;
                    decimal newPrice = 0;

                    if (ordersDuration.Months > 0)
                    {
                        newDuration = ordersDuration.Months;
                        newPrice = ((item.EvadedPrice * ordersDuration.Months) * (item.IsDiscountArticle ? -1 : 1));
                    }

                    itemToInsert.Duration = newDuration + 1;
                    itemToInsert.Price = newPrice + ((item.EvadedPrice / daysOfMonth * (ordersDuration.Days)) * (item.IsDiscountArticle ? -1 : 1));
                }
                else
                {
                    itemToInsert.Price = (item.EvadedPrice) * (duration) * (item.IsDiscountArticle ? -1 : 1);
                }  
                      
                itemToInsert.IsBundle = item.IsBundle;
                itemToInsert.ArticleID = item.ArticleID.Value;
                itemToInsert.Quantity = item.EvadedQuantity;
                itemToInsert.IsMasterServiceArticle = item.IsMasterServiceArticle;
                itemToInsert.CategoryID = item.CategoryId;
                itemToInsert.SubCategoryID = item.SubcategoryId;
                itemToInsert.IsUnaTantum = false;
                items.Add(itemToInsert);
            }
            order.Articles.AddRange(items);

            orders.Add(order);

            return orders;
        }

        private void SetAllSalesTypeId(){

        }

        public override void Reverse()
        {

        }
    }
}
