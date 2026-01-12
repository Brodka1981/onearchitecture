using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;

namespace Aruba.WebApi.ESecurity.Controllers.Order
{
    public class OrderHelper
    {
        public static readonly string SpidDefaultPriceListCode = ConfigurationManager.AppSettings["Spid.DefaultPriceListCode"];
        public static readonly string SubConservationDefaultPriceListCode = ConfigurationManager.AppSettings["SubConservation.DefaultPriceListCode"];

        private readonly ISpidBusinessLayer _spidBl;
        private readonly ISpidProvisioningProvider _spidProvider;
        private readonly UserContext _userContext;
        private readonly COMM_ReadModelInterface _readModelInterface;
        private readonly CUST_ReadModelInterface _custReadModelInterface;
        private readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface;

        private readonly string PriceTypeIDProvisiongParameterName_Spid;
        private readonly string RenewServiceIDProvisiongParameterName_Spid;
        private readonly string _spidRootProductCategoryCode;
        private readonly string _subRootProductCategoryCode;
        private readonly string _productCodeOtpMobile;
        private readonly string _rootIndividualProductCode;
        private readonly string _rootUnderageProductCode;
        private readonly string _storageGbProductCode;
        private readonly string _storageGbNvProductCode;
        private readonly string _subConservationCategoryCode;
        private readonly string _identificationTypeProvisioningParameterName_Spid;
        private readonly string _identityIdProvisioningParameterName_Spid;
        private readonly string _serviceIdProvisioningParameterName_Spid;
        private readonly string _subConservationServiceIdProvisioningParameterName;

        public OrderHelper(ISpidBusinessLayer spidBl, ISpidProvisioningProvider spidProvider, UserContext userContext)
        {
            _userContext = userContext;
            _spidBl = spidBl;
            _spidProvider = spidProvider;

            _readModelInterface = new COMM_ReadModelInterface(_userContext);
            _custReadModelInterface = new CUST_ReadModelInterface(_userContext);
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(_userContext);

            PriceTypeIDProvisiongParameterName_Spid = ConfigurationManager.AppSettings["Spid.PriceTypeIDProvisioningParName"];
            RenewServiceIDProvisiongParameterName_Spid = ConfigurationManager.AppSettings["Spid.RenewServiceIdProvisioningParName"];
            _productCodeOtpMobile = ConfigurationManager.AppSettings["Spid.OtpMobileCode"];
            _rootIndividualProductCode = ConfigurationManager.AppSettings["Spid.RootIndividualProductCode"];
            _rootUnderageProductCode = ConfigurationManager.AppSettings["Spid.RootUnderageProductCode"];
            _spidRootProductCategoryCode = ConfigurationManager.AppSettings["Spid.RootProductCategoryCode"];
            _subRootProductCategoryCode = ConfigurationManager.AppSettings["SubConservation.RootProductCategoryCode"];
            _storageGbProductCode = ConfigurationManager.AppSettings["SubConservation.StorageGbProductCode"];

            _storageGbNvProductCode = ConfigurationManager.AppSettings["SubConservation.StorageGbNvProductCode"];
            _subConservationCategoryCode = ConfigurationManager.AppSettings["SubConservation.CategoryCode"];
            _identificationTypeProvisioningParameterName_Spid = ConfigurationManager.AppSettings["Spid.IdentificationTypeProvisioningParameterName"];
            _identityIdProvisioningParameterName_Spid = ConfigurationManager.AppSettings["Spid.IdentityIdProvisioningParameterName"];
            _serviceIdProvisioningParameterName_Spid = ConfigurationManager.AppSettings["Spid.ServiceIdProvisioningParameterName"];
            _subConservationServiceIdProvisioningParameterName = ConfigurationManager.AppSettings["SubConservation.ServiceIdProvisioningParameterName"];
        }

