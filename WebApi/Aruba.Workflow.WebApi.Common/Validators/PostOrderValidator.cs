using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO;
using System.Threading.Tasks;

namespace Aruba.Workflow.WebApi.Common.Validators
{
    public class PostOrderValidator : ApiControllerValidatorBase<DTO.OrderInternal>
    {
        private class OrderElementWithProducts
        {
            public DTO.OrderElementInternal OrderElement { get; set; }
            public ReadModel.ProductInfo Product { get; set; }
            public ReadModel.ProductInfo ParentProduct { get; set; }
        }

        private Dictionary<string, IEnumerable<int>> _categoryCache = new Dictionary<string, IEnumerable<int>>();
        private Dictionary<int, ReadModel.ProductPricing> _priceListCache = new Dictionary<int, ReadModel.ProductPricing>();
        private COMM_ReadModelInterface _readModel;
        private LEGL_ReadModelInterface _leglReadModel;
        private SERV_ReadModelInterface _servReadModel;
        private Object categoryChacheLock = new Object();
        //private int _companyID;

        public PostOrderValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.OrderInternal body)
        {
            if (body.OrderElements == null || !body.OrderElements.Any())
                throw new WorkflowOperationException(MessageCodesOrder.VLD_ORDERELEMENTS_REQUIRED);
            try
            {
                //Get Needed Data
                //_companyID = body.CompanyID;
                _readModel = new COMM_ReadModelInterface(Controller.UserContext);
                _leglReadModel = new LEGL_ReadModelInterface(Controller.UserContext);
                _servReadModel = new SERV_ReadModelInterface(Controller.UserContext);

                List<ReadModel.ProductInfo> products = _readModel.GetProductsOfCompany();
                List<ReadModel.CatalogRule> catalogRules = _readModel.GetCatalogRules(body.BrandCode);
                List<ReadModel.ProductVariantInternal> productVariants = _readModel.GetProductVariants();

                var orderProducts = from p in products
                                    where body.OrderElements.Any(o => o.ProductCode == p.ProductCode)
                                    select p;

                var orderProductsTest = products.Where(p => body.OrderElements.Any(o => o.ProductCode == p.ProductCode));

                var orderProductsRoot =
                    orderProducts.Where(
                        p =>
                            body.OrderElements.Any(o => o.ProductCode == p.ProductCode && o.ParentElementNumber == null));

                IEnumerable<OrderElementWithProducts> orderElementWithProducts =
                    body.OrderElements.Select(e => new OrderElementWithProducts()
                    {
                        OrderElement = e,
                        Product = products.FirstOrDefault(p => p.ProductCode == e.ProductCode),
                        ParentProduct = e.ParentElementNumber != null
                            ? products.FirstOrDefault(
                                p =>
                                    p.ProductCode ==
                                    body.OrderElements.FirstOrDefault(el => el.ElementNumber == e.ParentElementNumber)
                                        .ProductCode)
                            : null,
                    });


                var tasks = new List<Task>();

                // 1. Check if all Products root in order are Root in rules
                tasks.Add(Task.Factory.StartNew(() => { CheckRoot(orderProductsRoot, catalogRules); }));

                // 2. Check AddOns dependency
                tasks.Add(Task.Factory.StartNew(() => { CheckAddOns(orderElementWithProducts, catalogRules); }));

                // 3. Check if there is any incompatible productIds
                tasks.Add(Task.Factory.StartNew(() => { CheckIncompatibilities(orderProducts, catalogRules); }));

                // 4. Quantity Check
                tasks.Add(Task.Factory.StartNew(() => { CheckQuantities(orderElementWithProducts, catalogRules); }));

                // 5. Duration Check
                //tasks.Add(Task.Factory.StartNew( () => { CheckDuration(orderElementWithProducts);}));

                // 6. Check the legal contracts
                if (!body.IsRenewal)
                    tasks.Add(Task.Factory.StartNew(() => { CheckContracts(body, orderProducts); }));

                // 7. Check ProvisioningParameters
                tasks.Add(Task.Factory.StartNew(() => { CheckProvisioningParameters(body); }));

                // 8. Check ProductVariant
                tasks.Add(Task.Factory.StartNew(() => { CheckProductVariant(body.OrderElements, productVariants); }));

                Task.WaitAll(tasks.ToArray());

            }
            catch (System.AggregateException taskException)
            {
                //get all exceptions from tasks execution.
                string messageError = string.Empty;
                if (taskException.InnerExceptions.Any())
                {
                    messageError = taskException.InnerExceptions.Aggregate(messageError, (current, innerException) => current + string.Format("Message:{0} StackTrace:{1}{2}", innerException.Message, innerException.StackTrace, Environment.NewLine));
                }
                throw new Exception(messageError);
            }

        }

