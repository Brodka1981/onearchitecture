using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Transactions;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.FullDAL;
using Aruba.MessageBrokerSystem.Entities;
//using WebGrease;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Helpers;
using Aruba.ServiceReferences;

namespace Aruba.Interfaces.Model
{
    public class COMM_ModelInterface : ModelInterfaceBase
    {
        readonly ArubaCommSysFullDAL _arubaCommSysFullDal = new ArubaCommSysFullDAL();
        //readonly ArubaDeliveryFullDAL _arubaDeliveryFullDAL = new ArubaDeliveryFullDAL();

        //public COMM_ModelInterface(int companyID)
        //    : base(companyID)
        //{
        //}

        public COMM_ModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        #region Public methods

        public bool UpdateOrderStatus(DTO.ModifiedOrderStatus parameter, string modifiedBy)
        {

            var modifiedOnUtc = DateTime.UtcNow;

            _arubaCommSysFullDal.Context.UpdateOrderStatus(parameter.OrderCode,
                                                     (int)parameter.OrderStatusID,
                                                     modifiedBy,
                                                     modifiedOnUtc);

            return true;
        }

        public bool UpdateOrderPaymentStatus(DTO.UpdateOrderPaymentStatus parameter, string modifiedBy)
        {
            var modifiedOnUtc = DateTime.UtcNow;

            _arubaCommSysFullDal.Context.UpdateOrderPaymentStatus(parameter.OrderCode,
                                                     parameter.OrderPaymentStatus.ToString(), null);

            return true;
        }

        //public int AddOrder(DTO.OrderInternal parameter, string createdBy, out string retOrderCode)
        //{
        //    var createdOnUtc = DateTime.UtcNow;
        //    var orderID = new ObjectParameter("OrderID", typeof(int));
        //    var orderCode = new ObjectParameter("OrderCode", typeof(string));


        //    var ProvisioningParameters = _arubaDeliveryFullDAL.Context.GetAllProvisioningParameters().Select(p => new ProvisioningParameterInternal
        //    {
        //        ProvisioningTypeID = p.PrevisioningTypeID,
        //        ParameterTypeID = p.ParameterTypeID,
        //        ParameterName = p.ParameterName,
        //        IsUserSpecified = p.IsUserSpecified,
        //        UnitOfMeasureID = p.UoMID,
        //        CopyEverywhere = p.CopyEverywhere,
        //        IsDescriptive = p.IsDescriptive
        //    }).ToList();

        //    using (TransactionScope scope = new TransactionScope())
        //    {
        //        int? mainCategoryID = null;
        //        string description = null;

        //        var descriptiveProvisioningParameters = ProvisioningParameters.Where(p => p.IsDescriptive).Select(param => new Aruba.Business.ReadModel.ProvisioningParameterInternal
        //        {
        //            ProvisioningTypeID = param.ProvisioningTypeID,
        //            ParameterName = param.ParameterName,
        //            IsDescriptive = param.IsDescriptive
        //        }).OrderBy(param => param.ParameterName).ToList();

        //        // calculate ORDER description
        //        description = COMM_Helper.GetOrderElementDescription(descriptiveProvisioningParameters, parameter.OrderElements, null, " - ");

        //        try
        //        {
        //            //Find mainCategoryID
        //            var orderElementRoot = parameter.OrderElements.OrderBy(ord => ord.ElementNumber)
        //                                                     .FirstOrDefault(ord => ord.ParentElementNumber == null);

        //            var categoriesOfMainProduct = _arubaCommSysFullDal.Context.GetCategoriesTreeOfProduct(UserContext.CompanyID, orderElementRoot.ProductCode).ToList();
        //            var categoryOfMainProduct = categoriesOfMainProduct.FirstOrDefault();
        //            mainCategoryID = categoryOfMainProduct.ProductCategoryID.Value;

        //            //Find description
        //            if (categoryOfMainProduct.ProductCategoryCode == "PEC")
        //            {
        //                var provisioningParameter = orderElementRoot.ProvisioningParameters.Where(prov => prov.ParameterName == "MailBoxName" && prov.ProvisioningTypeID == 9).FirstOrDefault();

