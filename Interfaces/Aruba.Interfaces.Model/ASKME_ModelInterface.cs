using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Askme.Models;
using Aruba.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Interfaces.Model
{
    [Obsolete("ASKME is deprecated.")]
    public class ASKME_ModelInterface : ModelInterfaceBase
    {
        Askme.AskmeClient client;
        public ASKME_ModelInterface(UserContext userContext)
            : base(userContext)
        {
            client = new Askme.AskmeClient(ConfigurationManager.AppSettings["Askme.Url"],
                      ConfigurationManager.AppSettings["Askme.Username"],
                      ConfigurationManager.AppSettings["Askme.Password"],
                      ConfigurationManager.AppSettings["Askme.GroupName"],
                      ConfigurationManager.AppSettings["Askme.ProductTypeKey"],
                      ConfigurationManager.AppSettings["Askme.ProductNameKey"],
                      ConfigurationManager.AppSettings["Askme.CacheExpired"],
                      ConfigurationManager.AppSettings["Askme.RequestTimeout"]);
            
        }

        [Obsolete("ASKME methods are deprecated.")]
        public bool AddSupportRequestComment(int userId, DTO.PostSupportRequestComment supportRequestComment)
        {
            Askme.Models.AskmeAddComment comment = new Askme.Models.AskmeAddComment
            {
                RequestId = supportRequestComment.RequestId,
                Note = supportRequestComment.Note,
                UserId = userId
            };
            comment.Attachments = new List<string>();
            if (supportRequestComment.Attachments != null)
            {
                comment.UploadId = client.GetUploadId();

                foreach (var attachment in supportRequestComment.Attachments)
                {
                    var askmeAttachment = client.UploadFile(new Askme.Models.AskmeUploadFile
                    {
                        File = attachment.Content,
                        Name = attachment.Name,
                        UploadId = comment.UploadId
                    });
                    comment.Attachments.Add(askmeAttachment);
                }
            }
            
            return client.AddComment(comment);

        }

        [Obsolete("ASKME methods are deprecated.")]
        public bool CommentoFornitore(DTO.PostSupportRequestComment supportRequestComment)
        {
            Askme.Models.AskmeAddComment comment = new Askme.Models.AskmeAddComment
            {
                RequestId = supportRequestComment.RequestId,
                Note = supportRequestComment.Note
            };
            comment.Attachments = new List<string>();
            if (supportRequestComment.Attachments != null)
            {
                comment.UploadId = client.GetUploadId();

                foreach (var attachment in supportRequestComment.Attachments)
                {
                    var askmeAttachment = client.UploadFile(new Askme.Models.AskmeUploadFile
                    {
                        File = attachment.Content,
                        Name = attachment.Name,
                        UploadId = comment.UploadId
                    });
                    comment.Attachments.Add(askmeAttachment);
                }
            }

            return client.CommentoFornitore(comment);

        }

        [Obsolete("ASKME methods are deprecated.")]
        public AskmeUser GetUserByUserCode(string login)
        {
            return client.GetUserByUserCode(login);
        }

        [Obsolete("ASKME methods are deprecated.")]
        public bool Reactivate(AskmeReactivate askmeReactivate)
        {
            return client.Reactivate(askmeReactivate);
        }

        [Obsolete("ASKME methods are deprecated.")]
        public bool AddSuspendedSupportRequestComment(int userId, DTO.PostSupportRequestComment supportRequestComment)
        {
            Askme.Models.AskmeReactivate comment = new Askme.Models.AskmeReactivate
            {
                RequestId = supportRequestComment.RequestId,
                Note = supportRequestComment.Note
            };
            comment.Attachments = new List<string>();
            if (supportRequestComment.Attachments != null)
            {
                comment.UploadId = client.GetUploadId();

                foreach (var attachment in supportRequestComment.Attachments)
                {
                    var askmeAttachment = client.UploadFile(new Askme.Models.AskmeUploadFile
                    {
                        File = attachment.Content,
                        Name = attachment.Name,
                        UploadId = comment.UploadId
                    });
                    comment.Attachments.Add(askmeAttachment);
                }
            }

            return client.Reactivate(comment);

        }

        [Obsolete("ASKME methods are deprecated.")]
        public SupportRequestUser AddContact(string login, CustomerInfo customer)
        {
            Askme.Models.AskmeAddUser askmeUser = new Askme.Models.AskmeAddUser();
            askmeUser.Login = login;
            askmeUser.CompanyId = client.GetCompanyId(ConfigurationManager.AppSettings["Askme.CompanyCode"]);
            if (customer.ContactData != null)
            {
                if (String.IsNullOrWhiteSpace(customer.ContactData.BusinessName))
                {
                    askmeUser.Name = customer.ContactData.FirstName;
                    askmeUser.Surname = customer.ContactData.LastName;
                }
                else
                {
                    askmeUser.Name = customer.ContactData.BusinessName;
                    askmeUser.Surname = customer.LegaleRepresentative != null ? string.Format("{0} {1}", customer.LegaleRepresentative.FirstName, customer.LegaleRepresentative.LastName) : customer.ContactData.BusinessName;
                }
            }

            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.Email))
                askmeUser.Email = customer.ContactData.Email;
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.Email))
                askmeUser.Email = customer.LegaleRepresentative.Email;

            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.StreetAddress))
                askmeUser.Address = string.Format("{0} {1}", customer.ContactData.StreetAddress, customer.ContactData.StreetNumber);
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.StreetAddress))
                askmeUser.Address = string.Format("{0} {1}", customer.LegaleRepresentative.StreetAddress, customer.LegaleRepresentative.StreetNumber);

            int zipCode;
            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.ZipCode))
            {
                if (int.TryParse(customer.ContactData.ZipCode, out zipCode))
                    askmeUser.ZipCode = zipCode;
            }
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.ZipCode))
            {
                if (int.TryParse(customer.LegaleRepresentative.ZipCode, out zipCode))
                    askmeUser.ZipCode = zipCode;
            }

            if (askmeUser.ZipCode != null && askmeUser.ZipCode.ToString().Length != 5)
                askmeUser.ZipCode = null;


            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.City))
                askmeUser.City = customer.ContactData.City;
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.City))
                askmeUser.City = customer.LegaleRepresentative.City;

            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.Province))
                askmeUser.Province = customer.ContactData.Province;
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.Province))
                askmeUser.Province = customer.LegaleRepresentative.Province;

            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.FiscalCode))
                askmeUser.FiscalCode = customer.ContactData.FiscalCode;
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.FiscalCode))
                askmeUser.FiscalCode = customer.LegaleRepresentative.FiscalCode;

            if (!string.IsNullOrWhiteSpace(askmeUser.FiscalCode) && askmeUser.FiscalCode.Length > 15)
                askmeUser.FiscalCode = askmeUser.FiscalCode.Substring(0, 15);

            if (customer.ContactData != null && customer.ContactData.PhoneNumber != null && !String.IsNullOrWhiteSpace(customer.ContactData.PhoneNumber.ToString()))
                askmeUser.PhoneNumber = customer.ContactData.PhoneNumber.ToString();
            else if (customer.LegaleRepresentative != null && customer.LegaleRepresentative.PhoneNumber != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.PhoneNumber.ToString()))
                askmeUser.PhoneNumber = customer.LegaleRepresentative.PhoneNumber.ToString();

            if (customer.ContactData != null && customer.ContactData.MobilePhoneNumber != null && !String.IsNullOrWhiteSpace(customer.ContactData.MobilePhoneNumber.ToString()))
                askmeUser.MobileNumber = customer.ContactData.MobilePhoneNumber.ToString();
            else if (customer.LegaleRepresentative != null && customer.LegaleRepresentative.MobilePhoneNumber != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.MobilePhoneNumber.ToString()))
                askmeUser.MobileNumber = customer.LegaleRepresentative.MobilePhoneNumber.ToString();

            if (customer.ContactData != null && customer.ContactData.FaxNumber != null && !String.IsNullOrWhiteSpace(customer.ContactData.FaxNumber.ToString()))
                askmeUser.Fax = customer.ContactData.FaxNumber.ToString();
            else if (customer.LegaleRepresentative != null && customer.LegaleRepresentative.FaxNumber != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.FaxNumber.ToString()))
                askmeUser.Fax = customer.LegaleRepresentative.FaxNumber.ToString();


            return MapAskmeUser(client.AddContact(askmeUser));
        }

        /// <summary>
        /// Add support request to AskMe. If template and notificationParameters are NULL no email is sent and, because AskMe needs 'oggetto' and 'descrizione' paramenter, 
        /// that informations are get from supportRequest.Subject / supportRequest.description
        /// </summary>
        /// <param name="supportRequest"></param>
        /// <param name="askmeUserId"></param>
        /// <param name="customer"></param>
        /// <param name="template"></param>
        /// <param name="notificationParameters"></param>
        /// <returns></returns>
        [Obsolete("ASKME methods are deprecated.")]
        public int AddSupportRequest(DTO.PostSupportRequest supportRequest, int askmeUserId, CustomerInfo customer, NotificationTemplate template = null, IEnumerable<NotificationParameter> notificationParameters = null)
        {
            if (supportRequest.Parameters == null)
                supportRequest.Parameters = new Dictionary<string, string>();
            supportRequest.Parameters.Add("MAILSUBJECT", supportRequest.Subject);                        

            if (customer.ContactData != null && customer.ContactData.PhoneNumber != null && !String.IsNullOrWhiteSpace(customer.ContactData.PhoneNumber.ToString()))
                supportRequest.Parameters.Add("PHONENUMBER", customer.ContactData.PhoneNumber.ToString());
            else if (customer.LegaleRepresentative != null && customer.LegaleRepresentative.PhoneNumber != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.PhoneNumber.ToString()))
                supportRequest.Parameters.Add("PHONENUMBER", customer.LegaleRepresentative.PhoneNumber.ToString());

            string email = null;
            if (customer.ContactData != null && !String.IsNullOrWhiteSpace(customer.ContactData.Email))
            {
                email = customer.ContactData.Email;
                supportRequest.Parameters.Add("EMAIL", customer.ContactData.Email);
            }
            else if (customer.LegaleRepresentative != null && !string.IsNullOrWhiteSpace(customer.LegaleRepresentative.Email))
            {
                email = customer.LegaleRepresentative.Email;
                supportRequest.Parameters.Add("EMAIL", customer.LegaleRepresentative.Email);
            }

            if (string.IsNullOrEmpty(supportRequest.NotificationEmail) && !string.IsNullOrEmpty(email))
                supportRequest.NotificationEmail = email;

            supportRequest.Parameters.Add("CUSTOMERCODE", customer.CustomerCode);
            supportRequest.Parameters.Add("USERNAMES", string.Join(";", customer.Usernames));
            if (String.IsNullOrWhiteSpace(customer.ContactData.BusinessName))
                supportRequest.Parameters.Add("CONTACTNAME", string.Format("{0} {1}", customer.ContactData.FirstName, customer.ContactData.LastName));
            else
                supportRequest.Parameters.Add("CONTACTNAME", customer.ContactData.BusinessName);

            //Prepare mail
            string mailDescription = supportRequest.Description;
            string mailSubject = supportRequest.Subject;
            bool sendMail = false;
            if (template != null && notificationParameters != null)
            {
                sendMail = true;
                mailDescription = template.TemplateContent;
                mailSubject = template.TemplateTitle;
                var stringSectionHelper = new StringSectionHelper("{{{0}={1}}}", "{{/{0}}}");

                //Handle sections
                foreach (var notificationEventParameter in notificationParameters.Where(p => p.ParameterType == NotificationParameterType.Section))
                {
                    var valuesPassed = supportRequest.Parameters
                        .Where(p => p.Key == notificationEventParameter.ParameterName)
                        .Select(p => p.Value)
                        .ToList();

                    mailDescription = stringSectionHelper.BuildSection(mailDescription, notificationEventParameter.ParameterName, valuesPassed);
                }

                foreach (var notificationEventParameter in notificationParameters.Where(p => p.ParameterType != NotificationParameterType.Section))
                {
                    var postNotificationEventParameter = supportRequest.Parameters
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
            }

            var companyId = client.GetCompanyId(ConfigurationManager.AppSettings["Askme.CompanyCode"]);
            var serviceId = client.GetServiceIdByServiceCode(companyId, supportRequest.ServiceCode);
            var parentId = client.GetParentAssetId(companyId, serviceId, supportRequest.ParentCode);
            var requestTypeId = client.GetRequestTypeId(companyId, serviceId, parentId, supportRequest.RequestTypeCode);
            var attributes = client.GetAttributes(serviceId, parentId, requestTypeId, ConfigurationManager.AppSettings["Askme.EventParametrType"]);
            var askmeRequest = new Askme.Models.AskmeAddRequest
            {
                CompanyId = companyId,
                ContactId = askmeUserId,
                Note = mailDescription,
                Description = supportRequest.Description,
                ParentCode = supportRequest.ParentCode,
                PriorityCode = supportRequest.PriorityCode,
                RequestTypeCode = supportRequest.RequestTypeCode,
                ServiceCode = supportRequest.ServiceCode,
                Subject = mailSubject,
                ProductType = supportRequest.ProductType,
                ProductName = supportRequest.ProductName,
                NotificationEmail = supportRequest.NotificationEmail
            };
            
            //AskMe attachments are REQUIRED by AskMe also if empty list
            askmeRequest.Attachments = new List<string>();
            if (supportRequest.Attachments != null)
            {                
                askmeRequest.UploadId = client.GetUploadId();
                foreach (var attachment in supportRequest.Attachments)
                {
                    var askmeAttachment = client.UploadFile(new Askme.Models.AskmeUploadFile
                    {
                        File = attachment.Content,
                        Name = attachment.Name,
                        UploadId = askmeRequest.UploadId
                    });
                    askmeRequest.Attachments.Add(askmeAttachment);
                }
            }

            if (string.IsNullOrWhiteSpace(askmeRequest.Subject))
            {
                askmeRequest.Subject = supportRequest.Subject;
            }

            return client.AddSupportRequest(askmeRequest, attributes, sendMail);
        }

        [Obsolete("ASKME methods are deprecated.")]
        public static MessageCode FormatGeneric(MessageCode messageCode, string message)
        {
            return new MessageCode(messageCode.Code, message, messageCode.MessageType);
        }

        [Obsolete("ASKME methods are deprecated.")]
        private SupportRequestUser MapAskmeUser(Askme.Models.AskmeUser askmeUser)
        {
            return new SupportRequestUser
            {
                Id = askmeUser.Id,
                Name = askmeUser.Name,
                Surname = askmeUser.Surname,
                UserCode = askmeUser.UserCode
            };
        }

        [Obsolete("ASKME methods are deprecated.")]
        public AskmeRequest GetAskmeRequest(string userName, int requestId)
        {
            return client.GetRequest(userName, requestId);
        }

        [Obsolete("ASKME methods are deprecated.")]
        public void PresaInCarico(int askmeRequestId, int userId)
        {
            client.PresaInCarico(askmeRequestId, userId);
        }

        [Obsolete("ASKME methods are deprecated.")]
        public void Sospensione(int askmeRequestId, string nota, string email)
        {
            client.Sospensione(askmeRequestId, nota, email);
        }

        [Obsolete("ASKME methods are deprecated.")]
        public void Sospensione(int askmeRequestId, string email)
        {
            client.Sospensione(askmeRequestId, null, email);
        }

        [Obsolete("ASKME methods are deprecated.")]
        public void Assegnazione(int askmeRequestId, int userId)
        {
            client.Assegnazione(askmeRequestId, userId);
        }

        [Obsolete("ASKME methods are deprecated.")]
        public void Chiusura(int idRichiesta, bool esitoInvioMail, bool esitoChiusuraRichiesta)
        {
            client.Chiusura(idRichiesta, esitoInvioMail, esitoChiusuraRichiesta);
        }
    }
}