        public ESecurityOrder MapCustomerOrderToESecurityOrder(CustomerOrder order)
        {
            if (order == null || order.Order == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_ORDER_BODY_NULL);

            var eSecurityOrder = new ESecurityOrder()
            {
                VoucherCode = order.Order.VoucherCode,
                CustomerInvoiceIdentity = order.CustomerInvoiceIdentity,
                AnagraphicData = _custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(Convert.ToInt32(order.Order.CustomerCode)),
            };

            if (eSecurityOrder.AnagraphicData == null || eSecurityOrder.AnagraphicData.Anagrafica == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_CUSTOMERID_NOT_FOUND.AddPar(order.Order.CustomerCode));

            //Checking selected payment type
            if (order.SelectedPayment != null)
            {
                eSecurityOrder.SelectedPayment = new SelectedPaymentType()
                {
                    PaymentTypeCode = order.SelectedPayment.PaymentTypeCode,
                    PaymentTypeSubCode = order.SelectedPayment.PaymentTypeSubCode,
                    UseAutoRenew = order.SelectedPayment.UseAutoRenew
                };
            }

            if (order.Order.OrderElements != null && order.Order.OrderElements.Any())
            {
                bool isSpidRenewUpgrade = false;
                DateTime? maxCredentialExpireDate = null;           //Max expiring date of credentials
                Business.ReadModel.GetSpidIdentityServiceResult spidService = null;
                List<Business.ReadModel.GetSpidIdentityServiceResult> spidServiceList = null;

                int identityRenewYears = 0;
                Business.DTO.ExternalServices.Exentrica.Spid provisioningDetail = null;  //Provisioning details if service exist

                //Loop only root element
                foreach (var rootElement in order.Order.OrderElements.Where(oe => oe.ParentElementNumber == null))
                {
                    var rootProductCategoryCode = _readModelInterface.GetProductCategoryCode(rootElement.ProductCode, "Aruba");

                    //Sub Conservation
                    if (rootProductCategoryCode == _subRootProductCategoryCode)
                    {
                        #region SubConservation
                        var subConservationService = _deliveryReadModelInterface.GetSubConservationServicesForCustomer(eSecurityOrder.AnagraphicData.Anagrafica.IDAnagrafica).OrderByDescending(s => s.ServiceID).FirstOrDefault();

                        var renewServiceIdParameter = rootElement.ProvisioningParameters.SingleOrDefault(p => p.ParameterName == _subConservationServiceIdProvisioningParameterName);

                        int serviceId = 0;
                        bool renewServiceIdParameterParseResult = false;
                        if (renewServiceIdParameter != null)
                            renewServiceIdParameterParseResult = int.TryParse(renewServiceIdParameter.ParameterValue, out serviceId);

                        if (subConservationService == null || !renewServiceIdParameterParseResult)
                        {
                            //First order
                            eSecurityOrder.SubConservationOrder = new SubConservationOrder()
                            {
                                RootProductCode = rootElement.ProductCode,
                                Duration = rootElement.Periods
                            };

                            //Get childrens
                            var childrenElements = order.Order.OrderElements.Where(oe => oe.ParentElementNumber == rootElement.ElementNumber);
                            if (childrenElements.Any())
                            {
                                eSecurityOrder
                                    .SubConservationOrder
                                    .OrderItems = childrenElements.Select(ce => new ESecurityOrderItem()
                                    {
                                        IsRoot = false,
                                        ProductCode = ce.ProductCode,
                                        Quantity = ce.Quantity,
                                    }).ToList();
                            }
                        }
                        else
                        {
                            //Renew or upgrade
                            eSecurityOrder.SubConservationOrder = new SubConservationOrder()
                            {
                                ServiceId = serviceId,
                                OrderItems = new List<ESecurityOrderItem>()
                            };

                            if (rootElement.ProductCode.Equals(_subRootProductCategoryCode))
                            {
                                eSecurityOrder.SubConservationOrder.RootProductCode = rootElement.ProductCode;
                                eSecurityOrder.SubConservationOrder.Duration = rootElement.Periods;
                                eSecurityOrder.SubConservationOrder.PricingType = PricingType.Renew;

                                //Get childrens
                                var childrenElements = order.Order.OrderElements.Where(oe => oe.ParentElementNumber == rootElement.ElementNumber).ToList();

                                if (childrenElements.Any())
                                {
                                    var catalog = _readModelInterface.GetCatalog(null, "Aruba", _subConservationCategoryCode, false, null, SubConservationDefaultPriceListCode);
                                    var baseConfiguration = catalog.BaseConfigurations.First();

                                    foreach (var childrenElement in childrenElements)
                                    {
                                        if (childrenElement.ProductCode.Equals(_storageGbProductCode))
                                        {
                                            var baseConfigProduct = baseConfiguration.Products.SingleOrDefault(p => p.ProductCode.Equals(_storageGbNvProductCode));
                                            int baseConfigQuantity = baseConfigProduct != null ? baseConfigProduct.Quantity : 0;

                                            int renewGbPart = subConservationService.NGBStorage - baseConfigQuantity;
                                            if (renewGbPart > 0)
                                            {
                                                eSecurityOrder.SubConservationOrder.OrderItems.Add(new ESecurityOrderItem()
                                                {
                                                    IsRoot = false,
                                                    ProductCode = childrenElement.ProductCode,
                                                    Quantity = renewGbPart,
                                                    Duration = rootElement.Periods,
                                                    PricingType = PricingType.Renew
                                                });
                                            }

                                            int upgradeGbPart = childrenElement.Quantity - renewGbPart;
                                            if (upgradeGbPart > 0)
                                            {
                                                //var newExpirationDate = subConservationService.ExpiresOnUtc.Value.AddYears(rootElement.Periods);
                                                int upgradeDuration = GetAdjustmentYears(subConservationService.ExpiresOnUtc.Value) + rootElement.Periods;

                                                eSecurityOrder.SubConservationOrder.OrderItems.Add(new ESecurityOrderItem()
                                                {
                                                    IsRoot = false,
                                                    ProductCode = childrenElement.ProductCode,
                                                    Quantity = upgradeGbPart,
                                                    Duration = upgradeDuration,
                                                    PricingType = PricingType.Upgrade
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                int upgradeDuration = GetAdjustmentYears(subConservationService.ExpiresOnUtc.Value);

                                if (upgradeDuration == 0)
                                    upgradeDuration = 1;

                                eSecurityOrder.SubConservationOrder.RootProductCode = null;
                                eSecurityOrder.SubConservationOrder.Duration = 0;
                                eSecurityOrder.SubConservationOrder.PricingType = PricingType.Upgrade;

                                eSecurityOrder.SubConservationOrder.OrderItems.Add(new ESecurityOrderItem()
                                {
                                    IsRoot = false,
                                    ProductCode = rootElement.ProductCode,
                                    Quantity = rootElement.Quantity,
                                    Duration = upgradeDuration,
                                    PricingType = PricingType.Upgrade
                                });
                            }
                        }
                        #endregion
                    }
                    //Spid
                    else if (rootProductCategoryCode == _spidRootProductCategoryCode)
                    {


                        if (spidServiceList == null && !rootElement.ProductCode.Equals(_rootUnderageProductCode, StringComparison.InvariantCultureIgnoreCase))
                            spidServiceList = _deliveryReadModelInterface.GetSpidIdentityServicesForCustomer(eSecurityOrder.AnagraphicData.Anagrafica.IDAnagrafica).OrderByDescending(s => s.ServiceID).ToList();
                        // Aggiunto per SPID Minori, è possibile avere più di una identità di questo tipo ed è distinguibile dal nome subaccount.
                        else if (spidServiceList == null && rootElement.ProductCode.Equals(_rootUnderageProductCode, StringComparison.InvariantCultureIgnoreCase))
                            spidServiceList = null;

                        // prendo il servizio con lo stesso codice del rootelement per vedere se primo ordine o upselling
                        spidService = spidServiceList?.Where(x => x.SpidIdentityTypeCode == rootElement.ProductCode && x.ParentServiceID == null).FirstOrDefault();

                        var identityRecognitionSelectedCode = rootElement.ProvisioningParameters.FirstOrDefault(p => p.ParameterName == _identificationTypeProvisioningParameterName_Spid);
                        var identityId = rootElement.ProvisioningParameters.FirstOrDefault(p => p.ParameterName == _identityIdProvisioningParameterName_Spid);

                        var serviceIDProvPar = rootElement.ProvisioningParameters.FirstOrDefault(p => p.ParameterName == _serviceIdProvisioningParameterName_Spid);
                        var renewServiceIDProvPar = rootElement.ProvisioningParameters.FirstOrDefault(p => p.ParameterName == RenewServiceIDProvisiongParameterName_Spid);

                        int expYears = 0;
                        int? expMonth = null;

                        PricingType itemPricingType;

                        // prendo il servizio con lo stesso codice del rootelement per vedere se primo ordine o upselling
                        // se diverso da null sto facendo upselling o renew
                        if (order.ServiceId.HasValue)
                        {
                            isSpidRenewUpgrade = true;
                            expMonth = rootElement.Periods * 12;
                            expYears = 0;
                            spidService = _deliveryReadModelInterface.GetSpidIdentityService(order.ServiceId.Value);

                            try
                            {
                                var serviceDatas = _spidBl.GetSpidServiceFromCustomerId(spidService.CustomerID);

                                // ricerco il servizio relativo all'identità specifica
                                var aidp = serviceDatas?
                                    .Where(a => a.ServiceID.Equals(order.ServiceId.Value) || (a.ParentServiceId.HasValue && a.ParentServiceId.Value.Equals(order.ServiceId.Value)))
                                    .FirstOrDefault(g => !string.IsNullOrWhiteSpace(g.SpidId));

                                if (aidp == null)
                                    provisioningDetail = null;
                                else
                                {
                                    provisioningDetail = _spidProvider.GetEntireSpidService(
                                        aidp.SpidId,
                                        _spidBl.GetSpidIdentificationTypeFromParentServiceID(spidService.ParentServiceID ?? spidService.ServiceID)
                                        );
                                }
                            }
                            catch (Exception ex)
                            {
                                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_GET_FROM_EXT_PROVIDER.AddPar(ex.Message, ex.StackTrace));
                            }

                            // default value
                            // in this case, serviceid is root product, so the PricingType has always value "Renew"
                            //  le estensioni senza rinnovo arrivano con periods=0
                            itemPricingType =rootElement.Periods==0 ? PricingType.Extend : PricingType.Renew;
                            
                        }
                        else
                        {
                            // primo ordine
                            spidService = spidServiceList?.Where(x => x.SpidIdentityTypeCode == rootElement.ProductCode && x.ParentServiceID == null).FirstOrDefault();
                            itemPricingType = PricingType.FirstPurchase;
                            expYears = rootElement.Periods;
                            expMonth = null;
                        }

                        eSecurityOrder.SpidOrder = new SpidOrder()
                        {
                            RootProductCode = rootElement.ProductCode,
                            IdentityRecognitionSelectedCode = identityRecognitionSelectedCode?.ParameterValue,
                            SpidIdentityId = order.ServiceId,  // presente solo se upselling o renew 
                            IsIdentityRenew = rootElement.Periods > 0,
                        };

                        //Insert root article as children
                        eSecurityOrder.SpidOrder.OrderItems = new List<ESecurityOrderItem>()
                        {
                            new ESecurityOrderItem()
                            {
                                IsRoot = true,
                                ProductCode = rootElement.ProductCode,
                                Quantity = rootElement.Quantity,
                                Duration = expYears,
                                PricingType = itemPricingType,
                                Renew_ExpMonths = expMonth,
                                Renew_ServiceID = order.ServiceId // presente solo se upselling o renew
                            }
                        };

                        identityRenewYears = rootElement.Periods > 0 ? rootElement.Periods : 0;

                        var idNewExpDate = new DateTime();
                        //Calc new expire date if user choose to not extend identity
                        if (!order.CanExtendIdentity.GetValueOrDefault(true))
                        {
                            int xpMonths = expMonth.GetValueOrDefault(0) > 0 ? expMonth.Value : expYears * 12;
                            idNewExpDate = spidService.ExpiresOnUtc.Value.AddMonths(xpMonths);
                        }

                        //Get childrens
                        var childrenElements = order.Order.OrderElements.Where(oe => oe.ParentElementNumber == rootElement.ElementNumber);
                        if (childrenElements.Any())
                        {
                            var credExpDate = new DateTime();
                            int itemServiceID;
                            string renParam;
                            PricingType pt;
                            //Loop all child element
                            foreach (var child in childrenElements)
                            {
                                itemServiceID = 0;
                                renParam = GetValueFromParam(child, RenewServiceIDProvisiongParameterName_Spid);

                                if (renParam != null)
                                {
                                    if (!int.TryParse(renParam, out itemServiceID))
                                        throw new Exception($"GetServiceIdFromParam : error when convert value '{renParam}' from param : '{RenewServiceIDProvisiongParameterName_Spid}' ");

                                    itemServiceID = int.Parse(renParam);
                                }

                                //Get pricing type for the element

                                //Devisu and deliver cost alwais return PricingType = "Activation"            
                                if (LoadSettingKey("Spid.OtherCostCode").Contains(child.ProductCode))
                                    pt = PricingType.Activation;
                                else
                                {

                                    //Must check provisioning parameter
                                    int priceTypeId;
                                    renParam = GetValueFromParam(child, PriceTypeIDProvisiongParameterName_Spid);

                                    if (!int.TryParse(renParam, out priceTypeId))
                                        pt = PricingType.FirstPurchase;
                                    else
                                        switch (priceTypeId)
                                        {
                                            case (int)PricingType.Activation:
                                                pt = PricingType.Activation;
                                                break;
                                            case (int)PricingType.FirstPurchase:
                                                pt = PricingType.FirstPurchase;
                                                break;
                                            case (int)PricingType.Renew:
                                                pt =rootElement.Periods==0 ? PricingType.Extend : PricingType.Renew;
                                                break;
                                            case (int)PricingType.Upgrade:
                                                pt = PricingType.Upgrade;
                                                break;
                                            default:
                                                throw new Exception($"PricingType : {priceTypeId} not implemented");
                                        }
                                }

                                //Check if item is of type "Credentials"
                                if (LoadSettingKey("Spid.CredentialCode").Contains(child.ProductCode))
                                {
                                    var newExpireDate = DateTime.Now;

                                    //Calculate the max expire date of article
                                    if (itemServiceID > 0)
                                    {
                                        // renewed credential, get expire date and add periods
                                        var serviceDetail = _deliveryReadModelInterface.GetSpidServiceDetail(itemServiceID);

                                        // confirm is not identity
                                        if (serviceDetail != null)
                                        {
                                            credExpDate = serviceDetail.ExpiresOnUtc.GetValueOrDefault(DateTime.Now);

                                            //Getting service expire date from spid provisioning data
                                            if (provisioningDetail != null) 
                                            { 
                                                // OTP
                                                if (serviceDetail.ParentServiceID.HasValue
                                                    && serviceDetail.OTPExternatID.HasValue 
                                                    && provisioningDetail.OTPs != null 
                                                    && provisioningDetail.OTPs.Any())
                                                {
                                                    var otp = provisioningDetail.OTPs.FirstOrDefault(o => o.CredentialID.Equals(serviceDetail.OTPExternatID));
                                                    if (otp != null && otp.ExpireUtcTime != DateTime.MinValue)
                                                        credExpDate = otp.ExpireUtcTime;
                                                }
                                                // L3
                                                else if (serviceDetail.ParentServiceID.HasValue
                                                    && serviceDetail.L3ExternalId.HasValue 
                                                    && provisioningDetail.L3s != null 
                                                    && provisioningDetail.L3s.Any())
                                                {
                                                    var l3 = provisioningDetail.L3s.FirstOrDefault(l => l.CredentialID.Equals(serviceDetail.L3ExternalId));
                                                    if (l3 != null && l3.ExpireUtcTime != DateTime.MinValue)
                                                        credExpDate = l3.ExpireUtcTime;
                                                }
                                                // Identity
                                                else if (!serviceDetail.ParentServiceID.HasValue 
                                                    && provisioningDetail.Identity != null
                                                    )
                                                    credExpDate = provisioningDetail.Identity.ExpireUtcTime;
                                            }

                                            newExpireDate = credExpDate.AddYears(child.Periods);
                                        }
                                    }
                                    // new credential, add expiring date starting from today
                                    else
                                        newExpireDate = DateTime.Today.AddYears(child.Periods);

                                    if (DateTime.Compare(newExpireDate, maxCredentialExpireDate.GetValueOrDefault(DateTime.MinValue)) > 0)
                                        maxCredentialExpireDate = newExpireDate;
                                }

                                var itm = new ESecurityOrderItem()
                                {
                                    IsRoot = false,
                                    ProductCode = child.ProductCode,
                                    Quantity = child.Quantity,
                                    Duration = child.Periods,
                                    PricingType = pt
                                };

                                //If renew item, serviceID item si required
                                if ((pt == PricingType.Renew || pt == PricingType.Extend) && itemServiceID > 0)
                                    itm.Renew_ServiceID = itemServiceID;

                                // user select to not extend identity
                                if (!order.CanExtendIdentity.GetValueOrDefault(true))
                                {
                                    int expMonths = 0;
                                    // è rinnovo: differenza tra scadenza credenziale e scadenza identità
                                    if (itemServiceID > 0)
                                        expMonths = DateHelper.GetMounthDifference(credExpDate, idNewExpDate);
                                    else
                                    {
                                        // è upselling: differenza tra scadenza identità e oggi
                                        expMonths = DateHelper.GetMounthDifference(DateTime.Today, idNewExpDate);
                                        //controllo che i mesi non superino la scadenza scelta
                                        if (child.Periods > 0)
                                        {
                                            var maxMonths = child.Periods * 12;
                                            if (expMonths > maxMonths)
                                                expMonths = maxMonths;
                                        }
                                    }

                                    itm.Renew_ExpMonths = expMonths;
                                }

                                //Add item to list
                                eSecurityOrder
                                .SpidOrder
                                .OrderItems.Add(itm);
                            }
                        }

                        eSecurityOrder.SpidOrder.ShipmentDetail = order.ShipmentDetail;
                        eSecurityOrder.SpidOrder.PricingType = itemPricingType;

                        //Checking convention
                        if (!string.IsNullOrWhiteSpace(order.ConventionCode))
                        {
                            eSecurityOrder.SpidOrder.ConventionCode = order.ConventionCode;

                            var conv = _spidBl.GetConventionData(order.ConventionCode, DateTime.Now).SingleOrDefault();
                            if (conv != null && conv.ConventionPayerTypeID.HasValue)
                            {
                                switch (conv.ConventionPayerTypeID.Value)
                                {
                                    case (int)Business.DTO.Enums.ConventionPayerTypes.Company:
                                        eSecurityOrder.IsPaidByThirdParty = true;
                                        break;
                                    case (int)Business.DTO.Enums.ConventionPayerTypes.Customer:
                                        eSecurityOrder.IsPaidByThirdParty = false;
                                        break;
                                    default:
                                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_CONVENTION_PAYER_TYPE_NOT_FOUND.AddPar(conv.ConventionPayerTypeID.Value));
                                }
                            }
                        }
                    }
                }

                // Check if identity renew order is needed
                if (isSpidRenewUpgrade)
                {
                    // aggiunta con l'introduzione di spid professional poichè in aidp possono esserci più servizi attivi
                    spidService = _deliveryReadModelInterface.GetSpidIdentityService(order.ServiceId.Value);

                    //Get identity element in list
                    var identityItems = eSecurityOrder.SpidOrder.OrderItems.FirstOrDefault(x => x.IsRoot);

                    var identityExpireDate = provisioningDetail != null
                                                && provisioningDetail.Identity != null
                                                && !provisioningDetail.Identity.ExpireUtcTime.Equals(DateTime.MinValue)
                                                ? provisioningDetail.Identity.ExpireUtcTime
                                                : spidService.ExpiresOnUtc.GetValueOrDefault();

                    //Order contains also a renew identity item... must consider the renew duration
                    if (identityRenewYears > 0)
                        identityExpireDate = identityExpireDate.AddYears(identityRenewYears);

                    if (maxCredentialExpireDate.HasValue && order.CanExtendIdentity.GetValueOrDefault(true))
                    {   // CanExtendIdentity : apply overflow only in user don't removed it in cart
                        int monthDifference = maxCredentialExpireDate.Value.InMonth() - identityExpireDate.InMonth();
                        if (monthDifference > 0)
                        {
                            //Credential expire date is greater than identity expire date.

                            if (identityItems != null)
                            {
                                int identityMonthDur = 0;
                                if (identityRenewYears > 0)
                                {
                                    //Expire time must be in month.
                                    identityMonthDur = identityRenewYears * 12;
                                    identityItems.Duration = 0;
                                }

                                //Add the overflow period.
                                identityItems.Renew_ExpMonths = identityMonthDur + monthDifference;
                            }
                        }
                    }


                    if (identityItems != null
                        && (identityItems.Duration > 0 || identityItems.Renew_ExpMonths > 0)
                        )
                    {
                        //Add OTP MOBILE renew item.
                        var spidOtpMobile = _spidBl.GetSpidOtpServiceDetails(eSecurityOrder.AnagraphicData.Anagrafica.IDAnagrafica).Single(o => o.SpidOtpCode.Equals(_productCodeOtpMobile) && o.ParentServiceID == spidService.ServiceID);

                        //Le date di scadenza di otpmobile e identità potrebbero essere diverse, devo fare  nuovamente il calcolo
                        var otpExpireDate = spidOtpMobile.ExpiresOnUtc.GetValueOrDefault();
                        if (provisioningDetail != null && provisioningDetail.OTPs != null && provisioningDetail.OTPs.Any())
                        {
                            if (spidOtpMobile.ParentServiceID.HasValue && spidOtpMobile.CredentialID.HasValue)
                            {
                                var otp = provisioningDetail.OTPs.FirstOrDefault(o => o.CredentialID.Equals(spidOtpMobile.CredentialID.Value));
                                if (otp != null && otp.ExpireUtcTime != DateTime.MinValue)
                                {
                                    otpExpireDate = otp.ExpireUtcTime;
                                }
                            }
                        }

                        //Se sto rinnovando anche l'identità aumento la scadenza dell'otp
                        if (identityItems.Duration > 0)
                            otpExpireDate = otpExpireDate.AddYears(identityItems.Duration);

                        var maxExpDate = new DateTime(Math.Max(maxCredentialExpireDate.GetValueOrDefault(DateTime.MinValue).Ticks, identityExpireDate.Ticks));
                        int otpMonthDiff = 0;

                        // apply overflow only in user don't removed it in cart
                        if (order.CanExtendIdentity.GetValueOrDefault(true))
                            otpMonthDiff = maxExpDate.InMonth() - otpExpireDate.InMonth();
                        // use the same overflow of identity
                        else
                            otpMonthDiff = identityItems.Renew_ExpMonths.GetValueOrDefault();
                        
                        eSecurityOrder.SpidOrder.OrderItems.Add(new ESecurityOrderItem()
                        {
                            PricingType = identityItems.PricingType,
                            Duration = identityItems.Duration,
                            Renew_ExpMonths = otpMonthDiff > 0 ? otpMonthDiff : 0,
                            Renew_ServiceID = spidOtpMobile.ServiceID,
                            IsRoot = false,
                            Quantity = spidOtpMobile.Quantity,
                            ProductCode = _productCodeOtpMobile,
                        });
                    }
                }

                // Dati sub account al momento utilizzati per spid minori
                // solo primo ordine
                if (order.SubAccount != null && !isSpidRenewUpgrade)
                {
                    // devo assegnare il parentid
                    if (string.IsNullOrEmpty(order.SubAccount.ParentIdentityId))
                    {
                        var statusToFind = new int[] {
                            (int)Business.DTO.Enums.ServiceStatus.Active,
                            (int)Business.DTO.Enums.ServiceStatus.Suspended,
                            (int)Business.DTO.Enums.ServiceStatus.Suspending
                        };

                        // recupero le identity (solo root product) ARUBASPA con stato attivo, sospeso e provisionate
                        // precedenza spid personale, poi spid professionale
                        var spidServiceListToCheck = _deliveryReadModelInterface.GetSpidIdentityServicesForCustomer(eSecurityOrder.AnagraphicData.Anagrafica.IDAnagrafica)
                                   .Where(x => !string.IsNullOrEmpty(x.SpidIdentityId) && statusToFind.Contains(x.ServiceStatusID) && x.ParentServiceID == null)
                                   .OrderByDescending(s => s.ServiceID)
                                   .ToList();

                        // Tenere presente che comunque posso avere massimo uno spid personale attivo o sospeso e massimo uno spid professionale attivo o sospeso

                        // AIDP PERSONAL
                        if (spidServiceListToCheck.Any(x => x.SpidIdentityTypeCode.Equals("SPID_IDENTITY_INDIVIDUAL", StringComparison.InvariantCultureIgnoreCase)))
                            order.SubAccount.ParentIdentityId = spidServiceListToCheck.Where(x => x.SpidIdentityTypeCode.Equals("SPID_IDENTITY_INDIVIDUAL", StringComparison.InvariantCultureIgnoreCase)).OrderByDescending(x => x.ServiceID).Select(x => x.SpidIdentityId).FirstOrDefault();
                        // AIDP PROFESSIONAL
                        else if (spidServiceListToCheck.Any(x => x.SpidIdentityTypeCode.Equals("SPID_IDENTITY_PROFESSIONAL", StringComparison.InvariantCultureIgnoreCase)))
                            order.SubAccount.ParentIdentityId = spidServiceListToCheck.Where(x => x.SpidIdentityTypeCode.Equals("SPID_IDENTITY_PROFESSIONAL", StringComparison.InvariantCultureIgnoreCase)).OrderByDescending(x => x.ServiceID).Select(x => x.SpidIdentityId).FirstOrDefault();

                        // valutare se generare eccezione
                        if (string.IsNullOrEmpty(order.SubAccount.ParentIdentityId))
                            order.SubAccount.ParentIdentityId = "ERR";
                    }

                    eSecurityOrder.SubAccount = order.SubAccount;
                }

            }

            return eSecurityOrder;
        }

        public ESecurityOrder MapESecurityAutomaticOrderToESecurityOrder(ESecuritySpidProcessedOrder order)
        {
            if (order == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_RENEW_ORDER_NULL_INPUT_DATA);

            if (string.IsNullOrWhiteSpace(order.IdentityId))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_RENEW_ORDER_INPUT_DATA_NULL_OR_EMPTY_SPIDIDENTITYID);

            var identityIdRegex = new Regex(@"^[a-zA-Z0-9]+$");
            if (!identityIdRegex.IsMatch(order.IdentityId))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_RENEW_ORDER_INPUT_DATA_INVALID_IDENTITYID);

            if (order.DurationInMonths <= 0)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_RENEW_ORDER_INPUT_DATA_INVALID_DURATION.AddPar(order.DurationInMonths));

            var spidIdentityService = _deliveryReadModelInterface.GetSpidIdentityService(order.IdentityId);

            if (spidIdentityService == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IDENTITYSERVICES_NOT_FOUND.AddPar(order.IdentityId));

            if (!spidIdentityService.SpidIdentityTypeCode.Equals(_rootIndividualProductCode))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_RENEW_ORDER_IDENTITY_TYPE_ERROR.AddPar(spidIdentityService.SpidIdentificationTypeCode));

            var items = new List<ESecurityOrderItem>
            {
                new ESecurityOrderItem
                {
                    Duration = order.DurationInMonths,
                    IsRoot = true,
                    PricingType = PricingType.Renew,
                    ProductCode = spidIdentityService.SpidIdentityTypeCode,
                    Quantity = 1,
                    Renew_ServiceID = spidIdentityService.ServiceID,
                    Renew_ExpMonths = order.DurationInMonths,
                },
            };

            // Recupero gli OTP associati all'identità
            var otpServices = _deliveryReadModelInterface.GetSpidOtpServicesByParentServiceId(spidIdentityService.ServiceID);

            // Aggiungo solamente l'item relativo all OTP Mobile
            otpServices.Where(o => o.SpidOtpCode.Equals(_productCodeOtpMobile)).ToList().ForEach(o =>
            {
                items.Add(new ESecurityOrderItem
                {
                    Duration = order.DurationInMonths,
                    IsRoot = false,
                    PricingType = PricingType.Renew,
                    ProductCode = o.SpidOtpCode,
                    Quantity = 1,
                    Renew_ServiceID = o.ServiceID,
                    Renew_ExpMonths = order.DurationInMonths,
                });
            });

            var anagraphicData = _custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(spidIdentityService.CustomerID);

            return new ESecurityOrder
            {
                AnagraphicData = anagraphicData,
                SpidOrder = new SpidOrder
                {
                    ConventionCode = null,
                    SpidIdentityId = spidIdentityService.ServiceID,
                    OrderItems = items,
                    RootProductCode = spidIdentityService.SpidIdentityTypeCode
                },
                SkipNotification = true,
                VoucherCode = null,
                SetOrderProccessed = true
            };
        }