        //                if (provisioningParameter != null)
        //                {
        //                    description = provisioningParameter.ParameterValue;
        //                }
        //            }
        //            else if (categoriesOfMainProduct.Any(cat => cat.ProductCategoryCode == "HOSTING"))
        //            {
        //                var provisioningParameter = orderElementRoot.ProvisioningParameters.Where(prov => prov.ParameterName == "DomainName" && prov.ProvisioningTypeID == 1).FirstOrDefault();

        //                if (provisioningParameter != null)
        //                {
        //                    description = provisioningParameter.ParameterValue;
        //                }
        //            }
        //        }
        //        catch { }

        //        var companyPaymentCondition = _arubaCommSysFullDal.Context.GetCompanyPaymentConditions(parameter.CompanyCode, null, true).FirstOrDefault();
        //        if (companyPaymentCondition == null)
        //        {
        //            throw new WorkflowOperationException(MessageCodesOrder.VLD_ORDER_COMPANY_PAYMENT_CONDITION_ISDEFAULT_NOT_FOUND);
        //        }
        //        int companyPaymentConditionID = companyPaymentCondition.CompanyPaymentConditionID;

        //        _arubaCommSysFullDal.Context.InsertOrder(parameter.CustomerCode,
        //                                                 parameter.CompanyCode,
        //                                                 parameter.BrandCode,
        //                                                 description, mainCategoryID,
        //                                                 parameter.CurrencyCode,
        //                                                 parameter.TotalPriceBeforeVat,
        //                                                 parameter.TotalPriceWithVat,
        //                                                 createdOnUtc, createdBy,
        //                                                 orderID, orderCode, companyPaymentConditionID);



        //        if (orderID.Value != null && parameter.CustomerIdentityIDs != null && parameter.CustomerIdentityIDs.Any())
        //        {
        //            foreach (var customerIdentityID in parameter.CustomerIdentityIDs)
        //            {
        //                AddOrderCustomerIdentity((int)orderID.Value, customerIdentityID, createdBy);
        //            }
        //        }

        //        if (orderID.Value != null && parameter.OrderElements != null && parameter.OrderElements.Any())
        //        {
        //            AddProvisioningParamatersWithCopyEverywhere(parameter.OrderElements, ProvisioningParameters);

        //            foreach (var element in parameter.OrderElements)
        //            {
        //                // calculate ORDER ELEMENT description
        //                var elementDescription = COMM_Helper.GetOrderElementDescription(descriptiveProvisioningParameters, parameter.OrderElements, element, " - ");
        //                AddOrderElement((int)orderID.Value, element, elementDescription, createdBy);
        //            }
        //        }

        //        scope.Complete();
        //    }

        //    retOrderCode = orderCode.Value.ToString();

        //    return (int)orderID.Value;
        //}

        public void AddOrderCustomerIdentity(int orderID, int OrderCustomerIdentityID, string createdBy)
        {
            var createdOnUtc = DateTime.UtcNow;

            using (TransactionScope scope = new TransactionScope())
            {
                _arubaCommSysFullDal.Context.InsertOrderCustomerIdentity(orderID, OrderCustomerIdentityID, createdOnUtc, createdBy);
                scope.Complete();
            }
        }

        public void AddProvisioningParamatersWithCopyEverywhere(List<DTO.OrderElementInternal> orderElements, List<ProvisioningParameterInternal> provisioningParameters)
        {

            //Loop all element of order to find Provisionin Parameters 
            //with flag "CopyEverywhere" 
            foreach (var element in orderElements)
            {
                foreach (var parameter in element.ProvisioningParameters)
                {
                    var provPar = provisioningParameters.FirstOrDefault(par => par.ParameterName == parameter.ParameterName && par.IsUserSpecified);
                    if (provPar != null && provPar.CopyEverywhere)
                    {
                        //If CopyEverywhere it's true -> copy this parameter in all remains 
                        //element that not have this valued parameter
                        foreach (var el in orderElements)
                        {
                            if (!el.ProvisioningParameters.Any(p => (p.ParameterName == parameter.ParameterName)))
                            {
                                if (element.ParentElementNumber == el.ElementNumber || element.ElementNumber == el.ParentElementNumber)
                                {
                                    //Add parameter to List of parameters
                                    el.ProvisioningParameters.Add(parameter);
                                }
                            }
                        }
                    }
                }
            }

        }