        #region Private methods

        private void CheckProvisioningParameters(DTO.OrderInternal order)
        {

            var orderElements = order.OrderElements;

            //Get All ProductsProvisioningParameters whit productCode
            var ProductsProvisioningParameters = _readModel.GetAllProductsProvisioningParameters();

            foreach (var element in orderElements)
            {
                if (element.ProvisioningParameters == null)
                {
                    continue;
                }

                //Find All ProductsProvisioningParameters for this ProductCode
                var tempProvisioningParameters = ProductsProvisioningParameters.Where(p => p.ProductCode == element.ProductCode);
                var parametersToCheck = new List<ReadModel.ProvisioningParameterInternal>();
                foreach (var tmpProvPar in tempProvisioningParameters)
                {
                    parametersToCheck.AddRange(tmpProvPar.ProvisioningParameters);
                }

                //Now check parameters passed in OrderElement
                foreach (var parameterToCheck in parametersToCheck)
                {
                    //Check IsMandatory
                    if (parameterToCheck.IsMandatory && !element.ProvisioningParameters.Any(p => p.ParameterName == parameterToCheck.ParameterName))
                    {
                        //Error of mandatory parameter
                        throw new WorkflowOperationException(MessageCodesOrder.VLD_PARAMETER_MANDATORY.AddPar(parameterToCheck.ParameterName));
                    }
                }

                //----------------------------------------------------------------------------------------------
                //----------------------HardCoded ParameterName validations-------------------------------------
                //----------------------------------------------------------------------------------------------

                //DomainName validation
                foreach (var provPar in element.ProvisioningParameters.Where(p => p.ParameterName == "DomainName"))
                {
                    DTO.Domain domainEntity;

                    try
                    {
                        domainEntity = new DTO.Domain(provPar.ParameterValue);
                    }
                    catch
                    {
                        throw new WorkflowOperationException(MessageCodesOrder.VLD_DOMAINNAME_NOT_VALID.AddPar(provPar.ParameterValue));
                    }
                    var validationResult = base.Controller.ValidateParameter(domainEntity);
                    if (!validationResult.Success)
                    {
                        throw new WorkflowOperationException(MessageCodesOrder.VLD_DOMAINNAME_NOT_VALID.AddPar(provPar.ParameterValue));
                    }
                }


                //DomainAuthCode validation
                foreach (var provPar in element.ProvisioningParameters.Where(p => p.ParameterName == "DomainAuthCode"))
                {
                    if (!provPar.ParameterValue.IsPrintable())
                    {
                        throw new WorkflowOperationException(MessageCodesOrder.VLD_DOMAINAUTHCODE_NOT_VALID.AddPar(provPar.ParameterValue));
                    }
                }


                //////////PEC MailboxName validation
                ////////foreach (var provPar in element.ProvisioningParameters.Where(p => p.ParameterName == "PECMailboxName"))
                ////////{

                ////////    var PECMailBox = provPar.ParameterValue.ToString();

                ////////    try
                ////////    {
                ////////        //The string should be splitted without problems
                ////////        var splittedMailBoxName = PECMailBox.Split('@')[0];
                ////////        var splittedMailBoxDomain = PECMailBox.Split('@')[1];
                ////////    }
                ////////    catch
                ////////    {
                ////////        throw new WorkflowOperationException(MessageCodesOrder.VLD_PECMAILBOXNAME_NOT_VALID);
                ////////    }

                ////////    //Check if the mailboxname already exists
                ////////    if (!_servReadModel.GetPECMailboxAvailability(PECMailBox))
                ////////    {
                ////////        throw new WorkflowOperationException(MessageCodesOrder.VLD_PECMAILBOXNAME_ALREADY_EXISTS.AddPar(PECMailBox));
                ////////    }

                ////////}


                //AuthoritativeDNS validation
                foreach (var provPar in element.ProvisioningParameters.Where(p => p.ParameterName == "AuthoritativeDNS"))
                {

                    foreach (var authoritativeDNS in provPar.ParameterValue.Split(';'))
                    {
                        var value = new DTO.AuthoritativeDNS(authoritativeDNS);

                        var validationResult = base.Controller.ValidateParameter(value);
                        if (!validationResult.Success)
                        {
                            throw new WorkflowOperationException(MessageCodesOrder.VLD_AUTHORITATIVEDNS_NOT_VALID.AddPar(value));
                        }
                    }
                }

                //----------------------------------------------------------------------------------------------
                //-------------------------HardCoded Products validations---------------------------------------
                //----------------------------------------------------------------------------------------------


                //////////PEC PECCERTDOM Validation
                ////////if (element.ProductCode == "PECCERTDOM")
                ////////{
                ////////    string domainName = string.Empty;

                ////////    try
                ////////    {
                ////////        domainName = element.ProvisioningParameters.First(p => p.ParameterName == "DomainName").ParameterValue.ToString();
                ////////        if (string.IsNullOrEmpty(domainName))
                ////////        {
                ////////            throw new Exception();
                ////////        }
                ////////    }
                ////////    catch
                ////////    {
                ////////        throw new WorkflowOperationException(MessageCodesOrder.VLD_PECCERTDOM_DOMAINNAME_NOT_PASSED);
                ////////    }

                ////////    if (!_servReadModel.ExistsPECDomainCertificationService(domainName, order.CustomerCode))
                ////////    {
                ////////        throw new WorkflowOperationException(MessageCodesOrder.VLD_PECCERTDOM_DOMAINNAME_NOT_VALID.AddPar(domainName));
                ////////    }
                ////////}
            }


        }


