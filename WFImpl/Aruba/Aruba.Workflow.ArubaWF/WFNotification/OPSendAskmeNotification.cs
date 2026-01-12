using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFNotification
{
    public class OPSendAskmeNotification : OperationBase<DTO.PostAskmeNotification, bool, NullWorkflowOperationValidator<DTO.PostAskmeNotification>>
    {
        private const string _brandCode = "Aruba";
        private string _url;
        private string _username;
        private string _password;
        private int _companyId;
        private string _companyCode;
        private int _languageId;
        private AskmeCustomerInfo _askmeCustomer;
        private AskmeRequest _askmeRequest;
        private CUST_ReadModelInterface _customerReadModelInterface;
        private NOTF_ReadModelInterface _notfReadModelInterface;
        private COMM_ReadModelInterface _commReadModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSendAskmeNotification(DTO.PostAskmeNotification parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {
                LoadSettings();

                _customerReadModelInterface = new CUST_ReadModelInterface(UserContext);
                _notfReadModelInterface = new NOTF_ReadModelInterface(UserContext);
                _commReadModelInterface = new COMM_ReadModelInterface(UserContext);

                AskmeInterface askme = new AskmeInterface(_url, _username, _password);
                _companyId = askme.GetCompanyId(_companyCode);

                PrepareEmail();

                var contactId = askme.GetContactIdByUserCode(_askmeCustomer.Login);
                if (contactId == null)
                {
                    contactId = askme.AddContact(_askmeCustomer);
                }
                _askmeRequest.ContactId = contactId.Value;
                var askmeResult = askme.AddRequest(_askmeRequest);

                Result = askmeResult.RequestId > 0 ? true : false;
            }
            catch (WorkflowOperationException e)
            {
                throw e;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesNotification.ERR_POST_NOTIFICATION_EVENT, e);                
            }
        }

        public override void Reverse()
        {
        }

        private void LoadSettings()
        {
            _url = ConfigurationManager.AppSettings["Askme.Url"];
            if (string.IsNullOrWhiteSpace(_url))
                throw new WorkflowOperationException(MessageCodesNotification.ERR_ASKMENOTIFICATION_APPSETTING, null, "Askme.Url");

            _username = ConfigurationManager.AppSettings["Askme.Username"];
            if (string.IsNullOrWhiteSpace(_username))
                throw new WorkflowOperationException(MessageCodesNotification.ERR_ASKMENOTIFICATION_APPSETTING, null, "Askme.Username");

            _password = ConfigurationManager.AppSettings["Askme.Password"];
            if (string.IsNullOrWhiteSpace(_password))
                throw new WorkflowOperationException(MessageCodesNotification.ERR_ASKMENOTIFICATION_APPSETTING, null, "Askme.Password");

            _companyCode = ConfigurationManager.AppSettings["Askme.CompanyCode"];
            if (string.IsNullOrWhiteSpace(_companyCode))
                throw new WorkflowOperationException(MessageCodesNotification.ERR_ASKMENOTIFICATION_APPSETTING, null, "Askme.CompanyCode");

            _languageId = ConfigurationManager.AppSettings["DefaultCommunicationLanguageID"].ToInt(1);
        }

        private void PrepareEmail()
        {
            int brandID = _commReadModelInterface.GetBrandIdFromCode(_brandCode);
            int companyID = _customerReadModelInterface.GetCompanyIdByCode(UserContext.CompanyCode);
            var customer = _customerReadModelInterface.GetCustomer(UserContext.CompanyCode, UserContext.UserName, UserContext.SubjectCode);
            _askmeCustomer = new AskmeCustomerInfo();
            _askmeCustomer.Login = UserContext.UserName;
            _askmeCustomer.CompanyId = _companyId;

            if (String.IsNullOrWhiteSpace(customer.ContactData.BusinessName))
            {
                _askmeCustomer.Name = customer.ContactData.FirstName;
                _askmeCustomer.Surname = customer.ContactData.LastName;
            }
            else
            {
                _askmeCustomer.Name = customer.ContactData.BusinessName;
                _askmeCustomer.Surname = customer.LegaleRepresentative != null ? string.Format("{0} {1}", customer.LegaleRepresentative.FirstName, customer.LegaleRepresentative.LastName) : customer.ContactData.BusinessName;
            }

            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.Email))
                _askmeCustomer.Email = customer.ContactData.Email;
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.Email))
                _askmeCustomer.Email = customer.LegaleRepresentative.Email;

            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.StreetAddress))
                _askmeCustomer.Address = string.Format("{0} {1}", customer.ContactData.StreetAddress, customer.ContactData.StreetNumber);
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.StreetAddress))
                _askmeCustomer.Address = string.Format("{0} {1}", customer.LegaleRepresentative.StreetAddress, customer.LegaleRepresentative.StreetNumber);

            int zipCode;
            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.ZipCode))
            {
                if (int.TryParse(customer.ContactData.ZipCode, out zipCode))
                    _askmeCustomer.ZipCode = zipCode;
            }
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.ZipCode))
            {
                if (int.TryParse(customer.LegaleRepresentative.ZipCode, out zipCode))
                    _askmeCustomer.ZipCode = zipCode;
            }

            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.City))
                _askmeCustomer.City = customer.ContactData.City;
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.City))
                _askmeCustomer.City = customer.LegaleRepresentative.City;

            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.Province))
                _askmeCustomer.Province = customer.ContactData.Province;
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.Province))
                _askmeCustomer.Province = customer.LegaleRepresentative.Province;

            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.FiscalCode))
                _askmeCustomer.FiscalCode = customer.ContactData.FiscalCode;
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.FiscalCode))
                _askmeCustomer.FiscalCode = customer.LegaleRepresentative.FiscalCode;

            if (customer.ContactData != null && customer.ContactData.PhoneNumber != null && !String.IsNullOrWhiteSpace(customer.ContactData.PhoneNumber.ToString()))
                _askmeCustomer.PhoneNumber = customer.ContactData.PhoneNumber.ToString();
            else if (customer.LegaleRepresentative != null && customer.LegaleRepresentative.PhoneNumber != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.PhoneNumber.ToString()))
                _askmeCustomer.PhoneNumber = customer.LegaleRepresentative.PhoneNumber.ToString();

            if (customer.ContactData != null && customer.ContactData.MobilePhoneNumber != null && !String.IsNullOrWhiteSpace(customer.ContactData.MobilePhoneNumber.ToString()))
                _askmeCustomer.MobileNumber = customer.ContactData.MobilePhoneNumber.ToString();
            else if (customer.LegaleRepresentative != null && customer.LegaleRepresentative.MobilePhoneNumber != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.MobilePhoneNumber.ToString()))
                _askmeCustomer.MobileNumber = customer.LegaleRepresentative.MobilePhoneNumber.ToString();

            if (customer.ContactData != null && customer.ContactData.FaxNumber != null && !String.IsNullOrWhiteSpace(customer.ContactData.FaxNumber.ToString()))
                _askmeCustomer.Fax = customer.ContactData.FaxNumber.ToString();
            else if (customer.LegaleRepresentative != null && customer.LegaleRepresentative.FaxNumber != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.FaxNumber.ToString()))
                _askmeCustomer.Fax = customer.LegaleRepresentative.FaxNumber.ToString();                        

            Parameter.Parameters.Add("PHONENUMBER", _askmeCustomer.PhoneNumber);
            Parameter.Parameters.Add("EMAIL", _askmeCustomer.Email);
            Parameter.Parameters.Add("CUSTOMERCODE", customer.CustomerCode);
            Parameter.Parameters.Add("USERNAMES", string.Join(";", customer.Usernames));
            if (String.IsNullOrWhiteSpace(customer.ContactData.BusinessName))
                Parameter.Parameters.Add("CONTACTNAME", string.Format("{0} {1}", customer.ContactData.FirstName, customer.ContactData.LastName));
            else
                Parameter.Parameters.Add("CONTACTNAME", customer.ContactData.BusinessName);

            var notificationId = _notfReadModelInterface.GetNotificationID(companyID, brandID, null, null, Parameter.RequestTypeId);
            if (notificationId == null)
                throw new WorkflowOperationException(MessageCodesNotification.VLD_CONTACT_INVALID_REQUEST_TYPE);

            List<int> languageIds = new List<int>();
            try
            {
                languageIds.Add(_customerReadModelInterface.GetCustomerLanguageId(UserContext.SubjectCode));
            }
            catch { }
            finally
            {
                languageIds.Add(_languageId);
            }

            var template = _notfReadModelInterface.GetNotificationTemplate(notificationId.Value, languageIds, 1);
            if (template == null)
                throw new WorkflowOperationException(MessageCodesNotification.ERR_NOTIFICATIONTEMPLATE_GET_FAILED);

            var notification = _notfReadModelInterface.GetNotifications(null, companyID, brandID, null, null, Parameter.RequestTypeId).FirstOrDefault();
            if (notification == null)
                throw new WorkflowOperationException(MessageCodesNotification.ERR_NOTIFICATION_NOT_EXIST);

            var notificationParameters = _notfReadModelInterface.GetNotificationParameters(notification.NotificationID);
            if (notificationParameters == null)
                throw new WorkflowOperationException(MessageCodesNotification.ERR_NOTIFICATIONPARAMETERS_NOT_EXIST);

            var mailDescription = template.TemplateContent;
            var mailSubject = template.TemplateTitle;

            var stringSectionHelper = new StringSectionHelper("{{{0}={1}}}", "{{/{0}}}");

            //Handle sections
            foreach (var notificationEventParameter in notificationParameters.Where(p => p.ParameterType == NotificationParameterType.Section))
            {
                var valuesPassed = Parameter.Parameters
                    .Where(p => p.Key == notificationEventParameter.ParameterName)
                    .Select(p => p.Value)
                    .ToList();

                mailDescription = stringSectionHelper.BuildSection(mailDescription, notificationEventParameter.ParameterName, valuesPassed);
            }

            foreach (var notificationEventParameter in notificationParameters.Where(p => p.ParameterType != NotificationParameterType.Section))
            {
                var postNotificationEventParameter = Parameter.Parameters
                    .Where(nep => nep.Key == notificationEventParameter.ParameterName)
                    .SingleOrDefault();

                var postNotificationEventParameterValue = string.Empty;
                var postNotificationEventParameterValueCrypted = string.Empty;
                var notificationEventParameterName = "@" + notificationEventParameter.ParameterName + "@";

                if (postNotificationEventParameter.Key != null)
                {
                    postNotificationEventParameterValue = postNotificationEventParameter.Value;
                    postNotificationEventParameterValueCrypted = postNotificationEventParameter.Value;
                }

                mailDescription = mailDescription.Replace(notificationEventParameterName, postNotificationEventParameterValue);
                mailSubject = mailSubject.Replace(notificationEventParameterName, postNotificationEventParameterValue);
            }
            mailDescription = mailDescription.Replace("<br/>", "\n");

            _askmeRequest = new AskmeRequest
            {
                CompanyId = _companyId,
                Note = mailDescription,
                Description = Parameter.Parameters["REASON"],
                ParentCode = Parameter.ParentCode,
                PriorityCode = Parameter.PriorityCode,
                RequestTypeCode = Parameter.RequestTypeCode,
                ServiceCode = Parameter.ServiceCode,
                Subject = mailSubject,                
                ServiceCategory = Parameter.ServiceCategory,
                ServiceName = Parameter.ServiceName
            };            
        }
    }
}