using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;
using Aruba.Business.ReadModel.Enums;
using Aruba.Common.Extensions.EsecurityCustomPriceListModifiers;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Conventions;
using Aruba.Workflow.ESecurity.Conventions.Config;
using Aruba.Workflow.ESecurity.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ESecurity
{
    public class OPSaveOrderSpid : OperationBase<ESecurityOrder, ESecuritySpidOrderInternalResult, NullWorkflowOperationValidator<ESecurityOrder>>
    {
        public override bool CanReverse { get { return true; }  }
        public override bool CanRetry {  get { return false; } }

        private readonly DELIVERY_ModelInterface _deliveryModelInterface;
        private readonly TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private DELIVERY_ReadModelInterface _deliveryReadModelInterface;
        private COMM_ReadModelInterface _commReadModelInterface;
        private TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;

        private CatalogOrderHelper _orderHelper;

        private int _salesAreaId;
        private decimal _totalOrder = 0;
        private decimal _totalDiscountOrder = 0;
        private int? _anagraphicCode;

        private readonly string SPID_L3_PRODUCT_CODE = "SPID_L3_ASSOCIATION";
        private readonly string SPID_L3_DISCOUNT_CONTEXT = "HAS-NOT-L3";
        private readonly int IMPORT_CONVENTION_TYPE_ID = 2;

        private readonly string brandCode = "Aruba";
        string _priceListCode;

        private int selectedPaymentType = (int) ArubaPaymentTypes.CartaDiCredito;

        private OrderUserContext orderUserContext = new OrderUserContext(); //Mantain buyer data

        private readonly string _rootCategoryCode = ConfigurationManager.AppSettings["Spid.CategoryCode"];
        private readonly string _salesAreaName = ConfigurationManager.AppSettings["Spid.SaleAreaName"];
        private readonly string _tableNameLinkIdentity = ConfigurationManager.AppSettings["Spid.TableNameLinkIdentity"];
        private readonly string _tableNameLinkOtp = ConfigurationManager.AppSettings["Spid.TableNameLinkOTP"];
        private readonly string _tableNameLinkL3 = ConfigurationManager.AppSettings["Spid.tableNameLinkL3"];

        private readonly List<string> _otpCategoryCodes = ConfigurationManager.AppSettings["Spid.OTPCategoriesCode"].ToListString();
        private readonly List<string> _l3CategoriesCode = ConfigurationManager.AppSettings["Spid.L3CategoriesCode"].ToListString();
        private readonly List<string> _productCodesInPrincipalOrder = ConfigurationManager.AppSettings["Spid.ProductCodesInPrincipalOrder"].ToListString();
        private readonly List<string> _productCodesNotInOrderToProcess = ConfigurationManager.AppSettings["Spid.ProductCodesNotInOrderToProcess"].ToListString();
        private readonly List<string> _productCategoriesNeedShipmentInfo = ConfigurationManager.AppSettings["Spid.ProductCategoriesNeedShipmentInfo"].ToListString();
        
        private readonly string _productCodeShippingCost = ConfigurationManager.AppSettings["Spid.ProductCodeShippingCost"];
        private readonly string _productCodeOtpMobile = ConfigurationManager.AppSettings["Spid.ProductOTPMobile"];
        private readonly string _productCodeIndividual = ConfigurationManager.AppSettings["Spid.ProductCodeIndividual"];
        private readonly string _productCodeLegal = ConfigurationManager.AppSettings["Spid.ProductCodeLegal"];
        private readonly string _productCodeProfessional = ConfigurationManager.AppSettings["Spid.ProductCodeProfessional"];
        private readonly string _productCodeUnderage = ConfigurationManager.AppSettings["Spid.ProductCodeUnderage"];
        private readonly string _productFamilyCode = ConfigurationManager.AppSettings["Spid.ProductFamilyCode"];
        private readonly string _convIMPCDRL22 = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"];
        private readonly string _productCodeOtpDisplay = ConfigurationManager.AppSettings["Spid.ProductOTPDisplay"];

        // Identifications
        private readonly string _productIdentification_CIE = ConfigurationManager.AppSettings["Spid.Identification_cie"];
        private readonly string _productIdentification_CNS = ConfigurationManager.AppSettings["Spid.Identification_cns"];
        private readonly string _productIdentification_SIGNATURE = ConfigurationManager.AppSettings["Spid.Identification_signature"];
        private readonly string _productIdentification_REMOTE_SIGNATURE = ConfigurationManager.AppSettings["Spid.Identification_remote_signature"];
        private readonly string _productIdentification_SPID_PERSONAL = ConfigurationManager.AppSettings["Spid.Identification_spid_personal"];
        private readonly string _productIdentification_DEVISU = ConfigurationManager.AppSettings["Spid.ProductCodeDeVisu"];        

        private readonly DateTime _orderDate = DateTime.Now;
        private readonly List<ServiceOrderToProcess> _ordersToProcess = new List<ServiceOrderToProcess>();
        private readonly List<int> _ordersInserted = new List<int>();
        private List<ArubaOrderItem> _arubaOrderItems = new List<ArubaOrderItem>();
        private Dictionary<string, string> _itemID_orderID = new Dictionary<string, string>();
        private List<DTO.Voucher.Order.OrderItem> _voucherOrderItems = new List<DTO.Voucher.Order.OrderItem>();
        
        private readonly ISpidBusinessLayer _spidBl;

        public OPSaveOrderSpid(
            ISpidBusinessLayer spidBl,
            ESecurityOrder parameter, 
            DELIVERY_ModelInterface deliveryModelInterface, 
            TECHNO_COMM_ModelInterface technoCommModelInterface) 
            : base(parameter)
        {
            _deliveryModelInterface = deliveryModelInterface;
            _technoCommModelInterface = technoCommModelInterface;
            _spidBl = spidBl;
        }

        public override void Reverse() 
        {

            var msg = new System.Text.StringBuilder();

            try
            {
                _deliveryModelInterface.RollbackTransaction();
            }
            catch (Exception d)
            {
                msg.AppendLine($"Failed _deliveryModelInterface.RollbackTransaction : {d.Message}");
            }

            try
            {
                _technoCommModelInterface.RollbackTransaction();
            }
            catch (Exception t)
            {
                msg.AppendLine($"Failed _technoCommModelInterface.RollbackTransaction : {t.Message}");
            }

            if (_ordersInserted != null)
            {
                foreach (var orderId in _ordersInserted.Distinct().ToList())
                    try
                    {
                        _technoCommModelInterface.CancelOrder(orderId);
                    }
                    catch (Exception o)
                    {
                        msg.AppendLine($"Failed CancelOrder for OrderId: {orderId} - {o.Message}");
                    }
            }

            // blank result
            Result = null;

            if (msg.Length > 0)
                throw new Exception(msg.ToString());
        }

        public override void Run()
        {
            if (Parameter == null || Parameter.SpidOrder == null)
                return;            

            //Initialize base parameters.
            var order = Parameter.SpidOrder;
            var orderSubAccount = Parameter.SubAccount;
            var anagraphicData = Parameter.AnagraphicData;
            
            _commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            _technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            string SpidPriceListCode = SubConservation.ServiceHelper.SpidDefaultPriceListCode;
            bool hasConvention = false;
            bool isImport = false;
            bool PostponedPayment = false;
            bool isConventionImportWithOrderRenew = false;
            //Check Convention
            var conventionCode = Parameter.SpidOrder.ConventionCode;
            if (!string.IsNullOrEmpty(conventionCode))
            {
                isConventionImportWithOrderRenew = conventionCode.Equals(_convIMPCDRL22);

                var Comm_ReadModelInterface = new COMM_ReadModelInterface(null);
                var conventionData = Comm_ReadModelInterface.GetConventionData(Parameter.SpidOrder.ConventionCode, DateTime.Now.Date);
                if ((conventionData != null) && (conventionData.Any()))
                {
                    var conv = conventionData.FirstOrDefault();
                    if (conv != null)
                    {
                        var serviceTypeId = (int) DTO.Enums.ServiceType.SPID;
                        var customerEmail = Parameter.AnagraphicData.Anagrafica.Email;

                        #region SOLUZIONE INTERNA A ONE ARCH

                        var ownerData = new OwnerData() {Email = customerEmail};

                        // Instanzia la factory che raccoglie le logiche di validazione delle convenzioni
                        var conventionCheckerFactory = new ConventionCheckerFactory();

                        // Recupera la configurazione per la validazione della convenzione Prysmian
                        var prysmianDomains = ConfigurationManager.AppSettings["Prysmian.DomainsNames"]
                            .Split(new char[] {','}, StringSplitOptions.RemoveEmptyEntries).ToList();
                        var prysmianConventionCode = ConfigurationManager.AppSettings["Prysmian.ConventionCode"];

                        // Aggiunge il validatore Prysmian alla factory
                        conventionCheckerFactory.AddConventionChecker(
                            new ConventionCheckerPrysmian(
                                new PrysmianConventionConfigurationSection()
                                {
                                    ConventionCode = prysmianConventionCode,
                                    ServiceTypeId = serviceTypeId,
                                    EmailDomains = prysmianDomains
                                }));

                        // Verifica la validità della convenzione per la richiesta
                        var res = new ConventionManager(conventionCheckerFactory, _commReadModelInterface)
                            .CheckUserEnabledToConvention(serviceTypeId, conventionCode, ownerData);

                        if (!res.Success)
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_CONVENTION_CUSTOMER_EMAIL_NOT_VALID.AddPar(new[] {customerEmail, conventionCode}));

                        #endregion SOLUZIONE INTERNA A ONE ARCH

                        SpidPriceListCode = conv.PriceListCode;
                        hasConvention = true;
                        isImport = conv.ConventionTypeID == IMPORT_CONVENTION_TYPE_ID; //Important: import convention does not have delivery costs
                        if (conv.ConventionPayerTypeID.HasValue)
                        {
                            var typePayment = _commReadModelInterface.GetConventionPayerTypes(conv.ConventionPayerTypeID.Value);
                            if (typePayment != null && typePayment.Any())
                            {
                                var f = typePayment.Select(y => y.ConventionPayerTypeID).ToList();
                                PostponedPayment = f != null && f.Any() && !f.Contains((int) DTO.Enums.ConventionPayerTypes.Customer);
                            }
                        }
                    }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_CONVENTION_NOT_FOUND);
                }
            }

            //Checking selected Payment
            if (Parameter.SelectedPayment != null && !string.IsNullOrWhiteSpace(Parameter.SelectedPayment.PaymentTypeSubCode))
                selectedPaymentType = (int)_spidBl.GetPaymentType(Parameter.SelectedPayment.PaymentTypeSubCode);
            else if (PostponedPayment)
                selectedPaymentType = (int) ArubaPaymentTypes.PagamentoPosticipato30ggFineMese;

            var catalog = _commReadModelInterface.GetCatalog(null, brandCode, _rootCategoryCode, false, null, SpidPriceListCode);
            _priceListCode = catalog.PriceList.PriceListCode;

            _orderHelper = new CatalogOrderHelper(catalog);
            _salesAreaId = _technoCommReadModelInterface.GetSalesAreaIdByName(_salesAreaName);
            _anagraphicCode = anagraphicData.Anagrafica.CodiceAnagrafico;

            int principalServiceLinkId = 0;
            int voucherOrderID = 0;


            orderUserContext.IDAnagrafica = Parameter.AnagraphicData.Anagrafica.IDAnagrafica;
            orderUserContext.CompanyCode = brandCode.ToUpper();

            // Aggiunto spid professional, per cui il cliente può avere già uno spid di diverso tipo

            Business.ReadModel.GetSpidIdentityServiceResult spidService = null;

            if (order.SpidIdentityId.HasValue)
            {
                // per rinnovi e upselling arrivo già con il serviceid di riferimento dell'identità
                spidService = _deliveryReadModelInterface.GetSpidIdentityService(order.SpidIdentityId.Value);
            }
            else
            {
                var spidServiceAll = _deliveryReadModelInterface.GetSpidIdentityServicesForCustomer(orderUserContext.IDAnagrafica)
                    .Where(x => x.SpidIdentityTypeCode == order.RootProductCode);

                // Spid minori consente acquisti multipli ma uno per cf del subaccount
                if (order.RootProductCode.Equals(_productCodeUnderage, StringComparison.InvariantCultureIgnoreCase))
                {
                    // posso avere molteplici identity minori
                    spidServiceAll.Where(x => x.ParentServiceID == null).ToList().ForEach(identity =>
                    {
                        var serviceId = identity.ServiceID;

                        if (orderSubAccount != null) // valorizzato solo per i primi ordini identità
                    {
                        // se c'è gia un subaccount con lo stesso nome restituisco errore
                        var hasSubAccountData = _deliveryReadModelInterface.GetSpidSubAccount(serviceId).Any(x => x.Nome == orderSubAccount.Nome);

                            if (hasSubAccountData && spidService == null)
                            {
                                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_UNDERAGE_ALREADY_PRESENT);
                            //spidService = hasSubAccountData ? identity : null;
                        }
                        }


                    });
                }
                // tutti gli altri prodotti, identità singola
                else
                    spidService = spidServiceAll.FirstOrDefault();

            }

            if (spidService != null)
            {
                //Getting user info from previous order
                var service = _deliveryReadModelInterface.GetSpidServiceDetail(spidService.ServiceID);
                orderUserContext.LoginID = service.LoginID.GetValueOrDefault();
                orderUserContext.Login = service.Login;
                orderUserContext.CompanyID = spidService.CompanyID;

                // Aggiunto spid professional, per cui il cliente può avere già uno spid di diverso tipo
                spidService.L3Services = _deliveryReadModelInterface.GetSpidL3ServicesForCustomer(orderUserContext.IDAnagrafica)
                    .Where(x=>x.ParentServiceID==service.ServiceID);
            }
            else
            {
                //non ho spid: primo ordine: uso le credenziali utente passate nel contesto
                orderUserContext.LoginID = UserContext.IDLoginTechnorail.Value;
                orderUserContext.Login = UserContext.UserName;
                orderUserContext.CompanyCode = UserContext.CompanyCode;
                orderUserContext.CompanyID = UserContext.CompanyID;
            }

            string context = string.Empty;
            int countL3 = 0;
            if (!(spidService == null || spidService.L3Services == null))
                countL3 = spidService.L3Services.Count(x => x.SpidL3Code == SPID_L3_PRODUCT_CODE);

            if (spidService == null || spidService.L3Services == null || countL3 == 0)
                context = SPID_L3_DISCOUNT_CONTEXT;

            var result = new DTO.ESecuritySpidOrderInternalResult()
            {
                
                //IsFirstOrder = (spidService == null) && !isConventionImportWithOrderRenew, //For renew or upselling setted to FALSE.
                IsFirstOrder =!order.SpidIdentityId.HasValue,
                OrderDate = _orderDate,
                SendMail = true,
                IdentificationType = Parameter.SpidOrder.IdentityRecognitionSelectedCode,
                ShipmentDetail = Parameter.SpidOrder.ShipmentDetail,
                ProductCode = Parameter.SpidOrder.RootProductCode,
                Login = orderUserContext.Login
            };
            
            //Take principal article.
            var principalArticleId = _commReadModelInterface.GetTechnorailPrincipalArticleIdByProductCategory(_rootCategoryCode);
            if (!principalArticleId.HasValue)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_PRINCIPALARTICLEID_MAPPING_NOT_FOUND.AddPar(_rootCategoryCode));


            // CHECK FISCALCODE
            if (  result.IsFirstOrder
               && !string.IsNullOrWhiteSpace(Parameter.SpidOrder.RootProductCode)
               && (Parameter.SpidOrder.RootProductCode.Equals(_productCodeIndividual) || Parameter.SpidOrder.RootProductCode.Equals(_productCodeProfessional) || Parameter.SpidOrder.RootProductCode.Equals(_productCodeUnderage))
               && !string.IsNullOrWhiteSpace(Parameter.AnagraphicData.Anagrafica.CodiceFiscale)
               && !Utils.FiscalValidator.IsFormalFiscalCodeValid(
                    Parameter.AnagraphicData.Anagrafica.CodiceFiscale,
                    Parameter.AnagraphicData.Anagrafica.Stato, true)
               )
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_INVALID_FISCALCODE);

            // verifica su ordini non evasi
            //if (spidService != null && _spidBl.HasPendingOrdersToProcess(spidService.ServiceID))
            //{
            //    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_UNPROCESSED_SERVICES);
            //}


            int mainOrderID = 0;
            //Insert articles.    
            if (order.OrderItems != null && order.OrderItems.Any())
            {
                bool containsRenew = order.OrderItems.Any(i => i.PricingType.Equals(PricingType.Renew) || i.PricingType.Equals(PricingType.Extend));
                int identityExtensionDuration = 0;
                //Take first root element then children.
                foreach (var product in order.OrderItems.OrderByDescending(o => o.IsRoot))
                {
                    if ((product.ProductCode == _productCodeIndividual || product.ProductCode == _productCodeLegal || product.ProductCode == _productCodeProfessional || product.ProductCode == _productCodeUnderage) && (product.Duration.Equals(0)))
                    {
                        identityExtensionDuration = product.Renew_ExpMonths.GetValueOrDefault(0);
                        if (identityExtensionDuration == 0)
                        {
                            principalServiceLinkId = spidService.ServiceID;
                            continue; //Identity with no duration: nothing to do, continue with next item
                        }
                    }

                    //Insert or reuse order.
                    bool newOrderId = false;
                    int orderId = GetOrderId(product, ref mainOrderID, ref newOrderId);

                    //Inserting convention 

                    if (hasConvention && newOrderId && (!isImport || spidService == null))
                        _technoCommModelInterface.InsertOrderConvention(orderId, Parameter.SpidOrder.ConventionCode);

                    if (product.IsRoot)
                    {

                        if (spidService == null)
                        {
                            //First purchase.
                            //Create master service.
                            principalServiceLinkId = _deliveryModelInterface.CreateNewDeliveryService(new DTO.DeliveryService()
                            {
                                ClassOfService = ClassOfService.Spid,
                                CompanyID = orderUserContext.CompanyID,
                                CustomerID = orderUserContext.IDAnagrafica,
                                LoginID = orderUserContext.LoginID,
                                Login = orderUserContext.Login,
                                OrderID = orderId,
                                ParentServiceID = null,
                                ProvisioningType = ProvisioningType.Spid,
                                Quantity = 1
                            });

                            //Create identity service.
                            _deliveryModelInterface.CreateSpidIdentityService(new DTO.SpidIdentityService()
                            {
                                IdentificationTypeCode = order.IdentityRecognitionSelectedCode,
                                ServiceId = principalServiceLinkId,
                                IdentityTypeCode = product.ProductCode
                            });

                            //Create identity sub account se necessario
                            if(orderSubAccount!=null)
                            {
                                //Salvo subaccount, al momento solo spid minori
                                orderSubAccount.ServiceId = principalServiceLinkId;
                                _deliveryModelInterface.CreateSpidIdentitySubaccount(orderSubAccount);
                            }

                            //insert Identity Item (L1)
                            decimal priceOfItem = InsertOrderItem(product, mainOrderID, principalServiceLinkId, _tableNameLinkIdentity, context, 1);

                            //Add order to process.
                            AddOrderServiceToProcess(product.ProductCode, orderId, principalServiceLinkId);

                            result.IdentityOrderId = orderId;
                            result.IdentityDuration = product.Duration;
                            result.IdentityPrice = priceOfItem;
                            result.IdentityType = GetIdentityName(order.RootProductCode);
                            result.ProductCode = product.ProductCode;
                        }
                        else
                        {
                            
                            //Upselling or renew.
                            principalServiceLinkId = spidService.ServiceID;

                            //Renew.
                            if ((product.Duration > 0) || (product.Renew_ExpMonths.GetValueOrDefault() > 0))
                            {
                                //Insert identity renew item (L1).
                                decimal priceOfItem = InsertOrderItem(product, orderId, principalServiceLinkId, _tableNameLinkIdentity);

                                //Add order to process.
                                AddOrderServiceToProcess(product.ProductCode, orderId, principalServiceLinkId);
                               
                                result.IdentityOrderId = orderId;
                                //TODOLS aggiunto x 12
                                result.IdentityDuration = product.Renew_ServiceID.GetValueOrDefault() > 0 ? product.Renew_ExpMonths.GetValueOrDefault(0) : product.Duration*12; //Expressed in month.
                                result.IdentityPrice = priceOfItem;
                                result.IdentityType = GetIdentityName(order.RootProductCode);
                            }
                        }
                    }
                    else
                    {
                        //Others products.
                        var productCategory = _orderHelper.GetCategoryCodeOfProduct(product.ProductCode);

                        //OTP category.
                        if (_otpCategoryCodes.Contains(productCategory))
                        {
                            decimal priceOfItem = 0;
                            int productDuration = 0;

                            if ((product.PricingType.Equals(PricingType.Renew) || product.PricingType.Equals(PricingType.Extend)) && product.Renew_ServiceID.HasValue)
                            {
                                productDuration = (product.Renew_ExpMonths != null && product.Renew_ExpMonths > 0) ? product.Renew_ExpMonths.GetValueOrDefault() : product.Duration * 12;
                                                               //Insert item.
                                priceOfItem += InsertOrderItem(product, orderId, product.Renew_ServiceID.Value, _tableNameLinkOtp, isAutoRenew: order.IsAutoRenew, identityExtensionDuration: identityExtensionDuration);

                                //Add order to process.
                                AddOrderServiceToProcess(product.ProductCode, orderId, product.Renew_ServiceID.Value);
                            }
                            else
                            {
                                if (_productCategoriesNeedShipmentInfo.Contains(productCategory) && order.ShipmentDetail == null && !isImport)
                                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_MISSING_SHIPMENT_INFO_FOR_OTP);

                                if (_productCategoriesNeedShipmentInfo.Contains(productCategory) && order.OrderItems.All(oi => oi.ProductCode != _productCodeShippingCost) && !isImport)
                                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_MISSING_SHIPPING_COST_FOR_OTP);

                                for (int k = 0; k < product.Quantity; k++)
                                {
                                    //Create OTP master service.
                                    int serviceLinkId = _deliveryModelInterface.CreateNewDeliveryService(new DTO.DeliveryService()
                                    {
                                        ClassOfService = ClassOfService.Spid,
                                        CompanyID = orderUserContext.CompanyID,
                                        CustomerID = orderUserContext.IDAnagrafica,
                                        LoginID = orderUserContext.LoginID,
                                        Login = orderUserContext.Login,
                                        OrderID = orderId,
                                        ParentServiceID = principalServiceLinkId,
                                        ProvisioningType = ProvisioningType.Spid,
                                        Quantity = 1
                                    });

                                    //Create OTP detail service.
                                    _deliveryModelInterface.CreateSpidOTPService(new DTO.SpidOTPService()
                                    {
                                        ServiceId = serviceLinkId,
                                        OTPTypeProductCode = product.ProductCode,
                                        Quantity = 1,
                                        Duration = product.Renew_ExpMonths.GetValueOrDefault(0) > 0 ? product.Renew_ExpMonths.Value : product.Duration * 12
                                    });


                                    //Insert Item
                                    priceOfItem += InsertOrderItem(product, orderId, serviceLinkId, _tableNameLinkOtp, context, k + 1);
                                    productDuration = product.Renew_ExpMonths.GetValueOrDefault(0) > 0 ? product.Renew_ExpMonths.Value : product.Duration * 12;

                                    //Add order to process.
                                    AddOrderServiceToProcess(product.ProductCode, orderId, serviceLinkId);

                                }

                                if (_productCategoriesNeedShipmentInfo.Contains(productCategory) && order.ShipmentDetail != null && !isImport)
                                {
                                    //Insert delivery data.
                                    var inserDatiSpedizioneOrdineResult = _technoCommModelInterface.InserDatiSpedizioneOrdine(orderId, orderUserContext.LoginID, order.ShipmentDetail);

                                    if (inserDatiSpedizioneOrdineResult.ReturnValue <= 0)
                                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_INSERT_SHIPMENT_INFORMATIONS_FAILED.AddPar(inserDatiSpedizioneOrdineResult.DescErrore));
                                }
                            }

                            if (result.OTPs == null)
                                result.OTPs = new List<DTO.ESecuritySpidOtpOrderInternalResult>();

                            // InsertOrderItem potrebbe impostare una duration diversa da quella di product,
                            // quindi si recupera l'ultimo item inserito e si prende duration da quello
                            int duration = productDuration;
                            var lastInsertedItem = _arubaOrderItems.Last();
                            if (lastInsertedItem != null || lastInsertedItem.TableNameLink == "Arubadelivery.SpidOTPServices")
                            {
                                duration = lastInsertedItem.Duration.Value;
                            }

                            result.OTPs.Add(new DTO.ESecuritySpidOtpOrderInternalResult()
                            {
                                Duration = duration,
                                OtpOrderId = orderId,
                                OtpType = _orderHelper.GetProductName(product.ProductCode),
                                ProductCode = product.ProductCode,
                                Price = priceOfItem,
                                Quantity = product.Quantity,
                                ParentExpirationDate = spidService != null ? spidService.ExpiresOnUtc : null
                            });
                        }
                        else if (_l3CategoriesCode.Contains(productCategory))
                        {
                            //L3 category.
                            decimal priceOfItem = 0;

                            if ((
                                product.PricingType.Equals(PricingType.Renew) || product.PricingType.Equals(PricingType.Extend)
                                ) 
                                && product.Renew_ServiceID.HasValue
                            )
                            {
                                int productDuration = (product.Renew_ExpMonths != null && product.Renew_ExpMonths > 0) ? product.Renew_ExpMonths.GetValueOrDefault() : product.Duration * 12;
                                //Insert item.
                                priceOfItem += InsertOrderItem(product, orderId, product.Renew_ServiceID.Value, _tableNameLinkL3, isAutoRenew: order.IsAutoRenew, identityExtensionDuration: identityExtensionDuration);

                                //Add order to process.
                                AddOrderServiceToProcess(product.ProductCode, orderId, product.Renew_ServiceID.Value);
                            }
                            else
                            {
                                for (int k = 0; k < product.Quantity; k++)
                                {
                                    //Create OTP master service.
                                    int serviceLinkId = _deliveryModelInterface.CreateNewDeliveryService(new DTO.DeliveryService()
                                    {
                                        ClassOfService = ClassOfService.Spid,
                                        CompanyID = orderUserContext.CompanyID,
                                        CustomerID = orderUserContext.IDAnagrafica,
                                        LoginID = orderUserContext.LoginID,
                                        Login = orderUserContext.Login,
                                        OrderID = orderId,
                                        ParentServiceID = principalServiceLinkId,
                                        ProvisioningType = ProvisioningType.Spid,
                                        Quantity = 1
                                    });

                                    //Create OTP detail service.
                                    _deliveryModelInterface.CreateSpidL3Service(new DTO.SpidL3Service()
                                    {
                                        ServiceId = serviceLinkId,
                                        L3TypeProductCode = product.ProductCode,
                                        Quantity = 1,
                                        Duration = product.Renew_ExpMonths.GetValueOrDefault(0) > 0 ? product.Renew_ExpMonths.Value : product.Duration * 12
                                    });

                                    //Insert Item
                                    priceOfItem += InsertOrderItem(product, orderId, serviceLinkId, _tableNameLinkL3, context, k + 1, identityExtensionDuration: identityExtensionDuration);

                                    //Add order to process.
                                    AddOrderServiceToProcess(product.ProductCode, orderId, serviceLinkId);
                                }
                            }

                            if (result.L3s == null)
                                result.L3s = new List<DTO.ESecuritySpidL3OrderInternalResult>();
                            // InsertOrderItem potrebbe impostare una duration diversa da quella di product,
                            // quindi si recupera l'ultimo item inserito e si prende duration da quello
                            int lastInsertedDuration = product.Renew_ExpMonths.GetValueOrDefault(0) > 0 ? product.Renew_ExpMonths.Value : product.Duration * 12;
                            var lastInsertedItem = _arubaOrderItems.Last();
                            if (lastInsertedItem != null || lastInsertedItem.TableNameLink == "Arubadelivery.SpidL3Services")
                            {
                                lastInsertedDuration = lastInsertedItem.Duration.Value;
                            }

                            result.L3s.Add(new DTO.ESecuritySpidL3OrderInternalResult()
                            {
                                Duration = lastInsertedDuration, // product.Renew_ExpMonths.GetValueOrDefault(0) > 0 ? product.Renew_ExpMonths.Value : product.Duration * 12,
                                L3OrderId = orderId,
                                L3Type = _orderHelper.GetProductName(product.ProductCode),
                                ProductCode = product.ProductCode,
                                Price = priceOfItem,
                                Quantity = product.Quantity,
                                ParentExpirationDate = spidService != null ? spidService.ExpiresOnUtc : null
                            });
                        }
                        else
                        {
                            // DEVISU E ALTRI RICONOSCIMENTI
                            
                            // RICONOSCIMENTO IDENTITY PER APPLICARE I MODIFICATORI PREZZO DVO
                            string previousIdentificationProductCode = "";
                            if (spidService != null)
                            {
                                previousIdentificationProductCode = spidService.SpidIdentificationTypeCode;
                            }

                            //Insert Item
                            decimal priceOfItem = InsertOrderItem(product, orderId, principalServiceLinkId, _tableNameLinkIdentity, context, 1,previousIdentificationCode: previousIdentificationProductCode);

                            //Shipping price.
                            if (product.ProductCode == _productCodeShippingCost)
                            {
                                result.ShippingPrice = priceOfItem;
                            }

                            // Riconoscimento
                            string[] allIdentifications = { _productIdentification_CIE, _productIdentification_CNS , _productIdentification_SIGNATURE , _productIdentification_REMOTE_SIGNATURE , _productIdentification_SPID_PERSONAL, _productIdentification_DEVISU };
                            if (allIdentifications.Contains(product.ProductCode))
                            {
                             
                                result.Identification=new DTO.ESecuritySpidIdentificationOrderInternalResult()
                                {
                                    OrderId = orderId,
                                    Price=priceOfItem,
                                    Quantity=1,
                                    ProductCode= product.ProductCode,
                                    Duration=0
                                };

                            }

                            //Add order to process.
                            AddOrderServiceToProcess(product.ProductCode, orderId, principalServiceLinkId);
                        }

                        //Insert correlation orders.
                        if ((mainOrderID > 0) && (orderId != mainOrderID))
                        {
                            _technoCommModelInterface.InsertOrderCorrelation(mainOrderID, orderId);
                        }
                    }
                }
            }

            //Voucher
            if (!string.IsNullOrWhiteSpace(Parameter.VoucherCode))
            {
                voucherOrderID = GetOrderId(null, ref mainOrderID);

                var voucherUtilities = new VoucherUtilities(UserContext);
                var purchaseTypeCode = "2"; // First purchase
                var orderItems = new List<ArubaOrderItem>();
                var discountItemResponse = voucherUtilities.GetVoucherDiscountItem(Parameter.VoucherCode, _productFamilyCode, purchaseTypeCode, _arubaOrderItems, voucherOrderID, _voucherOrderItems);

                if (discountItemResponse != null && discountItemResponse.OrderItem != null)
                {
                    var itemId = TryToInsertItem(discountItemResponse.OrderItem);

                    AddOrderItem(mainOrderID.ToString(), itemId.ToString());
                    _totalDiscountOrder = -(discountItemResponse.OrderItem.Price ?? 0);
                    result.VoucherUsed = discountItemResponse.VoucherUsed;
                }

                if (!_ordersInserted.Contains(voucherOrderID))
                {
                    _ordersInserted.Add(voucherOrderID);
                }
            }

            result.Total = _totalOrder - _totalDiscountOrder;
            result.TotalDiscount = _totalDiscountOrder;
            result.MainOrderId = mainOrderID;
            result.ServiceOrdersToProcess = _ordersToProcess;
            result.OrdersInserted = _ordersInserted;

            if (principalServiceLinkId > 0)
            {
                result.MainServiceId = principalServiceLinkId;
            }
            else
            {
                //If principalServiceLinkId is == 0 get principal serviceId because is a sub service
                var subService = _ordersToProcess.FirstOrDefault();
                if (subService != null)
                {
                    var mainServiceId = _deliveryReadModelInterface.GetServiceParentId(subService.ServiceId);
                    if (mainServiceId.HasValue)
                    {
                        result.MainServiceId = mainServiceId.Value;
                    }
                }
            }

            result.IDItems_OrderID = new Dictionary<string, string>(_itemID_orderID);

            Result = result;
        }

        private int GetOrderId(ESecurityOrderItem itm, ref int mainOrder, ref bool isNewOrderId)
        {
            int currMainOrder = mainOrder;
            int orderID = GetOrderId(itm, ref mainOrder);

            isNewOrderId = currMainOrder != orderID;

            return orderID;
        }

        private int GetOrderId(ESecurityOrderItem itm, ref int mainOrder)
        {
            if (itm == null)
            {
                //Itm null è usato solo per i voucher
                if (mainOrder == 0)
                {
                    mainOrder = InsertOrderID();
                }

                return mainOrder;
            }

            if ((itm.ProductCode == _productCodeIndividual || itm.ProductCode == _productCodeLegal || itm.ProductCode==_productCodeProfessional || itm.ProductCode == _productCodeUnderage) && (itm.Duration > 0 || itm.Renew_ExpMonths.GetValueOrDefault(0) > 0))
            {
                if(itm.Renew_ServiceID.HasValue && _spidBl.HasPendingOrdersToProcess(itm.Renew_ServiceID.Value))
                {
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_UNPROCESSED_SERVICES);
                }
                //E' un'identità ed ha una durata specificata
                mainOrder = InsertOrderID(); //Crea l'ordine principale

                return mainOrder;
            }

            if (_productCodesInPrincipalOrder.Contains(itm.ProductCode))
            {
                //E' un costo accessorio
                if (mainOrder == 0)
                {
                    mainOrder = InsertOrderID();
                }

                return mainOrder; //deve usare il main order
            }

            return InsertOrderID();
        }

        private int InsertOrderID()
        {
            //Take principal article.
            var principalArticleId = _commReadModelInterface.GetTechnorailPrincipalArticleIdByProductCategory(_rootCategoryCode);
            if (!principalArticleId.HasValue)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_PRINCIPALARTICLEID_MAPPING_NOT_FOUND.AddPar(_rootCategoryCode));

            var orderInsertedResult = _technoCommModelInterface.InsertOrder(new DTO.ArubaOrder()
            {
                ArticleID = principalArticleId.Value,
                CustomerID = orderUserContext.IDAnagrafica,
                IpAddress = ClientIP,
                RivAna = 230,
                OrderDate = _orderDate,
                PaymentType = selectedPaymentType.ToString()
            });

            if (orderInsertedResult.ReturnValue <= 0)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_INSERT_ORDER.AddPar(orderInsertedResult.DescErrore));

            return orderInsertedResult.ReturnValue;
        }


        private void AddOrderServiceToProcess(string productCode, int orderId, int serviceId)
        {
            if(!_ordersInserted.Contains(orderId))
                _ordersInserted.Add(orderId);

            if (!_productCodesNotInOrderToProcess.Contains(productCode))
            {
                //Add order to process queue
                if (!_ordersToProcess.Any(o => o.OrderId == orderId && o.ServiceId == serviceId))
                {
                    _ordersToProcess.Add(new ServiceOrderToProcess()
                    {
                        OrderId = orderId,
                        ServiceId = serviceId
                    });
                }
            }
        }

        private decimal InsertOrderItem(
            ESecurityOrderItem product,
            int orderId, 
            int serviceId, 
            string serviceTableName,
            string context = null, 
            int? currentItemQuantity = null, 
            string previousIdentificationCode = null, 
            bool? isAutoRenew = null,
            int identityExtensionDuration = 0)
        {
            decimal resultCost = 0;

            //Get article id.
            var productMapping = _commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(product.ProductCode);
            if (!productMapping.HasValue)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ARTICLEID_MAPPING_NOT_FOUND.AddPar(product.ProductCode));

            //Get price.
            var productPriceActivation = _orderHelper.GetProductPrice(product.ProductCode, PricingType.Activation);
            var productPriceActivationeModifier = _orderHelper.GetPriceModifiers(product.ProductCode, PricingType.Activation);
            var productPriceFirstPurchase = _orderHelper.GetProductPrice(product.ProductCode, PricingType.FirstPurchase);
            var productPriceFirstPurchaseModifier = _orderHelper.GetPriceModifiers(product.ProductCode, PricingType.FirstPurchase);
            var productPriceUpgrade = _orderHelper.GetProductPrice(product.ProductCode, PricingType.Upgrade);
            var customPriceModifiers = _orderHelper.GetCustomPriceModifiers(product.ProductCode);
            var productPriceRenew = _orderHelper.GetProductPrice(product.ProductCode, PricingType.Renew);

            if (!(orderUserContext.IDAnagrafica > 0))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_CUSTOMERID_NOT_FOUND.AddPar("NULL VALUE"));

            int customerId = orderUserContext.IDAnagrafica;

            //Add activation item.
            if (productPriceActivation.HasValue && product.PricingType.Equals(PricingType.Activation))
            {

                // NOTA i riconoscimenti vengono forzati a PricingType.Activation da onecart (comportamento pregresso)
                // ma i modificatori sono con PricingType.FirstPurchase perchè onecart funziona con PricingType.FirstPurchase (2)

                bool isPromotionArticle = false;
                var cost = productPriceActivation.Value;
                var rootCode = Parameter.SpidOrder.RootProductCode;
               
                // Primo ordine Riconoscimento Elettronico (non DVO)
                string[] allIdentificationsRE = { _productIdentification_CIE, _productIdentification_CNS, _productIdentification_SIGNATURE, _productIdentification_REMOTE_SIGNATURE, _productIdentification_SPID_PERSONAL };
                if (allIdentificationsRE.Contains(product.ProductCode) && productPriceFirstPurchaseModifier.Any() && string.IsNullOrEmpty(previousIdentificationCode))
                {
                    // applico modificatore
                    // i modificatori sono collegati all'identità tramite parentProductCode
                    var identificationModifier = productPriceFirstPurchaseModifier
                        .Where(x=> x.ParentProductCode != null && x.ParentProductCode.Equals(rootCode,StringComparison.InvariantCultureIgnoreCase))
                        .FirstOrDefault();
                    if (identificationModifier != null)
                    {
                        cost = identificationModifier.Price.GetValueOrDefault();
                    }
                    
                }

                // MODIFICATORE UPSELLING DVO
                // (per upselling è l'unico modificatore, se ne occorressero diversi occorrerà implementare la reflection)
                if (product.ProductCode.Equals(_productIdentification_DEVISU,StringComparison.InvariantCultureIgnoreCase) 
                    && customPriceModifiers.Any()
                    && !string.IsNullOrEmpty(previousIdentificationCode))
                {
                    if (previousIdentificationCode.Equals(_productIdentification_DEVISU, StringComparison.InvariantCultureIgnoreCase))
                    {
                        throw new Exception("DVO already bought.");
                    }

                    // applico modificatore (per DVO è unico per tutte le identità)
                    var identificationModifier = customPriceModifiers
                        .First();

                    Type customModifier = Type.GetType(identificationModifier.CustomModifier);
                    // se è in un altra assembly GetType restituisce null, ritento nella assembly delle Extensions
                    if (customModifier == null) customModifier = GetConcreteModifierFromExtensions(identificationModifier.CustomModifier);
                    if (customModifier != null)
                    {
                        // Il modificatore valuta la combinazione tipoIdentità-tipoRiconoscimentoIdentità per capire se era un RE a pagamento
                        // se precedente riconoscimento era a pagamento applico modificatore prezzo per dvo (10... euro anzichè 19.90)
                        var modifierInstance = (SpidUpsellingDVOOrderModifier)Activator.CreateInstance(customModifier);
                        decimal? newCost = modifierInstance.ApplyModifier(identificationModifier.Price.GetValueOrDefault(), product.ProductCode, previousIdentificationCode, rootCode);
                        if (newCost.HasValue)
                            cost = newCost.Value;
                    }

                }


                if (currentItemQuantity.HasValue)
                {
                    var discount = GetUnitDiscountProduct(product, cost, PricingType.Activation, context, currentItemQuantity.Value, 1);
                    isPromotionArticle = discount > 0;
                    cost -= discount ?? 0;
                }

                var itemToInsert = new DTO.ArubaOrderItem()
                {
                    OrderID = orderId,
                    AnagFatID = customerId,
                    ArticleID = productMapping.Value,
                    Price = cost,
                    Duration = 0,
                    FuturePrice = null,
                    LinkID = serviceId,
                    SaleAreaID = _salesAreaId,
                    TableNameLink = serviceTableName,
                    AnagraphicCode = _anagraphicCode,
                    Quantity = 1,
                    DismissFlag = false,
                    EvadedFlag = false,
                    Renew = 0,
                    InvoiceClosedFlag = false,
                    ModifyType = 0,
                    SaleTypeID = 2,
                    LooseCreditFlag = false,
                    PaymentTypeId = selectedPaymentType
                };

                itemToInsert.ItemsID = TryToInsertItem(itemToInsert);
                _arubaOrderItems.Add(itemToInsert);
                AddOrderItem(orderId.ToString(), itemToInsert.ItemsID.ToString());
                _voucherOrderItems.Add(new DTO.Voucher.Order.OrderItem()
                {
                    Amount = cost,
                    Code = itemToInsert.ItemsID.HasValue ? "I" + itemToInsert.ItemsID.ToString() : Guid.NewGuid().ToString(),
                    IsPromotionalArticle = isPromotionArticle,
                    ArticleCode = itemToInsert.ArticleID.ToString(),
                    MetadataItems = null,
                    ProductFamilyCode = _productFamilyCode,
                    PurchaseTypeCode = "2",
                    VAT = 0,
                });

                _totalOrder += cost;
                resultCost += cost;
            }

            //Add first purchase item.
            if (productPriceFirstPurchase.HasValue && product.PricingType.Equals(PricingType.FirstPurchase))
            {
                bool isPromotionArticle = false;

                var costForVoucherApplication = productPriceFirstPurchase.Value; //Voucher applies only on first year, so duration is 1
                var cost = productPriceFirstPurchase.Value * product.Duration;

                if (!String.IsNullOrWhiteSpace(context) && currentItemQuantity.HasValue)
                {
                    var discountForVoucherCost = GetUnitDiscountProduct(product, costForVoucherApplication, PricingType.FirstPurchase, context, currentItemQuantity.Value, 1);
                    var discount = GetUnitDiscountProduct(product, cost, PricingType.FirstPurchase, context, currentItemQuantity.Value);
                    isPromotionArticle = discount > 0;
                    cost -= discount ?? 0;
                    costForVoucherApplication -= discountForVoucherCost ?? 0;
                }

                var itemToInsert = new DTO.ArubaOrderItem()
                {
                    OrderID = orderId,
                    AnagFatID = customerId,
                    ArticleID = productMapping.Value,
                    Price = cost,
                    Duration = product.Renew_ExpMonths.GetValueOrDefault(0) > 0 ? product.Renew_ExpMonths : product.Duration * 12,
                    FuturePrice = null,
                    LinkID = serviceId,
                    SaleAreaID = _salesAreaId,
                    TableNameLink = serviceTableName,
                    AnagraphicCode = _anagraphicCode,
                    Quantity = 1,
                    DismissFlag = false,
                    EvadedFlag = false,
                    Renew = 0,
                    InvoiceClosedFlag = false,
                    ModifyType = 0,
                    SaleTypeID = 2,
                    LooseCreditFlag = false,
                    PaymentTypeId = selectedPaymentType
                };

                itemToInsert.ItemsID = TryToInsertItem(itemToInsert);

                _arubaOrderItems.Add(itemToInsert);
                AddOrderItem(itemToInsert.OrderID.ToString(), itemToInsert.ItemsID.ToString());

                _voucherOrderItems.Add(new DTO.Voucher.Order.OrderItem()
                {
                    Amount = costForVoucherApplication,
                    Code = itemToInsert.ItemsID.HasValue ? "I" + itemToInsert.ItemsID.ToString() : Guid.NewGuid().ToString(),
                    IsPromotionalArticle = isPromotionArticle,
                    ArticleCode = itemToInsert.ArticleID.ToString(),
                    MetadataItems = null,
                    ProductFamilyCode = _productFamilyCode,
                    PurchaseTypeCode = "2",
                    VAT = 0,
                });

                _totalOrder += cost;
                resultCost += cost;
            }

            //Add upgrade purchase item.
            if (productPriceUpgrade.HasValue && product.PricingType.Equals(PricingType.Upgrade))
            {
                bool isPromotionArticle = false;

                var costForVoucherApplication = productPriceUpgrade.Value; //Voucher applies only on first year, so duration is 1
                var cost = productPriceUpgrade.Value * product.Duration;
                // customPriceModifiers hanno idTipoAcquisto 1 (Attivazione) invece di 4 (upgrade)
                var upgradeCustomPriceModifiers = customPriceModifiers.Where(m => m.PricingTypeID == (int)PricingType.Activation);

                if (customPriceModifiers.Count() > 0)
                {
                    var upgradeModifier = upgradeCustomPriceModifiers.FirstOrDefault();
                    var customModifier = Type.GetType(upgradeModifier.CustomModifier);
                    if (customModifier != null)
                    {
                        var method = customModifier.GetMethod("ApplyModifiers", BindingFlags.Public);
                        if (method != null)
                        {
                            var modifierInstance = Activator.CreateInstance(customModifier);
                            var resultModifier = method.Invoke(modifierInstance, new object[] { upgradeModifier }) as Business.ReadModel.ProductPricing;
                            if (resultModifier != null)
                            {
                                cost = resultModifier.Price * product.Duration;
                            }
                        }
                    }
                }


                if (!String.IsNullOrWhiteSpace(context) && currentItemQuantity.HasValue)
                {
                    var discountForVoucherCost = GetUnitDiscountProduct(product, costForVoucherApplication, PricingType.Upgrade, context, currentItemQuantity.Value, 1);
                    var discount = GetUnitDiscountProduct(product, cost, PricingType.Upgrade, context, currentItemQuantity.Value);
                    isPromotionArticle = discount > 0;
                    cost -= discount ?? 0;
                    costForVoucherApplication -= discountForVoucherCost ?? 0;
                }

                var itemToInsert = new DTO.ArubaOrderItem()
                {
                    OrderID = orderId,
                    AnagFatID = customerId,
                    ArticleID = productMapping.Value,
                    Price = cost,
                    Duration = product.Renew_ExpMonths.GetValueOrDefault(0) > 0 ? product.Renew_ExpMonths : product.Duration * 12,
                    FuturePrice = null,
                    LinkID = serviceId,
                    SaleAreaID = _salesAreaId,
                    TableNameLink = serviceTableName,
                    AnagraphicCode = _anagraphicCode,
                    Quantity = 1,
                    DismissFlag = false,
                    EvadedFlag = false,
                    Renew = 0,
                    InvoiceClosedFlag = false,
                    ModifyType = 0,
                    SaleTypeID = 8, // upgrade
                    LooseCreditFlag = false,
                    PaymentTypeId = selectedPaymentType
                };

                itemToInsert.ItemsID = TryToInsertItem(itemToInsert);
                _arubaOrderItems.Add(itemToInsert);
                AddOrderItem(orderId.ToString(), itemToInsert.ItemsID.ToString());
                _voucherOrderItems.Add(new DTO.Voucher.Order.OrderItem()
                {
                    Amount = costForVoucherApplication,
                    Code = itemToInsert.ItemsID.HasValue ? "I" + itemToInsert.ItemsID.ToString() : Guid.NewGuid().ToString(),
                    IsPromotionalArticle = isPromotionArticle,
                    ArticleCode = itemToInsert.ArticleID.ToString(),
                    MetadataItems = null,
                    ProductFamilyCode = _productFamilyCode,
                    PurchaseTypeCode = "2",
                    VAT = 0,
                });

                _totalOrder += cost;
                resultCost += cost;
            }

            //Add renew item.
            if (productPriceRenew.HasValue && (product.PricingType.Equals(PricingType.Renew) || product.PricingType.Equals(PricingType.Extend)))
            {
                
                   int durationMonth = product.Renew_ExpMonths.HasValue && product.Renew_ExpMonths.Value > 0 ? product.Renew_ExpMonths.Value : product.Duration * 12;
                

                decimal cost;

                //In case of renew of identity product or OTP mobile duration arrive here in month.
                if (product.ProductCode.Equals(_productCodeIndividual) || product.ProductCode.Equals(_productCodeLegal) || product.ProductCode.Equals(_productCodeProfessional) || product.ProductCode.Equals(_productCodeUnderage) || product.ProductCode.Equals(_productCodeOtpMobile))
                {
                    int years = durationMonth / 12;
                    int month = durationMonth % 12;

                    cost = Math.Round((years * productPriceRenew.Value) + (month * (productPriceRenew.Value / 12)), 2);

                }
                else
                    cost = productPriceRenew.Value * product.Duration;


               
                if (isAutoRenew.HasValue && isAutoRenew.Value)
                {
                    //TODOLS uso anche Renew_ExpMonths=0
                    durationMonth = product.Renew_ExpMonths.HasValue && product.Renew_ExpMonths.Value >= 0 ? product.Renew_ExpMonths.Value : product.Duration * 12;

                    // check valid duration
                    if (durationMonth < 0 || durationMonth > 24)
                    {
                        throw new Exception(string.Format("RecalculateAutoRenewCost - duration cannot be < 0 or greater than 24. Calculated duration {0} for serviceId: {1}", durationMonth, serviceId));
                    }

                    // if autorenew, price = 0 when duration less than one year
                    if (durationMonth < 12)
                    {
                        cost = decimal.Zero;
                    }  

                    // if autorenew and duration in months between 13 and 23, than cost = one year
                    else if(durationMonth > 12 && durationMonth < 24)
                    {
                        cost = productPriceRenew.Value;
                    }
                }

                var itemToInsert = new DTO.ArubaOrderItem()
                {
                    OrderID = orderId,
                    AnagFatID = customerId,
                    ArticleID = productMapping.Value,
                    Price = cost,
                    Duration = durationMonth,
                    FuturePrice = null,
                    LinkID = serviceId,
                    SaleAreaID = _salesAreaId,
                    TableNameLink = serviceTableName,
                    AnagraphicCode = _anagraphicCode,
                    Quantity = 1,
                    DismissFlag = false,
                    EvadedFlag = false,
                    Renew = 1,
                    InvoiceClosedFlag = false,
                    ModifyType = 0,
                    SaleTypeID = 4,
                    LooseCreditFlag = false,
                    PaymentTypeId = selectedPaymentType
                };

                itemToInsert.ItemsID = TryToInsertItem(itemToInsert);
                
                // inserimento dati estensione nella tabella technorail SpidOrdini
                if (product.PricingType == PricingType.Extend && itemToInsert.ItemsID.HasValue)
                {
                    InsertSpidOrderAdditionalData(itemToInsert.ItemsID.Value,true);
                }

                _arubaOrderItems.Add(itemToInsert);
                AddOrderItem(orderId.ToString(), itemToInsert.ItemsID.ToString());

                _totalOrder += cost;
                resultCost += cost;
            }

            return resultCost;
        }