        public int AddOrderElement(int orderID, DTO.OrderElementInternal parameter, string description, string createdBy)
        {
            var createdOnUtc = DateTime.UtcNow;

            using (TransactionScope scope = new TransactionScope())
            {

                _arubaCommSysFullDal.Context.InsertOrderElement(orderID,
                                                                parameter.ElementNumber,
                                                                parameter.ParentElementNumber,
                                                                parameter.ContractID,
                                                                parameter.ContractElementID,
                                                                parameter.ProductCode,
                                                                parameter.Quantity,
                                                                parameter.Periods,
                                                                description,
                                                                createdOnUtc,
                                                                createdBy,
                                                                parameter.ProductVariantCode);

                if (parameter.ProvisioningParameters != null && parameter.ProvisioningParameters.Any())
                {
                    foreach (var previsioningParameter in parameter.ProvisioningParameters)
                    {
                        AddOrderElementPrevisioningParameter(orderID, parameter.ElementNumber, previsioningParameter, createdBy);
                    }
                }

                if (parameter.Prices != null && parameter.Prices.Any())
                {
                    foreach (var priceElement in parameter.Prices)
                    {
                        AddOrderElementPrices(orderID, parameter.ElementNumber, priceElement, createdBy);
                    }
                }

                scope.Complete();

            }
            return parameter.ElementNumber;
        }

        public void AddOrderElementPrevisioningParameter(int orderID, int elementNumber, DTO.OrderElementProvisioningParameter parameter, string createdBy)
        {
            var createdOnUtc = DateTime.UtcNow;

            using (TransactionScope scope = new TransactionScope())
            {
                _arubaCommSysFullDal.Context.InsertOrderElementPrevisioningParameter(orderID,
                                                                                     elementNumber,
                                                                                     parameter.ProvisioningTypeID,
                                                                                     parameter.ParameterName,
                                                                                     parameter.ParameterValue,
                                                                                     createdOnUtc, createdBy);
                scope.Complete();
            }

        }

        public void AddOrderElementPrices(int orderID, int elementNumber, DTO.OrderElementPrice parameter, string createdBy)
        {
            var createdOnUtc = DateTime.UtcNow;

            using (TransactionScope scope = new TransactionScope())
            {

                _arubaCommSysFullDal.Context.InsertOrderElementPrices(orderID,
                                                                      elementNumber,
                                                                      parameter.PriceListElementID,
                                                                      parameter.PriceModifierRuleID,
                                                                      parameter.VatRateID,
                                                                      parameter.PriceBeforeVAT,
                                                                      parameter.PriceWithVAT,
                                                                      createdOnUtc, createdBy);
                scope.Complete();
            }

        }

        public PriceListInfo AddPriceList(DTO.PriceList parameter, string currentUser)
        {
            var result = new PriceListInfo();

            InsertPriceList(parameter, currentUser);

            result.PriceListCode = parameter.PriceListCode;
            result.BrandCode = parameter.BrandCode;
            result.CompanyCode = parameter.CompanyCode;
            result.CurrencyCode = parameter.CurrencyCode;
            result.Name = parameter.Name;

            return result;
        }

        public PriceListInfo EditPriceList(DTO.PriceList parameter, string currentUser)
        {
            var result = new PriceListInfo();

            UpdatePriceList(parameter, currentUser);

            result.PriceListCode = parameter.PriceListCode;
            result.BrandCode = parameter.BrandCode;
            result.CompanyCode = parameter.CompanyCode;
            result.CurrencyCode = parameter.CurrencyCode;
            result.Name = parameter.Name;

            return result;
        }

        public void AddPriceListElements(DTO.PriceListElement parameter, string userName)
        {
            foreach (var productPricing in parameter.Details)
            {
                _arubaCommSysFullDal.Context.InsertPriceListElement(productPricing.Price, productPricing.DurationPeriods, productPricing.MaxDurationPeriods, productPricing.PeriodTypeID, productPricing.PricingTypeID,
                                                                    parameter.ProductCode, productPricing.StatusID, parameter.PriceListCode, parameter.BrandCode, userName,
                                                                    productPricing.ValidityBeginUtc, productPricing.ValidityEndUtc);
            }
        }

