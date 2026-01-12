using Aruba;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Provisioning.PartnerCenterSDK;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Microsoft.Store.PartnerCenter;
using Microsoft.Store.PartnerCenter.Exceptions;
using Microsoft.Store.PartnerCenter.Extensions;
using Microsoft.Store.PartnerCenter.Models;
using Microsoft.Store.PartnerCenter.Models.Agreements;
using Microsoft.Store.PartnerCenter.Models.Customers;
using Microsoft.Store.PartnerCenter.Models.Licenses;
using Microsoft.Store.PartnerCenter.Models.Offers;
using Microsoft.Store.PartnerCenter.Models.Orders;
using Microsoft.Store.PartnerCenter.Models.Roles;
using Microsoft.Store.PartnerCenter.Models.Subscriptions;
using Microsoft.Store.PartnerCenter.Models.Users;
using Microsoft.Store.PartnerCenter.Subscriptions;
using PartnerCenterSDK.PowerShell;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PartnerCenterSDK
{
    public sealed class Office365Provisioning : IDisposable
    {
        private static readonly TraceSource trace = new TraceSource("Office365Provisioning");

        private readonly ProvisioningConfig config;
        private readonly IAggregatePartner partnerOperations;

        //TODO: Remove MsOnlinePowerShellCmdLets
        private readonly MsOnlinePowerShellCmdLets msOnlinePowerShellCmdLets;

        public Office365Provisioning(
            ProvisioningConfig configuration, 
            MsOnlinePowerShellSession msOnlinePowerShellSession, 
            PartnercenterApisAuthorization auth)
        {
            this.config = configuration;
            this.partnerOperations = GetPartner(auth, config.ClientAppCredential, config.PartnercenterResourceEndpoint);
            this.msOnlinePowerShellCmdLets = new MsOnlinePowerShellCmdLets(msOnlinePowerShellSession);
        }

        public ProvisioningData ProvisioningStep0CreatePartnerCenterCustomer(ProvisioningData data)
        {
            var isNewCustomer = string.IsNullOrWhiteSpace(data.PartnerCenterCustomerId);

            Customer customer;

            if (isNewCustomer)
            {
                var newCustomer = CreateCustomer(data);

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
            if (!string.IsNullOrWhiteSpace(arubaAdminUserPassword))
            {
                data.ArubaAdminUserPassword = arubaAdminUserPassword;
            }

            return data;
        }

        public ProvisioningData PlaceOrder(ProvisioningData data)
        {
            var customerSubscriptions = SafeRetrieveCustomerSubscriptions(data.PartnerCenterCustomerId);
            var selectedSubscription = customerSubscriptions.FirstOrDefault(p => p.Status == SubscriptionStatus.Active
                && p.OfferId.Equals(data.Office365OfferId, StringComparison.InvariantCultureIgnoreCase));

            if (selectedSubscription == null)
            {
                CreateOrder(partnerOperations, config, data);

                trace.TraceInformation(string.Format("aquire subscription id for customer {0}.",
                    data.PartnerCenterCustomerId));

                customerSubscriptions = SafeRetrieveCustomerSubscriptions(data.PartnerCenterCustomerId);
                selectedSubscription = customerSubscriptions.FirstOrDefault(p => p.Status == SubscriptionStatus.Active
                    && p.OfferId.Equals(data.Office365OfferId, StringComparison.InvariantCultureIgnoreCase));
                data.SubscriptionId = selectedSubscription.Id;
            }
            else
            {
                data.SubscriptionId = selectedSubscription.Id;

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
            if (!string.IsNullOrWhiteSpace(customerAdminUser.PasswordProfile.Password))
            {
                data.CustomerAdminUserPassword = customerAdminUser.PasswordProfile.Password;
            }

            return data;
        }

        public void ProvisioningStep3AssignLicenseToCustomerAdminUser(ProvisioningData data)
        {
            if (config.AssignLicenseToCustomerAdminUser)
            {
                AssignLicenseToOffice365User(data.Office365OfferId,
                                             data.PartnerCenterCustomerId,
                                             data.CustomerAdminPartnerCenterCustomerUserId);
            }
        }

        public ProvisioningData ProvisioningStep4UpdateOrder(ProvisioningData data)
        {
            var customerSubscriptions = SafeRetrieveCustomerSubscriptions(data.PartnerCenterCustomerId);
            var selectedSubscription = customerSubscriptions.FirstOrDefault(p => p.Status == SubscriptionStatus.Active
                && p.OfferId.Equals(data.Office365OfferId, StringComparison.InvariantCultureIgnoreCase));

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
                    selectedSubscription.Quantity = data.Office365PurchasedLicenses;

                    var updatedSubscription = partnerOperations
                                       .Customers.ById(data.PartnerCenterCustomerId)
                                       .Subscriptions.ById(selectedSubscription.Id)
                                       .Patch(selectedSubscription);

                    if (updatedSubscription.Quantity != selectedSubscription.Quantity)
                    {
                        throw new InvalidOperationException(
                            string.Format("Subscription Update Error: quantity not updated from to {0} to {1}.", updatedSubscription.Quantity, selectedSubscription.Quantity));
                    }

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

        public void ReactivateSusbscription(string partnerCenterCustomerId, string office365OfferId)
        {
            var customerSubscriptions = SafeRetrieveCustomerSubscriptions(partnerCenterCustomerId);
            var selectedSubscription = customerSubscriptions.FirstOrDefault(p => p.OfferId.Equals(office365OfferId, StringComparison.InvariantCultureIgnoreCase));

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
                    selectedSubscription.Status = SubscriptionStatus.Active;

                    var updatedSubscription = partnerOperations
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

        public void SuspendSusbscription(string partnerCenterCustomerId, string office365OfferId)
        {
            var customerSubscriptions = SafeRetrieveCustomerSubscriptions(partnerCenterCustomerId);
            var selectedSubscription = customerSubscriptions.FirstOrDefault(p => p.OfferId.Equals(office365OfferId, StringComparison.InvariantCultureIgnoreCase));

            if (selectedSubscription == null)
            {
                throw new InvalidOperationException(
                        string.Format("Subscriptions for customer {0} not found.", partnerCenterCustomerId));
            }
            else
            {
                //update selected subscription,
                if (selectedSubscription.Status != SubscriptionStatus.Suspended)
                {
                    selectedSubscription.Status = SubscriptionStatus.Suspended;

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
            partnerOperations.Customers.ById(partnerCenterCustomerId).Delete();
            trace.TraceInformation(string.Format("customer {0} deleted.", partnerCenterCustomerId));
        }
        
        public ProvisioningData TryAddExternalDomain(ProvisioningData data)
        {
            return msOnlinePowerShellCmdLets.TryAddExternalDomain(data);
        }

        public ProvisioningData TryConfirmExternalDomain(ProvisioningData data)
        {
            return msOnlinePowerShellCmdLets.TryConfirmExternalDomain(data);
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
                PasswordProfile = new PasswordProfile() { ForceChangePassword = false, Password = arubaAdminUserPassword },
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

        public void SetCustomerAdminPassword(ProvisioningData data)
        {
            var partnerCenterCustomerId = data.PartnerCenterCustomerId;
            var customerAdminUser = SafeRetrieveCustomerUsers(partnerCenterCustomerId)
                .FirstOrDefault(u => u.UserPrincipalName == data.CustomerAdminUserName);

            if (customerAdminUser == null)
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_GET_OFFICE365_ADMIN_USER.AddPar(data.ServiceID));

            // transient password, reset
            SetCustomerAdminPassword(partnerCenterCustomerId, customerAdminUser);

            data.CustomerAdminUserPassword = customerAdminUser.PasswordProfile.Password;
        }

        public void SetCustomerAdminPassword(string partnerCenterCustomerId, CustomerUser customerAdminUser)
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
        }

        public void ConfirmCustomerAcceptance(ProvisioningData data)
        {
            var selectedCustomerId = data.PartnerCenterCustomerId;
            var selectedUserId = data.ArubaAdminPartnerCenterCustomerUserId;
            var agreements = partnerOperations.AgreementDetails.Get();
            if (agreements != null)
            {
                var microsoftCloudAgreement = agreements.Items.FirstOrDefault(agr => agr.AgreementType == AgreementType.MicrosoftCloudAgreement);
                if (microsoftCloudAgreement != null)
                {

                    var agreementToCreate = new Agreement()
                    {
                        UserId = selectedUserId,
                        PrimaryContact = new Microsoft.Store.PartnerCenter.Models.Agreements.Contact()
                        {
                            FirstName = string.IsNullOrWhiteSpace(data.FirstName) ? data.CompanyName : data.FirstName,
                            LastName = data.LastName,
                            Email = data.Email,
                            PhoneNumber = data.PhoneNumber
                        },
                        TemplateId = microsoftCloudAgreement.TemplateId,
                        DateAgreed = DateTime.UtcNow,
                        Type = AgreementType.MicrosoftCloudAgreement
                    };

                    partnerOperations.Customers.ById(selectedCustomerId).Agreements.Create(agreementToCreate);
                    trace.TraceInformation(string.Format("Customer acceptance created (CustomerId:{0}, UserId:{1})", selectedCustomerId, selectedUserId));
                }
                else
                {
                    trace.TraceInformation("No Microsoft Cloud Agreement found");
                }
            }
            else
            {
                trace.TraceInformation("No Partner Operations agreements found");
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
            result = msOnlinePowerShellCmdLets.UpdateVerificationStatus(result);

            //RETRIEVE SUBSCRIPTION
            var customerSubscriptions = SafeRetrieveCustomerSubscriptions(result.PartnerCenterCustomerId);
            if (customerSubscriptions != null)
            {
                var subscription = customerSubscriptions.FirstOrDefault();
                result.SubscriptionId = subscription != null ? subscription.Id : null;
            }

            return result;
        }

        private void AssignLicenseToOffice365User(string office365OfferId,
                                                 string partnerCenterCustomerId,
                                                 string partnerCenterCustomerUserId)
        {
            var office365Offer = GetOffice365Offer(office365OfferId);

            if (office365Offer == null)
            {
                throw new ArgumentNullException("office365Offer");
            }
            if (string.IsNullOrWhiteSpace(partnerCenterCustomerId))
            {
                throw new ArgumentNullException("partnerCenterCustomerId");
            }
            if (string.IsNullOrWhiteSpace(partnerCenterCustomerUserId))
            {
                throw new ArgumentNullException("partnerCenterCustomerUserId");
            }

            trace.TraceInformation(string.Format("assigning one {0} license to customer user {1}...",
                office365Offer.Product.Name, partnerCenterCustomerUserId));

            var licenses = SafeRetrieveCustomerUserLicenses(partnerCenterCustomerId, partnerCenterCustomerUserId);

            if (licenses.Any(lic => string.Compare(lic.ProductSku.Id, office365Offer.Product.Id, ignoreCase: true) == 0))
            {
                trace.TraceInformation(string.Format("a license for {0} has already been assigned to customer user {1}.",
                    office365Offer.Product.Name,
                    partnerCenterCustomerUserId));
                return;
            }

            var sku = SafeRetrieveCustomerSubscribedSkus(partnerCenterCustomerId, office365Offer.Product.Id, true);
            if (sku == null)
            {
                throw new InvalidOperationException(
                    string.Format("Unable to find a {0} Subscription for Customer {1}.",
                    office365Offer.Product.Name,
                    partnerCenterCustomerId));
            }

            if (sku.AvailableUnits < 1)
            {
                trace.TraceEvent(TraceEventType.Warning, 0, string.Format("No {0} licenses left to assign to User {1} for Customer {2}.",
                    office365Offer.Product.Name, partnerCenterCustomerUserId, partnerCenterCustomerId));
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
            licenses = SafeRetrieveCustomerUserLicenses(partnerCenterCustomerId, partnerCenterCustomerUserId);
            if (licenses.Count() <= initialLicenses)
            {
                trace.TraceEvent(TraceEventType.Error, 0,
                    string.Format("A license assignment request was made, but no licenses were assigned to Customer User {0}.",
                        partnerCenterCustomerUserId));
            }

            trace.TraceInformation(string.Format("one {0} license was assigned to customer user {1}.",
                office365Offer.Product.Name, partnerCenterCustomerUserId));
        }

        private Offer GetOffice365Offer(string offerId)
        {
            Offer office365Offer = partnerOperations.Offers
                .ByCountry(config.Office365PartnerCountry)
                .ById(offerId)
                .Get();

            return office365Offer;
        }

        private IEnumerable<Customer> QueryCustomerByDomain(string domainStartWith)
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

        private Customer CreateCustomer(ProvisioningData data)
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

            var cust = new Customer()
            {
                CompanyProfile = new CustomerCompanyProfile()
                {
                    CompanyName = data.CompanyName,
                    Domain = data.PartnerCenterCustomerPrimaryDomainName,
                },
                BillingProfile = new CustomerBillingProfile()
                {
                    CompanyName = data.CompanyName,
                    FirstName = data.FirstName,
                    LastName = data.LastName,
                    Email = data.Email,
                    Language = data.CultureInfo.TwoLetterISOLanguageName,
                    Culture = data.CultureInfo.Name,
                    DefaultAddress = new Address
                    {
                        FirstName = string.IsNullOrWhiteSpace(data.FirstName) ? data.LastName : data.FirstName,
                        LastName = data.LastName,
                        AddressLine1 = data.AddressLine1,
                        City = data.City,
                        Country = data.Country2LetterIsoCode,
                        PhoneNumber = data.PhoneNumber,
                        PostalCode = data.ZipCode,
                        State = data.Country2LetterIsoCode,
                    }
                }
            };

            if (cust.BillingProfile.Culture.Equals("mt-MT", StringComparison.OrdinalIgnoreCase))
                cust.BillingProfile.Language = "EN";

            var newCustomer = partnerOperations.Customers.Create(cust);

            return newCustomer;
        }

        private CustomerUser CreateCustomerAdminUser(ProvisioningData data)
        {
            var partnerCenterCustomerId = data.PartnerCenterCustomerId;

            if (data.CustomerAdminUserName != null && !data.CustomerAdminUserName.Contains(data.Office365DomainName))
            {
                data.CustomerAdminUserName += "@" + data.Office365DomainName;
            }

            CustomerUser customerAdminUser = SafeRetrieveCustomerUsers(partnerCenterCustomerId)
                .FirstOrDefault(u => u.UserPrincipalName == data.CustomerAdminUserName);

            if (customerAdminUser != null)
            {
                trace.TraceInformation("customer admin user already created.");

                // transient password, reset
                SetCustomerAdminPassword(partnerCenterCustomerId, customerAdminUser);
            }
            else
            {
                var generatedPassword = CreateValidOffice365Password();

                customerAdminUser = partnerOperations.Customers.ById(partnerCenterCustomerId)
                    .Users
                    .Create(new CustomerUser
                    {
                        DisplayName = "Amministratore",
                        UsageLocation = data.Country2LetterIsoCode,
                        UserPrincipalName = data.CustomerAdminUserName,
                        FirstName = data.FirstName,
                        LastName = data.LastName ?? data.CompanyName,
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

            
            msOnlinePowerShellCmdLets.SetCustomerAdminUserRoles(partnerCenterCustomerId, customerAdminUser.Id, customerAdminUser.UserPrincipalName, config.CustomerAdminUserRoles.ToArray());

            data.CustomerAdminPartnerCenterCustomerUserId = customerAdminUser.Id;

            return customerAdminUser;
        }
        
        private Customer SafeRetrieveCustomerById(string partnerCenterCustomerId)
        {
            Customer customer = null;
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

        private IEnumerable<Subscription> SafeRetrieveCustomerSubscriptions(string partnerCenterCustomerId)
        {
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
                catch (PartnerException)
                {
                    Thread.Sleep(this.config.SleepDelay);
                }
            }
            return Enumerable.Empty<Subscription>();
        }

        private SubscribedSku SafeRetrieveCustomerSubscribedSkus(string partnerCenterCustomerId, string productId, bool required = false)
        {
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
                        string.Compare(sub.ProductSku.Id, productId, ignoreCase: true) == 0);

                    if (!required || sku != null)
                    {
                        return sku;
                    }
                }
                catch (PartnerException)
                {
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

        private IEnumerable<License> SafeRetrieveCustomerUserLicenses(string partnerCenterCustomerId, string partnerCenterCustomerUserId)
        {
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
                catch (PartnerException)
                {
                    Thread.Sleep(this.config.SleepDelay);
                }
            }

            return Enumerable.Empty<License>();
        }

        private static Order CreateOrder(IAggregatePartner partnerOperations,
                                         ProvisioningConfig config,
                                         ProvisioningData data)
        {
            var partnerCenterCustomerId = data.PartnerCenterCustomerId;
            var orderLineFriendlyName = string.Format("Ordine {0} {1} per il cliente {2}",
                data.ArubaOrderId,
                data.Office365OfferName,
                data.ArubaLoginId);

            var order = new Order
            {
                ReferenceCustomerId = partnerCenterCustomerId,
                LineItems = new List<OrderLineItem>
                {
                    new OrderLineItem
                    {
                        OfferId = data.Office365OfferId,
                        FriendlyName = orderLineFriendlyName,
                        Quantity = data.Office365PurchasedLicenses,
                    },
                },
            };

            order = partnerOperations
                .Customers.ById(partnerCenterCustomerId)
                .Orders
                .Create(order);

            trace.TraceInformation(string.Format("\"{0}\" ({1}) placed.", orderLineFriendlyName, order.Id));

            return order;
        }

        private static IAggregatePartner GetPartner(PartnercenterApisAuthorization auth, ClientCredential cred, Uri endpoint)
        {
            // Get a user Azure AD Token
            var aadAuthResult = auth.GetPartnercenterAuth();
            PartnerService.Instance.ApiRootUrl = endpoint.ToRootHttpUriString();

            var partnerCredentials = PartnerCredentials.Instance.GenerateByUserCredentials(
                cred.ClientId,
                new AuthenticationToken(aadAuthResult.AccessToken, aadAuthResult.ExpiresOn), async delegate
                {
                    // Token Refresh callback
                    aadAuthResult = auth.GetPartnercenterAuth();
                    return await Task.FromResult(new AuthenticationToken(aadAuthResult.AccessToken, aadAuthResult.ExpiresOn));
                });

            // get operation with partnerCredentials
            return PartnerService.Instance.CreatePartnerOperations(partnerCredentials);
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

                    if (this.msOnlinePowerShellCmdLets != null)
                        this.msOnlinePowerShellCmdLets.Dispose();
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