//        private int RecalculateDuration(RecalculateDurationAndCostModel model)
//        {
//            var duration = model.OldDuration;
//#if DEBUG
//            model.IsSyncEnabled = true;
//#endif

//            if (!model.IsSyncEnabled)
//                return duration;

//            DateTime expirationDate = DateTime.MinValue;
//            DateTime parentExpirationDate = DateTime.MinValue;
//            List<string> otpCodes = new List<string> { _productCodeOtpDisplay, "SPID_OTP_USB", "SPID_OTP_DISPLAY_CARD" };
//            if (otpCodes.Contains(model.Product.ProductCode))
//            {
//                var otpDisplay = _deliveryReadModelInterface.GetSpidOtpService(serviceId: model.Product.Renew_ServiceID.Value);
//                expirationDate = otpDisplay.ExpiresOnUtc.Value.AddMonths(model.OldDuration);
//                var parentService = _deliveryReadModelInterface.GetSpidIdentityService(otpDisplay.ParentServiceID.Value);
//                parentExpirationDate = parentService.ExpiresOnUtc.Value;
//                // siamo nel caso di un rinnovo/upgrade, con estensione dell'identità,
//                // quindi si aggiunge la durata dell'estensione alla durata attuale dell'identità, che non è stata ancora processata
//                if (model.IdentityDuration > 0)
//                {
//                    parentExpirationDate = parentExpirationDate.AddMonths(model.IdentityDuration);
//                }
//            }
//            else if (model.Product.ProductCode == SPID_L3_PRODUCT_CODE)
//            {
//                var l3 = _deliveryReadModelInterface.GetSpidL3Service(model.Product.Renew_ServiceID.Value);
//                expirationDate = l3.ExpiresOnUtc.Value.AddMonths(model.OldDuration);
//                var parentService = _deliveryReadModelInterface.GetSpidIdentityService(l3.ParentServiceID.Value);
//                parentExpirationDate = parentService.ExpiresOnUtc.Value;
//                // siamo nel caso di un rinnovo/upgrade, con estensione dell'identità,
//                // quindi si aggiunge la durata dell'estensione alla durata attuale dell'identità, che non è stata ancora processata
//                if (model.IdentityDuration > 0)
//                {
//                    parentExpirationDate = parentExpirationDate.AddMonths(model.IdentityDuration);
//                }
//            }
//            else
//            {
//                return duration;
//            }

