using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common
{
    public class RequestChangeDataNoAuthUtils
    {

        ProcedureInterne_ModelInterface _procedureInterneModelInterface = null;

        public RequestChangeDataNoAuthUtils(ProcedureInterne_ModelInterface procedureInterneModelInterface)
        {
            _procedureInterneModelInterface = procedureInterneModelInterface;
        }

        public void UploadInDocFly(RequestChangeDataNoAuthDetail requestDetail, bool ignoreAttachmentExists = false, string pdaId = null, string pdvId = null)
        {
            try
            {
                if (requestDetail.Attachments == null || !requestDetail.Attachments.Any())
                {
                    if (ignoreAttachmentExists)
                    {
                        return;
                    }
                    else
                    {
                        throw new Exception("Attachments not found");
                    }
                }

                string username = null;
                if (requestDetail.RequestType == Business.ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin)
                {
                    username = requestDetail.Customers.FirstOrDefault().Logins.FirstOrDefault().Login;
                }
                else
                {
                    username = string.IsNullOrEmpty(requestDetail.PEC) ? requestDetail.UserName : requestDetail.PEC;
                }

                var docFlyContiguration = GetDocFlyChangeDataNoAuthConfiguration(requestDetail.RequestType);

                var personType = DocFlyGenericDocumentConfigurationPersonType.Individual;
                if (requestDetail.UserType.HasValue && requestDetail.UserType.Value != Business.ReadModel.Enums.RequestChangeDataNoAuthUserType.Private)
                {
                    personType = DocFlyGenericDocumentConfigurationPersonType.LegalPerson;
                }

                var fileContents = requestDetail.Attachments.ToDictionary(
                    a => a.IdAttachment,
                    a => string.IsNullOrEmpty(a.IdObjectStorage)
                        ? GetAttachmentClearContent(a)
                        : GetAttachmentSharedeObjectStorage(a.IdObjectStorage)
                );

                var docFlyDocumentConfiguration = new Interfaces.Helpers.DocFlyGenericDocumentConfiguration()
                {
                    DocumentClass = docFlyContiguration.DocClass,
                    BusinessName = requestDetail.BusinessName,
                    DocumentType = "documento di riconoscimento",
                    FirstName = requestDetail.FirstName,
                    LastName = requestDetail.LastName,
                    FiscalCode = requestDetail.FiscalCode,
                    UserName = username,
                    VatNumber = requestDetail.VatNumber,
                    DocumentNumber = requestDetail.PracticeId,
                    DocumentExpireDate = DateTime.Now.AddYears(1),
                    PersonType = personType,
                    Files = requestDetail.Attachments.Select(a => new Interfaces.Helpers.DocFlyGenericDocumentFile()
                    {
                        FileName = a.Name,
                        FileContent = fileContents[a.IdAttachment]
                    }).ToList()
                };

                var docFlyDocument = new Interfaces.Helpers.DocFlyGenericDocument();
                if (!string.IsNullOrEmpty(pdaId) && !string.IsNullOrEmpty(pdvId))
                {
                    docFlyDocument.Create(docFlyDocumentConfiguration, pdaId, pdvId);
                }
                else
                {
                    docFlyDocument.Create(docFlyDocumentConfiguration);
                }

                var docFlyHelper = GetDocFlyChangeDataNoAuthHelperInstance(docFlyContiguration);

                //Temporary disabled.
                //var result = docFlyHelper.UploadDocument(docFlyDocument.PdaId, "IPDV-generated.xml", docFlyDocument.Serialize());

                var result = new DocFlyGenericResult()
                {
                    ResponseStatus = DocFlyGenericResponseStatus.Success
                };

                if (result.ResponseStatus == Interfaces.Helpers.DocFlyGenericResponseStatus.Success)
                {
                    foreach (var attachment in requestDetail.Attachments)
                    {
                        //Temporary disabled.
                        //var res = docFlyHelper.UploadDocument(docFlyDocument.PdaId, attachment.Name, fileContents[attachment.IdAttachment]);

                        var res = new DocFlyGenericResult()
                        {
                            ResponseStatus = DocFlyGenericResponseStatus.Success
                        };

                        string pdaIdNotUploaded = $"NO_{docFlyDocument.PdaId}";

                        if (res.ResponseStatus == Interfaces.Helpers.DocFlyGenericResponseStatus.Success)
                        {
                            _procedureInterneModelInterface.RequestChangeDataNoAuth_UpdateRequestAttachment(requestDetail.RequestId, attachment.Name, attachment.PathShare, pdaIdNotUploaded, null, attachment.IdObjectStorage);
                        }
                        else
                        {
                            throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_DOCFLY_UPLOAD_PDA.AddPar(res.ErrorMessage));
                        }
                    }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_DOCFLY_UPLOAD_IPDV.AddPar(result.ErrorMessage));
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_UPLOAD_DOCFLY_ATTACHMENTS.AddPar(ex.ToString()));
            }
        }

        private ChangeDataNoAuthDocFlyConfiguration GetDocFlyChangeDataNoAuthConfiguration(Business.ReadModel.Enums.RequestChangeDataNoAuthType requestType)
        {

            string serviceType = string.Empty;
            switch (requestType)
            {
                case Business.ReadModel.Enums.RequestChangeDataNoAuthType.ArubaLogin:
                    serviceType = "Aruba";
                    break;
                case Business.ReadModel.Enums.RequestChangeDataNoAuthType.PECConsumer:
                case Business.ReadModel.Enums.RequestChangeDataNoAuthType.PECPartner:
                case Business.ReadModel.Enums.RequestChangeDataNoAuthType.PecActalis:
                    serviceType = "PEC";
                    break;
                case Business.ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Consumer:
                case Business.ReadModel.Enums.RequestChangeDataNoAuthType.Supervisore360Partner:
                    serviceType = "Supervisore360";
                    break;
                default:
                    break;
            }


            return new ChangeDataNoAuthDocFlyConfiguration()
            {
                ApiUrl = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".ApiUrl"],
                RequestTimeoutSec = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".RequestTimeoutSec"].ToIntNull(),
                ServiceUsername = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".ServiceUsername"],
                ServicePassword = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".ServicePassword"],
                Owner = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".Owner"],
                DocClass = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".DocClass"],
                Prod = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly." + serviceType + ".Prod"]
            };


        }

        public Interfaces.Helpers.DocFlyGenericProcessingHelper GetDocFlyChangeDataNoAuthHelperInstance(Business.ReadModel.Enums.RequestChangeDataNoAuthType requestType)
        {
            var docFlyContiguration = GetDocFlyChangeDataNoAuthConfiguration(requestType);
            return new Interfaces.Helpers.DocFlyGenericProcessingHelper(docFlyContiguration.ApiUrl, docFlyContiguration.RequestTimeoutSec, docFlyContiguration.ServiceUsername, docFlyContiguration.ServicePassword, docFlyContiguration.Owner, docFlyContiguration.Prod);
        }

        public Interfaces.Helpers.DocFlyGenericProcessingHelper GetDocFlyChangeDataNoAuthHelperInstance(ChangeDataNoAuthDocFlyConfiguration docFlyContiguration)
        {
            return new Interfaces.Helpers.DocFlyGenericProcessingHelper(docFlyContiguration.ApiUrl, docFlyContiguration.RequestTimeoutSec, docFlyContiguration.ServiceUsername, docFlyContiguration.ServicePassword, docFlyContiguration.Owner, docFlyContiguration.Prod);
        }

        private byte[] GetAttachmentClearContent(Business.ReadModel.RequestChangeDataNoAuthAttachment attachment)
        {

            var cryptedContent = File.ReadAllBytes(attachment.PathShare);
            var clearContent = new SecureBinary(cryptedContent, true);
            return clearContent.GetClearValue();
        }
        private byte[] GetAttachmentSharedeObjectStorage(string requestId)
        {

            string keyCloakApiUrlBase = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ApiBaseUrl");
            string keyCloakClientId = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ClientId");
            string keyCloakClientSecret = ConfigurationManager.AppSettings.Get("SharedObjectStorage.KeyCloak.ClientSecret");
            string sosApiUrlBase = ConfigurationManager.AppSettings.Get("SharedObjectStorage.ApiBaseUrl");
            string tenantName = ConfigurationManager.AppSettings.Get("SharedObjectStorage.tenant-name");


            try
            {
                var keyCloackInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);
                var accessToken = keyCloackInterface.GetAccessToken();

                var model = new SharedObjectStorageInterface(sosApiUrlBase, accessToken, tenantName);
                return model.GetStorageObjectAsync(requestId);
            }
            catch (WorkflowOperationException ex)
            {
                throw ex;
            }

        }

        public string GetOldMailAndSetPecCoreContacts(string pec, string email, string mobilePhoneNumber)
        {
            try
            {
                string pecCoreApiUrlBase = ConfigurationManager.AppSettings["RequestDataNoAuth.PECCore.ApiBaseUrl"];
                string keyCloakApiUrlBase = ConfigurationManager.AppSettings["RequestDataNoAuth.KeyCloak.ApiBaseUrl"];
                string keyCloakClientId = ConfigurationManager.AppSettings["RequestDataNoAuth.KeyCloak.ClientId"];
                string keyCloakClientSecret = ConfigurationManager.AppSettings["RequestDataNoAuth.KeyCloak.ClientSecret"];
                string keyCloakUsername = ConfigurationManager.AppSettings["RequestDataNoAuth.KeyCloak.UserName"];
                string keyCloakPassword = ConfigurationManager.AppSettings["RequestDataNoAuth.KeyCloak.Password"];
                var keykloakInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);

                var access_token = keykloakInterface.GetAccessToken();
                if (access_token != null)
                {
                    var pecCoreInterface = new PECCoreInterface(pecCoreApiUrlBase, access_token);
                    string oldMail = "";

                    // Recuperare la mail con vecchio get
                    var resultGetContact = pecCoreInterface.GetContact(pec);
                    if (resultGetContact != null)
                        if (resultGetContact.data != null)
                            oldMail = resultGetContact.data.mail;

                    if ((email != null && email != "") || (mobilePhoneNumber != null && mobilePhoneNumber != ""))
                    {
                        if (email == "" || String.IsNullOrEmpty(email))
                            email = null;
                        var resultSetContact = pecCoreInterface.SetContact(new PECCoreSetContactRequest()
                        {
                            mail = email,
                            mobile = mobilePhoneNumber,
                            username = pec
                        });

                        if (resultSetContact != null)
                        {
                            if (resultSetContact.errors != null && resultSetContact.errors.Any())
                            {
                                throw new Exception(string.Join(",", resultSetContact.errors.Select(e => e.ToString())));
                            }
                            else
                            {
                                return oldMail;
                            }
                        }
                    }
                    return oldMail;
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_GET_AND_SET_PEC_CONTACT.AddPar(ex.ToString()));
            }

            return null;
        }

        public string SetSupervisore360Contacts(string username, string email, string mobilePhoneNumber)
        {
            try
            {
                string supervisore360ApiUrlBase = ConfigurationManager.AppSettings["RequestDataNoAuth.Supervisore360.ApiBaseUrl"];
                string keyCloakApiUrlBase = ConfigurationManager.AppSettings["RequestDataNoAuth.Supervisore360.KeyCloak.ApiBaseUrl"];
                string keyCloakClientId = ConfigurationManager.AppSettings["RequestDataNoAuth.Supervisore360.KeyCloak.ClientId"];
                string keyCloakClientSecret = ConfigurationManager.AppSettings["RequestDataNoAuth.Supervisore360.KeyCloak.ClientSecret"];

                var keykloakInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);

                var access_token = keykloakInterface.GetAccessToken();
                if (access_token != null)
                {
                    var supervisore360Interface = new Supervisore360Interface(supervisore360ApiUrlBase, access_token);
                    string oldMail = "";

                    // Recuperare la mail con vecchio get
                    var resultGetContact = supervisore360Interface.GetContact(username);

                    if (resultGetContact != null)
                        oldMail = resultGetContact.email;

                    var resultSetContact = supervisore360Interface.SetContact(new Supervisore360SetContactRequest
                    {
                        email = email,
                        mobileNumber = mobilePhoneNumber,
                        userId = resultGetContact.userId
                    });


                    if (resultSetContact != null)
                    {
                        if (resultSetContact.errors != null && resultSetContact.errors.Any())
                        {
                            throw new Exception(string.Join(",", resultSetContact.errors.Select(e => e.ToString())));
                        }
                        else
                        {
                            return oldMail;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_GET_AND_SET_SUPERVISORE360_CONTACT.AddPar(ex.ToString()));
            }

            return null;
        }

        public void InsertPECNote(string pec, string note, string operatorMod)
        {
            Task.Factory.StartNew(() => {

                try
                {
                    var serviceManager = new ServiceManager();
                    var pecService = serviceManager.GetPECService();
                    var resultGetPecMailBoxByMailBoxName = pecService.GetPecMailBoxByMailBoxName(pec);
                    if (resultGetPecMailBoxByMailBoxName.Success && resultGetPecMailBoxByMailBoxName.Value != null && resultGetPecMailBoxByMailBoxName.Value.Any())
                    {
                        var idCasella = resultGetPecMailBoxByMailBoxName.Value.FirstOrDefault().IDArubaPecCasella;

                        if (idCasella > 0)
                        {
                            pecService.InsertPecNote(idCasella, note, operatorMod, false);
                        }
                    }
                }
                catch { }

            });

        }

        public string GetOldMailAndUpdatePECConsumerContacts(string pec, string email, string mobilePhoneNumber, string username, string ipAddress)
        {
            try
            {
                var serviceManager = new ServiceManager();
                var pecService = serviceManager.GetPECService();
                var resultGetPecMailBoxByMailBoxName = pecService.GetPecMailBoxByMailBoxName(pec);
                if (resultGetPecMailBoxByMailBoxName.Success && resultGetPecMailBoxByMailBoxName.Value != null && resultGetPecMailBoxByMailBoxName.Value.Any())
                {
                    var idCasella = resultGetPecMailBoxByMailBoxName.Value.FirstOrDefault().IDArubaPecCasella;

                    if (idCasella > 0)
                    {
                        var actualOwnerData = pecService.GetOwnerData(idCasella);

                        if (actualOwnerData.Success)
                        {
                            var actualEMail = actualOwnerData.Value.Email;
                            var result = pecService.UpdateOwnerContactData(idCasella, email, mobilePhoneNumber, new ServiceReferences.PEC_FWServiceReference.LogonInfo()
                            {
                                IP = ipAddress,
                                Username = username
                            });
                            return actualEMail;
                        }
                        else
                        {
                            throw new Exception(string.Format("GetOwnerData MailBox {0} - Error: ", pec, actualOwnerData.ResultMessage));
                        }
                    }
                    else
                    {
                        throw new Exception(string.Format("GetPecMailBoxByMailBoxName MailBox {0} - MailBoxId not found", pec));
                    }
                }
                else
                {
                    throw new Exception(string.Format("GetPecMailBoxByMailBoxName MailBox {0} - Error: {1}", pec, resultGetPecMailBoxByMailBoxName.ResultMessage));
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_GET_AND_SET_PEC_CONTACT_CONSUMER.AddPar(ex.ToString()));
            }

        }

        public class ChangeDataNoAuthDocFlyConfiguration
        {
            public string ApiUrl { get; set; }
            public int? RequestTimeoutSec { get; set; }
            public string ServiceUsername { get; set; }
            public string ServicePassword { get; set; }
            public string Owner { get; set; }
            public string DocClass { get; set; }
            public string Prod { get; set; }
        }
    }
}
