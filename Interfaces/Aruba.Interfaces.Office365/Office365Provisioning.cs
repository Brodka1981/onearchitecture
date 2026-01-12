using Aruba.Interfaces.Office365.Models;
using Aruba.Interfaces.Office365.PowerShell;
using Microsoft.Store.PartnerCenter;
using Microsoft.Store.PartnerCenter.Carts;
using Microsoft.Store.PartnerCenter.Exceptions;
using Microsoft.Store.PartnerCenter.Models;
using Microsoft.Store.PartnerCenter.Models.Agreements;
using Microsoft.Store.PartnerCenter.Models.Carts;
using Microsoft.Store.PartnerCenter.Models.Customers;
using Microsoft.Store.PartnerCenter.Models.Licenses;
using Microsoft.Store.PartnerCenter.Models.Offers;
using Microsoft.Store.PartnerCenter.Models.Products;
using Microsoft.Store.PartnerCenter.Models.Roles;
using Microsoft.Store.PartnerCenter.Models.Subscriptions;
using Microsoft.Store.PartnerCenter.Models.Users;
using Microsoft.Store.PartnerCenter.Subscriptions;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;

using BillingCycleType = Microsoft.Store.PartnerCenter.Models.Products.BillingCycleType;
using Product = Microsoft.Store.PartnerCenter.Models.Products.Product;
using System.Threading.Tasks;
using System.Net.Http;
using System.Dynamic;
using Aruba.Business.ReadModel;
using Microsoft.Store.PartnerCenter.Models.Query;
using System.Runtime.InteropServices;
using System.Configuration;
using System.Collections.Concurrent;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Office365.MicrosoftGraph;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.ReadModel.Enums;
//using Aruba.Interfaces.Office365.MicrosoftGraph.Models;
//using Tavis.UriTemplates;

namespace Aruba.Interfaces.Office365
{
    public sealed class Office365Provisioning : IDisposable
    {
        private static readonly TraceSource trace = new TraceSource("Office365Provisioning");

        public const string Office365ProductTypeId = "OnlineServicesNCE";

        private readonly ProvisioningConfig config;
        private readonly PartnerAppAndUserCredentials credentials;
        private readonly IAggregatePartner partnerOperations;
        private readonly GraphApiService graphApiService;

        public Office365Provisioning(PartnerAppAndUserCredentials credentials, ProvisioningConfig configuration)
        {
            this.config = configuration;
            this.credentials = credentials;

            this.partnerOperations = PartnerCenterUtil.GetUserPartnerOperationsAsync(credentials).Result;

            var tokenResult = PartnerCenterUtil.LoginToNewGraph(credentials).Result;
            graphApiService = new GraphApiService(tokenResult.Item1);
        }

        public ProvisioningData ProvisioningStep0CreatePartnerCenterCustomer(ProvisioningData data)
        {
            var isNewCustomer = string.IsNullOrWhiteSpace(data.PartnerCenterCustomerId);

            Microsoft.Store.PartnerCenter.Models.Customers.Customer customer;

            if (isNewCustomer)
            {
                var newCustomer = CreateCustomer(data);

                data.ArubaAdminUserPassword = newCustomer.UserCredentials.Password;

                Thread.Sleep(10000);

                data.PartnerCenterCustomerId = newCustomer.Id;
                trace.TraceInformation(string.Format("new customer {0} ({1}) created.",
                    data.CompanyName,
                    newCustomer.Id));

                customer = newCustomer;
            }
            else
            {
                customer = SafeRetrieveCustomerById(data.PartnerCenterCustomerId);
                if (customer == null)
                {
                    throw new InvalidOperationException(
                        string.Format("Customer {0} not found.", data.PartnerCenterCustomerId));
                }

                data.PartnerCenterCustomerId = customer.Id;
            }

            return data;
        }

        public ProvisioningData AddGroupToDefaultRelationship(ProvisioningData data)
        {
            if (data.PartnerCenterCustomerId == null)
            {
                throw new ArgumentNullException($"CustomerId is null.");
            }
            var customer = SafeRetrieveCustomerById(data.PartnerCenterCustomerId);
            if (customer == null)
            {
                throw new InvalidOperationException($"Customer {data.PartnerCenterCustomerId} not found.");
            }

            var defaultRelationship = graphApiService.GetDefaultDelegatedAdminRelationshipsByCustomerTenantIdAsync(data.PartnerCenterCustomerId).Result;
            if (defaultRelationship == null)
            {
                throw new ArgumentNullException($"No Default delegatedadminrelationship founded for customer {data.PartnerCenterCustomerId}");
            }

            //Check if autoextend is present
            if (!defaultRelationship.AutoExtendDuration.Equals("P180D"))
            {
                var adminAgentsGroup = graphApiService.GetSecurityEnabledGroupsByDisplayNameAsync("AdminAgents").Result;

                if (adminAgentsGroup == null)
                {
                    throw new ArgumentNullException($"Not found group AdminAgents for customer {data.PartnerCenterCustomerId}");
                }

                var addedRolesAndGroup = graphApiService.PostAccessAssignmentAsync(defaultRelationship.Id, adminAgentsGroup.Id).Result;

                if (addedRolesAndGroup.Exception != null)
                {
                    throw addedRolesAndGroup.Exception;
                }
            }

            return data;
        }


        public bool CheckGroupToDefaultRelationshipAdded(ProvisioningData data)
        {
            bool groupAdded = false;
            if (data.PartnerCenterCustomerId == null)
            {
                throw new ArgumentNullException($"CustomerId is null.");
            }
            var customer = SafeRetrieveCustomerById(data.PartnerCenterCustomerId);
            if (customer == null)
            {
                throw new InvalidOperationException($"Customer {data.PartnerCenterCustomerId} not found.");
            }

            var defaultRelationship = graphApiService.GetDefaultDelegatedAdminRelationshipsByCustomerTenantIdAsync(data.PartnerCenterCustomerId).Result;
            if (defaultRelationship == null)
            {
                throw new ArgumentNullException($"No Default delegatedadminrelationship founded for customer {data.PartnerCenterCustomerId}");
            }

            //Check if autoextend is present
            if (!defaultRelationship.AutoExtendDuration.Equals("P180D"))
            {
                var adminAgentsGroup = graphApiService.GetSecurityEnabledGroupsByDisplayNameAsync("AdminAgents").Result;

                if (adminAgentsGroup == null)
                {
                    throw new ArgumentNullException($"Not found group AdminAgents for customer {data.PartnerCenterCustomerId}");
                }
                var accessAssignments = graphApiService.GetAccessAssignmentsAsync(defaultRelationship.Id).Result;

                if ((accessAssignments.Where(x => x.AccessContainer != null).FirstOrDefault() != null)
                    && (accessAssignments.Where(x => x.AccessContainer.Id.Equals(adminAgentsGroup.Id)).FirstOrDefault() != null))
                {
                    groupAdded = true;
                }
            }

            return groupAdded;
        }


        public ProvisioningData ProvisioningStep1SetArubaAdminPassword(ProvisioningData data)
        {
            string arubaAdminUserName,
                   arubaAdminUserPassword,
                   arubaAdminPartnerCenterCustomerUserId;

            SetArubaAdminPassword(data.PartnerCenterCustomerId,
                                  data.PartnerCenterCustomerPrimaryDomainName,
                                  out arubaAdminPartnerCenterCustomerUserId,
                                  out arubaAdminUserName,
                                  out arubaAdminUserPassword);

            if (!string.IsNullOrWhiteSpace(arubaAdminPartnerCenterCustomerUserId))
            {
                data.ArubaAdminPartnerCenterCustomerUserId = arubaAdminPartnerCenterCustomerUserId;
            }
            if (!string.IsNullOrWhiteSpace(arubaAdminUserName))
            {
                data.ArubaAdminUserName = arubaAdminUserName;
            }
            //if (!string.IsNullOrWhiteSpace(arubaAdminUserPassword))
            //{
            //    data.ArubaAdminUserPassword = arubaAdminUserPassword;
            //}

            return data;
        }


