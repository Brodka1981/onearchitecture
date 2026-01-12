using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Http;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using CommonConfig = Aruba.Workflow.WebApi.Common;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.WebApi.Controllers.Contact
{
    public class ContactController : ApiControllerBase
    {
        private readonly string DEFAULT_RECIPIENT_EMAIL = ConfigurationManager.AppSettings["ContactController.DEFAULT_RECIPIENT"] ?? string.Empty;


        public ApiResponse<bool> PostContactRequest([FromBody] DTO.PostContactParameters value)
        {
            var response = new ApiResponse<bool>() { Success = false, Body = false };

            try
            {
                var request = Helper.GetApiRequest();
                CUST_ReadModelInterface customerReadModelInterface = new CUST_ReadModelInterface(UserContext);
                var customer =
                        customerReadModelInterface.GetCustomer(UserContext.CompanyCode, UserContext.UserName, UserContext.SubjectCode);
                if (String.IsNullOrWhiteSpace(customer.ContactData.BusinessName))
                    value.Parameters.Add("CONTACTNAME", string.Format("{0} {1}", customer.ContactData.FirstName, customer.ContactData.LastName));
                else
                    value.Parameters.Add("CONTACTNAME", customer.ContactData.BusinessName);

                string phone = "";
                if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.PhoneNumber.ToString()))
                    phone = customer.ContactData.PhoneNumber.ToString();
                else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.PhoneNumber.ToString()))
                    phone = customer.LegaleRepresentative.PhoneNumber.ToString();
                value.Parameters.Add("PHONENUMBER", phone);

                string email = "";
                if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.Email))
                    email = customer.ContactData.Email;
                else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.Email))
                    email = customer.LegaleRepresentative.Email;
                value.Parameters.Add("EMAIL", email);

                value.Parameters.Add("CUSTOMERCODE", customer.CustomerCode);
                value.Parameters.Add("USERNAMES", string.Join(";", customer.Usernames));

                var validator = new ContactValidator(this);
                validator.Validate(value);

                var readInterface = new NOTF_ReadModelInterface(UserContext);
                var notification = readInterface.GetNotificationID(1, 2, null, null, value.RequestTypeId);

                if (notification.HasValue)
                {
                    List<int> languageIds = new List<int>();
                    try
                    {
                        languageIds.Add(customerReadModelInterface.GetCustomerLanguageId(UserContext.SubjectCode));
                    }
                    catch { }
                    finally
                    {
                        languageIds.Add(CommonConfig.Config.GetDefaultLanguageID());
                    }


                    var template = readInterface.GetNotificationTemplate(notification.Value, languageIds, 1);
                    if (template == null)
                        return new ApiResponse<bool>(MessageCodesNotification.ERR_NOTIFICATIONTEMPLATE_GET_FAILED) { Body = false };

                    string recipient = string.IsNullOrEmpty(DEFAULT_RECIPIENT_EMAIL) ? value.Parameters["RECIPIENT"] : DEFAULT_RECIPIENT_EMAIL;
                    value.Parameters.Remove("RECIPIENT");

                    var notificationData = new PostNotificationEvent()
                    {
                        NotificationTypeID = value.RequestTypeId,
                        NotificationEventParameters =
                            new List<PostNotificationEventParameter>(
                                value.Parameters.Select(x => new PostNotificationEventParameter() { Name = x.Key, Value = x.Value }).ToList()),
                        LanguageID = template.LanguageID,
                        CompanyCode = UserContext.CompanyCode,
                        UserID = UserContext.UserID ?? 0,
                        BrandCode = "Aruba",
                        Username = UserContext.UserName,
                        DeliveryData = new[]
                        {
                            new PostDeliveryData
                            {
                                ChannelID = 1,
                                Recipient = recipient,
                                ID = Guid.NewGuid(),
                                Sender = email
                            }
                        }

                    };

                    var workFlowResults = ExecuteWorkflowEx<PostNotificationEvent, PostNotificationEventResult>(notificationData, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", true);

                    if (workFlowResults.Success)
                    {
                        response.Success = response.Body = true;
                    }
                    else
                    {
                        return new ApiResponse<bool>(workFlowResults);
                    }

                }
                else
                    return new ApiResponse<bool>(MessageCodesNotification.VLD_CONTACT_INVALID_REQUEST_TYPE) { Body = false };

            }
            catch (Exception er)
            {
                return new ApiResponse<bool>(MessageCodesNotification.ERR_POST_CONTACT_KO) { Body = false, ExceptionMessage = er.Message };
            }

            return response;
        }

        [Obsolete("ASKME methods are deprecated.")]
        public ApiResponse<int> PostSupportRequest([FromBody] DTO.PostSupportRequest body)
        {
            ASKME_ReadModelInterface askmeReadModelInterface = new ASKME_ReadModelInterface(UserContext);
            var validator = new PostSupportRequestValidator(this);
            validator.Validate(body);            
            ApiResponse<int> response = ExecuteWorkflow<PostSupportRequest, int>(body);
            return response;
        }

        [Obsolete("ASKME methods are deprecated.")]
        public ApiResponse<bool> PostSupportRequestComment([FromBody] DTO.PostSupportRequestComment body)
        {
            ASKME_ReadModelInterface askmeReadModelInterface = new ASKME_ReadModelInterface(UserContext);
            var validator = new PostSupportRequestCommentValidator(this);
            validator.Validate(body);
            ApiResponse<bool> response = ExecuteWorkflow<PostSupportRequestComment, bool>(body);
            return response;
        }

        [Obsolete("ASKME methods are deprecated.")]
        public ApiResponse<SupportRequestResult> GetSupportRequests(string searchValue = null, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var response = new ApiResponse<SupportRequestResult>();

            try
            {
                ASKME_ReadModelInterface askmeReadModelInterface = new ASKME_ReadModelInterface(UserContext);
                response.Body = askmeReadModelInterface.GetSupportRequests(searchValue, sortBy, sortMode, currentPage, pageSize);
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<SupportRequestResult>(MessageCodesAskme.ERR_SUPPORTREQUEST_GET_SUPPORTREQUESTS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        [Obsolete("ASKME methods are deprecated.")]
        public ApiResponse<SupportRequestResult> GetSupportRequestsByParams(string productName, string productType = null, string assetCode = null, string serviceCode = null, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var response = new ApiResponse<SupportRequestResult>();

            try
            {
                ASKME_ReadModelInterface askmeReadModelInterface = new ASKME_ReadModelInterface(UserContext);
                response.Body = askmeReadModelInterface.GetSupportRequestsByParams(productName, productType, assetCode, serviceCode, sortBy, sortMode, currentPage, pageSize);
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<SupportRequestResult>(MessageCodesAskme.ERR_SUPPORTREQUEST_GET_SUPPORTREQUESTS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        [Obsolete("ASKME methods are deprecated.")]
        public ApiResponse<SupportRequestDetails> GetSupportRequest(int idRequest)
        {
            var response = new ApiResponse<SupportRequestDetails>();

            try
            {
                ASKME_ReadModelInterface askmeReadModelInterface = new ASKME_ReadModelInterface(UserContext);
                CUST_ReadModelInterface custReadModelInterface = new CUST_ReadModelInterface(UserContext);
                var supportRequestDetails = askmeReadModelInterface.GetSupportRequest(idRequest);
                response.Body = custReadModelInterface.UpdateCustomerInfo(supportRequestDetails);
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<SupportRequestDetails>(MessageCodesAskme.ERR_SUPPORTREQUEST_GET_SUPPORTREQUEST_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        [Obsolete("ASKME methods are deprecated.")]
        public ApiResponse<SupportRequestFileContent> GetSupportRequestAttachment(int idRequest, int idFile)
        {
            var response = new ApiResponse<SupportRequestFileContent>();

            try
            {
                ASKME_ReadModelInterface askmeReadModelInterface = new ASKME_ReadModelInterface(UserContext);
                response.Body = askmeReadModelInterface.GetSupportRequestAttachment(idRequest, idFile);
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<SupportRequestFileContent>(MessageCodesAskme.ERR_SUPPORTREQUEST_GET_SUPPORTREQUESTFILE_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }
    }
}