        public void AddPriceModifierRule(DTO.PriceModifierRule parameter, string userName)
        {
            _arubaCommSysFullDal.Context.InsertPriceModifierRule(
                parameter.BrandCode,
                parameter.CustomerCode,
                parameter.PriceListCode,
                parameter.ProductCode,
                parameter.CategoryCode,
                parameter.ParentProductCode,
                parameter.ParentCategoryCode,
                parameter.ProvisioningParameterName,
                parameter.ProvisioningParameterValueExpression,
                parameter.PricingTypeID,
                parameter.DiscountRate,
                parameter.Price);
        }

        public void UpdatePriceModifierRule(DTO.PriceModifierRule parameter, string userName)
        {
            _arubaCommSysFullDal.Context.UpdatePriceModifierRule(
                parameter.PriceModifierRuleID,
                parameter.BrandCode,
                parameter.CustomerCode,
                parameter.PriceListCode,
                parameter.ProductCode,
                parameter.CategoryCode,
                parameter.ParentProductCode,
                parameter.ParentCategoryCode,
                parameter.ProvisioningParameterName,
                parameter.ProvisioningParameterValueExpression,
                parameter.PricingTypeID,
                parameter.DiscountRate,
                parameter.Price);
        }

        public void UpdatePriceListElements(DTO.ModifiedPriceListElement parameter, string userName)
        {
            foreach (var productPricing in parameter.Details)
            {
                _arubaCommSysFullDal.Context.UpdatePriceListElement(productPricing.PriceListElementID, productPricing.Price, productPricing.DurationPeriods, productPricing.MaxDurationPeriods, productPricing.PeriodTypeID, productPricing.PricingTypeID, parameter.ProductCode, productPricing.StatusID,
                                                                    parameter.PriceListCode, parameter.BrandCode, userName, productPricing.ValidityBeginUtc, productPricing.ValidityEndUtc);
            }
        }

        public void DeletePriceListElements(DTO.ModifiedPriceListElement parameter, string userName)
        {
            foreach (var productPricing in parameter.Details)
            {
                //_arubaCommSysFullDal.Context.UpdatePriceListElement(productPricing.PriceListElementID, productPricing.Price, productPricing.DurationPeriods, productPricing.MaxDurationPeriods, productPricing.PeriodTypeID, productPricing.PricingTypeID, parameter.ProductCode, productPricing.StatusID,
                //                                                    parameter.PriceListCode, parameter.BrandCode, userName, productPricing.ValidityBeginUtc, productPricing.ValidityEndUtc);

                _arubaCommSysFullDal.Context.DeletePriceListElement(productPricing.PriceListElementID,
                    parameter.ProductCode, parameter.PriceListCode, parameter.BrandCode, userName);
            }
        }

        public List<int> InsertCustomerAddresses(List<DTO.OrderCustomerIdentity> addresses, string userName, string customerCode)
        {
            List<int> ids = new List<int>();
            using (TransactionScope transaction = new TransactionScope())
            {
                foreach (var item in addresses)
                {
                    if (item.ExistingCustomerIdentityID == null || item.ExistingCustomerIdentityID == 0)
                    {
                        CUST_ModelInterface modelInterface = new CUST_ModelInterface(UserContext);
                        ids.Add(modelInterface.InsertCustomerContactData(userName, item.Contacts, customerCode, item.Contacts.IdentityType));
                    }
                }

                transaction.Complete();
            }

            return ids;
        }

        public bool UpdateBrandPriceList(string brandCode, string priceListCode, string modifiedBy)
        {
            using (var dbContextTransaction = _arubaCommSysFullDal.Context.Database.BeginTransaction())
            {
                try
                {
                    _arubaCommSysFullDal.Context.UpdateBrandPriceListByPriceListCode(brandCode, priceListCode, modifiedBy);
                    dbContextTransaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    dbContextTransaction.Rollback();
                    return true;
                }
            }
        }

