using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.TECHNORAIL.Cloud;
using Aruba.Business.DTO.TECHNORAIL.Cloud.XmlParameters;
using Aruba.Interfaces.Common;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CloudComputing;
using Aruba.Technorail.DAL;
using ReadModels = Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.WsAdminService;
using CloudCoupon = Aruba.Business.DTO.CloudCoupon;
using DTO = Aruba.Business.DTO;
using System.Data.SqlClient;
using System.Data;
using Aruba.Interfaces.Cloud.Adapters;
using XML = Aruba.Interfaces.Cloud.XMLParameters;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Interfaces.Model
{
    public class TECHNO_CLOUD_ModelInterface : ModelInterfaceBase
    {
        ArubaTechnorailDAL dal;
        private System.Data.Entity.DbContextTransaction _technorailTransaction;
        private Cloud.WsAdminReadInterface wsAdminInterface = new Cloud.WsAdminReadInterface();

        public TECHNO_CLOUD_ModelInterface(UserContext userContext)
            : base(userContext)
        {
            dal = new ArubaTechnorailDAL();
        }

        public TECHNO_CLOUD_ModelInterface(UserContext userContext, ArubaTechnorailDAL dal)
            : base(userContext)
        {
            this.dal = dal;
        }

        protected T RemapCloudSqlException<T>(Func<T> func)
        {
            try
            {
                return func();
            }
            catch (System.Data.Entity.Core.EntityCommandExecutionException eex)
            {
                if (eex.InnerException is SqlException)
                {
                    var sex = (SqlException)eex.InnerException;
                    if (sex.Number == 50000 && !string.IsNullOrEmpty(sex.Message) && sex.Message.Contains('|'))
                    {
                        var args = sex.Message.Split('|');
                        if (MessageCodesRepository<MessageCode>.Instance.ContainsCode(args[0]))
                        {
                            if (args.Length > 2)
                                throw new WorkflowOperationException(MessageCodesRepository<MessageCode>.Instance.Get(args[0]).AddPar(args.Skip(2).Select(s => (object)s).ToArray()));
                            throw new WorkflowOperationException(MessageCodesRepository<MessageCode>.Instance.Get(args[0]));
                        }
                        else
                            throw new WorkflowOperationException(new MessageCode(args[0], args[1], MessageCode.enMessageType.Error));
                    }
                }
                throw;
            }
        }

        protected void RemapCloudSqlException(Action func)
        {
            try
            {
                func();
            }
            catch (System.Data.Entity.Core.EntityCommandExecutionException eex)
            {
                if (eex.InnerException is SqlException)
                {
                    var sex = (SqlException)eex.InnerException;
                    if (sex.Number == 50000 && !string.IsNullOrEmpty(sex.Message) && sex.Message.Contains('|'))
                    {
                        var args = sex.Message.Split('|');
                        if (MessageCodesRepository<MessageCode>.Instance.ContainsCode(args[0]))
                        {
                            if (args.Length > 2)
                                throw new WorkflowOperationException(MessageCodesRepository<MessageCode>.Instance.Get(args[0]).AddPar(args.Skip(2).Select(s => (object)s).ToArray()));
                            throw new WorkflowOperationException(MessageCodesRepository<MessageCode>.Instance.Get(args[0]));
                        }
                        else
                            throw new WorkflowOperationException(new MessageCode(args[0], args[1], MessageCode.enMessageType.Error));
                    }
                }
                throw;
            }
        }

        public void BeginTransaction()
        {
            _technorailTransaction = dal.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void RollbackTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Rollback();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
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
        }

        public int InsertCloudComputing(CloudComputing cloudComputing)
        {
            var cloudComputingId = new ObjectParameter("IDCloudComputing", typeof(int));

            dal.ArubaTechnorailContext.USP_Cloud_InsertCloudComputing(
                cloudComputing.IDLogin,
                (int)cloudComputing.ServiceState,
                cloudComputing.ActivationDate,
                cloudComputing.DeactivationDate,
                cloudComputing.SMSAlert,
                cloudComputing.ThresholdAlertSMS,
                cloudComputing.UserID,
                (int)cloudComputing.UserType,
                cloudComputing.ResellerName,
                cloudComputing.ResellerTag,
                cloudComputing.PaymentTypeId,
                cloudComputing.CompanyID,
                cloudComputing.LanguageCode,
                cloudComputing.FriendCodeID,
                cloudComputing.GeneratedFriendCoupon,
                cloudComputing.ParentCompanyID,
                cloudComputingId);

            return (int)cloudComputingId.Value;
        }

        public void SetCloudServiceStatus(int idCloudComputing, int status, int? userID = null, int? companyID = null, string cloudUserName = null)
        {
            dal.ArubaTechnorailContext.USP_Cloud_SetCloudServiceStatus(idCloudComputing, status, userID, companyID, cloudUserName);
        }

        public void SetCloudRechargeStatus(int idItems, int status)
        {
            dal.ArubaTechnorailContext.USP_Cloud_SetRecharceStatus(idItems, status);
        }

        public ReadModels.CloudUser CreateCloudUser(string login, decimal? tresholdCredit, string lang, string currency, int companyID, int? profileId)
        {
            ServiceReferences.WsAdminService.Language language;
            if (!Enum.TryParse(lang?.ToLowerInvariant(), out language))
                throw new Exception(string.Format("Cannot create user for {0}: cannot parse language {1}", login, lang));

            var serviceManager = new ServiceManager();

            using (var wsAdmin = serviceManager.GetWsAdminServiceByCompany(companyID))
            {
                var res = wsAdmin.CreateUser(new ServiceReferences.WsAdminService.NewUser()
                {
                    CurrencyCode = currency,
                    PricelistId = null,
                    OverdraftLimit = 0,
                    ThresholdCredit = tresholdCredit,
                    Role = ServiceReferences.WsAdminService.Roles.User,
                    UserExternalId = login,
                    Language = language,
                    ProfileId = profileId
                });

                if (res.Success)
                {
                    return new ReadModels.CloudUser()
                    {
                        Username = res.Value.Username,
                        Password = res.Value.Password,
                        ID = res.Value.UserId,
                        CompanyID = companyID //Not used in the code but set for convenience
                    };
                }
                else
                    throw new Exception(string.Format("Cannot create user for {0}: {1}", login, res.ExceptionInfo._message));
            }
        }

        public void InsertNote(int iDCloudComputing, string serviceTabName, string noteText, string op)
        {
            var descErrore = new ObjectParameter("DescErrore", typeof(string));
            var @return = new ObjectParameter("return", typeof(int));

            dal.ArubaTechnorailContext.USP_Note_Insert(iDCloudComputing, serviceTabName, noteText, op, descErrore, @return);
        }

        public ReadModels.CloudUser CreateCloudReseller(string name, string tag, decimal? tresholdCredit, string login, int priceList, int parentCompanyID)
        {
            var serviceManager = new ServiceManager();

            using (var wsAdmin = serviceManager.GetWsAdminServiceByCompany(parentCompanyID))
            {
                var res = wsAdmin.CreateReseller(new ServiceReferences.WsAdminService.NewReseller()
                {
                    CompanyName = name,
                    PrefixCode = tag,
                    PriceListID = priceList,
                    ThresholdCredit = tresholdCredit,
                    ExternalID = login
                });

                if (res.Success)
                {
                    return new ReadModels.CloudUser()
                    {
                        Username = res.Value.AdminUsername,
                        Password = res.Value.AdminPassword,
                        ID = res.Value.AdminUserID,
                        CompanyID = res.Value.CompanyID
                    };
                }
                else
                    throw new Exception(string.Format("Cannot create reseller for {0}: {1}", login, res.ResultMessage));

            }
        }

        public void ProcessOrderItemAndEvadeRecharge(int orderId, int idItems)
        {
            using (var dbContextTransaction = dal.ArubaTechnorailContext.Database.BeginTransaction())
            {
                OrderItemProcess(orderId);
                SetCloudRechargeStatus(idItems, (int)ReadModels.CloudRechargeStatus.Processed);
                dbContextTransaction.Commit();
            }
        }

        public void OrderItemProcess(int idOrdine)
        {
            dal.ArubaTechnorailContext.USP_Cloud_OrderItemProcess(idOrdine);
        }

        public ReadModels.CloudRechargeResult RechargeCloudReseller(int companyID, decimal amount, int parentCompanyId, int orderOrderId, string note = null, bool preventDuplicateOrders = false)
        {
            var serviceManager = new ServiceManager();
            using (var wsAdmin = serviceManager.GetWsAdminServiceByCompany(parentCompanyId))
            {
                var result = wsAdmin.RechargeResellerAccount2(new RechargeResellerAccountRequest
                {
                    CompanyId = companyID,
                    Amount = amount,
                    ContextCode = orderOrderId.ToString(),
                    Note = note,
                    AvoidDuplicateContextCode = preventDuplicateOrders
                });
                return new ReadModels.CloudRechargeResult(result.Success, result.ResultMessage, result.ResultCode);
            }
        }

        public ReadModels.CloudRechargeResult RechargeCloudUser(int userID, decimal amount, int companyID, int orderOrderId, string note = null, bool preventDuplicateOrders = false)
        {
            var serviceManager = new ServiceManager();
            using (var wsAdmin = serviceManager.GetWsAdminServiceByCompany(companyID))
            {
                WsResultOfCreditInfo result = wsAdmin.RechargeUserAccount2(new RechargeUserAccountRequest
                {
                    UserId = userID,
                    Amount = amount,
                    ContextCode = orderOrderId.ToString(),
                    Note = note,
                    AvoidDuplicateContextCode = preventDuplicateOrders

                });

                return new ReadModels.CloudRechargeResult(result.Success, result.ResultMessage, result.ResultCode);
            }
        }

        public void DeassociateProfile(int userID, int profileID, int companyID)
        {
            var serviceManager = new ServiceManager();
            using (var wsAdmin = serviceManager.GetWsAdminServiceByCompany(companyID))
            {
                var result = wsAdmin.SetDeassociateUsersProfile(profileID, new[] { userID });

                if (!result.Success)
                    throw new Exception(
                        string.Format("Cannot deassociate profile {0} from user {1}: {2}",
                        profileID, userID, result.ResultMessage)
                        );
            }
        }

        public ReadModels.CloudGetUserCreditResult GetUserCredit(int userID)
        {
            var serviceManager = new ServiceManager();
            using (var wsAdmin = serviceManager.GetWsAdminService())
            {
                var result = wsAdmin.GetUserCredit(userID);
                if (!result.Success)
                {
                    throw new Exception(
                        string.Format("Cannot find Profile of User {0}",
                        userID)
                        );
                }
                return new ReadModels.CloudGetUserCreditResult(result.Value.AccountID, result.Value.AccountBalance, result.Value.AvailableBalance);
            }
        }

        public CloudDebitUserAccountResult CloudDebitUserAccount(int userID, decimal amount, string note)
        {
            var serviceManager = new ServiceManager();
            using (var wsAdmin = serviceManager.GetWsAdminService())
            {
                var result = wsAdmin.DebitUserAccount(userID, amount, note);

                if (!result.Success)
                    throw new Exception(
                        string.Format("Error on Debit operation: UserID {0} \nError: {1}",
                        userID, result.ResultMessage)
                        );

                return new CloudDebitUserAccountResult(true, "");
            }
        }

        public int? GetUserProfileID(int userID, int companyID)
        {
            var serviceManager = new ServiceManager();
            using (var wsAdmin = serviceManager.GetWsAdminServiceByCompany(companyID))
            {
                var result = wsAdmin.GetUsersProfiles(new[] { userID });
                if (result.Success)
                {
                    var profile = result.Value.FirstOrDefault();
                    if (profile == null)
                        return null;

                    return profile.Profile.ProfileID;
                }
                else
                    throw new Exception(string.Format("GetUserProfileID failed for user {0}: {1}", userID, result.ResultMessage));
            }
        }

        public int InsertCloudOrderDetail(CloudComputingOrderDetail cloudComputingOrderDetail)
        {
            var cloudComputingOrderDetailId = new ObjectParameter("IDOrdiniCloud", typeof(int));

            dal.ArubaTechnorailContext.USP_Cloud_InsertOrdiniCloud(
                cloudComputingOrderDetail.OrderId,
                cloudComputingOrderDetail.IsFirstOrder,
                cloudComputingOrderDetail.VoucherId,
                cloudComputingOrderDetail.VoucherCode,
                cloudComputingOrderDetail.RechargePrice,
                cloudComputingOrderDetail.OrderDate,
                cloudComputingOrderDetailId);

            return (int)cloudComputingOrderDetailId.Value;
        }

        public int InsertCloudDiscount(CloudDiscount cloudDiscount)
        {
            var cloudDiscountId = new ObjectParameter("IDCloudComputingSconto", typeof(int));

            dal.ArubaTechnorailContext.USP_Cloud_InsertCloudDiscount(
                cloudDiscount.CustomerId,
                cloudDiscount.MinThreshold,
                cloudDiscount.PercentValue,
                cloudDiscount.InsertDate,
                cloudDiscount.RevocationDate,
                cloudDiscount.Operator,
                cloudDiscountId);

            return (int)cloudDiscountId.Value;
        }

        public int InsertCloudRechargeDetail(CloudRechargeDetail cloudRechargeDetail)
        {
            var cloudRechargeDetailId = new ObjectParameter("IDDettaglio", typeof(int));

            dal.ArubaTechnorailContext.USP_Cloud_InsertCloudComputingDettagliRicariche(
                cloudRechargeDetail.IdCloudComputing,
                cloudRechargeDetail.IdItem,
                (int)cloudRechargeDetail.CloudRechargeState,
                cloudRechargeDetailId);

            return (int)cloudRechargeDetailId.Value;
        }

        public int CreateFlexibleContract(int idCloudComputing, int invoiceFrequency, string note, string operatorName,
            string initialParameters, string contractCode, string offerCode, int? monthsDuration, bool hideContractInCustomerArea)
        {
            return RemapCloudSqlException(() =>
            {
                var flexibleContractId = new ObjectParameter("FlexibleContractID", typeof(int));

                dal.ArubaTechnorailContext.USP_Cloud_CreateFlexibleContract(
                    idCloudComputing,
                    null,
                    invoiceFrequency,
                    note,
                    operatorName,
                    initialParameters,
                    contractCode,
                    offerCode,
                    monthsDuration,
                    flexibleContractId,
                    hideContractInCustomerArea);

                return (int)flexibleContractId.Value;
            });
        }

        public int TakeOverFlexibleContract(int flexibleContractId, string operatorName, string contractCode, DateTime effectiveDate, DateTime expirationDate, int monthsDuration)
        {
            return RemapCloudSqlException(() =>
            {
                var newFlexibleContractId = new ObjectParameter("NewFlexibleContractID", typeof(int));

                dal.ArubaTechnorailContext.USP_Cloud_TakeOverFlexibleContract(flexibleContractId, operatorName, contractCode, effectiveDate, expirationDate, monthsDuration, newFlexibleContractId);

                return (int)newFlexibleContractId.Value;
            });
        }

        public void UpdateCloudComputingLogin(string login, string username)
        {
            RemapCloudSqlException(() =>
            {
                dal.ArubaTechnorailContext.USP_Cloud_UpdateCloudComputingLogin(login, username);
            });
        }

        public void UpdateCloudComputing(int idCloudComputing, int paymentTypeId)
        {
            RemapCloudSqlException(() =>
            {
                dal.ArubaTechnorailContext.USP_Cloud_UpdateCloudComputing(idCloudComputing, paymentTypeId);
            });
        }

        public int UpdateFlexibleContractStatus(int userId, int statusId, string reason, string operatorName = null)
        {
            return RemapCloudSqlException(() =>
            {
                var flexibleContractId = new ObjectParameter("FlexibleContractID", typeof(int));
                dal.ArubaTechnorailContext.USP_Cloud_UpdateFlexibleContractStatus(userId, statusId, reason, operatorName, flexibleContractId);
                return (int)flexibleContractId.Value;
            });
        }

        public void UpdateFlexibleContractDates(int flexibleContractID, DateTime? activationDate, bool? insertExpirationDate)
        {
            RemapCloudSqlException(() =>
            {
                dal.ArubaTechnorailContext.USP_Cloud_UpdateFlexibleContractDates(flexibleContractID, activationDate, insertExpirationDate);
            });
        }

        public void UpdateFlexibleContractDates(int flexibleContractID, DateTime? activationDate, DateTime? expirationDate, int? monthsDuration)
        {
            RemapCloudSqlException(() =>
            {
                dal.ArubaTechnorailContext.USP_Cloud_UpdateFlexibleContractDatesExplicitly(flexibleContractID, activationDate, expirationDate, monthsDuration);
            });
        }

        public void UpdateFlexibleContractActivationStatus(int flexibleContractID, int? activationStatusID = null, bool? hasActivationError = null, string lastMessage = null)
        {
            RemapCloudSqlException(() =>
            {
                dal.ArubaTechnorailContext.USP_Cloud_UpdateFlexibleContractActivationStatus(flexibleContractID, activationStatusID, hasActivationError, lastMessage);
            });
        }

        public void UpdateFlexibleContractDurationExtension(int flexibleContractID, int monthContractDuration, DateTime validTo)
        {
            RemapCloudSqlException(() =>
            {
                dal.ArubaTechnorailContext.USP_Cloud_UpdateFlexibleContractDurationExtension(flexibleContractID, monthContractDuration, validTo);
            });
        }

        public void DecreaseCoupon(string couponCode)
        {
            dal.ArubaTechnorailContext.USP_Cloud_DecreaseCoupon(couponCode);
        }

        public void SaveUserContacts(int cloudUserId, CloudContactType contactType, string value, int? companyID = null)
        {
            var serviceManager = new ServiceManager();
            var wsAdminService = companyID.HasValue ? serviceManager.GetWsAdminServiceByCompany(companyID.Value) : serviceManager.GetWsAdminService();
            var userContact = wsAdminService.GetUserContacts(cloudUserId).Value;
            if (!userContact.Any(uc => uc.ContactType == (ServiceReferences.WsAdminService.AdminContactType)contactType))
            {
                if (!string.IsNullOrEmpty(value))
                {
                    ServiceReferences.WsAdminService.UserNewContact contact = new ServiceReferences.WsAdminService.UserNewContact();
                    contact.UserID = cloudUserId;
                    contact.ContactType = (ServiceReferences.WsAdminService.AdminContactType)contactType;
                    contact.Value = value;
                    wsAdminService.InsertUserContact(contact);
                }
            }
        }

        public void InsertOrUpdateUserContacts(CloudUserContacts cloudUserContacts)
        {

            using (var wsAdminService = new ServiceManager().GetWsAdminService(cloudUserContacts.CloudCompanyId))
            {
                var userContact = wsAdminService.GetUserContacts(cloudUserContacts.UserId).Value;

                var emailContactsToDelete = userContact.Where(uc => uc.ContactType == ServiceReferences.WsAdminService.AdminContactType.Email && !string.IsNullOrEmpty(cloudUserContacts.Email)
                                                                    || uc.ContactType == ServiceReferences.WsAdminService.AdminContactType.MobileNumber)
                                                        .Select(uc => uc.UserContactID)
                                                        .ToArray();
                if (emailContactsToDelete.Any())
                {
                    wsAdminService.DeleteUserContacts(emailContactsToDelete);
                }

                if (!string.IsNullOrEmpty(cloudUserContacts.Email))
                {
                    ServiceReferences.WsAdminService.UserNewContact contact = new ServiceReferences.WsAdminService.UserNewContact();
                    contact.UserID = cloudUserContacts.UserId;
                    contact.ContactType = ServiceReferences.WsAdminService.AdminContactType.Email;
                    contact.Value = cloudUserContacts.Email;
                    wsAdminService.InsertUserContact(contact);
                }

                if (!string.IsNullOrEmpty(cloudUserContacts.MobileNumber))
                {
                    ServiceReferences.WsAdminService.UserNewContact contact = new ServiceReferences.WsAdminService.UserNewContact();
                    contact.UserID = cloudUserContacts.UserId;
                    contact.ContactType = ServiceReferences.WsAdminService.AdminContactType.MobileNumber;
                    contact.Value = cloudUserContacts.MobileNumber;
                    wsAdminService.InsertUserContact(contact);
                }
            }
        }
        public bool ToggleSmsTresholdLimitAlert(ToggleSmsTresholdLimitAlert toggleSmsLimitAlertDto)
        {
            WebServiceResultOfBoolean response;
            bool result = false;
            using (var cloudComputingService = new ServiceManager().GetCloudComputingService())
            {
                if (toggleSmsLimitAlertDto.Enabled)
                    response = cloudComputingService.SetAvvisiSMS(toggleSmsLimitAlertDto.CloudId, toggleSmsLimitAlertDto.PhoneNumber);
                else
                    response = cloudComputingService.UnsetAvvisiSMS(toggleSmsLimitAlertDto.CloudId);

                if (response.Success)
                {
                    result = response.Value;
                }
            }

            return result;
        }
        public bool SetUserPassword(int userId, string password)
        {
            bool result = false;
            using (var cloudComputingService = new ServiceManager().GetCloudComputingService())
            {
                var response = cloudComputingService.SetUserPassword(userId, password);

                if (!response.Success)
                {
                    throw new Exception("Error calling wsAdmin: " + response.ResultMessage);
                }
                result = response.Value;
            }

            return result;
        }

        public bool ChangePassword(ChangePassword changePassword)
        {
            bool result = false;
            using (var cloudComputingService = new ServiceManager().GetCloudComputingService())
            {
                var response = cloudComputingService.ChangePassword(changePassword.Login, changePassword.CurrentPassword.GetClearTextValue(), changePassword.Password.GetClearTextValue());
                if (response.Success)
                {
                    result = response.Value;
                }
                else if (response.ExceptionInfo != null && response.ExceptionInfo.Message.Contains("ExceptionCode=101"))
                {
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_CHANGE_PASSWORD_WRONG_CURRENT_PASSWORD);
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_CHANGE_PASSWORD_FAILED);
                }
            }

            return result;
        }

        public bool ResetPassword(ResetPassword resetPassword)
        {
            bool result = false;
            using (var cloudComputingService = new ServiceManager().GetCloudComputingService())
            {
                var response = cloudComputingService.ResetPassword(resetPassword.Login, resetPassword.IdAnagrafica, null);
                if (response.Success)
                {
                    result = response.Value;
                }
            }

            return result;
        }

        public WebServiceResult SetCloudTresholdLimitAmount(CloudTresholdLimitAmount limitAmount)
        {
			WebServiceResult result = null;
            using (var cloudComputingService = new ServiceManager().GetCloudComputingService())
            {
                result = cloudComputingService.UdpdateThresholdCredit(limitAmount.UserId, limitAmount.AmountLimit);
            }

            return result;
        }
        public string CreateFriendCode(FriendCode parameter)
        {
            string result = string.Empty;
            using (var cloudComputingService = new ServiceManager().GetCloudComputingService())
            {
                var newFriendCode = new NewFriendCode
                {
                    TellAFriendNetwork = (ServiceReferences.CloudComputing.TellAFriendNetworkTypes)parameter.TellAFriendNetwork,
                    UserID = parameter.UserId,
                    ValidityEndDate = parameter.ValidityEndDate
                };

                var response = cloudComputingService.CreateFriendCode(newFriendCode);
                if (response.Success)
                {
                    result = response.Value;
                }
            }

            return result;
        }

        public bool SetSharedFriendCode(SharedFriendCode sharedFriendCode)
        {
            bool result = false;
            using (var cloudComputingService = new ServiceManager().GetCloudComputingService())
            {
                var response = cloudComputingService.SetSharedFriendCode(sharedFriendCode.FriendCode);
                result = response.Success;
            }

            return result;
        }

        public bool InsertCloudCompanySettings(CloudCompanySetting companySetting)
        {
            var username = (UserContext != null) ? UserContext.UserName : "";

            dal.ArubaTechnorailContext.USP_Cloud_InsertCompanySettings(companySetting.CompanyID, companySetting.Key,
                companySetting.Value, username);

            return true;
        }

        public bool UpdateCloudCompanySetting(CloudCompanySetting companySetting)
        {
            var username = (UserContext != null) ? UserContext.UserName : "";

            dal.ArubaTechnorailContext.USP_Cloud_UpdateCompanySettings(companySetting.CompanyID, companySetting.Key,
                companySetting.Value, (int)companySetting.Status, username);

            return true;
        }

        public int? InsertSchedaProduct(SchedaProduct schedaProduct)
        {
            var username = (UserContext != null) ? UserContext.UserName : "";

            return dal.ArubaTechnorailContext.USP_InsertSchedaProduct(schedaProduct.Description, schedaProduct.CodeC4C,
                schedaProduct.EnCodeC4C, schedaProduct.IsEnabled).FirstOrDefault();
        }

        public bool UpdateSchedaProduct(SchedaProduct schedaProduct)
        {
            var username = (UserContext != null) ? UserContext.UserName : "";

            dal.ArubaTechnorailContext.USP_UpdateSchedaProduct(schedaProduct.SchedaProductId, schedaProduct.Description,
                schedaProduct.CodeC4C, schedaProduct.EnCodeC4C, schedaProduct.IsEnabled);

            return true;
        }

        public bool DeleteSchedaProduct(int schedaProductId)
        {
            var username = (UserContext != null) ? UserContext.UserName : "";

            dal.ArubaTechnorailContext.USP_DeleteSchedaProduct(schedaProductId);

            return true;
        }

        public void UpdateViesAttemps(int cloudComputingID)
        {
            if (cloudComputingID <= 0)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CLOUDCOMPUTING_NOT_FOUND);

            dal.ArubaTechnorailContext.USP_Cloud_UpdateViesAttemps(cloudComputingID);
        }

        public int UpdateCloudComputingOrderItemDetail(CloudOrderItemDetail cloudOrderItemDetail)
        {
            var outputParameter = new ObjectParameter("TotalRecordCount", typeof(string));

            var res = dal.ArubaTechnorailContext.USP_Cloud_UpdateCloudComputing_DettagliRicariche(
                cloudOrderItemDetail.OrderDetailId
                , cloudOrderItemDetail.CloudComputingId
                , cloudOrderItemDetail.ItemsId
                , cloudOrderItemDetail.StatusId
                , cloudOrderItemDetail.LastUdateDate, outputParameter);


            return res;

        }

        public void UpdateCompanyID(int cloudComputingID, int companyID)
        {
            if (cloudComputingID <= 0)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CLOUDCOMPUTING_NOT_FOUND);

            dal.ArubaTechnorailContext.USP_Cloud_UpdateCloudComputingCompanyID(cloudComputingID, companyID);
        }

        public bool UpdateCustomerValidate(int idAnagrafica, string codIvaDefault)
        {
            bool success = false;
            var serviceManager = new ServiceManager();

            using (var oceanoAnagraficaService = serviceManager.GetOceanoTechnorailAnagraficaService())
            {
                var result = oceanoAnagraficaService.AggiornaCustomerValidate(idAnagrafica, codIvaDefault);

                if (result.Valore == "1" || result.Valore == "2")
                {
                    success = true;
                }

                else
                {
                    //TODO: log message
                }
            }
            return success;
        }

        public void InsertCloudCouponRequests(List<PostCloudCouponRequestItemWfParam> cloudCouponRequests)
        {
            var parametersCollection = new ParametersCollectionCloudCouponRequest()
            {
                Items = new List<CloudCouponRequestHistoryParameter>()
            };

            parametersCollection.Items.AddRange(cloudCouponRequests.Select(req => new CloudCouponRequestHistory()
            {
                RequestDate = req.RequestDate,
                RootCompanyPrefixCode = req.RootCompanyPrefixCode,
                VoucherCode = req.VoucherCode,
                ResultMessage = req.ResultCode,
                EmailAddress = req.EmailAddress,
                Operator = req.Operator,
                VatNumberTaxID = req.VatNumberTaxID,
                VoucherSent = !string.IsNullOrEmpty(req.VoucherCode),
                Applicant = req.Applicant,
                MobileNumber = req.MobileNumber,
            }).Select(x => x.ToCloudCouponRequestHistoryParameter()).ToList());

            var xmlParamsOk = parametersCollection.ToXml();
            dal.ArubaTechnorailContext.USP_Cloud_InsertCloudCouponRequests(xmlParamsOk);
        }

        public void InsertCloudCoupon(CloudCoupon cloudCoupon)
        {
            dal.ArubaTechnorailContext.USP_Cloud_InsertCloudCoupon(cloudCoupon.Code,
                cloudCoupon.Value, cloudCoupon.Available, cloudCoupon.SentTo, cloudCoupon.SentDate,
                cloudCoupon.ValidForRenewing, cloudCoupon.FriendCodeID, cloudCoupon.CloudCouponTypeID,
                cloudCoupon.Operator);
        }

        public void InsertCloudComputingRephrasedOrdersAssociation(int cancelledOrderId, int rephrasedOrderId, DateTime insertDate, string operatorName)
        {
            dal.ArubaTechnorailContext.USP_Cloud_InsertCloudComputing_AssociazioneOrdiniRiformulati(cancelledOrderId,
                rephrasedOrderId, insertDate, operatorName);
        }

        public ReadModels.CloudUser GetCloudUserByID(int userID)
        {
            return wsAdminInterface.GetCloudUserByID(userID);
        }

        public ReadModels.DeactivateCloudServiceDetails DeactivateCloudService(int cloudComputingID, string textNote, string operatorNote)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_DeactivateCloudService(cloudComputingID, textNote, operatorNote).ToList();

            ReadModels.DeactivateCloudServiceDetails details = new ReadModels.DeactivateCloudServiceDetails();
            foreach (var order in result)
            {
                details.OrdersDiscarded.Add(new ReadModels.DeactivateCloudServiceOrderDetails
                {
                    OrderID = order.IDOrdine,
                    Discarded = order.Annullato ?? false,
                    ItemsID = order.IDItems
                });
            }
            details.CloudComputingID = cloudComputingID;

            return details;
        }

        public bool DeleteCloudUser(int userID, int companyID)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService(companyID))
            {
                var res = wsAdminService.DeleteUser(userID);

                if (res.Success)
                {
                    return true;
                }

                throw new Exception(string.Format("Cannot delete user with ID {0}: {1}", userID, res.ResultMessage));
            }
        }
        
        public void SetCloudAutoRecharge(int cloudComputingId, decimal? creditThreshold, decimal? CreditToRecharge)
        {
            dal.ArubaTechnorailContext.USP_SetCloudAutoRecharge(cloudComputingId, creditThreshold, CreditToRecharge);
        }

        public List<ReadModels.CloudUser> GetCloudUserByLogin(string login, int companyId)
        {            
            return wsAdminInterface.GetCloudUserByLogin(login, companyId);
        }

        public void InsertAbusesCloud(DTO.AbuseCloud parameter)
        {
            XML.AbuseCloudCollection abuseCloudCollection = new XML.AbuseCloudCollection();
            abuseCloudCollection.Items = new List<AbuseCloud>();
            abuseCloudCollection.Items.Add(parameter);

            dal.ArubaTechnorailContext.USP_Cloud_InsertAbusesCloud(abuseCloudCollection.ToXml());
        }

        public int InsertAbuseCloud(DTO.AbuseCloud abuse)
        {

            var newId = new ObjectParameter("Result", typeof(int));

            var abuseIpAddressCollection = new XML.AbuseIPAddressCollection();
            abuseIpAddressCollection.Items = new List<AbuseIPAddress>();
            abuse.Ips.ForEach(x => abuseIpAddressCollection.Items.Add(x));

            var abuseNotesAddressCollection = new XML.AbuseNotaCollection();
            abuseNotesAddressCollection.Items = new List<AbuseNota>();
            abuse.Note.ForEach(x => abuseNotesAddressCollection.Items.Add(x));


            dal.ArubaTechnorailContext.USP_Cloud_InsertAbuseCloud(abuse.IDStatoSegnalazione, abuse.IDLogin,
                abuse.UserID, abuse.IDTipoAttacco, abuse.Emergency, abuse.Operatore, abuse.DataInvioMailAbuso,
                abuse.DataRispostaAbuso
                //, abuse.DataInvioMailDettagliAbuso
                //, abuse.DataRispostaDettagliAbuso
                , DateTime.Now, abuse.Username, abuse.Dettaglio, abuse.AskmeTicketID,
                abuseIpAddressCollection.ToXml(), abuseNotesAddressCollection.ToXml(), abuse.IDTipoSegnalazione,
                abuse.OrderId, newId);

            return (int)newId.Value;
        }


        public void UpdateAbuseCloud(ReadModels.AbuseCloudModel abuse)
        {            
            UpdateAbuseCloud(abuse.ToDTO());
        }

        public void UpdateAbuseCloud(DTO.AbuseCloud parameter)
        {
            var abuseCloudCollection = new XML.AbuseCloudCollection();
            abuseCloudCollection.Items = new List<AbuseCloud>();
            abuseCloudCollection.Items.Add(parameter);

            dal.ArubaTechnorailContext.USP_Cloud_UpdateAbuseCloud(abuseCloudCollection.ToXml());            
        }

        public void UpdateAbuseCloudIP(DTO.AbuseIPAddress parameter)
        {
            var abuseIpAddressCollection = new XML.AbuseIPAddressCollection();
            abuseIpAddressCollection.Items = new List<AbuseIPAddress>();
            abuseIpAddressCollection.Items.Add(parameter);

            dal.ArubaTechnorailContext.USP_Cloud_UpdateSegnalazioneAbusi_IP(abuseIpAddressCollection.ToXml());
        }

        public void UpdateAbuseCloudNota(DTO.AbuseNota parameter)
        {
            var abuseNotaCollection = new XML.AbuseNotaCollection();
            abuseNotaCollection.Items = new List<AbuseNota>();
            abuseNotaCollection.Items.Add(parameter);

            dal.ArubaTechnorailContext.USP_Cloud_UpdateSegnalazioneAbusi_Note(abuseNotaCollection.ToXml());
        }

        public void AddAbuseCloudIP(DTO.AbuseIPAddress parameter)
        {
            var abuseIpAddressCollection = new XML.AbuseIPAddressCollection();
            abuseIpAddressCollection.Items = new List<AbuseIPAddress>();
            abuseIpAddressCollection.Items.Add(parameter);

            dal.ArubaTechnorailContext.USP_Cloud_AddSegnalazioneAbusi_IP(abuseIpAddressCollection.ToXml());
        }

        public void DelAbuseCloudIP(int parameter)
        {
            dal.ArubaTechnorailContext.USP_Cloud_DelSegnalazioneAbusi_IP(parameter);            
        }

        public void DelAbuseCloudNota(int parameter)
        {
            dal.ArubaTechnorailContext.USP_Cloud_DelSegnalazioneAbusi_Nota(parameter);            
        }

        public void AddAbuseCloudNota(DTO.AbuseNota parameter)
        {
            XML.AbuseNotaCollection abuseNotaCollection = new XML.AbuseNotaCollection();
            abuseNotaCollection.Items = new List<AbuseNota>();
            abuseNotaCollection.Items.Add(parameter);

            dal.ArubaTechnorailContext.USP_Cloud_AddSegnalazioneAbusi_Nota(abuseNotaCollection.ToXml());
        }

        public void DelAbuseCloud(int parameter)
        {
            dal.ArubaTechnorailContext.USP_Cloud_DelSegnalazioneAbusi(parameter);
        }

        public bool SuspendCloudUser(string username, string operatorName, bool notifyUser)
        {
            var userID = Cloud.Helper.GetCloudUserIDByUsername(username);
            if (!userID.HasValue)
                throw new Exception("Not valid username");

            return SuspendCloudUser(userID.Value, operatorName, notifyUser);
        }

        public bool SuspendCloudUser(int userID, string operatorName, bool notifyUser)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                var request = new ServiceReferences.WsAdminService.DisableCloudUserRequest();
                request.UserId = userID;
                request.NotifyUser = notifyUser;
                request.OperatorUserName = operatorName;

                var res = wsAdminService.DisableCloudUser(request);

                if (res.Success)
                {
                    return true;
                }

                throw new Exception(string.Format("Cannot suspend user with ID {0}: {1}", userID, res.ResultMessage));
            }
        }

        public bool LockVirtualMachine(string operatorName, string notes, 
            string IP, int DatacenterId, string VMUniqueName, 
            int? UserId, bool setServerPowerOff)
        {
            bool r = true;
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                var ssp = new ServiceReferences.WsAdminService.SearchServerParameters
                {
                    PublicIpAddress = IP,
                    DatacenterId = DatacenterId
                };
                if (UserId.HasValue)
                {
                    ssp.UserIds = (new List<int>() { UserId.Value }).ToArray();
                }

                var lvmid = new List<int>();
                var servers = wsAdminService.GetServers(ssp).Value;
                if(servers != null)
                {
                    var ls = servers.Where(x => !string.IsNullOrEmpty(x.UniqueServerName) && x.UniqueServerName == VMUniqueName);
                    foreach (var s in ls)
                    {
                        int? uuid = null;
                        if (ssp.UserIds != null && ssp.UserIds.Any())
                        {
                            uuid = ssp.UserIds.First();
                        }
                        if (!wsAdminService.GetActiveVirtualMachineLocks(
                            uuid, DatacenterId, s.UniqueServerName, null, null
                            ).Value.Any())
                        {
                            lvmid.Add(s.ServerId);
                        }
                    }
                }                
                r = LockVirtualMachine(operatorName, notes, DatacenterId, lvmid, setServerPowerOff);
            }
            return r;
        }

        public bool UnlockVirtualMachine(string operatorName, string notes, string IP, int DatacenterId, string VMUniqueName, int? UserId)
        {
            bool r = true;
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                var ssp = new ServiceReferences.WsAdminService.SearchServerParameters
                {
                    PublicIpAddress = IP,
                    DatacenterId = DatacenterId
                };
                if (UserId.HasValue)
                {
                    ssp.UserIds = (new List<int>() { UserId.Value }).ToArray();
                }

                var lvmid = new List<int>();
                var ls = wsAdminService.GetServers(ssp).Value.Where(x => !string.IsNullOrEmpty(x.UniqueServerName) && x.UniqueServerName == VMUniqueName);
                foreach (var s in ls)
                {
                    int? uuid = null;
                    if (ssp.UserIds != null && ssp.UserIds.Any())
                    {
                        uuid = ssp.UserIds.First();
                    }
                    if (wsAdminService.GetActiveVirtualMachineLocks(
                        uuid, DatacenterId, s.UniqueServerName, null, null
                        ).Value.Any())
                    {
                        lvmid.Add(s.ServerId);
                    }
                }
                r = UnlockVirtualMachine(operatorName, notes, DatacenterId, lvmid);
            }
            return r;
        }

        public bool UnlockVirtualMachine(string operatorName, string notes, int DatacenterId, List<int> VMIds)
        {
            bool r = true;
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                foreach (var vmid in VMIds)
                {
                    var res = wsAdminService.UnlockVirtualMachine(
                        vmid,
                        DatacenterId,
                        operatorName,
                        notes);
                    r = r && res.Success;
                    if (!r)
                    {
                        throw new Exception(
                            string.Format("Cannot Unlock VM with ID {0} on DC {1}: {2}",
                            vmid, DatacenterId, res.ResultMessage));
                    }
                }
            }
            return r;
        }

        public bool LockVirtualMachine(string operatorName, string notes, int DatacenterId, List<int> VMIds, bool setServerPowerOff)
        {
            bool r = true;
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                foreach (var vmid in VMIds)
                {
                    var res = wsAdminService.LockVirtualMachine(
                        vmid,
                        DatacenterId,
                        operatorName,
                        notes,
                        setServerPowerOff);
                    r = r && res.Success;
                    if (!r)
                    {
                        throw new Exception(
                            string.Format("Cannot Lock VM with ID {0} on DC {1}: {2}",
                            vmid, DatacenterId, res.ResultMessage));
                    }
                }
            }
            return r;
        }

        public bool SetUserStatus(int userID, ServiceReferences.WsAdminService.AdminStatus status)
        {
            bool r = false;
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                int[] userIDs = { userID };
                var res = wsAdminService.SetUserStatus(userIDs, status);
                r = res.Success;
                if (!r)
                {
                    throw new Exception(string.Format("Cannot change user status! (user: {0}, status: {1}, error: {2})", userID, status.ToString(), res.ResultMessage));
                }
                return r;
            }
        }
    

        /// <summary>
        /// Gets cloud users with filters pagination and sorting
        /// </summary>
        /// <param name="statusIds"></param>
        /// <param name="userIds"></param>
        /// <returns></returns>
        public List<ReadModels.CloudUser> GetCloudUsers(int[] statusIds, int[] userIds)
        {
            var result = new List<ReadModels.CloudUser>();

            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                var requestResult = wsAdminService.GetUsers(new GetUsersRequest()
                {
                    Filters = new GetUsersRequestFilters()
                    {
                        StatusIds = statusIds,
                        UserIds = userIds
                    },
                    Options = new GetUsersRequestOptions
                    {
                        IncludeAccountData = false,
                        IncludePricelistData = false
                    }
                });

                if (requestResult.Success)
                {
                    var wsaResult = requestResult.Value;
                    if (wsaResult.TotalRecords > 0)
                    {
                        foreach (var user in wsaResult.Users)
                        {
                            result.Add(new ReadModels.CloudUser
                            {
                                CompanyID = user.CompanyID,
                                ID = user.UserID,
                                Status = (ReadModels.Enums.CloudUserStatus)user.StatusID,
                                Username = user.UserName
                            });
                        }
                    }

                    return result;
                }

                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GET_CLOUD_USER);
            }
        }

        public void UpdateConguagliOrdiniCommercialiStatus(int idConguagliOrdiniCommerciali, ConguagliOrdiniCommercialiStatuses status, string lastMessage)
        {
            RemapCloudSqlException(() => 
            {
                dal.ArubaTechnorailContext.USP_Cloud_UpdateConguagliOrdiniCommercialiStatus(
                    idConguagliOrdiniCommerciali, 
                    status.ToString(), 
                    lastMessage);
            });            
        }

        public void UpdateConguagliOrdiniCommercialiLastUpdateDate(int idConguagliOrdiniCommerciali)
        {
            RemapCloudSqlException(() =>
            {
                dal.ArubaTechnorailContext.USP_Cloud_UpdateConguagliOrdiniCommercialiLastUpdateDate(idConguagliOrdiniCommerciali);
            });
        }

        public void UpdateCloudComputingC004(int flexibleContractID, DateTime effectiveDate, DateTime expirationDate, int registryID, int orderID, string details)
        {
            RemapCloudSqlException(() =>
            {
                dal.ArubaTechnorailContext.USP_Cloud_UpdateCloudComputing_C004_E(flexibleContractID, effectiveDate, expirationDate, orderID, registryID, details);
            });

        }

        public void InsertCloudComputingC004(int flexibleContractID, DateTime effectiveDate, DateTime expirationDate, int registryID, int orderID, string details)
        {
            RemapCloudSqlException(() =>
            {
                dal.ArubaTechnorailContext.USP_Cloud_InsertCloudComputing_C004_E(flexibleContractID, effectiveDate, expirationDate, orderID, registryID, details);
            });

        }


        public void SetFlagFatturaChiusura(int orderId, bool flag)
        {
            dal.ArubaTechnorailContext.USP_Cloud_SetFlagFatturaChiusura(orderId, flag);
        }

        public void UpdateFlexibleContractCommitment(int flexibleContractId, decimal? monthlyCommitment, string note, string contractCode, string offerCode, int? invoiceFrequency, bool commitmentAdjustmentOrderEnabled, bool hideContractInCustomerArea)
        {
            dal.ArubaTechnorailContext.USP_Cloud_UpdateFlexibleContractCommitment(flexibleContractId, 
                monthlyCommitment, note, contractCode, offerCode, invoiceFrequency, commitmentAdjustmentOrderEnabled, hideContractInCustomerArea);
        }

        public void UpdateFlexibleContractProjection(int flexibleContractId, decimal monthlyProjection)
        {
            dal.ArubaTechnorailContext.USP_Cloud_UpdateFlexibleContractProjection(flexibleContractId, monthlyProjection);
        }

        public void InsertCloudOperazioniPleskAutomation(int idCloudOperazioniPlesk, PleskAutomationProcessType processType)
        {
            dal.ArubaTechnorailContext.USP_UpsertPleskAutomation(idCloudOperazioniPlesk,
                automaticProcessID: null,
                automaticProcessStatusID: (int)PleskAutomationProcessStatus.Waiting,
                automaticProcessTypeID: (int)processType,
                operatorName: null,
                iDCloudStatusOperazioniPlesk: null,
                codiceErrore: null,
                messaggioErrore: null,
                idLicenza: null,
                codiceLicenza: null,
                chiaveLicenza: null);

        }

        public void UpdateCloudOperazioniPleskAutomation(int idCloudOperazioniPlesk, int? automaticProcessId, 
            PleskAutomationProcessStatus? automaticProcessStatus, string operatorName, CloudStatusOperazioniPlesk? idCloudStatusOperazioniPlesk,
            int? idLicenza, string codiceLicenza, string chiaveLicenza,
            string errorCode, string errorMessage)
        {
            int errorCodeInt = 0;
            if (!string.IsNullOrEmpty(errorMessage))
            {
                errorCodeInt = -1;
                errorMessage = string.Format("[{0}] {1}", errorCode, errorMessage);
            }

            dal.ArubaTechnorailContext.USP_UpsertPleskAutomation(idCloudOperazioniPlesk,
                automaticProcessId,
                (int?)automaticProcessStatus,
                null, //automaticProcessTypeID
                operatorName,
                (int?)idCloudStatusOperazioniPlesk,
                errorCodeInt,
                errorMessage,
                idLicenza,
                codiceLicenza,
                chiaveLicenza);
        }

        public void SetBloccoFatturazione(int userId, bool bloccoFatturazione)
        {
            dal.ArubaTechnorailContext.USP_Cloud_SetBloccoFatturazione(userId, bloccoFatturazione);
        }

        public TransationResult InsertServiceOwnerData(ServiceOwnerData serviceInvoiceData)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_NA_InserisciDatiIntestatario(
                serviceInvoiceData.Name,
                serviceInvoiceData.Surname,
                serviceInvoiceData.FiscalCode,
                serviceInvoiceData.VatNumber,
                serviceInvoiceData.DocumentNumber,
                serviceInvoiceData.Address,
                serviceInvoiceData.City,
                serviceInvoiceData.ZipCode,
                serviceInvoiceData.Province,
                serviceInvoiceData.Country,
                serviceInvoiceData.Nationality,
                serviceInvoiceData.PhoneNumber,
                serviceInvoiceData.FaxNumber,
                serviceInvoiceData.MobilePhoneNumber,
                serviceInvoiceData.Email,
                serviceInvoiceData.VatNumberRif,
                serviceInvoiceData.CompanyRif,
                serviceInvoiceData.Gender,
                serviceInvoiceData.BirthDate,
                serviceInvoiceData.BirthCity,
                serviceInvoiceData.BirthProvince,
                serviceInvoiceData.BirthCountry,
                serviceInvoiceData.CustomerId,
                serviceInvoiceData.BusinessName,
                serviceInvoiceData.UserTypeIdIn,
                descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertServiceBillingData(ServiceBillingData serviceBillingData)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_NA_InserisciDatiFatturazione(
                serviceBillingData.Name,
                serviceBillingData.Surname,
                serviceBillingData.FiscalCode,
                serviceBillingData.VatNumber,
                serviceBillingData.DocumentNumber,
                serviceBillingData.Address,
                serviceBillingData.City,
                serviceBillingData.ZipCode,
                serviceBillingData.Province,
                serviceBillingData.Country,
                serviceBillingData.PhoneNumber,
                serviceBillingData.FaxNumber,
                serviceBillingData.Email,
                serviceBillingData.CustomerId,
                serviceBillingData.UserTypeIdIn,
                descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult UpdateCorrelationServiceData(CorrelationServiceData oldCorrelationServiceData, CorrelationServiceData newCorrelationServiceData, string modifiedByLogin, string modifiedFromIpAddress)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_STD_CorrelazioneDatiServizio_Update(
                oldCorrelationServiceData.ServiceTabId,
                oldCorrelationServiceData.ServiceTabName,
                oldCorrelationServiceData.ServiceOwnerDataId,
                oldCorrelationServiceData.ServiceBillingDataId,
                newCorrelationServiceData.ServiceTabId,
                newCorrelationServiceData.ServiceTabName,
                newCorrelationServiceData.ServiceOwnerDataId,
                newCorrelationServiceData.ServiceBillingDataId,
                modifiedByLogin,
                modifiedFromIpAddress,
                descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public void UpsertCloudComputingNotificheCredito(int idCloudComputing, bool? flagNotificationOneDay, bool? flagNotificationTwoDays, bool? flagNotificationFiveDays)
        {
            dal.ArubaTechnorailContext.USP_UpsertCloudComputingNotificheCredito(idCloudComputing, flagNotificationTwoDays, flagNotificationFiveDays, flagNotificationOneDay);
        }

        public void InsertLogEventi(int userID, int idCloudComputing, string tipoUtente, string tipoFlusso, string tipoEvento, string nomeEvento, bool successoOperazione, bool successoNotifica, string errore)
        {
            var idLogEvento = new ObjectParameter("IDLogEvento", typeof(int));
            dal.ArubaTechnorailContext.USP_Cloud_InsertLogEventi(userID, idCloudComputing, tipoUtente, tipoFlusso, tipoEvento, nomeEvento, successoOperazione, successoNotifica, errore, idLogEvento);
        }

        public USP_Cloud_ChangeCloudOwnership_Result ChangeCloudOwnership(int idLogin, int newIdLogin)
        {
            return dal.ArubaTechnorailContext.USP_Cloud_ChangeCloudOwnership(idLogin, newIdLogin)
                .SingleOrDefault();
        }

        public void UpdatePleskTuxCareQueue(int queueId, PleskTuxCareQueueStatuses status, string error)
        {
            dal.ArubaTechnorailContext.USP_Update_PleskTuxCareQueue(queueId, (int)status, error);
        }
    }
}