        private void CheckContracts(DTO.OrderInternal body, IEnumerable<ReadModel.ProductInfo> orderProducts)
        {
            if (body.IsRenewal)
            {
                return;
            }
                
            //Take all products in order and put in CommaList
            var products = orderProducts.Select(p => p.ProductCode).ToList();

            var mandatoryContracts = _leglReadModel.GetLegalContractsForProducts(body.CompanyCode, products).Where(c => c.IsMandatory);
            if (mandatoryContracts.Any())
            {
                if (body.ContractSignatures == null)
                {
                    var missingContractCodes = String.Join(", ", mandatoryContracts.Select(contract => contract.ContractCode));
                    throw new WorkflowOperationException(MessageCodesOrder.VLD_SIGNATURE_CONTRACT_MISSING.AddPar(missingContractCodes));
                }

                foreach (var contract in mandatoryContracts)
                {
                    if (!body.ContractSignatures.Any(p => p.ContractCode == contract.ContractCode && p.IsSigned))
                    {
                        throw new WorkflowOperationException(MessageCodesOrder.VLD_SIGNATURE_CONTRACT_MISSING.AddPar(contract.ContractCode));
                    }
                }
            }
        }

        private void CheckRoot(IEnumerable<ReadModel.ProductInfo> orderProducts, List<ReadModel.CatalogRule> catalogRules)
        {

            foreach (var prod in orderProducts)
            {
                if (!catalogRules.Any(rule => ((rule.ProductAID == prod.ProductID) || (GetCategories(prod.ProductCategoryCode).Contains(rule.ProductCategoryAID.GetValueOrDefault())) && rule.CatalogRuleTypeID == 1)))
                {
                    throw new WorkflowOperationException(MessageCodesOrder.VLD_ROOT_PRODUCT_REQUIRED.AddPar(prod.ProductCode));
                }
            }


        }

