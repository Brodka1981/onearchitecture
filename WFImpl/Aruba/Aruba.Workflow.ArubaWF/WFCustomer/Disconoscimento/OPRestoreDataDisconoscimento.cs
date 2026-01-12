using System.Diagnostics.Eventing.Reader;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Aruba.Business.ReadModel;
using System.Net.Http;
using NTF = Aruba.WebApi.Client.Notifications;
using System.Collections.Generic;
using Aruba.Interfaces.Model;
using System.Web;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using Aruba.ServiceReferences;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPRestoreDataDisconoscimento : OperationBase<RestoreDataDisconoscimentoRequest, RestoreDataDisconoscimentoResponse, NullWorkflowOperationValidator<RestoreDataDisconoscimentoRequest>>
    {
        public OPRestoreDataDisconoscimento(RestoreDataDisconoscimentoRequest parameter) : base(parameter) { }
        public override bool CanRetry { get{ return true; }}
        public override bool CanReverse{ get { return true; }}

        public override void Run(){

            Result = new RestoreDataDisconoscimentoResponse() { };

            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var technoCustModelInterface = new TECHNO_CUST_ModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var custModelInterface = new CUST_ModelInterface(UserContext);

            var modifiedCustomerData = technoCustReadModelInterface.GetCustomerModifiedDataByGuid(Parameter.GuidChange);

            if (modifiedCustomerData.DisconoscimentoJustDone)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_DISCONOSCIMENTO_JUST_DONE);
            }

            if (modifiedCustomerData.DisconoscimentoLinkExpired)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_DISCONOSCIMENTO_LINK_EXPIRED);
            }

            var customerInfo = custReadModelInterface.GetCustomer(null, modifiedCustomerData.CustomerId.ToString());

            if(customerInfo != null)
            {
                //Change data in Anagrafica
                var customerLogin = modifiedCustomerData.LoginChange;
                string phonePrefix = custReadModelInterface.GetPrefixForIsoCode(customerInfo.ContactData?.CountryCode);
                var oldCell = custReadModelInterface.GetPhoneNumberFromString(modifiedCustomerData.OldCell, phonePrefix);
                var customerUpdatedData = GetCustomerInternal(customerInfo, modifiedCustomerData.OldEmail, oldCell);
                var responseUpdate = ExecuteWorkflow<DTO.CustomerInternal>("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFCustomer.WFUpdateCustomer", customerUpdatedData, false);
                if (responseUpdate.Success)
                {
                    //Add in Registry
                    Result.RestoredData = true;

                    try
                    {
                        technoCustModelInterface.InsertAnagraficaDisconoscimentoRegistry(modifiedCustomerData.CustomerId, Parameter.GuidChange, ClientIP, customerLogin, modifiedCustomerData.NewCell, modifiedCustomerData.NewEmail, modifiedCustomerData.OldCell, modifiedCustomerData.OldEmail);
                        Result.InsertInRegistry = true;
                    }
                    catch (Exception ex)
                    {
                        Result.InsertInRegistryError = ex.ToString();
                    }

                    try
                    {
                        //Set new random password
                        var newPassword = PasswordHelper.GetRandomPasswordAruba();
                        var secureStringPassword = new SecureString(newPassword);
                        var requestChangePassword = new DTO.ChangePasswordRequestInternal()
                        {
                            CompanyId = UserContext.CompanyID,
                            UserName = customerLogin,
                            NewPassword = secureStringPassword
                        };
                        var responseChangePassword = ExecuteWorkflow<DTO.ChangePasswordRequestInternal>("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFChangePassword", requestChangePassword, false);

                        if (responseChangePassword.Success)
                        {
                            Result.PassChanged = true;
                        }
                        else
                        {
                            Result.PassChangedError = responseChangePassword.Error != null ? responseChangePassword.Error.Message : responseChangePassword.ResultMessage;
                        }
                    }
                    catch (Exception ex)
                    {
                        Result.PassChangedError = ex.ToString();
                    }

                    try
                    {
                        var serviceManager = new ServiceManager();
                        var loginService = serviceManager.GetLoginService();
                        var requestSendResetMailPassword = new ServiceReferences.LoginService.SendResetPasswordLinkMailRequest()
                        {
                            CustomerEmail = modifiedCustomerData.OldEmail,
                            CustomerId = modifiedCustomerData.CustomerId,
                            GetResetPasswordLinkRequest = new ServiceReferences.LoginService.GetResetPasswordLinkRequest()
                            {
                                ServiceCode = "ARUBA",
                                CompanyID = UserContext.CompanyID,
                                Login = customerLogin,
                                Lang = !string.IsNullOrWhiteSpace(modifiedCustomerData.CommLanguage) ? modifiedCustomerData.CommLanguage : "it",
                                IPRequest = ClientIP,
                                IsSetPassword = false,
                            }
                        };

                        var resultSendResetMailPassword = loginService.SendResetPasswordLinkMail(requestSendResetMailPassword);

                        if (resultSendResetMailPassword.Success)
                        {
                            Result.ResetPassMailSent = true;
                        }
                        else
                        {
                            Result.ResetPassMailSentError = resultSendResetMailPassword.ExceptionInfo != null && !string.IsNullOrWhiteSpace(resultSendResetMailPassword.ExceptionInfo.Message) ? resultSendResetMailPassword.ExceptionInfo.Message : resultSendResetMailPassword.ResultMessage;
                        }
                    }
                    catch (Exception ex)
                    {
                        Result.ResetPassMailSentError = ex.ToString();
                    }

                    try
                    {
                        InvalidateAllUserSessionKeyCloak(customerLogin);
                        Result.InvalidateKeycloakSessions = true;
                    }
                    catch (Exception ex)
                    {
                        Result.InvalidateKeycloakSessionsError = ex.ToString();
                    }

                }
                else
                {
                    Result.RestoredDataError = responseUpdate.Error.ToString();
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_DISCONOSCIMENTO_RESTORE_DATA_FAILED.AddPar(responseUpdate.Error));
                }
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_DISCONOSCIMENTO_CUSTOMER_NOT_FOUND);
            }

        }

        public override void Reverse()
        {
        }

        private CustomerInternal GetCustomerInternal(CustomerInfo customer, string email, RM.PhoneNumber cell )
        {
            var internalCustomerEntity = new DTO.CustomerInternal()
            {
                IsInternalProcedure = true,
                CompanyCode = customer.CompanyCode,
                CustomerCode = customer.CustomerCode,
                BrandCode = customer.BrandCode,
                ContactData = new CustomerContactData()
                {
                    SubjectLegalTypeID = (int)customer.ContactData.SubjectLegalTypeID,
                    CertifiedEmail = customer.ContactData.CertifiedEmail,
                    City = customer.ContactData.City,
                    CityCode = customer.ContactData.CityCode,
                    CountryCode = customer.ContactData.CountryCode,
                    BirthDate = customer.ContactData.BirthDate != null ? customer.ContactData.BirthDate.GetValueOrDefault() : new DateTime(1800,1,1),
                    BirthCity = customer.ContactData.BirthCity,
                    BirthCityCode = customer.ContactData.BirthCityCode,
                    BirthCountryCode = customer.ContactData.BirthCountryCode,
                    BirthProvince = customer.ContactData.BirthProvince,
                    BirthProvinceCode = customer.ContactData.BirthProvinceCode,
                    BusinessName = customer.ContactData.BusinessName,
                    FirstName = customer.ContactData.FirstName,
                    LastName = customer.ContactData.LastName,
                    VatNumber2 = customer.ContactData.VatNumber2,
                    DocumentTypeID = customer.ContactData.DocumentTypeID ?? 0,
                    Email = email,
                    Facebook = customer.ContactData.Facebook,
                    FaxNumber = customer.ContactData.FaxNumber != null ? new DTO.PhoneNumber() { Number = customer.ContactData.FaxNumber.Number, Prefix = customer.ContactData.FaxNumber.Prefix } : new DTO.PhoneNumber(),
                    Gender = customer.ContactData.Gender,
                    IdentificationDocumentCertificationAuthority = customer.ContactData.IdentificationDocumentCertificationAuthority,
                    IdentificationDocumentNumber = customer.ContactData.IdentificationDocumentNumber,
                    IdentificationDocumentValidFromDate = customer.ContactData.IdentificationDocumentValidFromDate,
                    MobilePhoneNumber = cell != null ? new DTO.PhoneNumber() { Number = cell.Number, Prefix = cell.Prefix } : new DTO.PhoneNumber(),
                    PhoneNumber = customer.ContactData.PhoneNumber != null ? new DTO.PhoneNumber() { Number = customer.ContactData.PhoneNumber.Number, Prefix = customer.ContactData.PhoneNumber.Prefix } : new DTO.PhoneNumber(),
                    Province = customer.ContactData.Province,
                    ProvinceCode = customer.ContactData.ProvinceCode,
                    SecondaryEmail = customer.ContactData.SecondaryEmail,
                    Skype = customer.ContactData.Skype,
                    StreetAddress = customer.ContactData.StreetAddress,
                    StreetNumber = customer.ContactData.StreetNumber,
                    Twitter = customer.ContactData.Twitter,
                    ZipCode = customer.ContactData.ZipCode,
                    FiscalCode = customer.ContactData.FiscalCode,
                    VatNumber1 = customer.ContactData.VatNumber1
                }
            };
            internalCustomerEntity.CommLanguage = customer.CommLanguage;
            internalCustomerEntity.RequestAppName = Parameter.RequestApp;
            internalCustomerEntity.RequestDevice = Parameter.RequestDevice;

            return internalCustomerEntity;
        }

        private void InvalidateAllUserSessionKeyCloak(string login)
        {
            var url = ConfigurationManager.AppSettings["KafkaServiceUrl"];
            var kafkaSslCaLocation = ConfigurationManager.AppSettings["KafkaSslCaLocation"];
            var kafkaSslCertificateLocation = ConfigurationManager.AppSettings["KafkaSslCertificateLocation"];
            var kafkaSslKeyLocation = ConfigurationManager.AppSettings["KafkaSslKeyLocation"];

            var conf = new Confluent.Kafka.ProducerConfig
            {
                BootstrapServers = url,
                SecurityProtocol = Confluent.Kafka.SecurityProtocol.Ssl,
                SslCaLocation = kafkaSslCaLocation,
                SslCertificateLocation = kafkaSslCertificateLocation,
                SslKeyLocation = kafkaSslKeyLocation
            };

            var _kafkaProducer = new Confluent.Kafka.ProducerBuilder<Confluent.Kafka.Null, string>(conf);

            var jsonObject = new Newtonsoft.Json.Linq.JObject();
            jsonObject.Add("eventtype", "resetpwd");
            jsonObject.Add("username", login);
            jsonObject.Add("timestamp", DateTime.Now.ToString("yyyyMMddHHmmssffff"));
            string errorProducer = null;

            using (var producer = _kafkaProducer
            .SetErrorHandler((prod, error) =>
            {
                errorProducer += error.Reason;
            })
            .Build())
            {
                producer.Produce("serviceoperation", new Confluent.Kafka.Message<Confluent.Kafka.Null, string> { Value = jsonObject.ToString() });
            }

            if (!string.IsNullOrWhiteSpace(errorProducer))
            {
                throw new Exception("ERROR: " + errorProducer);
            }
        }

    }
}