        /// <summary>
        /// Check if user's logged is same of order's owner requested
        /// or is requested from Company' users
        /// </summary>
        /// <returns>bool</returns>
        public bool CheckOwner(string customerCode)
        {
            // if use company's profile
            if (_userContext.SubjectTypeID.HasValue
               && _userContext.SubjectTypeID.Value.Equals((int)SubjectType.Company)
               && _userContext.SubjectType.Equals(SubjectType.Company)
               )
                return true;

            int customerInt;
            // when is user, check owner
            if (!string.IsNullOrWhiteSpace(customerCode) // not empty
                && int.TryParse(customerCode, out customerInt) // is int
                && _userContext.SubjectTypeID.HasValue
                && _userContext.SubjectTypeID.Value.Equals((int)SubjectType.Customer)
                && _userContext.SubjectType.Equals(SubjectType.Customer)
                && !string.IsNullOrWhiteSpace(_userContext.UserName)
                && _userContext.IDAnagraficaTechnorail.HasValue
            )
            {
                customerInt = int.Parse(customerCode);
                var anagraphic = _custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(_userContext.IDAnagraficaTechnorail.Value);

                if (anagraphic == null
                    || anagraphic.Anagrafica == null
                    || !anagraphic.Anagrafica.IDAnagrafica.Equals(customerInt)
                   )
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_CUSTOMERID_NOT_VALID.AddPar(customerCode));

                return true;
            }