        private void CheckDuration(IEnumerable<OrderElementWithProducts> elements)
        {

            /*
            foreach (var element in elements)
            {
                var priceListElement = GetPriceListElement(element.OrderElement.PriceListElementID);

                if (priceListElement != null)
                {
                    if (element.OrderElement.Periods > priceListElement.MaxDurationPeriods.GetValueOrDefault(int.MaxValue) ||
                        element.OrderElement.Periods < priceListElement.DurationPeriods)
                    {
                        throw new WorkflowOperationException(MessageCodesOrder.VLD_ORDERELEMENT_DURATION_OUTOFRANGE.AddPar(element.OrderElement.ProductCode));
                    }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesOrder.VLD_PRICELISTELEMENT_REQUIRED.AddPar(element.OrderElement.PriceListElementID));
                }
            }
            */
        }


        private void CheckAddOns(IEnumerable<OrderElementWithProducts> elements, List<ReadModel.CatalogRule> catalogRules)
        {


            foreach (var element in elements.Where(el => el.ParentProduct != null && el.Product != null))
            {
                //ProductA - ProductB
                if (catalogRules.Any(catalog => catalog.CatalogRuleTypeID == 2 &&
                    (catalog.ProductBID == element.ParentProduct.ProductID &&
                        catalog.ProductAID == element.Product.ProductID)))
                {

                }
                //CategoryA - CategoryB
                else if (catalogRules.Any(catalog => catalog.CatalogRuleTypeID == 2 &&
                        GetCategories(element.ParentProduct.ProductCategoryCode).Contains(catalog.ProductCategoryBID.GetValueOrDefault()) &&
                        GetCategories(element.Product.ProductCategoryCode).Contains(catalog.ProductCategoryAID.GetValueOrDefault())
                    ))
                {

                }
                //ProductB - CategoryA
                else if (catalogRules.Any(catalog => catalog.CatalogRuleTypeID == 2 &&
                        (catalog.ProductBID == element.ParentProduct.ProductID &&
                        GetCategories(element.Product.ProductCategoryCode).Contains(catalog.ProductCategoryAID.GetValueOrDefault())
                    )))
                {

                }
                //ProductA - CategoryB
                else if (catalogRules.Any(catalog => catalog.CatalogRuleTypeID == 2 &&
                        GetCategories(element.ParentProduct.ProductCategoryCode).Contains(catalog.ProductCategoryBID.GetValueOrDefault()) &&
                        catalog.ProductAID == element.Product.ProductID)
                    )
                {

                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesOrder.VLD_ADDON_PRODUCT_REQUIRED.AddPar(element.Product.ProductCode, element.ParentProduct.ProductCode));
                }

            }

        }


        private void CheckIncompatibilities(IEnumerable<ReadModel.ProductInfo> orderProducts, List<ReadModel.CatalogRule> catalogRules)
        {

            foreach (var p1 in orderProducts)
            {
                foreach (var p2 in orderProducts.Where(p => p != p1))
                {
                    // ProductAID - ProductBID
                    if (catalogRules.Any(r => r.CatalogRuleTypeID == 3 &&
                                                r.ProductAID != null &&
                                                r.ProductAID == p1.ProductID &&
                                                r.ProductBID != null &&
                                                r.ProductBID == p2.ProductID))
                        throw new WorkflowOperationException(MessageCodesOrder.VLD_INCOMPATIBLE_PRODUCTS);

                    // ProductCategoryAID - ProductCategoryBID
                    if (catalogRules.Any(r => r.CatalogRuleTypeID == 3 &&
                                                r.ProductCategoryAID != null &&
                                                GetCategories(p1.ProductCategoryCode) != null &&
                                                GetCategories(p1.ProductCategoryCode).Contains(r.ProductCategoryAID.GetValueOrDefault()) &&
                                                r.ProductCategoryBID != null &&
                                                GetCategories(p2.ProductCategoryCode) != null &&
                                                GetCategories(p2.ProductCategoryCode).Contains(r.ProductCategoryBID.GetValueOrDefault())))
                        throw new WorkflowOperationException(MessageCodesOrder.VLD_INCOMPATIBLE_CATEGORIES);

                    // ProductAID - ProductCategoryBID
                    if (catalogRules.Any(r => r.CatalogRuleTypeID == 3 &&
                                                r.ProductAID != null &&
                                                r.ProductAID == p1.ProductID &&
                                                r.ProductCategoryBID != null &&
                                                GetCategories(p2.ProductCategoryCode) != null &&
                                                GetCategories(p2.ProductCategoryCode).Contains(r.ProductCategoryBID.GetValueOrDefault())))
                        throw new WorkflowOperationException(MessageCodesOrder.VLD_INCOMPATIBLE_PRODUCT_CATEGORY);

                    // ProductCategoryAID - ProductBID
                    if (catalogRules.Any(r => r.CatalogRuleTypeID == 3 &&
                                                r.ProductCategoryAID != null &&
                                                GetCategories(p1.ProductCategoryCode) != null &&
                                                GetCategories(p1.ProductCategoryCode).Contains(r.ProductCategoryAID.GetValueOrDefault()) &&
                                                r.ProductBID != null &&
                                                r.ProductBID == p2.ProductID))
                        throw new WorkflowOperationException(MessageCodesOrder.VLD_INCOMPATIBLE_CATEGORY_PRODUCT);
                }
            }

        }

        private void CheckQuantities(IEnumerable<OrderElementWithProducts> elements, List<ReadModel.CatalogRule> catalogRules)
        {

            foreach (var rule in catalogRules.Where(r => r.CatalogRuleTypeID == 2 && (r.MaxQuantity != null || r.MinQuantity != null)))
            {

                // ProductAID - ProductBID
                if (rule.ProductAID != null && rule.ProductBID != null)
                {
                    //Prendo tutti i root
                    foreach (var elRoot in elements.Where(el => el.OrderElement.ParentElementNumber == null))
                    {
                        int sum = elements.Where(e => e.Product != null && e.ParentProduct != null && e.Product.ProductID == rule.ProductAID && e.ParentProduct.ProductID == rule.ProductBID && e.OrderElement.ParentElementNumber == elRoot.OrderElement.ElementNumber)
                        .Sum(el => el.OrderElement.Quantity);
                        if (sum > 0 && (rule.MinQuantity != null && sum < rule.MinQuantity) || (rule.MaxQuantity != null && sum > rule.MaxQuantity))
                            throw new WorkflowOperationException(MessageCodesOrder.VLD_QUANTITY_RULE_PRODUCT);
                    }

                    /*
                    int sum = elements.Where(e => e.Product != null && e.ParentProduct != null && e.Product.ProductID == rule.ProductAID && e.ParentProduct.ProductID == rule.ProductBID)
                        .Sum(el => el.OrderElement.Quantity);
                    if (sum > 0 && (rule.MinQuantity != null && sum < rule.MinQuantity) || (rule.MaxQuantity != null && sum > rule.MaxQuantity))
                        throw new WorkflowOperationException(MessageCodesOrder.VLD_QUANTITY_RULE_PRODUCT);
                    */
                }

                // ProductCategoryAID - ProductCategoryBID
                else if (rule.ProductCategoryAID != null && rule.ProductCategoryBID != null)
                {
                    //Prendo tutti i root
                    foreach (var elRoot in elements.Where(el => el.OrderElement.ParentElementNumber == null))
                    {
                        // get all the products which have their category in the product B category/subcategory
                        // and the parent in the product A category/subcategories
                        int sum = (from el in elements
                                   where el.Product != null && el.ParentProduct != null &&
                                           GetCategories(el.Product.ProductCategoryCode).Contains(rule.ProductCategoryAID.Value) &&
                                           GetCategories(el.ParentProduct.ProductCategoryCode).Contains(rule.ProductCategoryBID.Value) &&
                                           el.OrderElement.ParentElementNumber == elRoot.OrderElement.ElementNumber
                                   select el).Sum(e => e.OrderElement.Quantity);

                        if (sum > 0 && (rule.MinQuantity != null && sum < rule.MinQuantity) || (rule.MaxQuantity != null && sum > rule.MaxQuantity))
                            throw new WorkflowOperationException(MessageCodesOrder.VLD_QUANTITY_RULE_CATEGORIES);
                    }
                }

                // ProductAID - ProductCategoryBID
                else if (rule.ProductAID != null && rule.ProductCategoryBID != null)
                {
                    //Prendo tutti i root
                    foreach (var elRoot in elements.Where(el => el.OrderElement.ParentElementNumber == null))
                    {
                        // get all the products which have their category in the product B category/subcategory
                        // and the parent product A 
                        int sum = (from el in elements
                                   where el.Product != null && el.ParentProduct != null && rule.ProductCategoryAID.HasValue &&
                                           GetCategories(el.Product.ProductCategoryCode).Contains(rule.ProductCategoryAID.Value) &&
                                           el.ParentProduct.ProductID == rule.ProductBID &&
                                           el.OrderElement.ParentElementNumber == elRoot.OrderElement.ElementNumber
                                   select el).Sum(e => e.OrderElement.Quantity);

                        if (sum > 0 && (rule.MinQuantity != null && sum < rule.MinQuantity) || (rule.MaxQuantity != null && sum > rule.MaxQuantity))
                            throw new WorkflowOperationException(MessageCodesOrder.VLD_QUANTITY_RULE_PRODUCT_CATEGORY);
                    }
                }

                // ProductCategoryAID - ProductBID
                else if (rule.ProductCategoryAID != null && rule.ProductBID != null)
                {
                    //Prendo tutti i root
                    foreach (var elRoot in elements.Where(el => el.OrderElement.ParentElementNumber == null))
                    {
                        // get all the products which have Product = Product B
                        // and the parent in the product A category/subcategories
                        int sum = (from el in elements
                                   where el.Product != null && el.ParentProduct != null &&
                                           el.Product.ProductID == rule.ProductAID && rule.ProductCategoryBID.HasValue &&
                                           GetCategories(el.ParentProduct.ProductCategoryCode).Contains(rule.ProductCategoryBID.Value) &&
                                           el.OrderElement.ParentElementNumber == elRoot.OrderElement.ElementNumber
                                   select el).Sum(e => e.OrderElement.Quantity);

                        if (sum > 0 && (rule.MinQuantity != null && sum < rule.MinQuantity) || (rule.MaxQuantity != null && sum > rule.MaxQuantity))
                            throw new WorkflowOperationException(MessageCodesOrder.VLD_QUANTITY_RULE_CATEGORY_PRODUCT);
                    }
                }
            }

        }

        private void CheckProductVariant(List<OrderElementInternal> orderElementsList, List<ReadModel.ProductVariantInternal> productVariants)
        {

            foreach (var item in orderElementsList.Where(x => !String.IsNullOrEmpty(x.ProductVariantCode)).Distinct(new ProductVariantCodeCompare()).ToList())
            {
                if (!productVariants.Any(x => x.ProductVariantCode == item.ProductVariantCode))
                {
                    throw new WorkflowOperationException(MessageCodesOrder.VLD_PRODUCT_VARIANT_CODE_NOT_FOUND.AddPar(item.ProductVariantCode));
                }
            }

        }

        private class ProductVariantCodeCompare : IEqualityComparer<OrderElementInternal>
        {
            public bool Equals(OrderElementInternal x, OrderElementInternal y)
            {
                return x.ProductVariantCode == y.ProductVariantCode;
            }
            public int GetHashCode(OrderElementInternal codeh)
            {
                return codeh.ProductVariantCode.GetHashCode();
            }
        }

        private IEnumerable<int> GetCategories(string categoryCode)
        {

            if (_categoryCache.ContainsKey(categoryCode))
                return _categoryCache[categoryCode];

            lock (categoryChacheLock)
            {
                if (!_categoryCache.ContainsKey(categoryCode))
                {
                    var readModel = new COMM_ReadModelInterface(Controller.UserContext);
                    _categoryCache.Add(categoryCode, readModel.GetCategoryTree(categoryCode).Select(c => c.ProductCategoryID.GetValueOrDefault()));
                }
            }

            return _categoryCache[categoryCode];

        }

        private ReadModel.ProductPricing GetPriceListElement(int PriceListElementID)
        {

            if (_priceListCache.ContainsKey(PriceListElementID))
                return _priceListCache[PriceListElementID];

            var readModel = new COMM_ReadModelInterface(Controller.UserContext);
            var productPricing = readModel.GetProductPricing(PriceListElementID);
            if (productPricing != null)
            {

                _priceListCache.Add(PriceListElementID, productPricing);
                return _priceListCache[PriceListElementID];
            }
            else
            {
                return null;
            }

        }

        #endregion

    }
}