        /// <summary>
        /// Method to make orders on Microsoft Partner Center for the MS365 catalog items
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        /// <remarks>This method allows one order item at time!</remarks>
        public ProvisioningData PlaceOrder(ProvisioningData data)
        {
            // Get Customer Country 
            if (data.SubscriptionId == null)
            {
                // Get Customer Country 
                var partnerCenterCustomerId = data.PartnerCenterCustomerId;
                var customer = partnerOperations.Customers.ById(partnerCenterCustomerId).Get();
                var customerCountry = customer.BillingProfile.DefaultAddress.Country;

                var office365CatalogItemId = GetProductCatalogItemId(data.Office365ProductTitle, Office365ProductTypeId, customerCountry);

                var order = CreateOrder(partnerOperations, data, office365CatalogItemId);

                trace.TraceInformation(string.Format("aquire subscription id for customer {0}.",
                    data.PartnerCenterCustomerId));

                data.SubscriptionId = order.Orders.FirstOrDefault().LineItems.FirstOrDefault().SubscriptionId;
                data.Office365CatalogItemId = office365CatalogItemId;
                data.Office365OrderId = order.Orders.FirstOrDefault()?.Id;
            }
            else
            {
                trace.TraceInformation(string.Format("an order has already been placed for customer {0}.",
                   data.PartnerCenterCustomerId));
            }

            return data;
        }

        public ProvisioningData ProvisioningStep3CreateCustomerDomainAndCustomerAdminUser(ProvisioningData data)
        {
            var customerAdminUser = CreateCustomerAdminUser(data);

            if (!string.IsNullOrWhiteSpace(customerAdminUser.Id))
            {
                data.CustomerAdminPartnerCenterCustomerUserId = customerAdminUser.Id;
            }
            if (!string.IsNullOrWhiteSpace(customerAdminUser.UserPrincipalName))
            {
                data.CustomerAdminUserName = customerAdminUser.UserPrincipalName;
            }
            if (customerAdminUser.PasswordProfile != null && !string.IsNullOrWhiteSpace(customerAdminUser.PasswordProfile.Password))
            {
                data.CustomerAdminUserPassword = customerAdminUser.PasswordProfile.Password;
            }

            return data;
        }

        public void ProvisioningStep3AssignLicenseToCustomerAdminUser(ProvisioningData data)
        {
            if (config.AssignLicenseToCustomerAdminUser)
            {
                AssignLicenseToOffice365User(data.PartnerCenterCustomerId,
                                             data.CustomerAdminPartnerCenterCustomerUserId,
                                             data.Office365ProductTitle);

            }
        }

        public ProvisioningData ProvisioningStep4UpdateOrder(ProvisioningData data)
        {
            PartnerException RetrieveCustomerException = null;
            var customerSubscriptions = SafeRetrieveCustomerSubscriptions(data.PartnerCenterCustomerId, out RetrieveCustomerException);
            var selectedSubscription = customerSubscriptions.FirstOrDefault(p => p.Status == SubscriptionStatus.Active
                && p.Id.Equals(data.SubscriptionId, StringComparison.InvariantCultureIgnoreCase));

            if (selectedSubscription == null)
            {
                throw new InvalidOperationException(
                        string.Format("Subscriptions for customer {0} not found.", data.PartnerCenterCustomerId));
            }
            else
            {
                //update selected subscription,
                if (selectedSubscription.Quantity != data.Office365PurchasedLicenses)
                {
                    var subscriptionDiff = Math.Abs(data.Office365PurchasedLicenses - selectedSubscription.Quantity);

                    //nce aggiorna il numero di licenze
                    SafeUpdateLicencesQuantity(data, selectedSubscription);

                    if (selectedSubscription.Quantity > data.Office365PurchasedLicenses)
                    {
                        trace.TraceInformation(string.Format("subscription quantity for customer {0} increased by {1}.",
                        data.PartnerCenterCustomerId,
                        subscriptionDiff));
                    }
                    else
                    {
                        trace.TraceInformation(string.Format("subscription quantity for customer {0} decreased by {1}.",
                        data.PartnerCenterCustomerId,
                        subscriptionDiff));
                    }
                }
                else
                {
                    trace.TraceInformation(string.Format("subscription quantity for customer {0} already match.",
                        data.PartnerCenterCustomerId));
                }
            }

            return data;
        }

        private Subscription SafeUpdateLicencesQuantity(ProvisioningData data, Subscription originalSubscription)
        {
            var newLicenseQuantity = data.Office365PurchasedLicenses;

            originalSubscription.Quantity = newLicenseQuantity;
            var updatedSubscription = partnerOperations
                                    .Customers.ById(data.PartnerCenterCustomerId)
                                    .Subscriptions.ById(originalSubscription.Id)
                                    .Patch(originalSubscription);

            int tries = 0;
            while (tries++ < this.config.MaxSafeRetrieveTries)
            {
                if (updatedSubscription.Quantity != newLicenseQuantity)
                {
                    Thread.Sleep(this.config.SleepDelay);
                    PartnerException RetrieveCustomerException = null;
                    var customerSubscriptions = SafeRetrieveCustomerSubscriptions(data.PartnerCenterCustomerId, out RetrieveCustomerException);
                    updatedSubscription = customerSubscriptions.FirstOrDefault(p => p.Id.Equals(data.SubscriptionId, StringComparison.InvariantCultureIgnoreCase));

                    continue;
                }
            }

            if (updatedSubscription.Quantity != newLicenseQuantity)
            {
                throw new InvalidOperationException(
                    string.Format("The Subscription Update takes longer than the expected time. Please try later."));
            }

            return updatedSubscription;
        }

        public void ReactivateSusbscription(ProvisioningData provisioningData)
        {
            string partnerCenterCustomerId = provisioningData.PartnerCenterCustomerId;
            string office365SubscriptionId = provisioningData.SubscriptionId;

            PartnerException RetrieveCustomerException = null;
            var customerSubscriptions = SafeRetrieveCustomerSubscriptions(partnerCenterCustomerId, out RetrieveCustomerException);
            var selectedSubscription = customerSubscriptions.FirstOrDefault(p => p.Id.Equals(office365SubscriptionId, StringComparison.InvariantCultureIgnoreCase));

            if (RetrieveCustomerException != null && selectedSubscription == null)
            {
                throw new InvalidOperationException($"Subscriptions for customer {partnerCenterCustomerId} not found.\n\nSubsciptionId:{office365SubscriptionId}\n\nError:\n{RetrieveCustomerException.Message}\n\nStackTrace:\n{RetrieveCustomerException.StackTrace}");
            }

            if (selectedSubscription == null)
            {
                throw new InvalidOperationException(
                        string.Format("Subscriptions for customer {0} not found.", partnerCenterCustomerId));
            }
            else
            {
                //update selected subscription,
                if (selectedSubscription.Status != SubscriptionStatus.Active)
                {
                    //nce riattiva sottoscrizione scaduta
                    selectedSubscription.Status = SubscriptionStatus.Active;
                    var updatedSubscription = partnerOperations
                                       .Customers.ById(partnerCenterCustomerId)
                                       .Subscriptions.ById(selectedSubscription.Id)
                                       .Patch(selectedSubscription);

                    //nce ripristina il rinnovo automatico della sottoscrizione
                    selectedSubscription.AutoRenewEnabled = true;
                    updatedSubscription = partnerOperations
                                       .Customers.ById(partnerCenterCustomerId)
                                       .Subscriptions.ById(selectedSubscription.Id)
                                       .Patch(selectedSubscription);


                    trace.TraceInformation(string.Format("subscription {1} activated for customer {0}.",
                        partnerCenterCustomerId, selectedSubscription.Id));
                }
                else
                {
                    trace.TraceInformation(string.Format("subscription {1} for customer {0} already activated.",
                        partnerCenterCustomerId, selectedSubscription.Id));
                }
            }
        }

