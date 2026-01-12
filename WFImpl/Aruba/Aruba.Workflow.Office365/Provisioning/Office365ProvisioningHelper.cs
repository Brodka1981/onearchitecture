using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.Office365;
using Aruba.Interfaces.Office365.MicrosoftGraph.Models;
using Aruba.Interfaces.Office365.Models;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Concurrent;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Aruba.Workflow.Office365.Provisioning
{
    public class Office365ProvisioningHelper : IDisposable
    {
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly Office365Provisioning office365;

        public Office365ProvisioningHelper(UserContext userContext, string clientIP, bool isAsync = true)
        {
            this.deliveryModelInterface = new DELIVERY_ModelInterface(userContext);
            this.deliveryReadModelInterface = new DELIVERY_ReadModelInterface(userContext);

            var provisioningConfig = new ProvisioningConfig
            {
                Office365DomainNameTemplate = ConfigurationManager.AppSettings["Office365DomainNameTemplate"], // timestamp, testtimestamp, arubaloginid
                Office365PartnerCountry = ConfigurationManager.AppSettings["Office365PartnerCountry"],
                AssignLicenseToCustomerAdminUser = bool.Parse(ConfigurationManager.AppSettings["AssignLicenseToCustomerAdminUser"]),
                CustomerAdminUserRoles = new[] {
                    Office365DirectoryRoles.ServiceAdministrator,
                    Office365DirectoryRoles.ExchangeAdministrator,
                    Office365DirectoryRoles.SkypeAdministrator,
                    Office365DirectoryRoles.SharePointAdministrator,
                    Office365DirectoryRoles.UserAccountAdministrator,
                },
                MaxSafeRetrieveTries = 25,
                SleepDelay = 2000
            };

            if (!isAsync) provisioningConfig.MaxSafeRetrieveTries = 1;

            var refreshToken = deliveryReadModelInterface.GetOffice365ValidRefreshToken();

            if (refreshToken == null || string.IsNullOrEmpty(refreshToken.Value))
            {
                throw new RefreshTokenExpiredException("Refresh token missing");
            }

            var credentials = new PartnerAppAndUserCredentials
            {
                PartnerTenantId = ConfigurationManager.AppSettings["ManagingPartnerTenantId"],
                ApplicationId = ConfigurationManager.AppSettings["PartnerCenterNativeAppId"],
                ApplicationSecret = ConfigurationManager.AppSettings["PartnerCenterNativeAppSecret"],
                RefreshToken = refreshToken.Value,
            };

            try
            {
                office365 = new Office365Provisioning(credentials, provisioningConfig);
            }
            catch (Exception exception)
            {
                bool invalidateToken = false;

                if (exception is AggregateException)
                {
                    var ae = exception as AggregateException;
                    foreach (var e in ae.InnerExceptions)
                    {
                        // Handle the custom exception.
                        if (e is Aruba.Interfaces.Office365.Exceptions.AuthenticationException)
                        {
                            var authenticationException = e as Aruba.Interfaces.Office365.Exceptions.AuthenticationException;
                            invalidateToken = authenticationException.IsRefreshTokenExpired;
                        }
                    }
                }

                if (exception is Aruba.Interfaces.Office365.Exceptions.AuthenticationException)
                {
                    var authenticationException = exception as Aruba.Interfaces.Office365.Exceptions.AuthenticationException;
                    invalidateToken = authenticationException.IsRefreshTokenExpired;
                }

                if (invalidateToken)
                {
                    deliveryModelInterface.InvalidateOffice365RefreshToken(refreshToken.ID);

                    throw new RefreshTokenExpiredException("Refresh token expired", exception);
                }
                else
                {
                    throw;
                }
            }
        }

        public void DeleteAllCustomer()
        {
            // create customer and save id
            office365.DeleteAllCustomer();
        }

        public ProvisioningData CreatePartnerCenterCustomer(ProvisioningData provisioningData)
        {
            // create customer and save id
            provisioningData = office365.ProvisioningStep0CreatePartnerCenterCustomer(provisioningData);
            UpdateService(provisioningData);
            return provisioningData;
        }

        public ProvisioningData AddGroupToDefaultRelationship(ProvisioningData provisioningData)
        {
            // Add Group To Default Relationship and AutoExtend
            provisioningData = office365.AddGroupToDefaultRelationship(provisioningData);
            UpdateService(provisioningData);
            return provisioningData;
        }

        public bool CheckGroupToDefaultRelationshipAdded(ProvisioningData provisioningData)
        {
            return office365.CheckGroupToDefaultRelationshipAdded(provisioningData);
        }

        public ProvisioningData SetArubaAdminPassword(ProvisioningData provisioningData)
        {
            provisioningData = office365.ProvisioningStep1SetArubaAdminPassword(provisioningData);
            UpdateService(provisioningData);
            return provisioningData;
        }

        public ProvisioningData SetCustomerAdminPassword(ProvisioningData provisioningData)
        {
            office365.SetCustomerAdminPassword(provisioningData);
            return provisioningData;
        }

        public ProvisioningData TryAddExternalDomain(ProvisioningData provisioningData)
        {
            return office365.TryAddExternalDomain(provisioningData);
        }

        public Aruba.Interfaces.Office365.MicrosoftGraph.Models.ResultWithException<ProvisioningData> TryConfirmExternalDomain(ProvisioningData provisioningData)
        {
            var provisioningDataResult = office365.TryConfirmExternalDomain(provisioningData);
            UpdateService(provisioningDataResult.Result);
            return provisioningDataResult;
        }

        public ProvisioningData PlaceOrder(ProvisioningData provisioningData)
        {
            provisioningData = office365.PlaceOrder(provisioningData);
            UpdateService(provisioningData);
            return provisioningData;
        }

        public ProvisioningData CreateCustomerDomainAndCustomerAdminUser(ProvisioningData provisioningData)
        {
            provisioningData = office365.ProvisioningStep3CreateCustomerDomainAndCustomerAdminUser(provisioningData);
            UpdateService(provisioningData);
            return provisioningData;
        }

        public void AddRuleGlobalAdmin(string userId, string customerId)
        {
            office365.AddRuleGlobalAdmin(userId, customerId);
        }

        public ProvisioningData UpdateOrder(ProvisioningData provisioningData)
        {
            return office365.ProvisioningStep4UpdateOrder(provisioningData);
        }

        public void AssignLicenseToCustomerAdminUser(ProvisioningData provisioningData)
        {
            office365.ProvisioningStep3AssignLicenseToCustomerAdminUser(provisioningData);
        }

        public void ReactivateSusbscription(ProvisioningData provisioningData)
        {
            office365.ReactivateSusbscription(provisioningData);
        }

        public void SuspendSusbscription(string partnerCenterCustomerId, string subscriptionId)
        {
            office365.SuspendSusbscription(partnerCenterCustomerId, subscriptionId);
        }

        public void UpdateService(ProvisioningData provisioningData)
        {
            deliveryModelInterface.SetOffice365MicrosoftData(provisioningData.ServiceID,
                provisioningData.PartnerCenterCustomerPrimaryDomainName,
                provisioningData.PartnerCenterCustomerId,
                provisioningData.ArubaAdminPartnerCenterCustomerUserId,
                provisioningData.ArubaAdminUserName,
                provisioningData.CustomerAdminPartnerCenterCustomerUserId,
                provisioningData.CustomerAdminUserName,
                provisioningData.SubscriptionId,
                provisioningData.Office365DomainNameVerificationLabel,
                provisioningData.Office365DomainNameVerified,
                provisioningData.DomainConfigurationTypeID);
        }

        public ProvisioningData Map(GetOffice365ServiceByServiceIDResult service, DeliveryServiceOrder order)
        {
            var genericStrNormalizer = DeliveryServiceOrderNormalizer.GenericStringLengthNormalizer();
            var businessNameNormalizer = DeliveryServiceOrderNormalizer.BusinessNameNormalizer(order);

            var provisioningData = new ProvisioningData
            {
                ServiceID = service.ServiceID,
                ArubaOrderId = service.OrderID.ToString(),
                ArubaLoginId = service.LoginID.ToString(),
                FirstName = genericStrNormalizer.Normalize(order.CustomerFirstName),
                LastName = genericStrNormalizer.Normalize(order.CustomerLastNameOrBusinessName),
                CompanyName = businessNameNormalizer.Normalize(order.CustomerLastNameOrBusinessName),
                Email = order.CustomerEmail,
                PhoneNumber = order.CustomerPhone,
                AddressLine1 = genericStrNormalizer.Normalize(order.CustomerAddress),
                City = order.CustomerMunicipality,
                ZipCode = order.CustomerZipCode,
                Country2LetterIsoCode = order.CustomerCountry,
                Office365DomainName = service.PrimaryDomainName,
                Office365OfferId = service.Office365OfferId,
                Office365OfferName = service.ClassOfServiceName,
                Office365PurchasedLicenses = service.NumberOfSeats,
                PartnerCenterCustomerPrimaryDomainName = service.UserNameMicrosoft,
                PartnerCenterCustomerId = service.PartnerCenterCustomerId,
                CustomerAdminPartnerCenterCustomerUserId = service.CustomerAdminPartnerCenterCustomerUserId,
                CustomerAdminUserName = service.CustomerAdminUserName ?? "admin",
                ArubaAdminPartnerCenterCustomerUserId = service.ArubaAdminPartnerCenterCustomerUserId,
                ArubaAdminUserName = service.ArubaAdminUserName,
                SubscriptionId = service.SubscriptionId,
                DomainConfigurationTypeID = service.DomainConfigurationTypeID.Value,
                Office365DomainNameVerificationLabel = service.RecordTXT,
                Office365DomainNameVerified = service.RecordTXTVerified,
                Office365ProductTitle = Office365MailDataUtility.GetOfferDescription(service.ClassOfServiceId),
                CustomerFiscalCode = order.CustomerFiscalCode,
                CustomerVatNo = order.CustomerVatNo,
            };

            var culture = deliveryReadModelInterface.GetOffice365CountryCultures(provisioningData.Country2LetterIsoCode)
                .OrderBy(p => p.CountryOrder).FirstOrDefault();

            if (culture == null) throw new Interfaces.Office365.Exceptions.CultureNotFoundException(string.Format("Can't find any culture on Office365CountryCultures for '{0}' country", provisioningData.Country2LetterIsoCode));

            provisioningData.CultureInfo = CultureInfo.GetCultures(CultureTypes.AllCultures).Where(c => c.Name == culture.CultureName)
                .FirstOrDefault();

            if (provisioningData.CultureInfo == null) throw new Interfaces.Office365.Exceptions.CultureNotFoundException(string.Format("Culture '{0}' not installed", culture.CultureName));

            return provisioningData;
        }

        public ProvisioningData Map(GetOffice365ServiceByServiceIDResult service)
        {
            var provisioningData = new ProvisioningData
            {
                ServiceID = service.ServiceID,
                ArubaOrderId = service.OrderID.ToString(),
                ArubaLoginId = service.LoginID.ToString(),
                Office365DomainName = service.PrimaryDomainName,
                Office365OfferId = service.Office365OfferId,
                Office365OfferName = service.ClassOfServiceName,
                Office365PurchasedLicenses = service.NumberOfSeats,
                PartnerCenterCustomerPrimaryDomainName = service.UserNameMicrosoft,
                PartnerCenterCustomerId = service.PartnerCenterCustomerId,
                CustomerAdminPartnerCenterCustomerUserId = service.CustomerAdminPartnerCenterCustomerUserId,
                CustomerAdminUserName = service.CustomerAdminUserName ?? "admin",
                ArubaAdminPartnerCenterCustomerUserId = service.ArubaAdminPartnerCenterCustomerUserId,
                ArubaAdminUserName = service.ArubaAdminUserName,
                SubscriptionId = service.SubscriptionId,
                DomainConfigurationTypeID = service.DomainConfigurationTypeID.HasValue ? service.DomainConfigurationTypeID.Value : 0,
                Office365DomainNameVerificationLabel = service.RecordTXT,
                Office365DomainNameVerified = service.RecordTXTVerified,
                Office365ProductTitle = Office365MailDataUtility.GetOfferDescription(service.ClassOfServiceId)
            };

            return provisioningData;
        }

        public ProvisioningData GetProvisioningDataFromMicrosoft(ProvisioningData currentService)
        {
            return office365.GetProvisioningDataFromMicrosoft(currentService);
        }

        public ProvisioningData TryConfirmCustomerAcceptance(ProvisioningData provisioningData)
        {
            office365.ConfirmMicrosoftAgreement(provisioningData);
            return provisioningData;
        }

        private static string DomainExtractAndConcatLevels(string domainName, params int[] levels)
        {
            var domain = new StringBuilder();

            for (int i = 0; i < levels.Length; i++)
            {
                if (domain.Length > 0) domain.Append(".");
                domain.Append(DomainExtractLevel(domainName, levels[i]));
            }

            return domain.ToString();
        }

        private static string DomainExtractLevel(string domainName, int level)
        {
            var index = level - 1;
            var revFragments = domainName.Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries)
                .Reverse()
                .ToArray();

            if (revFragments.Length < index)
            {
                index = revFragments.Length - 1;
            }

            return revFragments[index].Trim();
        }

        public void Dispose()
        {
            if (office365 != null)
                office365.Dispose();
        }

        public ConcurrentBag<QuadraturaEstrazioneDatiOffice365> GetEstrazioniQuadrature(out ConcurrentBag<Exception> exceptions)
        {
            return office365.GetEstrazioniQuadrature(exceptions: out exceptions);
        }
    }
}