            return false;

        }

        public bool ContainsSpidProduct(CustomerOrder order)
        {
            foreach (var rootElement in order.Order.OrderElements.Where(oe => oe.ParentElementNumber == null))
            {
                var rootProductCategoryCode = _readModelInterface.GetProductCategoryCode(rootElement.ProductCode, "Aruba");

                //Spid
                if (rootProductCategoryCode == _spidRootProductCategoryCode)
                    return true;
            }

            return false;
        }

        private string GetValueFromParam(OrderElement element, string param)
        {
            var paramFounded = element.ProvisioningParameters.FirstOrDefault(p => p.ParameterName == param);

            if (paramFounded != null)
                return paramFounded.ParameterValue;

            return null;

        }

        private int GetAdjustmentYears(DateTime actualExpirationDate)
        {
            var i = 0;
            var d = DateTime.Now.AddYears(1);

            while (d.Date <= actualExpirationDate.Date)
            {
                i++;
                d = d.AddYears(1);
            }

            return i;
        }

        private List<string> LoadSettingKey(string key, char separator = '|')
        {
            return ConfigurationManager.AppSettings[key].Split(separator).ToList();
        }

        public decimal GetSpidAutoRenewPrice(int serviceId, int yearsDuration, string conventionCode)
        {
            var spidService = _spidBl.GetSpidServiceDetail(serviceId);
            if (spidService == null)
                throw new Exception(MessageCodesPec.ERR_CUSTOMER_SPID_GET_SERVICE_DETAILS_FAILED.Message);

            string priceListCode = SpidDefaultPriceListCode;

            if (!string.IsNullOrWhiteSpace(conventionCode))
            {
                var conventionData = _readModelInterface.GetConventionData(conventionCode, DateTime.Now);
                if (conventionData != null && conventionData.Any())
                    priceListCode = conventionData.First().PriceListCode;
            }

            string productCode;

            if (spidService.IdentificationTypeId.HasValue)
            {
                var service = _deliveryReadModelInterface.GetSpidIdentityService(spidService.ServiceID, true);
                if (service == null)
                    throw new Exception(MessageCodesPec.ERR_CUSTOMER_SPID_GET_SERVICE_DETAILS_FAILED.Message);

                productCode = service.SpidIdentityTypeCode;
            }
            else if (spidService.OTPServiceTypeId.HasValue)
            {
                var service = _deliveryReadModelInterface.GetSpidOtpService(spidService.ServiceID, true);
                if (service == null)
                    throw new Exception(MessageCodesPec.ERR_CUSTOMER_SPID_GET_SERVICE_DETAILS_FAILED.Message);

                productCode = service.SpidOtpCode;
            }
            else if (spidService.L3ServiceTypeId.HasValue)
            {
                var service = _deliveryReadModelInterface.GetSpidL3Service(spidService.ServiceID, true);
                if (service == null)
                    throw new Exception(MessageCodesPec.ERR_CUSTOMER_SPID_GET_SERVICE_DETAILS_FAILED.Message);

                productCode = service.SpidL3Code;
            }
            else
                throw new Exception(MessageCodesPec.ERR_CUSTOMER_SPID_GET_SERVICE_DETAILS_FAILED.Message);

            decimal totalPrice = decimal.Zero;

            var productPrice = new Workflow.ESecurity.CatalogOrderHelper
                (
                    _readModelInterface.GetCatalog(null, "Aruba", _spidRootProductCategoryCode, false, null, priceListCode)
                )
                .GetProductPrice(productCode, PricingType.Renew);

            totalPrice += (productPrice ?? 0) * yearsDuration;

            return totalPrice;
        }