        public void SuspendSusbscription(string partnerCenterCustomerId, string office365SubscriptionId)
        {
            PartnerException RetrieveCustomerException = null;
            var customerSubscriptions = SafeRetrieveCustomerSubscriptions(partnerCenterCustomerId, out RetrieveCustomerException);
            var selectedSubscription = customerSubscriptions.FirstOrDefault(p => p.Id.Equals(office365SubscriptionId, StringComparison.InvariantCultureIgnoreCase));

            if (selectedSubscription == null)
            {
                trace.TraceInformation(
                        string.Format("Subscriptions for customer {0} not found.", partnerCenterCustomerId));
            }
            else
            {
                //update selected subscription,
                if (selectedSubscription.Status != SubscriptionStatus.Suspended && selectedSubscription.Status != SubscriptionStatus.Disabled && selectedSubscription.Status != SubscriptionStatus.Expired && selectedSubscription.Status != SubscriptionStatus.Deleted)
                {
                    selectedSubscription.Status = SubscriptionStatus.Suspended;

                    //nce sospende licenza attiva 
                    var updatedSubscription = partnerOperations
                                       .Customers.ById(partnerCenterCustomerId)
                                       .Subscriptions.ById(selectedSubscription.Id)
                                       .Patch(selectedSubscription);

                    trace.TraceInformation(string.Format("subscription {1} suspended for customer {0}.",
                        partnerCenterCustomerId, selectedSubscription.Id));
                }
                else
                {
                    trace.TraceInformation(string.Format("subscription {1} for customer {0} already suspended.",
                        partnerCenterCustomerId, selectedSubscription.Id));
                }
            }
        }

        public void DeleteCustomers(params string[] partnerCenterCustomerIds)
        {
            foreach (var toDelete in partnerCenterCustomerIds)
            {
                DeleteCustomer(toDelete);
            }
        }

        public void DeleteCustomer(string partnerCenterCustomerId)
        {
            if (string.IsNullOrWhiteSpace(partnerCenterCustomerId))
            {
                throw new ArgumentNullException(partnerCenterCustomerId);
            }
            //TODO ? nce api che cancella customer su MS per deprovisioning (non viene chiamata da nessuno)
            partnerOperations.Customers.ById(partnerCenterCustomerId).Delete();
            trace.TraceInformation(string.Format("customer {0} deleted.", partnerCenterCustomerId));
        }

        public void DeleteAllCustomer()
        {
            List<string> idListDeleted = new List<string>();
            List<string> idListNotDeleted = new List<string>();
            List<string> idList = new List<string>();
            ResourceCollection<Microsoft.Store.PartnerCenter.Models.Customers.Customer> customers = null; //Lista di customers
            Link nextCustomers = null; //Link relativo ai customer successivi a quelli già retrived
            IQuery queryCustomers = null; //Query di ricerca dei custopmers
            string continuationTokenCustomers = null; //Token univoco relativo alla chiamata ai customer fatta
            do
            {
                customers = nextCustomers == null ? partnerOperations.Customers.Get() : partnerOperations.Customers.Query(queryCustomers);
                nextCustomers = customers.Links.Next;
                continuationTokenCustomers = nextCustomers == null ? null : nextCustomers.Headers.Where(x => x.Key.Equals("MS-ContinuationToken")).FirstOrDefault().Value;
                queryCustomers = nextCustomers == null ? null : QueryFactory.Instance.BuildSeekQuery(SeekOperation.Next, 1000, 0, null, null, continuationTokenCustomers);

                foreach (var customer in customers.Items)
                {
                    try
                    {
                        idList.Add(customer.Id);
                    }
                    catch (Exception e)
                    {
                    }
                }


            } while (nextCustomers != null);

            foreach (var id in idList)
            {
                try
                {
                    partnerOperations.Customers.ById(id).Delete();
                    idListDeleted.Add(id);
                }
                catch (Exception e)
                {
                    idListNotDeleted.Add(id);
                }
            }

        }

        public ProvisioningData TryAddExternalDomain(ProvisioningData data)
        {
            var graphApiServiceTenantClient = GetGraphTenantClient(
                credentials.ApplicationSecret,
                credentials.ApplicationId,
                data.PartnerCenterCustomerId,
                data.Office365RefreshTokenGraph,
                data.Office365InternalCerberoTenantID
                );
            return graphApiServiceTenantClient.TryAddExternalDomain(data).Result;
        }

        public Aruba.Interfaces.Office365.MicrosoftGraph.Models.ResultWithException<ProvisioningData> TryConfirmExternalDomain(ProvisioningData data)
        {
            var graphApiServiceTenantClient = GetGraphTenantClient(
                credentials.ApplicationSecret,
                credentials.ApplicationId,
                data.PartnerCenterCustomerId,
                data.Office365RefreshTokenGraph,
                data.Office365InternalCerberoTenantID
                );
            return graphApiServiceTenantClient.TryConfirmExternalDomain(data).Result;
        }

        public void SetCustomerAdminPassword(ProvisioningData data)
        {
            var partnerCenterCustomerId = data.PartnerCenterCustomerId;
            var customerAdminUser = SafeRetrieveCustomerUsers(partnerCenterCustomerId)
                .FirstOrDefault(u => u.UserPrincipalName == data.CustomerAdminUserName);

            if (customerAdminUser == null)
                throw new ApplicationException("Error encountered while trying to get office 365 admin user for Service ID: " + data.ServiceID);

            // transient password, reset
            SetCustomerAdminPassword(partnerCenterCustomerId, customerAdminUser);

            data.CustomerAdminUserPassword = customerAdminUser.PasswordProfile.Password;
        }

        public string SetCustomerAdminPassword(string partnerCenterCustomerId, CustomerUser customerAdminUser)
        {
            var password = CreateValidOffice365Password();
            customerAdminUser.PasswordProfile = new PasswordProfile() { ForceChangePassword = true, Password = password };

            // update customer user information
            var updatedCustomerUserInfo = partnerOperations
                .Customers.ById(partnerCenterCustomerId)
                .Users.ById(customerAdminUser.Id)
                .Patch(customerAdminUser);

            trace.TraceInformation(string.Format(
                "customer admin user {0} password changed to {1}. keep this confidential.",
                    updatedCustomerUserInfo.UserPrincipalName,
                    password));
            return password;
        }

        /// <summary>
        /// Se il customer non ha già sottoscritto un agreement di tipo MicrosoftCustomerAgreement
        /// ne crea uno nuovo
        /// </summary>
        /// <param name="data"></param>
        public void ConfirmMicrosoftAgreement(ProvisioningData data)
        {
            const string agreementType = "MicrosoftCustomerAgreement";

            AgreementMetaData microsoftAgreement;
            try
            {
                microsoftAgreement = partnerOperations.AgreementDetails.ByAgreementType(agreementType).Get().Items.Single();
            }
            catch (Exception ex)
            {
                trace.TraceInformation("No agreement found for type: " + agreementType + " Exception: " + ex);
                return;
            }

            var microsoftCustomerAgreements = partnerOperations.Customers.ById(data.PartnerCenterCustomerId)
                .Agreements.ByAgreementType(agreementType)
                .Get();

            if (microsoftCustomerAgreements.TotalCount == 0)
            {
                CreateAgreement(data, microsoftAgreement);
            }
            else
            {
                trace.TraceInformation("Customer agreement already created for customerId " + data.PartnerCenterCustomerId);
            }
        }