//            var difference = DateHelper.GetMounthDifference(expirationDate, parentExpirationDate);
//            // credenziale scade dopo l'identità, differenza < 0
//            if (difference < 0)
//            {
//                duration = model.OldDuration + difference;
//            }

//            if (duration < 0)
//            {
//                throw new Exception($"RecalculateDuration - Calculated an invalid duration for service {model.Product.Renew_ServiceID}. CalculatedDuration is {duration}. It must be >= 0");
//            }

//            return duration;
//        }

        private static Type GetConcreteModifierFromExtensions(string fullTypeName)
        {
            // recupero il tipo solo per potere prendere il nome dell'assembly
            Type typeFromExtensionsAssembly = typeof(SpidUpsellingDVOOrderModifier);
            Assembly commonExtensionsAssembly = Assembly.Load(typeFromExtensionsAssembly.Assembly.FullName);
            var customModifier = commonExtensionsAssembly.GetType(fullTypeName);
            return customModifier;
        }

        private decimal? GetUnitDiscountProduct(ESecurityOrderItem product, decimal unitPrice, PricingType pricingType, string context, int currentItemQuantity, int? currentItemDuration = null)
        {
            int duration = currentItemDuration.GetValueOrDefault(product.Duration);

            var discountsToApply = _commReadModelInterface.GetItemsDiscount(brandCode, _priceListCode, product.ProductCode, null, duration, product.Quantity, unitPrice, null, (int) pricingType, context);
            decimal totalDiscount = 0;
            foreach (var discountToApply in discountsToApply)
            {
                int? discountArticleId = null;
                if (!string.IsNullOrWhiteSpace(discountToApply.ProductCodeDiscount))
                {
                    var articlesDict = _commReadModelInterface.GetProductTechnorailMappingArticleIDs(new List<string>() {discountToApply.ProductCodeDiscount}).FirstOrDefault();
                    if (articlesDict.Value > 0)
                        discountArticleId = articlesDict.Value;
                }

                decimal unitDiscount = unitPrice - discountToApply.DiscountedPrice;
                decimal discount = 0;

                if (discountToApply.AppliedOnDuration.HasValue)
                    discount = unitDiscount * Math.Min(duration, discountToApply.AppliedOnDuration.Value);
                else
                    discount = unitDiscount * duration;

                if (discountToApply.AppliedOnQuantity.HasValue && discountToApply.AppliedOnQuantity.Value < currentItemQuantity)
                    discount = 0;

                string discountArticleName = string.Empty;

                if (discountArticleId <= 0)
                    totalDiscount += discount;                

            }

            return totalDiscount;
        }

        private int TryToInsertItem(ArubaOrderItem orderItem)
        {
            var res = _technoCommModelInterface.InsertItem(orderItem);

            if (res.ReturnValue <= 0)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_INSERT_ITEM.AddPar(res.DescErrore));
            
            return res.ReturnValue;
        }

        private void InsertSpidOrderAdditionalData(int itemId,bool isExtension)
        {
            var res = _technoCommModelInterface.InsertSpidOrdiniAdditionalData(itemId, isExtension);
            if (res.ReturnValue <= 0)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_INSERT_SPIDORDINI.AddPar(string.Format($"itemId: {itemId}")));
        }

        private string GetIdentityName(string productCode)
        {
            if (productCode.Equals(_productCodeIndividual))
                return "Aruba ID Personale";
            else if (productCode.Equals(_productCodeLegal))
                return "Aruba ID Aziendale";
            else if (productCode.Equals(_productCodeProfessional))
                return "Aruba ID Professionale";
            else if (productCode.Equals(_productCodeUnderage))
                return "Aruba ID Minore";

            return string.Empty;
        }

        public void AddOrderItem(string orderId, string itemId)
        {
            if (_itemID_orderID == null)
                _itemID_orderID = new Dictionary<string, string>();

            if(!_itemID_orderID.Any(g => g.Key.Equals(itemId) && g.Value.Equals(orderId)))
                _itemID_orderID.Add(itemId, orderId);
        }
    }

    internal class OrderUserContext
    {
        public int IDAnagrafica { get; set; }
        public int LoginID { get; set; }
        public string Login { get; set; }
        public string CompanyCode { get; set; }
        public int CompanyID { get; set; }
    }

    //internal class RecalculateDurationAndCostModel
    //{
    //    public bool IsSyncEnabled { get; set; }
    //    public ESecurityOrderItem Product { get; set; }
    //    //public int ServiceId { get; set; }
    //    public bool? IsAutoRenew { get; set; }
    //    public int OldDuration { get; set; }
    //    public int IdentityDuration { get; set; }
    //}
}