        public List<int> InsertContractAsActive(string orderCode, List<OrderElementCorrelation> orderElementsNumber)
        {
            var result = new List<int>();

            using (var dbContextTransaction = _arubaCommSysFullDal.Context.Database.BeginTransaction())
            {
                try
                {
                    var rootOrderElements = orderElementsNumber.Where(x => !x.ParentElementNumber.HasValue);
                    foreach (var orderElement in rootOrderElements)
                    {
                        var childOrderElements = new List<OrderElementCorrelation>();
                        bool hasChild = true;
                        OrderElementCorrelation child;
                        var parentElementNumber = orderElement.ElementNumber;

                        while (hasChild)
                        {
                            if ((child = orderElementsNumber.FirstOrDefault(x => x.ParentElementNumber.HasValue && x.ParentElementNumber.Value == parentElementNumber)) != null)
                            {
                                childOrderElements.Add(child);
                                parentElementNumber = child.ElementNumber;
                            }
                            else
                            {
                                hasChild = false;
                            }
                        }

                        int? parentContractElementID = null;
                        int? contractID = _arubaCommSysFullDal.Context.InsertContractAsActive(orderCode, orderElement.ElementNumber).FirstOrDefault();
                        _arubaCommSysFullDal.Context.SetContractIDAndContractElementIDInOrderElement(orderCode, orderElement.ElementNumber, contractID, null);

                        foreach (var orderElementNumber in childOrderElements)
                        {
                            var insertedContractElementID = _arubaCommSysFullDal.Context.InsertContractElementsAsActive(orderCode, orderElementNumber.ElementNumber,
                                contractID, parentContractElementID);

                            if (insertedContractElementID == null)
                                break;

                            var contractElementID = insertedContractElementID.FirstOrDefault();
                            _arubaCommSysFullDal.Context.SetContractIDAndContractElementIDInOrderElement(orderCode, orderElementNumber.ElementNumber, contractID, contractElementID);

                            parentContractElementID = contractElementID;
                        }

                        SetOrderAndContractStatus(orderCode, contractID, OrderStatus.Processing, ContractStatus.Activating);

                        result.Add(contractID.Value);
                    }

                    dbContextTransaction.Commit();

                    return result;
                }
                catch (Exception ex)
                {
                    dbContextTransaction.Rollback();

                    throw ex;
                }
            }
        }

        /// <summary>
        /// use this method to update order and contract status based on input parameters. 
        /// This method contains all necessary logic to manage the update in the right way (history and so on)
        /// </summary>
        /// <param name="orderCode"></param>
        /// <param name="contractID"></param>
        /// <param name="orderStatus"></param>
        /// <param name="contractStatus"></param>
        private void SetOrderAndContractStatus(string orderCode, int? contractID, OrderStatus orderStatus, ContractStatus contractStatus)
        {
            bool generateHistory = false;
            switch (contractStatus)
            {
                case ContractStatus.Activating: //if setting to Activating, do not hystoricize 
                    generateHistory = false;
                    break;
                default:
                    generateHistory = false;
                    break;
            }

            //TODO: (Fabio Xodo)
            /* there is still no functionality developed that needs history of contracts, 
             * but in the future it'll be necessary to add history for
             * - adding a contract element
             * - removing a contract element
             * - extending a contract
             * - ...
             * each of these cases is based on different logic and it could NOT be based on OrderStatus or ContractStatus.
             * Once we develop the other functionalities we'll have to modify the present logic to fit our needs.             
             */

            _arubaCommSysFullDal.Context.SetOrderAndContractStatus(orderCode, contractID, (int)orderStatus, (int)contractStatus, generateHistory);

        }

        public void ReverseActivateContract(List<int> contractsID)
        {
            foreach (var contractID in contractsID)
            {
                _arubaCommSysFullDal.Context.ReverseActivateContract(contractID);
            }
        }

        //public void ReverseCreateService(List<int> servicesID)
        //{
        //    foreach (var serviceID in servicesID)
        //    {
        //        _arubaDeliveryFullDAL.Context.ReverseCreateService(serviceID);
        //    }
        //}