        public ProvisioningData GetProvisioningDataFromMicrosoft(ProvisioningData currentService)
        {
            var result = new ProvisioningData() { ServiceID = currentService.ServiceID };

            //RETRIEVE CUSTOMER INFO
            var customer = new Microsoft.Store.PartnerCenter.Models.Customers.Customer();

            if (!string.IsNullOrWhiteSpace(currentService.PartnerCenterCustomerId))
                customer = SafeRetrieveCustomerById(currentService.PartnerCenterCustomerId);

            if (customer == null || customer.CompanyProfile == null)
            {
                if (!string.IsNullOrWhiteSpace(currentService.PartnerCenterCustomerPrimaryDomainName))
                {
                    customer = QueryCustomerByDomain(currentService.PartnerCenterCustomerPrimaryDomainName).FirstOrDefault();
                    if (customer != null && customer.CompanyProfile != null)
                    {
                        customer = SafeRetrieveCustomerById(customer.CompanyProfile.TenantId);
                    }
                }
            }

            if (customer == null || customer.CompanyProfile == null)
                return result;

            result.PartnerCenterCustomerId = customer.CompanyProfile.TenantId;
            result.PartnerCenterCustomerPrimaryDomainName = customer.CompanyProfile.Domain;

            var customerUsers = SafeRetrieveCustomerUsers(result.PartnerCenterCustomerId);

            //RETRIEVE ADMIN INFO
            var arubaAdminUser = customerUsers
                .Where(p => p.UserPrincipalName.Contains(result.PartnerCenterCustomerPrimaryDomainName))
                .FirstOrDefault();

            if (arubaAdminUser == null)
                return result;

            result.ArubaAdminUserName = arubaAdminUser.UserPrincipalName;
            result.ArubaAdminPartnerCenterCustomerUserId = arubaAdminUser.Id;

            //RETRIEVE PRIMARY DOMAIN
            if (customer.CustomDomains == null || !customer.CustomDomains.Contains(currentService.Office365DomainName))
                return result;

            result.Office365DomainName = currentService.Office365DomainName;

            //RETRIEVE CUSTOMER USERNAME
            var customerAdminUser = customerUsers
                .Where(p => p.UserPrincipalName.Contains(result.Office365DomainName))
                .FirstOrDefault();

            if (customerAdminUser != null)
            {
                result.CustomerAdminUserName = arubaAdminUser.UserPrincipalName;
                result.CustomerAdminPartnerCenterCustomerUserId = arubaAdminUser.Id;
            }

            //UPDATE DOMAIN VERIFICATION INFO
            if (currentService.Office365RefreshTokenGraph != null)
            {
                var graphApiServiceTenantClient = GetGraphTenantClient(
                    credentials.ApplicationSecret,
                    credentials.ApplicationId,
                    currentService.PartnerCenterCustomerId,
                    currentService.Office365RefreshTokenGraph,
                    currentService.Office365InternalCerberoTenantID
                    );
                result = graphApiServiceTenantClient.UpdateVerificationStatus(result).Result;
            }

            //RETRIEVE SUBSCRIPTION
            PartnerException RetrieveCustomerException = null;
            var customerSubscriptions = SafeRetrieveCustomerSubscriptions(result.PartnerCenterCustomerId, out RetrieveCustomerException);
            if (customerSubscriptions != null)
            {
                var subscription = customerSubscriptions.OrderByDescending(s => s.CreationDate).FirstOrDefault();
                result.SubscriptionId = subscription != null ? subscription.Id : null;
            }

            return result;
        }

        /// <summary>
        /// Get catalog item id from MS partner center
        /// </summary>
        /// <param name="office365ProductTitle"></param>
        /// <param name="office365ProductTypeId"></param>
        /// <param name="countryISO"></param>
        /// <returns></returns>
        public string GetProductCatalogItemId(string office365ProductTitle, string office365ProductTypeId, string customerCountry)
        {
            try
            {
                //var countryISO = config.Office365PartnerCountry;

                var productId = SafeRetrieveProductId(office365ProductTitle, office365ProductTypeId, customerCountry);
                var sku = SafeRetrieveSKUId(productId, customerCountry);
                var availabilityId = SafeRetrieveAvailabilityId(productId, sku, customerCountry);

                return $"{productId}:{sku}:{availabilityId}";
            }
            catch (Exception ex)
            {
                throw new Exception($"It is not possible to retrieve from MS Partner Center the catalog-item-id corresponding to the available subscription type for the customer: [\"{office365ProductTitle}\"]", ex);
            }
        }

        public ConcurrentBag<QuadraturaEstrazioneDatiOffice365> GetEstrazioniQuadrature(out ConcurrentBag<Exception> exceptions)
        {
            int limitParallell365 = 5;
            //ConcurrentBag<Tuple<Subscription, Customer, int>> estrazioniInputs = new ConcurrentBag<Tuple<Subscription, Customer, int>>(); //Oggetto che serve per generare l'estrazione
            ConcurrentBag<Exception> exceptionsLocal = new ConcurrentBag<Exception>(); //Eccezzioni non in out
            exceptions = new ConcurrentBag<Exception>(); //OUT eccezzioni
            ConcurrentBag<QuadraturaEstrazioneDatiOffice365> estrazioni = new ConcurrentBag<QuadraturaEstrazioneDatiOffice365>(); //Estrazioni di Office365
            ResourceCollection<Microsoft.Store.PartnerCenter.Models.Customers.Customer> customers = null; //Lista di customers
            Link nextCustomers = null; //Link relativo ai customer successivi a quelli già retrived
            IQuery queryCustomers = null; //Query di ricerca dei custopmers
            string continuationTokenCustomers = null; //Token univoco relativo alla chiamata ai customer fatta

            try
            {
                int.TryParse(ConfigurationManager.AppSettings["limitParallell365"], out limitParallell365);
                if (limitParallell365 == 0)
                    limitParallell365 = 5;
                do
                {
                    //Prendo il customer ed i dati relativi
                    customers = nextCustomers == null ? partnerOperations.Customers.Get() : partnerOperations.Customers.Query(queryCustomers);
                    nextCustomers = customers.Links.Next;
                    continuationTokenCustomers = nextCustomers == null ? null : nextCustomers.Headers.Where(x => x.Key.Equals("MS-ContinuationToken")).FirstOrDefault().Value;
                    queryCustomers = nextCustomers == null ? null : QueryFactory.Instance.BuildSeekQuery(SeekOperation.Next, 1000, 0, null, null, continuationTokenCustomers);

                    //Avvio il task che si occupa di ciclare i customers, prendere la lista di subscriptions e generare la lista di Input per l'estrazione
                    Task.Run(() => Parallel.ForEach(customers.Items, new ParallelOptions { MaxDegreeOfParallelism = limitParallell365 }, customer => {
                        try
                        {
                            //Estraggo le subscription
                            ResourceCollection<Subscription> subscriptions = partnerOperations.Customers.ById(customer.Id).Subscriptions.Get();
                            foreach (var subscription in subscriptions.Items)
                            {
                                bool subscriptionNotExtracted = !estrazioni.Any(x => x.IdSottoscrizione.ToLower().Replace(" ", "").Trim().Equals(subscription.Id.ToLower().Replace(" ", "").Trim()));
                                if (subscriptionNotExtracted)
                                {
                                    //estrazioniInputs.Add(estrazioneInputs);
                                    if (subscription.Status != SubscriptionStatus.Deleted)
                                    {
                                        Exception exception = new Exception();
                                        var estrazione = GetEstrazioneQuadraturaBySubscriptionAndCustomer(subscription, customer, exception: out exception);
                                        if (exception != null)
                                            exceptionsLocal.Add(exception);
                                        estrazioni.Add(estrazione);
                                    }
                                }
                            }
                        }
                        catch (Exception e) // Exception Retrive Subscriptions
                        {
                            exceptionsLocal.Add(new Exception($"Error in retrive subscriptions for Customer Id: {customer.Id}", e));
                        }
                    })).Wait();

                    exceptions = exceptionsLocal;

                } while (nextCustomers != null);

            }
            catch (Exception e)  // Exception Generic
            {
                exceptions.Add(e);
            }
            return estrazioni;
        }
        #region private methods and variables

        //private static Mutex mut = new Mutex();

