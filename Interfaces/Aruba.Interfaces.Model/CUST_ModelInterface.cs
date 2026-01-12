using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Blacklist;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.FullDAL;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Security;
using DTO = Aruba.Business.DTO;

namespace Aruba.Interfaces.Model
{
    public class CUST_ModelInterface : ModelInterfaceBase
    {
        ArubaCommSysFullDAL dalCommSys = new ArubaCommSysFullDAL();
        ArubaRegistryFullDAL registryDal = new ArubaRegistryFullDAL();
        ArubaTechnorailDAL technorailDal = new ArubaTechnorailDAL();

        private System.Data.Entity.DbContextTransaction _technorailTransaction;
        private System.Data.Entity.DbContextTransaction _arubaRegistryTransaction;
        private System.Data.Entity.DbContextTransaction _ArubaCommSysTransaction;
        //public CUST_ModelInterface(int companyID)
        //    : base(companyID)
        //{
        //}

        public CUST_ModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public void BeginTransaction()
        {
            _technorailTransaction = technorailDal.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            _arubaRegistryTransaction = registryDal.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            _ArubaCommSysTransaction = dalCommSys.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void RollbackTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Rollback();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
            }

            if (_arubaRegistryTransaction != null)
            {
                _arubaRegistryTransaction.Rollback();
                _arubaRegistryTransaction.Dispose();
                _arubaRegistryTransaction = null;
            }

            if (_ArubaCommSysTransaction != null)
            {
                _ArubaCommSysTransaction.Rollback();
                _ArubaCommSysTransaction.Dispose();
                _ArubaCommSysTransaction = null;
            }
        }

