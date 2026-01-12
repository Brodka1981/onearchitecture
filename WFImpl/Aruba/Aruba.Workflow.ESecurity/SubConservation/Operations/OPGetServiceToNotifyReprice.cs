using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Services.Payment;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace Aruba.Workflow.ESecurity.SubConservation.Operations
{
    public class OPGetServiceToNotifyReprice : OperationBase<ServiceToNotifyRepriceRequest,
                                                             ServiceToNotifyRepriceResult,
                                                             NullWorkflowOperationValidator<ServiceToNotifyRepriceRequest>
                                                            >
    {
        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public readonly ISubConservationBL _bl;

        private readonly CbaServiceHelper _cbaHelper;

        public OPGetServiceToNotifyReprice(ISubConservationBL bl, CbaServiceHelper cbaHelper, ServiceToNotifyRepriceRequest setup) : base(setup)
        {
            string className = $"{nameof(OPGetServiceToNotifyReprice)}";

            if (bl == null)
                throw new WorkflowOperationException(
                   MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(new List<string>
                   {
                          className,
                          $"{nameof(ISubConservationBL)}"
                   }.ToArray())
                   );

            _bl = bl;

            if (setup == null)
                throw new WorkflowOperationException(
                  MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(new List<string>
                  {
                          className,
                          $"{nameof(ServiceToNotifyRepriceRequest)}"
                  }.ToArray())
                  );

            if (cbaHelper == null)
                throw new WorkflowOperationException(
                  MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(new List<string>
                  {
                          className,
                          $"{nameof(CbaServiceHelper)}"
                  }.ToArray())
                  );

            _cbaHelper = cbaHelper;
        }

        public override void Reverse() { }

        public override void Run()
        {
            Result = new ServiceToNotifyRepriceResult()
            {
                Message = null,
                Severity = SeverityType.NONE,
                StepName = $"{nameof(OPGetServiceToNotifyReprice)}",
                StepOrder = this.StepNumber,
                NotifyToSend = null,
            };

            if (Parameter.DayReminder.Equals(default(int)))
            {
                AddInformation(SeverityType.ERROR, $"Invalid value {nameof(Parameter.DayReminder)} : {Parameter.DayReminder}");
                return;
            }

            if (Parameter.ServiceStatues == null || !Parameter.ServiceStatues.Any())
            {
                AddInformation(SeverityType.ERROR, $"{nameof(Parameter.ServiceStatues)} is null or empty");
                return;
            }

            if (Parameter.ProductsInReprice == null || !Parameter.ProductsInReprice.Any())
            {
                Result.Severity = SeverityType.INFO;
                Result.Message = "No products repriced";
                return;
            }

            var servicesInExpire = _bl.GetServicesExpiringInDate(
                expireDaysLeft: Parameter.DayReminder ,
                expireDaysRight: Parameter.DayReminder + 1,
                overrideStatuses: string.Join(",", Parameter.ServiceStatues)
                );

            if (servicesInExpire == null || !servicesInExpire.Any())
            {
                Result.Severity = SeverityType.INFO;
                Result.Message = "No services expire in interval";
                return;
            }

            var automaticConfig = _bl.GetServiziAddebitiAutomaticiConfig();
            if (automaticConfig == null
                || automaticConfig.DaysToServiceExpiredAndMailsToSend == null
                || automaticConfig.DaysToServiceExpiredAndMailsToSend.DaysToServiceExpiredAndMailsToSend == null
                || !automaticConfig.DaysToServiceExpiredAndMailsToSend.DaysToServiceExpiredAndMailsToSend.Any()
            )
            {
                Result.Severity = SeverityType.ERROR;
                Result.Message = $"No Automatic Service Configuration was found";
                return;
            }

            var catalog = _bl.GetCatalog();
            if (catalog == null || catalog.Products == null || !catalog.Products.Any())
            {
                Result.Severity = SeverityType.ERROR;
                Result.Message = MessageCodesProductCategory.ERR_PRODUCTCATEGORY_GETALL_FAILED.Message;
                return;
            }

            if (catalog == null || catalog.Products == null || !catalog.Products.Any())
            {
                Result.Severity = SeverityType.ERROR;
                Result.Message = MessageCodesProductCategory.ERR_PRODUCTCATEGORY_GETALL_FAILED.Message;
                return;
            }

            // get the first day of before expire
            var firstAttemp = automaticConfig.DaysToServiceExpiredAndMailsToSend
                                             .DaysToServiceExpiredAndMailsToSend
                                             .Where(a => a.DayToServiceExpired.HasValue)
                                             .Select(b => b.DayToServiceExpired.Value)
                                             .OrderByDescending(c => c)
                                             .First();
            firstAttemp *= -1;

            var productsBaseConfig = catalog.BaseConfigurations.First().Products;


            // only base products with price
            var productsBaseRenewable = catalog.Products.Where(a => a.ProductPricings.Any(b => b.PricingTypeID.Equals((int)Business.ReadModel.Enums.PricingType.Renew) //only renew
                                                                                           && b.Price > decimal.Zero // mandatory to pay
                                                                                        )
                                                                   && productsBaseConfig.Select(c => c.ProductCode).Distinct().Contains(a.ProductCode) // prelevo solo i prodotti base
                                                                 )
                                                            .Select(k => k)
                                                            .ToList();
            // only additional products with price
            var additionalProductsRenewable = catalog.Products.Where(a => a.ProductPricings.Any(b => b.PricingTypeID.Equals((int)Business.ReadModel.Enums.PricingType.Renew) //only renew
                                                                               && b.Price > decimal.Zero // mandatory to pay
                                                                            )
                                                       && !productsBaseConfig.Select(c => c.ProductCode).Distinct().Contains(a.ProductCode) // prelevo solo i prodotti aggiuntivi
                                                                     )
                                                                .Select(k => k)
                                                                .ToList();

            int realDuration;
            string description;
            decimal tempPrice = decimal.Zero, totalPriceService = decimal.Zero;
            var deviceType = DeviceType.Sdd;
            DateTime nextAttempRenew;
            GetSubConservationServiceResult service;
            ProductInReprice productInReprice = null;
            Business.DTO.TECHNORAIL.ServizioAddebitoAutomatico automatic;
            Result.NotifyToSend = new List<ServiceToNotifyReprice>();

            string storageGbProductCode = ConfigurationManager.AppSettings["SubConservation.StorageGbProductCode"].ToString().ToUpperInvariant();
            string storageGbNVProductCode = ConfigurationManager.AppSettings["SubConservation.StorageGbNvProductCode"].ToString().ToUpperInvariant();

            // from any services, get first order (or last renew order) provisioned for retrive the duration
            var lastProvisionedOrdersFromServiceIDs = _bl.GetLastOrderProvisionedByIDServices(servicesInExpire.Select(x => x.ServiceID).ToList());

            foreach (var srv in servicesInExpire)
            {
                service = _bl.GetSubConservationService(srv.ServiceID);
                if (service == null)
                {
                    AddInformation(SeverityType.WARNING, $"Service with ID: {srv.ServiceID} was not found");
                    continue;
                }

                if (!service.ExpiresOnUtc.HasValue)
                {
                    AddInformation(SeverityType.WARNING, $"Service with ID: {srv.ServiceID} haven't ExpiresOnUtc");
                    continue;
                }

                nextAttempRenew = service.ExpiresOnUtc.Value.AddDays(firstAttemp).Date;

                if (!Parameter.ServiceStatues.Contains(service.ServiceStatusID))
                {
                    AddInformation(SeverityType.WARNING, $"Service with ID: {srv.ServiceID} has incorrect state : {srv.ServiceStatusID}");
                    continue;
                }

                if (service.CustomerID <= default(int))
                {
                    AddInformation(SeverityType.ERROR, $"Customer with ID: {srv.CustomerID} do not found");
                    continue;
                }

                automatic = _bl.GetServizioAddebitoAutomatico(srv.ServiceID); // if null, continue

                // not has automatic service, then skip
                if (automatic == null)
                    continue;

                if (!automatic.Enabled || automatic.Blocked)
                {
                    AddInformation(SeverityType.INFO, $"ServiceID: {srv.ServiceID} with AutomaticRenewServiceID: {automatic.IDServizioAddebitoAutomatico} is not Enable ({automatic.Enabled}) or Blocked ({automatic.Blocked})");
                    continue;
                }

                var anagraphic = _bl.GetAnagraficaDetails(service.CustomerID);
                if (anagraphic == null)
                {
                    AddInformation(SeverityType.ERROR, $"ServiceID: {srv.ServiceID} with AutomaticRenewServiceID: {automatic.IDServizioAddebitoAutomatico} is not Enable ({automatic.Enabled}) or Blocked ({automatic.Blocked})");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(anagraphic.Email))
                {
                    AddInformation(SeverityType.ERROR, $"ServiceID: {srv.ServiceID} with AutomaticRenewServiceID: {automatic.IDServizioAddebitoAutomatico} is not Enable ({automatic.Enabled}) or Blocked ({automatic.Blocked})");
                    continue;
                }

                deviceType = DeviceType.Sdd;
                try
                {
                    deviceType = _cbaHelper.GetDevice(automatic.DeviceType);

                    if (!deviceType.Equals(DeviceType.CreditCard) && !deviceType.Equals(DeviceType.PayPal))
                        throw new Exception($"Invalid deviceType: {deviceType}");

                    // check device's information
                    description = _cbaHelper.GetDeviceDescription(new ServiceAutoRenewItem()
                    {
                        CompanyId = automatic.Company,
                        Login = service.Login,
                        DeviceID = automatic.DeviceID,
                        DeviceType = automatic.DeviceType,
                        ProductType = automatic.ProductType,
                    });
                }
                catch (Exception ex)
                {
                    AddInformation(SeverityType.WARNING, $"ServiceID: {srv.ServiceID} has not valide device to pay - Error: {ex.Message}");
                    continue;
                }

                // reset price
                tempPrice = decimal.Zero;
                totalPriceService = decimal.Zero;

                // loop for base products
                foreach (var pdtBase in productsBaseRenewable)
                {
                    productInReprice = Parameter.ProductsInReprice.SingleOrDefault(q => q.ProductCode.Equals(pdtBase.ProductCode));

                    if (productInReprice == null)
                        totalPriceService += pdtBase.ProductPricings.Single(zz => zz.PricingTypeID.Equals((int)Business.ReadModel.Enums.PricingType.Renew) //only renew
                                                                        && zz.Price > decimal.Zero // mandatory to pay
                                                                ).Price;
                    else if (productInReprice.DateReprice > nextAttempRenew)
                        totalPriceService += productInReprice.ActualPrice;
                    else
                        totalPriceService += productInReprice.FuturePrice;

                }

                // loop for additional products
                foreach (var pdtAdditional in additionalProductsRenewable)
                {
                    tempPrice = decimal.Zero;

                    //because not exists a correlation with additional products, i must to use config's key to recognize additional service products
                    if (pdtAdditional.ProductCode.ToUpperInvariant().Equals(storageGbProductCode))
                    {
                        productInReprice = Parameter.ProductsInReprice.SingleOrDefault(q => q.ProductCode.Equals(pdtAdditional.ProductCode));

                        if (productInReprice == null)
                            tempPrice += pdtAdditional.ProductPricings.Single(zz => zz.PricingTypeID.Equals((int)Business.ReadModel.Enums.PricingType.Renew) //only renew
                                                                            && zz.Price > decimal.Zero // mandatory to pay
                                                                    ).Price;

                        else if (productInReprice.DateReprice > nextAttempRenew)
                            tempPrice += productInReprice.ActualPrice;
                        else
                            tempPrice += productInReprice.FuturePrice;

                        var gbBase = productsBaseConfig.Where(hh => hh.ProductCode.Equals(storageGbNVProductCode)).FirstOrDefault();
                            
                        if(gbBase != null)
                            tempPrice *= service.NGBStorage - gbBase.Quantity;
                    }

                    totalPriceService += tempPrice;
                }
                
                realDuration = lastProvisionedOrdersFromServiceIDs.Single(y => y.ServiceID.Equals(service.ServiceID)).Duration / 12; // transform in years
                
                totalPriceService *= realDuration;

                Result.NotifyToSend.Add(
                    new ServiceToNotifyReprice()
                    {
                        ServiceID = service.ServiceID,
                        AutomaticRenewServiceID = automatic.IDServizioAddebitoAutomatico,
                        Device = deviceType,
                        DeviceDescription = description,
                        ExpireService = srv.ExpiresOnUtc.Value.Date,
                        NextAttempRenew = nextAttempRenew,
                        SendTo = anagraphic.Email,
                        CustomerID = service.CustomerID,
                        Duration = realDuration,
                        TotalPrice = totalPriceService,
                        TotalPriceWithTax = _bl.AddVatToPrice(totalPriceService),
                    }
                );
            }
        }

        private void AddInformation(SeverityType typeSeverity, params object[] par)
        {
            var appender = new System.Text.StringBuilder(Result.Message);

            foreach (object item in par)
                appender.AppendLine(item.ToString());

            if (typeSeverity > Result.Severity)
                Result.Severity = typeSeverity;

            Result.Message = appender.ToString();
        }
    }
}