        private QuadraturaEstrazioneDatiOffice365 GetEstrazioneQuadraturaBySubscriptionAndCustomer(Subscription subscription, Microsoft.Store.PartnerCenter.Models.Customers.Customer customer, out Exception exception)
        {
            exception = null;
            QuadraturaEstrazioneDatiOffice365 estrazione = new QuadraturaEstrazioneDatiOffice365();
            //Ottengo i dati del customer
            estrazione.customerID = customer.Id;
            estrazione.TenantId = customer.CompanyProfile?.TenantId?.Replace(" ", "").ToLower().Trim();
            estrazione.DominioPrimario = customer.CompanyProfile.Domain;
            estrazione.NomeCliente = customer.CompanyProfile.CompanyName;
            estrazione.DominioCliente = customer.CustomDomains?.FirstOrDefault();

            try
            {
                //-- Logica Admin (cancellata per dati non congruenti) --
                /* 
                mut.WaitOne();
                //Prendo tutti gli account relativi alla company del customer
                var customerUsers = SafeRetrieveCustomerUsers(customer.CompanyProfile.TenantId);

                //Prendo l'utente Admin
                CustomerUser arubaAdminUser = customerUsers
                    .Where(p => p.UserPrincipalName.Contains(customer.CompanyProfile.Domain))
                    .FirstOrDefault();

                //Ottengo l'Id dell'amministratore
                if (arubaAdminUser != null)
                    estrazione.IdAmministratore = arubaAdminUser.Id?.Replace(" ", "").ToLower().Trim();
                mut.ReleaseMutex();
                */

                // Ottiengo i dati relativi alla sottoscrizione
                estrazione.IdSottoscrizione = subscription.Id?.Replace(" ", "").ToLower().Trim();
                estrazione.StatoSottoscrizione = subscription.Status.ToString();
                estrazione.PacchettoAcquistato = subscription.OfferName.Replace(" ", "").ToLower().Trim();
                estrazione.NumeroLicenzeAcquistate = subscription.Quantity;
                estrazione.DataAttivazione = subscription.EffectiveStartDate;
                estrazione.DataScadenza = subscription.BillingCycleEndDateTime; //subscription.CommitmentEndDateTime;
                estrazione.RinnovoAutomatico = subscription.AutoRenewEnabled;
                estrazione.DurataTermine = subscription.TermDuration;
                estrazione.FrequenzaFatturazione = subscription.BillingCycle.ToString();
            }
            catch (Exception e) // Exception Subscription
            {
                estrazione.exception = e;
                exception = new Exception($"Error in subscription Id: {subscription.Id}", e);
            }
            return estrazione;
        }

        private string SafeRetrieveProductId(string office365ProductTitle, string office365ProductTypeId, string countryISO)
        {

            var products = SafeRetrieveCatalogProducts(countryISO).Where(p => p.Title.Equals(office365ProductTitle, StringComparison.InvariantCultureIgnoreCase) && p.ProductType.Id.Equals(office365ProductTypeId, StringComparison.InvariantCultureIgnoreCase)).ToList();
            if (products == null || products.Count == 0)
            {
                throw new Exception($"There is no product in the partner center catalog that correspond to product-title:[{office365ProductTitle}] and product-type: [{office365ProductTypeId}] for the country: [{countryISO}]");
            }
            else if (products.Count > 1)
            {
                throw new Exception($"There are {products.Count} products in the partner center catalog that correspond to product-title:[{office365ProductTitle}] and product-type: [{office365ProductTypeId}] for the country: [{countryISO}]");
            }

            return products.First().Id;
        }

        private string SafeRetrieveSKUId(string productId, string countryISO)
        {
            var titleService = new MS365ServiceTitle();
            var productSkus = SafeRetrieveProductSKUs(countryISO, productId).Where(_sku => _sku.SupportedBillingCycles.Any(sbc => sbc == BillingCycleType.Monthly)).ToList();
            productSkus = productSkus.Where((_sku) => titleService.Titles.Any((x) => _sku.Title.ToLower().Trim().Equals(x.ToLower().Trim()))).ToList();
            if (productSkus == null || productSkus.Count == 0)
            {
                throw new Exception($"There is no product SKU in the partner center catalog that correspond to productID:[{productId}] and billing cycle type: [{BillingCycleType.Monthly}] for the country: [{countryISO}]");
            }
            else if (productSkus.Count > 1)
            {
                throw new Exception($"There are {productSkus.Count} product SKUs in the partner center catalog that correspond to productID:[{productId}] and billing cycle type: [{BillingCycleType.Monthly}] for the country: [{countryISO}]");
            }

            return productSkus.First().Id;
        }

        private string SafeRetrieveAvailabilityId(string productId, string sku, string countryISO)
        {
            var availabilityObj = SafeRetrieveProductAvailability(countryISO, productId, sku).ToList();
            if (availabilityObj == null || availabilityObj.Count == 0)
            {
                throw new Exception($"There is no availabilityId in the partner center catalog that correspond to productID:[{productId}] and product SKU: [{sku}] for the country: [{countryISO}]");
            }
            else if (availabilityObj.Count > 1)
            {
                throw new Exception($"There are {availabilityObj.Count} availabilityIds in the partner center catalog that correspond to productID:[{productId}] and and product SKU: [{sku}] for the country: [{countryISO}]");
            }

            return availabilityObj.First().Id;
        }

        private IEnumerable<Product> SafeRetrieveCatalogProducts(string countryCode)
        {
            int tries = 0;
            while (tries++ < this.config.MaxSafeRetrieveTries)
            {
                try
                {
                    // Get the products for the specified catalog view.
                    var products = partnerOperations.Products.ByCountry(countryCode).ByTargetView("OnlineServices").Get().Items;
                    return products;
                }
                catch (PartnerException)
                {
                    Thread.Sleep(this.config.SleepDelay);
                }
            }
            return Enumerable.Empty<Product>();
        }


        private IEnumerable<Sku> SafeRetrieveProductSKUs(string countryCode, string productId)
        {
            int tries = 0;
            while (tries++ < this.config.MaxSafeRetrieveTries)
            {
                try
                {
                    // Get the SKU details.
                    var skus = partnerOperations.Products.ByCountry(countryCode).ById(productId).Skus.Get().Items;
                    return skus;
                }
                catch (PartnerException)
                {
                    Thread.Sleep(this.config.SleepDelay);
                }
            }
            return Enumerable.Empty<Sku>();
        }

        private IEnumerable<Availability> SafeRetrieveProductAvailability(string countryCode, string productId, string skuId)
        {
            int tries = 0;
            while (tries++ < this.config.MaxSafeRetrieveTries)
            {
                try
                {
                    // Get the availability details.
                    var availability = partnerOperations.Products.ByCountry(countryCode).ById(productId).Skus.ById(skuId).Availabilities.Get().Items;
                    return availability;
                }
                catch (PartnerException)
                {
                    Thread.Sleep(this.config.SleepDelay);
                }
            }
            return Enumerable.Empty<Availability>();
        }