        public decimal GetSubConservationAutoRenewPrice(int serviceId, int yearsDuration)
        {

            var subConservationService = _deliveryReadModelInterface.GetSubConservationService(serviceId);
            if (subConservationService == null)
                throw new Exception(MessageCodesPec.ERR_CUSTOMER_SUBCONSERVATION_NO_SERVICE_FOUND.Message);

            var rootCategoryCode = ConfigurationManager.AppSettings["SubConservation.CategoryCode"];
            var productCodesExcludedFromBaseConfiguration = ConfigurationManager.AppSettings["SubConservation.ProductCodesExcludedFromBaseConfiguration"].ToListString('|');
            var productCodeStorageGbNv = ConfigurationManager.AppSettings["SubConservation.StorageGbNvProductCode"];
            var productCodeStorageGb = ConfigurationManager.AppSettings["SubConservation.StorageGbProductCode"];

            var catalog = _readModelInterface.GetCatalog(null, "Aruba", rootCategoryCode, false, null, SubConservationDefaultPriceListCode);
            var orderHelper = new Workflow.ESecurity.CatalogOrderHelper(catalog);

            var baseConfiguration = catalog.BaseConfigurations.FirstOrDefault();
            if (baseConfiguration == null)
                throw new Exception(MessageCodesESecurity.ERR_SUBCONS_BUNDLE_NOT_FOUND.AddPar(rootCategoryCode).Message);

            decimal baseConfigurationTotalPrice = 0;
            decimal extraGbStoragePrice = 0;
            int extraGbQuantity = 0;

            var baseConfigurationRenewProducts = baseConfiguration.Products.Where(p => orderHelper.GetProductPrice(p.ProductCode, PricingType.Renew) != null && !productCodesExcludedFromBaseConfiguration.Contains(p.ProductCode)).ToList();
            foreach (var baseProduct in baseConfigurationRenewProducts)
            {
                var productPrice = orderHelper.GetProductPrice(baseProduct.ProductCode, PricingType.Renew);
                baseConfigurationTotalPrice += (productPrice ?? 0) * yearsDuration * baseProduct.Quantity;

                if (baseProduct.ProductCode.Equals(productCodeStorageGbNv, StringComparison.InvariantCultureIgnoreCase))
                    extraGbQuantity = subConservationService.NGBStorage - baseProduct.Quantity;
            }

            if (extraGbQuantity > 0)
            {
                var productGbStoragePrice = orderHelper.GetProductPrice(productCodeStorageGb, PricingType.Renew);
                extraGbStoragePrice = (productGbStoragePrice ?? 0) * yearsDuration * extraGbQuantity;
            }

            return baseConfigurationTotalPrice + extraGbStoragePrice;
        }
    }
}