        //public Dictionary<int, int> CreateServicesForContractElements(List<ContractElementDetail> contractElementsDetail)
        //{
        //    foreach (var contractElementDetail in contractElementsDetail)
        //    {
        //        foreach (var cedProvisioningType in contractElementDetail.ProvisioningParamaters)
        //        {

        //        }
        //    }

        //    return new Dictionary<int, int>();
        //}

        //public void MapContractElementWithService(int contractElementID, int serviceID)
        //{
        //    _arubaCommSysFullDal.Context.InsertContractElementsService(contractElementID, serviceID);
        //}

        //public void ReverseMapContractElementWithService(List<KeyValuePair<int, int>> contractswithservices)
        //{
        //    foreach (var cws in contractswithservices)
        //    {
        //        _arubaCommSysFullDal.Context.ReverseContractElementsService(cws.Key, cws.Value);
        //    }
        //}

        public void DeleteOrder(int orderId)
        {
            _arubaCommSysFullDal.Context.DeleteOrder(orderId);
        }

        public void InsertServiceContractNoteAdmin(DTO.ServiceContractNote contractNote)
        {
            _arubaCommSysFullDal.Context.InsertServiceContractNoteAdmin(
                contractNote.CompanyCode,
                contractNote.ContractCode,
                contractNote.ContractElementID,
                contractNote.Text,
                UserContext.UserName);
        }

        public void UpdateServiceContractElementStatusAdmin(DTO.ServiceContractElementStatus contractElementStatus)
        {
            _arubaCommSysFullDal.Context.UpdateServiceContractElementStatusAdmin(
                contractElementStatus.ContractElementID,
                contractElementStatus.ContractElementStatusID,
                contractElementStatus.IsProcessing);
        }

        public void UpdateServiceContractStatusAdmin(DTO.ServiceContractStatus contractStatus)
        {
            _arubaCommSysFullDal.Context.UpdateServiceContractStatusAdmin(
                contractStatus.CompanyCode,
                contractStatus.ContractCode,
                contractStatus.ContractStatusID,
                contractStatus.IsProcessing);
        }

        public void HistoricizeContract(string companyCode, string contractCode)
        {
            _arubaCommSysFullDal.Context.HistoricizeContractFromCode(companyCode, contractCode);
        }

        public void UpdateServiceContractAndElements(DTO.ServiceContractStatus status, Aruba.Business.ReadModel.ServiceContractDetailAdmin contract, bool updateElements = true)
        {
            UpdateServiceContractStatusAdmin(status);

            foreach (var element in contract.ContractElements)
            {
                if (updateElements && element.ContractElementStatusID == contract.ContractStatusID)
                {
                    UpdateServiceContractElementStatusAdmin(new DTO.ServiceContractElementStatus()
                    {
                        ContractElementID = element.ContractElementID,
                        ContractElementStatusID = status.ContractStatusID,
                        IsProcessing = status.IsProcessing,
                    });
                }
            }
        }

        public void InsertMOSSOrder(MOSSOrder MOSSOrder)
        {
            var vatService = ServiceManager.GetVatService();
            vatService.SetIdOrder(new ServiceReferences.VatService.DtoSetIdOrder()
            {
                IdOrder = MOSSOrder.OrderId,
                Token = MOSSOrder.Token
            });
        }

        public void SaveCloudState(string key, CloudState state)
        {
            var stateJson = JsonSerializer.ObjectToString(state);
            _arubaCommSysFullDal.Context.USP_CLOUD_SaveState(key, stateJson);
        }

        #endregion

        #region Private methods
        private void InsertPriceList(DTO.PriceList parameter, string currentUser)
        {
            _arubaCommSysFullDal.Context.InsertPriceList(parameter.PriceListCode, parameter.Name,
                parameter.CurrencyCode, parameter.BrandCode, parameter.CompanyCode, currentUser);
        }

        private void UpdatePriceList(DTO.PriceList parameter, string currentUser)
        {
            _arubaCommSysFullDal.Context.UpdatePriceList(parameter.PriceListCode, parameter.Name,
                parameter.CurrencyCode, parameter.BrandCode, parameter.CompanyCode, currentUser);
        }

        #endregion
    }
}