        private void SetArubaAdminPassword(string partnerCenterCustomerId,
                                           string partnerCenterCustomerPrimaryDomainName,
                                           out string arubaAdminPartnerCenterCustomerUserId,
                                           out string arubaAdminUserName,
                                           out string arubaAdminUserPassword)
        {
            var customer = SafeRetrieveCustomerById(partnerCenterCustomerId);

            //TODO: replace with actual "global admin" role check
            var arubaAdminUser = SafeRetrieveCustomerUsers(partnerCenterCustomerId)
                .Where(p => p.UserPrincipalName != null && p.UserPrincipalName.Contains(partnerCenterCustomerPrimaryDomainName))
                .FirstOrDefault();

            if (arubaAdminUser == null)
            {
                trace.TraceInformation("no aruba admin to update found.");
                arubaAdminPartnerCenterCustomerUserId = null;
                arubaAdminUserName = null;
                arubaAdminUserPassword = null;
                return;
            }
            arubaAdminPartnerCenterCustomerUserId = arubaAdminUser.Id;

            if (arubaAdminUser.DisplayName == "Amministratore Aruba365")
            {
                trace.TraceInformation("aruba admin already updated.");
                arubaAdminUserName = arubaAdminUser.UserPrincipalName;
                arubaAdminUserPassword = null;
                return;
            }

            arubaAdminUserPassword = CreateValidOffice365Password();
            var updatedCustomerUser = new CustomerUser()
            {
                //Example customer information
                //Commentato per malfunzionamento //PasswordProfile = new PasswordProfile() { ForceChangePassword = false, Password = arubaAdminUserPassword },
                DisplayName = "Amministratore Aruba365",
                UsageLocation = config.Office365PartnerCountry,
            };

            // update customer user information
            var updatedCustomerUserInfo = partnerOperations
                .Customers.ById(partnerCenterCustomerId)
                .Users.ById(arubaAdminUser.Id)
                .Patch(updatedCustomerUser);

            arubaAdminUserName = arubaAdminUser.UserPrincipalName;
            trace.TraceInformation(string.Format(
                "admin user {0} password changed to {1}. keep this confidential.",
                    arubaAdminUserName,
                    arubaAdminUserPassword));
        }

        private Agreement CreateAgreement(ProvisioningData data, AgreementMetaData agreement)
        {
            var selectedUserId = data.ArubaAdminPartnerCenterCustomerUserId;
            var agreementToCreate = new Agreement()
            {
                UserId = selectedUserId,
                PrimaryContact = new Microsoft.Store.PartnerCenter.Models.Agreements.Contact()
                {
                    FirstName = string.IsNullOrWhiteSpace(data.FirstName) ? GetFirstIndexOfString(data.CompanyName) : GetFirstIndexOfString(data.FirstName),
                    LastName = GetFirstIndexOfString(data.LastName),
                    Email = data.Email,
                    PhoneNumber = data.PhoneNumber
                },
                TemplateId = agreement.TemplateId,
                DateAgreed = DateTime.UtcNow,
                Type = agreement.AgreementType
            };

            var createdAgreement = partnerOperations.Customers.ById(data.PartnerCenterCustomerId).Agreements.Create(agreementToCreate);

            trace.TraceInformation(string.Format("Customer acceptance created (CustomerId:{0}, UserId:{1})", data.PartnerCenterCustomerId, createdAgreement.UserId));

            return createdAgreement;
        }

        private void AssignLicenseToOffice365User(string partnerCenterCustomerId,
                                                 string partnerCenterCustomerUserId,
                                                 string office365ProductTitle)
        {
            PartnerException RetrieveCustomerException = null;
            if (string.IsNullOrWhiteSpace(partnerCenterCustomerId))
            {
                throw new ArgumentNullException("partnerCenterCustomerId");
            }
            if (string.IsNullOrWhiteSpace(partnerCenterCustomerUserId))
            {
                throw new ArgumentNullException("partnerCenterCustomerUserId");
            }
            if (string.IsNullOrWhiteSpace(office365ProductTitle))
            {
                throw new ArgumentNullException("office365ProductTitle");
            }

            trace.TraceInformation(string.Format("assigning one {0} license to customer user {1}...",
                office365ProductTitle, partnerCenterCustomerUserId));

            var licenses = SafeRetrieveCustomerUserLicenses(partnerCenterCustomerId, partnerCenterCustomerUserId, out RetrieveCustomerException);
            if (licenses.Any(lic => string.Compare(lic.ProductSku.Name, office365ProductTitle, ignoreCase: true) == 0))
            {
                trace.TraceInformation($"a license for {office365ProductTitle} has already been assigned to customer user {partnerCenterCustomerUserId}. Error: {RetrieveCustomerException.ToString()}");
                return;
            }

            var sku = SafeRetrieveCustomerSubscribedSkus(partnerCenterCustomerId, office365ProductTitle, out RetrieveCustomerException, true);
            if (sku == null)
            {
                throw new InvalidOperationException(
                    string.Format("Unable to find a {0} Subscription for Customer {1}.",
                    office365ProductTitle,
                    partnerCenterCustomerId));
            }
            if (sku.AvailableUnits < 1)
            {
                trace.TraceEvent(TraceEventType.Warning, 0, $"No {office365ProductTitle} licenses left to assign to User {partnerCenterCustomerUserId} for Customer {partnerCenterCustomerId}. Error: {RetrieveCustomerException.ToString()}");
                return;
            }

            var licenseUpdate = new LicenseUpdate();
            var license = new LicenseAssignment
            {
                SkuId = sku.ProductSku.Id,
                ExcludedPlans = null,
            };

            licenseUpdate.LicensesToAssign = new List<LicenseAssignment>() { license };
            var licenseAllotment = partnerOperations
                .Customers.ById(partnerCenterCustomerId)
                .Users.ById(partnerCenterCustomerUserId)
                .LicenseUpdates
                .Create(licenseUpdate);

            var initialLicenses = licenses.Count();
            licenses = SafeRetrieveCustomerUserLicenses(partnerCenterCustomerId, partnerCenterCustomerUserId, out RetrieveCustomerException);
            if (licenses.Count() <= initialLicenses)
            {
                trace.TraceEvent(TraceEventType.Error, 0, $"A license assignment request was made, but no licenses were assigned to Customer User {partnerCenterCustomerUserId}. Error: {RetrieveCustomerException.ToString()}");
            }

            trace.TraceInformation(string.Format("one {0} license was assigned to customer user {1}.",
                office365ProductTitle, partnerCenterCustomerUserId));
        }

        private Offer GetOffice365Offer(string offerId)
        {
            Offer office365Offer = partnerOperations.Offers
                .ByCountry(config.Office365PartnerCountry)
                .ById(offerId)
                .Get();

            return office365Offer;
        }

        private IEnumerable<Microsoft.Store.PartnerCenter.Models.Customers.Customer> QueryCustomerByDomain(string domainStartWith)
        {
            if (string.IsNullOrWhiteSpace(domainStartWith)) throw new ArgumentNullException("domainStartWith");

            var findCustomer = partnerOperations.Customers.Query(
                Microsoft.Store.PartnerCenter.Models.Query.QueryFactory.Instance.BuildSimpleQuery(
                    new Microsoft.Store.PartnerCenter.Models.Query.SimpleFieldFilter(
                    CustomerSearchField.Domain.ToString(),
                    Microsoft.Store.PartnerCenter.Models.Query.FieldFilterOperation.StartsWith,
                    domainStartWith))).Items;

            return findCustomer;
        }

        private Microsoft.Store.PartnerCenter.Models.Customers.Customer CreateCustomer(ProvisioningData data)
        {
            if (data == null) throw new ArgumentNullException("data");

            if (string.IsNullOrWhiteSpace(data.PartnerCenterCustomerPrimaryDomainName))
            {
                throw new ArgumentNullException("PartnerCenterCustomerPrimaryDomainName");
            }

            trace.TraceInformation(string.Format("creating a new customer @ {0}...", data.PartnerCenterCustomerPrimaryDomainName));

            if (partnerOperations.Domains.ByDomain(data.PartnerCenterCustomerPrimaryDomainName).Exists())
            {
                throw new PartnerCenterCustomerPrimaryDomainNameExistsException(string.Format("Domain {0} already exists.", data.PartnerCenterCustomerPrimaryDomainName));
            }

            var cust = new Microsoft.Store.PartnerCenter.Models.Customers.Customer()
            {
                CompanyProfile = new CustomerCompanyProfile()
                {
                    CompanyName = data.CompanyName,
                    Domain = data.PartnerCenterCustomerPrimaryDomainName,
                    OrganizationRegistrationNumber = data.CustomerFiscalCode ?? data.CustomerVatNo,
                },
                BillingProfile = new CustomerBillingProfile()
                {
                    CompanyName = data.CompanyName,
                    FirstName = GetFirstIndexOfString(data.FirstName),
                    LastName = GetFirstIndexOfString(data.LastName),
                    Email = data.Email,
                    Language = data.CultureInfo.TwoLetterISOLanguageName,
                    Culture = data.CultureInfo.Name,
                    DefaultAddress = new Address
                    {
                        FirstName = string.IsNullOrWhiteSpace(data.FirstName) ? GetFirstIndexOfString(data.LastName) : GetFirstIndexOfString(data.FirstName),
                        LastName = GetFirstIndexOfString(data.LastName),
                        AddressLine1 = data.AddressLine1,
                        City = data.City,
                        Country = data.Country2LetterIsoCode,
                        PhoneNumber = data.PhoneNumber,
                        PostalCode = data.ZipCode,
                        State = data.Country2LetterIsoCode,
                    }
                },
                AllowDelegatedAccess = true,
            };

            if (cust.BillingProfile.Culture.Equals("mt-MT", StringComparison.OrdinalIgnoreCase))
                cust.BillingProfile.Language = "EN";

            var newCustomer = partnerOperations.Customers.Create(cust);

            return newCustomer;
        }