        public void CommitTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Commit();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
            }

            if (_arubaRegistryTransaction != null)
            {
                _arubaRegistryTransaction.Commit();
                _arubaRegistryTransaction.Dispose();
                _arubaRegistryTransaction = null;
            }

            if (_ArubaCommSysTransaction != null)
            {
                _ArubaCommSysTransaction.Commit();
                _ArubaCommSysTransaction.Dispose();
                _ArubaCommSysTransaction = null;
            }
        }

        #region Public Methods

        public void SetUsernameRemindAsProcessed(string requestToken, string modifiedBy)
        {
            registryDal.Context.SetUsernameRemindAsProcessed(requestToken, modifiedBy);
        }

        public CustomerInfo UpdateCustomerData(CustomerInternal customer, CustomerInfo customerToUpdate, string modifiedBy)
        {
            // Managing everything into a single transaction since the update is not supposed to have 
            // multiple steps. If need to add other steps then we need to find a different way
            // to manage the transaction.
            using (var dbContextTransaction = dalCommSys.Context.Database.BeginTransaction())
            {
                try
                {
                    CustomerInfo result = customerToUpdate;

                    CustomerContactData customerData = customer.ContactData;
                    CustomerContactData legalRepresentative = customer.LegaleRepresentative;

                    // Insert customer data
                    UpdateCustomer(modifiedBy, customerData, customer.CustomerCode);

                    // insert Legal Representative Data
                    UpdateLegalRepresentative(modifiedBy, legalRepresentative, customer.CustomerCode);

                    // create the CustomerInfo to return 
                    UpdateCustomerInfoContactDataFromDto(customer.ContactData, result);

                    if (legalRepresentative != null)
                    {
                        result.LegaleRepresentative = CreateCustomerInfoContactDataFromDto(legalRepresentative);
                    }

                    dbContextTransaction.Commit();

                    return result;
                }
                catch (Exception e)
                {
                    dbContextTransaction.Rollback();
                    throw e;
                }
            }
        }

        public CustomerInfo InsertCustomerData(CustomerWithUserData customer, string createdBy)
        {

            //3.	Insert customer and customer data on CommSys
            CustomerInfo result = new CustomerInfo();

            CustomerContactData customerData = customer.ContactData;
            CustomerContactData legalRepresentative = customer.LegaleRepresentative;

            ObjectParameter customerIdValue = new ObjectParameter("CustomerID", typeof(int));
            ObjectParameter customerCodeValue = new ObjectParameter("CustomerCode", typeof(string));
            dalCommSys.Context.InsertCustomerContent(customer.UserId,
                 customer.BrandCode,
                 1,
                 customer.PaymentTypeId,
                 customer.AutomaticRenew,
                 customer.FullFillmentAutomaticRenew,
                 createdBy,
                 createdBy,
                 customer.UserName,
                 customer.CompanyCode,
                 customerIdValue, customerCodeValue);
            if (customerCodeValue.Value == null || customerIdValue.Value == null)
            {
                throw new Exception("InsertCustomerContent didn't return a valid Customer Code and ID");
            }
            string customerCode = customerCodeValue.Value.ToString();
            int customerId = (int)customerIdValue.Value;

            // Insert customer data
            InsertCustomerContactData(createdBy, customerData, customerCode, CustomerIdentityType.Main);


            if (legalRepresentative != null)
                // insert Legal Representative Data
                InsertCustomerContactData(createdBy, legalRepresentative, customerCode, CustomerIdentityType.LegalRappresentative);

            // create the CustomerInfo to return 
            //result.Login = customer.UserName;
            result.Usernames = new List<string>() { customer.UserName };
            result.CustomerCode = customerCode;

            result.CompanyCode = customer.CompanyCode;
            result.ContactData = CreateCustomerInfoContactDataFromDto(customer.ContactData);

            if (legalRepresentative != null)
            {
                result.LegaleRepresentative = CreateCustomerInfoContactDataFromDto(legalRepresentative);
            }

            result.BrandCode = customer.BrandCode;
            result.CustomerCode = customerCode;


            UpdateUserWithSubjectID(customer.UserId, customerId);

            return result;

        }

        public void DeleteCustomer(string customerCode)
        {
            dalCommSys.Context.DeleteCustomer(customerCode);
        }

        public void DeleteCustomerIdentity(int customerIdentityId)
        {
            dalCommSys.Context.DeleteCustomerIdentity(customerIdentityId);
        }

        public CustomerWithUserData RegisterUser(CustomerInternal customer, string createdBy)
        {
            CustomerWithUserData result = new CustomerWithUserData(customer);
            //1.	Insert user in Registry System
            ObjectParameter userNameValue = new ObjectParameter("UserName", typeof(string));
            ObjectParameter userIdValue = new ObjectParameter("UserId", typeof(int));

            dalCommSys.Context.GetNextUserName(UserContext.CompanyID, userNameValue);

            if (userNameValue.Value == null)
            {
                // return null, Manage Rollback! Check if a USERNAMES generator is defined for this company in the table SYST_Numerators
                return null;
            }
            result.UserName = (string)userNameValue.Value;

            registryDal.Context.InsertUser(0, createdBy, createdBy, UserContext.CompanyID, result.UserName, 2, null, userIdValue);
            if (userIdValue.Value == null)
            {
                // return null, Manage Rollback!
                return null;
            }
            result.UserId = (int)userIdValue.Value;
            dalCommSys.Context.InsertUser(result.UserId, 0, createdBy, createdBy, UserContext.CompanyID, result.UserName, 2, null);


            return result;
        }

        public CustomerWithUserData RegisterUser(ImportedCustomerInternal importedCustomer, string createdBy)
        {
            CustomerWithUserData result = new CustomerWithUserData(importedCustomer);
            //1.	Insert user in Registry System
            //ObjectParameter userNameValue = new ObjectParameter("UserName", typeof(string));
            ObjectParameter userIdValue = new ObjectParameter("UserId", typeof(int));

            //registryDal.Context.GetUserName("N", CompanyID, userNameValue);
            if (importedCustomer.ExternalUsername == null)
            {
                // return null, Manage Rollback!
                return null;
            }
            result.UserName = importedCustomer.ExternalUsername;

            var customerIdValue = (int?)dalCommSys.Context.GetCustomerIdByCode(importedCustomer.CustomerCode).FirstOrDefault();
            if (customerIdValue == null || !customerIdValue.HasValue)
            {
                // return null, Manage Rollback!
                return null;
            }

            registryDal.Context.InsertUser(1, createdBy, createdBy, UserContext.CompanyID, result.UserName, 2, customerIdValue.Value, userIdValue);
            if (userIdValue.Value == null)
            {
                // return null, Manage Rollback!
                return null;
            }
            result.UserId = (int)userIdValue.Value;
            return result;
        }

        public void AddUser(int userId, string userName, int subjectId, int statusId, int companyId, DateTime createdOnUtc, string createdBy, DateTime modifyOnUtc, string modifiedBy, bool userDefined)
        {
            dalCommSys.Context.AddUser(userId, userName, subjectId, statusId, companyId, createdOnUtc, createdBy, modifyOnUtc, modifiedBy, userDefined);
        }

        public void UpdateUserWithSubjectID(int userId, int subjectId)
        {
            registryDal.Context.UpdateUser(userId, subjectId, 1);
            dalCommSys.Context.UpdateUser(userId, subjectId, 1);
        }


        public void DisableUser(int userId)
        {
            registryDal.Context.SetUserAsDeleted(userId);
        }

        public void DeleteUser(int userId)
        {
            registryDal.Context.DeleteUser(userId);
        }

        public void SetUserAsImportingStatus(int userId)
        {
            registryDal.Context.SetUserAsImporting(userId);
        }

        public CustomerWithUserData RegisterUserInCerbero(CustomerWithUserData customer, string ipRequest)
        {
            //2.	Call Cerbero CreateLogin passing a generated username, and random generated pwd (as in login.asmx) 
            //      and the companyId from the authentication context
            var cerberoService = new ServiceManager().GetCerberoService();
            CreateUserRequest userRequest = new CreateUserRequest()
            {
                //UserCode = customer.CustomerCode,
                UserName = customer.UserName,
                Password = GeneratePassword(),
                IPRequest = ipRequest,
            };


            int companyID = dalCommSys.Context.Get_CerberoCompanyId_By_CompanyCode(customer.CompanyCode).FirstOrDefault().GetValueOrDefault();

            var response = cerberoService.CreateUser(userRequest, companyID);

            if (!response.ResponseResult.Success)
            {
                throw new Exception(MessageCodesCustomer.ERR_CUSTOMER_CREATE_FAILED.Message);
            }

            // we call Cerbero here instead of another operation (step) to avoid
            // transporting the password from step to step
            try
            {
                var tokenReqest = new CreateUserSsoTokenRequest()
                {
                    UserName = customer.UserName,
                    Password = userRequest.Password,
                    IPRequest = ipRequest,
                };
                var tokenExpiry = Convert.ToInt32(ConfigurationManager.AppSettings["TokenExpiry"]);
                var resultToken = cerberoService.CreateUserSsoTokenExpiry(tokenReqest, tokenExpiry, companyID);

                // The token passed to the following steps is no more the token generated in Cerbero, 
                // but a generic GUID
                if (resultToken.ResponseResult.Success)
                {
                    var userAuthSsoToken = new DTO.UserAuthSsoToken();
                    userAuthSsoToken.CompanyCode = customer.CompanyCode;
                    userAuthSsoToken.Login = customer.UserName;
                    userAuthSsoToken.CerberoToken = resultToken.ResponseData.userSsoToken;

                    customer.SsoToken = userAuthSsoToken.FormatSsoToken();
                    customer.CerberoToken = userAuthSsoToken.CerberoToken;
                }
            }
            catch (Exception)
            {
                // leave ssoToken null if call to Cerbero fails
                // TO DO! Should not rethrow exception?
            }
            finally
            {
                var authModelInterface = new AUTH_ModelInterface(UserContext);
                customer.ResetToken = authModelInterface.GeneratePasswordResetRequest(customer.UserId, customer.UserName);
            }

            return customer;
        }



        /// <summary>
        /// Restituisce una password generata a caso
        /// </summary>
        /// <returns>string</returns>
        public string GeneratePassword()
        {
            var rnd = new Random();
            string newPassword = string.Empty;
            while (true)
            {

                // genera una password casuale lunga 10
                string tempPassword = Membership.GeneratePassword(10, 0).ToLower();

                // Sostituisce tutti i caratteri non alfanumerici con un numero
                tempPassword = Regex.Replace(tempPassword, @"[^a-z0-9]", m => rnd.Next(0, 9).ToString());

                // controlla che la password contenga numeri e lettere
                int letterCounter = Regex.Matches(tempPassword, @"[a-z]").Count;
                int numberCounter = Regex.Matches(tempPassword, @"[0-9]").Count;
                if ((letterCounter > 0) && (numberCounter > 0))
                {
                    newPassword = tempPassword;
                    return newPassword;
                }
            }
        }

        public void InsertOrUpdateCustomerPreferences(CustomerPreferences customerPreferences)
        {

            foreach (var customerPreference in customerPreferences.CustomerPreferenceValues)
            {

                dalCommSys.Context.InsertOrUpdatePreferences(customerPreferences.CustomerCode,
                                                                     customerPreference.Key,
                                                                     customerPreference.Value);
            }

        }

        public string GenerateUsernameRemindRequest(Aruba.Business.ReadModel.Enums.CustomerHintsSearchType searchType, string searchValue, string CreatedBy = null)
        {
            var requestToken = Guid.NewGuid();
            registryDal.Context.GenerateUsernameRemindRequest(requestToken, searchType.ToString(), searchValue, CreatedBy);
            return requestToken.ToString();
        }

        public bool UpdateCustomerPriceList(string customerCode, string priceListCode, string modifiedBy)
        {
            using (var dbContextTransaction = dalCommSys.Context.Database.BeginTransaction())
            {
                try
                {
                    dalCommSys.Context.UpdateCustomerPriceListByPriceListCode(customerCode, priceListCode, modifiedBy);

                    dbContextTransaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    dbContextTransaction.Rollback();
                    return false;
                }
            }
        }


        public int InsertCustomerContactData(string createdBy, CustomerContactData customerData, string customerCode, CustomerIdentityType identityType)
        {
            
            int customerIdentityID = -1;

            using (var dbContextTransaction = dalCommSys.Context.Database.BeginTransaction())
            {

                if (customerData == null)
                    return -1;

                if (customerData.IdentificationDocumentValidFromDate < SqlDateTime.MinValue.Value)
                    customerData.IdentificationDocumentValidFromDate = null;
                if (customerData.IdentificationDocumentValidToDate < SqlDateTime.MinValue.Value)
                    customerData.IdentificationDocumentValidToDate = null;

                ObjectParameter customerIdentityValue = new ObjectParameter("CustomerIdentityId", typeof(int));

                var res = dalCommSys.Context.InsertCustomerIdentityContent(customerCode, (int)identityType, customerData.SubjectLegalTypeID,
                    customerData.FirstName,
                    customerData.LastName,
                    customerData.BusinessName,
                    customerData.BirthDate,
                    customerData.Gender != null ? customerData.Gender.ToString() : null,
                    customerData.FiscalCode,
                    customerData.VatNumber1,
                    customerData.VatNumber2,
                    null, // Nationality not managed at the moment
                    customerData.CountryCode,
                    customerData.CityCode,
                    customerData.City,
                    customerData.Province,
                    customerData.StreetAddress,
                    Convert.ToInt32(customerData.StreetNumber),
                    customerData.ZipCode,
                    customerData.BirthCountryCode,
                    customerData.BirthCityCode,
                    customerData.BirthCity,
                    customerData.BirthProvince,
                    customerData.IdentificationDocumentValidFromDate,
                    customerData.IdentificationDocumentValidToDate,
                    customerData.IdentificationDocumentCertificationAuthority,
                    customerData.DocumentTypeID,
                    customerData.IdentificationDocumentNumber,
                        customerData.PhoneNumber != null ? customerData.PhoneNumber.ToStringEx(true) : null,
                        customerData.MobilePhoneNumber != null ? customerData.MobilePhoneNumber.ToStringEx(true) : null,
                        customerData.FaxNumber != null ? customerData.FaxNumber.ToStringEx(true) : null,
                    customerData.Email,
                    customerData.SecondaryEmail,
                    customerData.CertifiedEmail,
                    customerData.Skype,
                    customerData.Facebook,
                    customerData.Twitter,
                    createdBy,
                    createdBy,
                    customerIdentityValue);

                customerIdentityID = (int)customerIdentityValue.Value;

                if (customerData.DataExtension != null && customerIdentityID > 0)
                {
                    dalCommSys.Context.InsertCustomerIdentityExtension(
                        customerIdentityID,
                        (int)customerData.DataExtension.OwnerTypeID,
                        customerData.DataExtension.EmailTransferProc,
                        customerData.DataExtension.PreferenceLanguage);
                }

                dbContextTransaction.Commit();
                return customerIdentityID;
            }
           


        }


        public void CreateBlacklistItem(string item, int? itemTypeID, string createdBy, string description, int? statusID = null, int? entryTypeID = null)
        {
            RemapBlackListSqlException(() =>
            {
                dalCommSys.Context.CreateBlackListItem(item, itemTypeID, createdBy, description, statusID, entryTypeID);
            });
        }

        public BlacklistItemsResult GetBlacklistItems(int pageNum, int pageSize, string contains = null, int? itemTypeID = null, int? statusID = null, int? entryTypeID = null, string sortBy = null, string sortMode = null)
        {
            return RemapBlackListSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items = dalCommSys.Context.GetBlackListItems(contains, itemTypeID, statusID, entryTypeID, sortBy, sortMode, pageNum, pageSize, totRec)
                    .Select(i => new BlacklistItem
                    {
                        Item = i.Item,
                        ItemID = i.ItemID,
                        ItemTypeID = i.ItemTypeID,
                        CreatedOnUtc = i.CreatedOnUtc,
                        CreatedBy = i.CreatedBy,
                        Description = i.Description,
                        StatusID = i.StatusID,
                        EntryTypeID = i.EntryTypeID
                    })
                    .ToArray();

                return new BlacklistItemsResult
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public IEnumerable<BlackListPhoneNumberInfo> GetBlackListPhoneNumberInfo(string phoneNumber)
        {
            return RemapBlackListSqlException(() =>
            {
                var items = dalCommSys.Context.GetBlackListPhoneNumberInfo(phoneNumber)
                    .Select(i => new BlackListPhoneNumberInfo
                    {
                        IsoCode = i.IsoCode,
                        PhonePrefix = i.PhonePrefix,
                        PhoneNumber = i.PhoneNumber
                    })
                    .ToArray();

                return items;
            });
        }

        public bool GetBlackListItemExist(string item, int itemTypeID)
        {
            return RemapBlackListSqlException(() =>
            {
                return dalCommSys.Context.GetBlackListItemExist(item, itemTypeID).SingleOrDefault() ?? false;
            });
        }

        public BlacklistCheckItemResult GetBlacklistCheckItem(string item, int itemTypeID)
        {
            return RemapBlackListSqlException(() =>
            {
                return dalCommSys.Context.GetBlacklistCheckItem(item, itemTypeID)
                    .Select(i => new BlacklistCheckItemResult
                    {
                        Allowed = i.HasValue ? !i.Value : true
                    })
                    .SingleOrDefault();
            });
        }

        public BlacklistItem GetBlacklistItemByID(int itemID)
        {
            return RemapBlackListSqlException(() =>
            {
                return dalCommSys.Context.GetBlackListItemByID(itemID)
                    .Select(i => new BlacklistItem
                    {
                        ItemID = i.ItemID,
                        Item = i.Item,
                        ItemTypeID = i.ItemTypeID,
                        CreatedOnUtc = i.CreatedOnUtc,
                        CreatedBy = i.CreatedBy,
                        Description = i.Description,
                        StatusID = i.StatusID,
                        EntryTypeID = i.EntryTypeID
                    })
                    .SingleOrDefault();
            });
        }

        public BlacklistItemDetailsResult GetBlacklistItemDetails(int itemID)
        {
            return RemapBlackListSqlException(() =>
            {
                var histories = dalCommSys.Context.GetBlackListItemHistory(itemID)
                    .Select(h => new BlacklistItemHistory
                    {
                        ItemID = h.ItemID,
                        Item = h.Item,
                        ItemTypeID = h.ItemTypeID,
                        CreatedOnUtc = h.CreatedOnUtc,
                        CreatedBy = h.CreatedBy,
                        Description = h.Description,
                        StatusID = h.StatusID,
                        EntryTypeID = h.EntryTypeID,
                        HistoryID = h.HistoryID
                    })
                    .ToArray();

                return dalCommSys.Context.GetBlackListItemByID(itemID)
                    .Select(i => new BlacklistItemDetailsResult
                    {
                        ItemID = i.ItemID,
                        Item = i.Item,
                        ItemTypeID = i.ItemTypeID,
                        CreatedOnUtc = i.CreatedOnUtc,
                        CreatedBy = i.CreatedBy,
                        Description = i.Description,
                        StatusID = i.StatusID,
                        EntryTypeID = i.EntryTypeID,
                        Histories = histories
                    })
                    .SingleOrDefault();
            });
        }

        public void EnableBlacklistItem(int itemID, bool enable, string description, string createdBy)
        {
            RemapBlackListSqlException(() =>
            {
                dalCommSys.Context.EnableBlackListItem(itemID, enable, description, createdBy);
            });
        }

        public void DeleteBlacklistItem(int itemID, string description, string createdBy)
        {
            RemapBlackListSqlException(() =>
            {
                dalCommSys.Context.DeleteBlackListItemByID(itemID, description, createdBy);
            });
        }

        public void InsertBlackListImportError(int? operationID, string item, int? itemTypeID, string description, string message, string importBy)
        {
            RemapBlackListSqlException(() =>
            {
                dalCommSys.Context.InsertBlackListImportError(operationID, item, itemTypeID, description, message, importBy);
            });
        }

        public bool BlackListImportOperationIsRunning(string serviceUrl)
        {
            return RemapBlackListSqlException(() =>
            {
                return dalCommSys.Context.BlackListImportOperationIsRunning(serviceUrl).SingleOrDefault() ?? false;
            });
        }

        public int EndBlackListImportOperation(int? operationID, string errorMessage)
        {
            return RemapBlackListSqlException(() =>
            {
                return dalCommSys.Context.EndBlackListImportOperation(operationID, errorMessage);
            });
        }

        public int? EnqueueBlackListImportOperation(string serviceUrl, string serviceUser)
        {
            return RemapBlackListSqlException(() =>
            {
                return dalCommSys.Context.EnqueueBlackListImportOperation(serviceUrl, serviceUser).Single();
            });
        }

        public void UpdateBlackListImportOperationProgress(int? operationID, int? progress)
        {
            RemapBlackListSqlException(() =>
            {
                dalCommSys.Context.UpdateBlackListImportOperationProgress(operationID, progress);
            });
        }
        public bool UpdateCustomerDefaultLanguage(CustomerDefaultLanguage parameter)
        {
            return technorailDal.ArubaTechnorailContext.USP_UpdateUserDefaultLanguage(UserContext.UserName, parameter.LanguageCode).ToBool();
        }

        public TransationResult GetOrAddProvince(string provinceCode, string provinceName)
        {
            var valueProvince = new ObjectParameter("IdProvince", typeof(int));
            var outputDescParameter = new ObjectParameter("DescErrore", typeof(string));

            dalCommSys.Context.USP_Geography_GetOrAddProvinceByProvinceCode(provinceCode, provinceName, valueProvince, outputDescParameter);

            return new TransationResult { ReturnValue = (int)valueProvince.Value, DescErrore = outputDescParameter.Value.ToString() };
        }


        public TransationResult UpdateCity(ModifiedCityCommSys modifiedCity)
        {
            var outputReturnParameter = new System.Data.Entity.Core.Objects.ObjectParameter("Return", typeof(int));
            var outputDescParameter = new System.Data.Entity.Core.Objects.ObjectParameter("DescErrore", typeof(string));

            dalCommSys.Context.USP_City_Update(
                modifiedCity.IDProvince,
                260,
                modifiedCity.CodiceCatastaleNew,
                modifiedCity.CodiceCatastaleOld,
                modifiedCity.IsSuppressed,
                outputReturnParameter,
                outputDescParameter);

            return new TransationResult { ReturnValue = (int)outputReturnParameter.Value, DescErrore = outputDescParameter.Value.ToString() };
        }

        public TransationResult CreateCity(NewCityCommSys newCity)
        {
            var outputCityIDParameter = new System.Data.Entity.Core.Objects.ObjectParameter("CityId", typeof(int));
            var outputDescParameter = new System.Data.Entity.Core.Objects.ObjectParameter("DescErrore", typeof(string));

            dalCommSys.Context.USP_City_Create(
                newCity.NameEnglish,
                newCity.ProvinceId,
                newCity.CountryId,
                newCity.CodiceCatastale,
                newCity.IsSuppressed,
                outputCityIDParameter,
                outputDescParameter);

            return new TransationResult { DescErrore = outputDescParameter.Value.ToString(), ReturnValue = (int)outputCityIDParameter.Value };
        }

        public int AddFormContact(FormContact formContact)
        {
            var serviceManager = new ServiceManager();
            var formContactsService = serviceManager.GetFormContattiService();
            var result = formContactsService.AddFormContatto(new ServiceReferences.FormContattiService.FormContatto()
            {
                CodiceFiscale = formContact.FiscalCode,
                CodiceTipoForm = formContact.FormTypeCode,
                Cognome = formContact.LastName,
                Nome = formContact.FirstName,
                Email = formContact.Email,
                ExtraData = formContact.ExtraData,
                IndirizzoIP = formContact.IPAddress,
                PartitaIVA = formContact.VATNumber,
                RagioneSociale = formContact.CompanyName,
                Telefono = formContact.PhoneNumber
            });

            if (result.Success)
            {
                return result.Value;
            }
            else
            {
                throw new Exception(result.ExceptionInfo.Message);
            }
        } 

        

        #endregion


        #region Private Methods

        private void UpdateCustomer(string modifiedBy, CustomerContactData customerData, string customerCode)
        {
            dalCommSys.Context.UpdateCustomerIdentityContent(customerCode,
                null, // Nationality not managed at the moment
                customerData.CountryCode,
                customerData.CityCode,
                customerData.City,
                customerData.Province,
                customerData.StreetAddress,
                Convert.ToInt32(customerData.StreetNumber),
                customerData.ZipCode,
                customerData.IdentificationDocumentValidFromDate,
                customerData.IdentificationDocumentValidToDate,
                customerData.IdentificationDocumentCertificationAuthority,
                customerData.DocumentTypeID,
                customerData.IdentificationDocumentNumber,
                customerData.PhoneNumber.ToStringEx(true),
                customerData.MobilePhoneNumber.ToStringEx(true),
                customerData.FaxNumber.ToStringEx(true),
                customerData.Email,
                customerData.SecondaryEmail,
                customerData.CertifiedEmail,
                customerData.Skype,
                customerData.Facebook,
                customerData.Twitter,
                modifiedBy);
        }

        private void UpdateLegalRepresentative(string modifiedBy, CustomerContactData legalRepresentative, string customerCode)
        {
            if (legalRepresentative != null)
            {
                dalCommSys.Context.UpdateCustomerLegalRepresentative(customerCode,
                    legalRepresentative.FirstName,
                    legalRepresentative.LastName,
                    legalRepresentative.BusinessName,
                    legalRepresentative.BirthDate,
                    legalRepresentative.Gender != null ? legalRepresentative.Gender.ToString() : null,
                    legalRepresentative.FiscalCode,
                    legalRepresentative.VatNumber1,
                    legalRepresentative.VatNumber2,
                    null, // Nationality not managed at the moment
                    legalRepresentative.CountryCode,
                    legalRepresentative.CityCode,
                    legalRepresentative.City,
                    legalRepresentative.Province,
                    legalRepresentative.StreetAddress,
                    Convert.ToInt32(legalRepresentative.StreetNumber),
                    legalRepresentative.ZipCode,
                    legalRepresentative.BirthCountryCode,
                    legalRepresentative.BirthCityCode,
                    legalRepresentative.BirthCity,
                    legalRepresentative.BirthProvince,
                    legalRepresentative.IdentificationDocumentValidFromDate,
                    legalRepresentative.IdentificationDocumentValidToDate,
                    legalRepresentative.IdentificationDocumentCertificationAuthority,
                    legalRepresentative.DocumentTypeID,
                    legalRepresentative.IdentificationDocumentNumber,
                    legalRepresentative.PhoneNumber.ToString(),
                    legalRepresentative.MobilePhoneNumber.ToString(),
                    legalRepresentative.FaxNumber.ToString(),
                    legalRepresentative.Email,
                    legalRepresentative.SecondaryEmail,
                    legalRepresentative.CertifiedEmail,
                    legalRepresentative.Skype,
                    legalRepresentative.Facebook,
                    legalRepresentative.Twitter,
                    modifiedBy);
            }
        }

        private void UpdateCustomerInfoContactDataFromDto(CustomerContactData contact, CustomerInfo result)
        {
            result.ContactData.CertifiedEmail = contact.CertifiedEmail;
            result.ContactData.DocumentTypeID = contact.DocumentTypeID;
            result.ContactData.Email = contact.Email;
            result.ContactData.FaxNumber = new Aruba.Business.ReadModel.PhoneNumber { Prefix = contact.FaxNumber.Prefix, Number = contact.FaxNumber.Number };
            result.ContactData.Gender = contact.Gender;
            result.ContactData.IdentificationDocumentCertificationAuthority = contact.IdentificationDocumentCertificationAuthority;
            result.ContactData.IdentificationDocumentNumber = contact.IdentificationDocumentNumber;
            result.ContactData.IdentificationDocumentValidFromDate = contact.IdentificationDocumentValidFromDate;
            result.ContactData.MobilePhoneNumber = new Aruba.Business.ReadModel.PhoneNumber { Prefix = contact.MobilePhoneNumber.Prefix, Number = contact.MobilePhoneNumber.Number };
            result.ContactData.PhoneNumber = new Aruba.Business.ReadModel.PhoneNumber { Prefix = contact.PhoneNumber.Prefix, Number = contact.PhoneNumber.Number };
            result.ContactData.ProvinceCode = contact.ProvinceCode;
            result.ContactData.Province = "";
            result.ContactData.City = contact.City;
            result.ContactData.SecondaryEmail = contact.SecondaryEmail;
            result.ContactData.StreetAddress = contact.StreetAddress;
            result.ContactData.StreetNumber = contact.StreetNumber;
            result.ContactData.ZipCode = contact.ZipCode;
            result.ContactData.Facebook = contact.Facebook;
            result.ContactData.Skype = contact.Skype;
            result.ContactData.Twitter = contact.Twitter;
        }



        private CustomerInfoContactData CreateCustomerInfoContactDataFromDto(CustomerContactData contact)
        {
            return new CustomerInfoContactData
            {
                SubjectLegalTypeID = contact.SubjectLegalTypeID,
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                BirthCity = contact.BirthCity,
                BirthCityCode = contact.BirthCityCode,
                BirthCountryCode = contact.BirthCountryCode,
                BirthDate = contact.BirthDate,
                BirthProvinceCode = contact.BirthProvinceCode,
                BusinessName = contact.BusinessName,
                CertifiedEmail = contact.CertifiedEmail,
                DocumentTypeID = contact.DocumentTypeID,
                Email = contact.Email,
                FaxNumber = new Aruba.Business.ReadModel.PhoneNumber { Prefix = contact.FaxNumber.Prefix, Number = contact.FaxNumber.Number },
                FiscalCode = contact.FiscalCode,
                Gender = contact.Gender,
                IdentificationDocumentCertificationAuthority = contact.IdentificationDocumentCertificationAuthority,
                IdentificationDocumentNumber = contact.IdentificationDocumentNumber,
                IdentificationDocumentValidFromDate = contact.IdentificationDocumentValidFromDate,
                MobilePhoneNumber = new Aruba.Business.ReadModel.PhoneNumber { Prefix = contact.MobilePhoneNumber.Prefix, Number = contact.MobilePhoneNumber.Number },
                PhoneNumber = new Aruba.Business.ReadModel.PhoneNumber { Prefix = contact.PhoneNumber.Prefix, Number = contact.PhoneNumber.Number },
                ProvinceCode = contact.ProvinceCode,
                Province = "",
                City = contact.City,
                CityCode = contact.CityCode,
                CountryCode = contact.CountryCode,
                SecondaryEmail = contact.SecondaryEmail,
                StreetAddress = contact.StreetAddress,
                StreetNumber = contact.StreetNumber,
                VatNumber1 = contact.VatNumber1,
                VatNumber2 = contact.VatNumber2,
                ZipCode = contact.ZipCode,
                Facebook = contact.Facebook,
                Skype = contact.Skype,
                Twitter = contact.Twitter
            };
        }

        private void RemapBlackListSqlException(Action action)
        {
            RemapBlackListSqlException(() =>
            {
                action();
                return true;
            });
        }

        private T RemapBlackListSqlException<T>(Func<T> func)
        {
            try
            {
                return func();
            }
            catch (System.Data.Entity.Core.EntityCommandExecutionException eex)
            {
                if (eex.InnerException is System.Data.SqlClient.SqlException)
                {
                    var sex = (System.Data.SqlClient.SqlException)eex.InnerException;
                    if (sex.Number == 50000 && !string.IsNullOrEmpty(sex.Message) && sex.Message.Contains('|'))
                    {
                        var args = sex.Message.Split('|');
                        if (MessageCodesBlacklist.MessageCodes.ContainsKey(args[0]))
                        {
                            if (args.Length > 2)
                                throw new Aruba.MessageBrokerSystem.Entities.WorkflowOperationException(MessageCodesBlacklist.MessageCodes[args[0]].AddPar(args.Skip(2).Select(s => (object)s).ToArray()));
                            throw new Aruba.MessageBrokerSystem.Entities.WorkflowOperationException(MessageCodesBlacklist.MessageCodes[args[0]]);
                        }
                        else
                            throw new Aruba.MessageBrokerSystem.Entities.WorkflowOperationException(new MessageCode(args[0], args[1], MessageCode.enMessageType.Error));
                    }
                }
                throw;
            }
        }

        #endregion

    }
}