        private CustomerUser CreateCustomerAdminUser(ProvisioningData data)
        {
            var partnerCenterCustomerId = data.PartnerCenterCustomerId;

            if (data.CustomerAdminUserName != null && !data.CustomerAdminUserName.Contains(data.Office365DomainName) && !data.CustomerAdminUserName.Contains("@"))
            {
                data.CustomerAdminUserName += "@" + data.Office365DomainName;
            }

            CustomerUser customerAdminUser = SafeRetrieveCustomerUsers(partnerCenterCustomerId)
                .FirstOrDefault(u => u.UserPrincipalName == data.CustomerAdminUserName);

            if (customerAdminUser != null)
            {
                trace.TraceInformation("customer admin user already created.");
                if (data.Office365RefreshTokenGraph == null)
                {
                    string generatedPassword = null;
                    customerAdminUser.PasswordProfile = new PasswordProfile();
                    generatedPassword = SetCustomerAdminPassword(partnerCenterCustomerId, customerAdminUser);

                    // transient password, reset
                    customerAdminUser.PasswordProfile.Password = generatedPassword;
                }
            }
            else
            {
                var generatedPassword = CreateValidOffice365Password();

                var emaildev = partnerOperations.Customers.ById(partnerCenterCustomerId).Users.ById(data.ArubaAdminPartnerCenterCustomerUserId).GetAsync().Result.UserPrincipalName.Replace("admin@", "");

                data.CustomerAdminUserName = data.CustomerAdminUserName.Replace($"{data.Office365DomainName}", emaildev);

                customerAdminUser = partnerOperations.Customers.ById(partnerCenterCustomerId)
                    .Users
                    .Create(new CustomerUser
                    {
                        DisplayName = "Amministratore",
                        UsageLocation = data.Country2LetterIsoCode,
                        UserPrincipalName = data.CustomerAdminUserName,
                        FirstName = GetFirstIndexOfString(data.FirstName),
                        LastName = GetFirstIndexOfString(data.LastName) ?? GetFirstIndexOfString(data.CompanyName),
                        PasswordProfile = new PasswordProfile
                        {
                            ForceChangePassword = true,
                            Password = generatedPassword,
                        },
                        UserDomainType = UserDomainType.None,
                    });

                customerAdminUser.PasswordProfile = new PasswordProfile();
                customerAdminUser.PasswordProfile.Password = generatedPassword;

                trace.TraceInformation(string.Format("customer admin user {0} created with password {1}",
                                customerAdminUser.UserPrincipalName,
                                customerAdminUser.PasswordProfile.Password));
            }

            //ADD ROLE Global Admin
            AddRuleGlobalAdmin(customerAdminUser, data.PartnerCenterCustomerId);

            data.CustomerAdminPartnerCenterCustomerUserId = customerAdminUser.Id;

            return customerAdminUser;
        }

        private CustomerUser GetCustomerUserByIdAndCustomerId(string customerId, string userId)
        {
            return partnerOperations.Customers.ById(customerId).Users.ById(userId).Get();
        }

        private void AddRuleGlobalAdmin(CustomerUser customerAdminUser, string customerId)
        {
            try
            {
                var roules = partnerOperations.Customers.ById(customerId).DirectoryRoles.Get().Items;
                var idGlobalAdministrator = roules.Where(x => x.Name.Equals("Company Administrator")).FirstOrDefault()?.Id;
                partnerOperations.Customers.ById(customerId).DirectoryRoles.ById(idGlobalAdministrator).UserMembers.Create(new UserMember { Id = customerAdminUser.Id, DisplayName = customerAdminUser.DisplayName, UserPrincipalName = customerAdminUser.UserPrincipalName });
            }
            catch (Exception e)
            {
                trace.TraceInformation($"Cannot add user Global Admin Role for UserId:{customerAdminUser.Id} Email:{customerAdminUser.UserPrincipalName} Error: {e.Message}.");
            }
        }
        public void AddRuleGlobalAdmin(string userId, string customerId)
        {
            var customerAdminUser = GetCustomerUserByIdAndCustomerId(customerId, userId);

            try
            {
                var roules = partnerOperations.Customers.ById(customerId).DirectoryRoles.Get().Items;
                var idGlobalAdministrator = roules.Where(x => x.Name.Equals("Company Administrator")).FirstOrDefault()?.Id;
                partnerOperations.Customers.ById(customerId).DirectoryRoles.ById(idGlobalAdministrator).UserMembers.Create(new UserMember { Id = customerAdminUser.Id, DisplayName = customerAdminUser.DisplayName, UserPrincipalName = customerAdminUser.UserPrincipalName });
            }
            catch (Exception e)
            {
                trace.TraceInformation($"Cannot add user Global Admin Role for UserId:{customerAdminUser.Id} Email:{customerAdminUser.UserPrincipalName} Error: {e.Message}.");
            }
        }

        private Microsoft.Store.PartnerCenter.Models.Customers.Customer SafeRetrieveCustomerById(string partnerCenterCustomerId)
        {
            Microsoft.Store.PartnerCenter.Models.Customers.Customer customer = null;
            int tries = 0;
            while (tries++ < this.config.MaxSafeRetrieveTries)
            {
                try
                {
                    customer = partnerOperations.Customers.ById(partnerCenterCustomerId).Get();
                    break;
                }
                catch (PartnerException)
                {
                    Thread.Sleep(this.config.SleepDelay);
                }
            }
            return customer;
        }

        private IEnumerable<CustomerUser> SafeRetrieveCustomerUsers(string partnerCenterCustomerId)
        {
            int tries = 0;
            while (tries++ < this.config.MaxSafeRetrieveTries)
            {
                try
                {
                    var customers = partnerOperations
                        .Customers.ById(partnerCenterCustomerId)
                        .Users
                        .Get().Items ?? Enumerable.Empty<CustomerUser>();

                    return customers;
                }
                catch (PartnerException)
                {
                    Thread.Sleep(this.config.SleepDelay);
                }
            }

            return Enumerable.Empty<CustomerUser>();
        }

        private IEnumerable<DirectoryRole> SafeRetrieveCustomerDirectoryRoles(string partnerCenterCustomerId)
        {
            int tries = 0;
            while (tries++ < this.config.MaxSafeRetrieveTries)
            {
                try
                {
                    return partnerOperations
                        .Customers.ById(partnerCenterCustomerId)
                        .DirectoryRoles
                        .Get().Items ?? Enumerable.Empty<DirectoryRole>();
                }
                catch (PartnerException)
                {
                    Thread.Sleep(this.config.SleepDelay);
                }
            }

            return Enumerable.Empty<DirectoryRole>();
        }

        private ISubscription SafeRetrieveCustomerSubscription(string partnerCenterCustomerId, string subscriptionId)
        {
            int tries = 0;
            while (tries++ < this.config.MaxSafeRetrieveTries)
            {
                try
                {
                    return partnerOperations
                        .Customers.ById(partnerCenterCustomerId)
                        .Subscriptions.ById(subscriptionId);
                }
                catch (PartnerException)
                {
                    Thread.Sleep(this.config.SleepDelay);
                }
            }
            return null;
        }

        private IEnumerable<Subscription> SafeRetrieveCustomerSubscriptions(string partnerCenterCustomerId, out PartnerException RetrieveCustomerException)
        {
            RetrieveCustomerException = null;
            int tries = 0;
            while (tries++ < this.config.MaxSafeRetrieveTries)
            {
                try
                {
                    return partnerOperations
                        .Customers.ById(partnerCenterCustomerId)
                        .Subscriptions
                        .Get().Items ?? Enumerable.Empty<Subscription>();
                }
                catch (PartnerException e)
                {
                    RetrieveCustomerException = e;
                    Thread.Sleep(this.config.SleepDelay);
                }
            }
            return Enumerable.Empty<Subscription>();
        }

        private SubscribedSku SafeRetrieveCustomerSubscribedSkus(string partnerCenterCustomerId, string productName, out PartnerException RetrieveCustomerException, bool required = false)
        {
            RetrieveCustomerException = null;
            int tries = 0;
            while (tries++ < this.config.MaxSafeRetrieveTries)
            {
                try
                {
                    var subscribedSkus = partnerOperations
                        .Customers.ById(partnerCenterCustomerId)
                        .SubscribedSkus
                        .Get().Items ?? Enumerable.Empty<SubscribedSku>();

                    var sku = subscribedSkus.FirstOrDefault(sub =>
                        string.Compare(sub.ProductSku.Name, productName, ignoreCase: true) == 0);

                    if (!required || sku != null)
                    {
                        return sku;
                    }
                }
                catch (PartnerException e)
                {
                    RetrieveCustomerException = e;
                    Thread.Sleep(this.config.SleepDelay);
                }
            }
            return null;
        }

        private IEnumerable<SubscribedSku> SafeRetrieveCustomerSubscribedSkus(string partnerCenterCustomerId)
        {
            int tries = 0;
            while (tries++ < this.config.MaxSafeRetrieveTries)
            {
                try
                {
                    return partnerOperations
                        .Customers.ById(partnerCenterCustomerId)
                        .SubscribedSkus
                        .Get().Items ?? Enumerable.Empty<SubscribedSku>();
                }
                catch (PartnerException)
                {
                    Thread.Sleep(this.config.SleepDelay);
                }
            }
            return Enumerable.Empty<SubscribedSku>();
        }

        private IEnumerable<License> SafeRetrieveCustomerUserLicenses(string partnerCenterCustomerId, string partnerCenterCustomerUserId, out PartnerException RetrieveCustomerException)
        {
            RetrieveCustomerException = null;
            int tries = 0;
            while (tries++ < this.config.MaxSafeRetrieveTries)
            {
                try
                {
                    return partnerOperations
                        .Customers.ById(partnerCenterCustomerId)
                        .Users.ById(partnerCenterCustomerUserId)
                        .Licenses
                        .Get().Items ?? Enumerable.Empty<License>();
                }
                catch (PartnerException e)
                {
                    RetrieveCustomerException = e;
                    Thread.Sleep(this.config.SleepDelay);
                }
            }

            return Enumerable.Empty<License>();
        }

        private static CartCheckoutResult CreateOrder(IAggregatePartner partnerOperations, ProvisioningData data, string office365CatalogItemId)
        {
            var partnerCenterCustomerId = data.PartnerCenterCustomerId;
            var orderLineFriendlyName = string.Format("Ordine {0} {1} per il cliente {2}",
                data.ArubaOrderId,
                data.Office365OfferName,
                data.ArubaLoginId);

            var cart = new Cart
            {
                LineItems = new List<CartLineItem>
                {
                    new CartLineItem
                    {
                        CatalogItemId = office365CatalogItemId,
                        FriendlyName = orderLineFriendlyName,
                        Quantity = data.Office365PurchasedLicenses,
                        BillingCycle = BillingCycleType.Monthly //<<==The billing cycle type value against to MS NCE API is always the minimum billing cycle expected for Aruba MSO365 products
                    }
                }
            };

            cart = partnerOperations.Customers.ById(partnerCenterCustomerId).Carts.Create(cart);

            var checkoutResult = partnerOperations.Customers.ById(partnerCenterCustomerId).Carts.ById(cart.Id).Checkout();

            if (checkoutResult.OrderErrors.Any())
            {
                var error = checkoutResult.OrderErrors.FirstOrDefault();
                throw new Exception($"{error?.Code} - {error?.Description}");
            }

            trace.TraceInformation(string.Format("\"{0}\" placed - Dati Partner Center MS: OrderID {1} - CustomerId {2} - Order Catalog Item Id {3}", orderLineFriendlyName, checkoutResult.Orders.FirstOrDefault()?.Id, checkoutResult.Orders.FirstOrDefault()?.ReferenceCustomerId, office365CatalogItemId));

            return checkoutResult;
        }

        private static string CreateValidOffice365Password(int nonAlphaNumChars = 2)
        {
            string password;
            HashSet<UnicodeCategory> supportedUnicodeCategories = new HashSet<UnicodeCategory>
            {
                UnicodeCategory.OtherPunctuation,
                UnicodeCategory.CurrencySymbol,
            };

            var validPassword = false;
            do
            {
                password = System.Web.Security.Membership.GeneratePassword(8, nonAlphaNumChars);
                validPassword = password.Any(char.IsUpper)
                    && password.Any(char.IsLower)
                    && password.Any(char.IsPunctuation)
                    && password.Any(char.IsNumber)
                    && password.Any(c => supportedUnicodeCategories.Contains(char.GetUnicodeCategory(c)));
            }
            while (!validPassword);
            return password;
        }

        private static GraphApiService GetGraphTenantClient(string applicationSecret, string applicationId, string tenantId, string currentRefreshtoken, int? internalTenantId)
        {
            var tecno = new TECHNO_SERV_ReadModelInterface(null);
            if (currentRefreshtoken == null)
            {
                throw new Exception($"Not found refreshtoken for tenant {tenantId}");
            }
            if (internalTenantId == null)
            {
                throw new Exception($"InternalTenantId for TenantId {tenantId}");
            }
            var tokensTenantClient = PartnerCenterUtil.LoginToNewGraphWithRefresh(new PartnerAppAndUserCredentials
            {
                RefreshToken = currentRefreshtoken,
                ApplicationSecret = applicationSecret,
                ApplicationId = applicationId,
                PartnerTenantId = tenantId
            }).Result;

            string newRefreshToken = tokensTenantClient.Item2;
            int maxLength = 250;

            var newRefreshTokenArray = Enumerable.Range(0, (newRefreshToken.Length + maxLength - 1) / maxLength)
                                   .Select(i => newRefreshToken.Substring(i * maxLength, Math.Min(maxLength, newRefreshToken.Length - i * maxLength)))
                                   .ToArray();

            bool changed = tecno.UpdatePasswordOnCerbero(
                CerberoServiceType.Office365,
                (int)internalTenantId,
                newRefreshTokenArray);

            if (!changed)
            {
                throw new Exception($"Cannot change refreshtoken for internalTenantId {internalTenantId} and Client Tenant Id: {tenantId}");
            }
            return new GraphApiService(tokensTenantClient.Item1);
        }

        private string GetFirstIndexOfString(string str, int index = 40)
        {
            return str.Substring(0, Math.Min(index, str.Length));
        }

        #endregion private methods

        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls
        void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    if (trace != null)
                        trace.Close();
                }
                disposedValue = true;
            }
        }

        // This code added to correctly implement the disposable pattern.
        public void Dispose()
        {
            Dispose(true);
        }
        #endregion
    }
}
