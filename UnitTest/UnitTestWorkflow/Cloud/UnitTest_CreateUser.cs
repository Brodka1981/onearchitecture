using Aruba;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_CreateUser : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void CreateCloudUserFromLogin()
        {
            //Test for create a Cloud User from login without orders

            var login = "10764762@aruba.it";
            var tresholdCredit = 5;
            var overdraft = 1000;
            var languageCode = "it";
            var currency = "EUR";
            int? cloudCompanyID = 1;
            int? cloudParentCompanyID = null;
            int? profile = null;

            var tableNameLink = "CloudComputing"; //ConfigurationManager.AppSettings["Cloud.TableNameLink"];


            var userContext = GetUserContext(DefaultCompanyCode, login);

            var commReadModelInterface = new COMM_ReadModelInterface(userContext);
            var custReadModelInterface = new CUST_ReadModelInterface(userContext);
            var modelInterface = new TECHNO_CLOUD_ModelInterface(userContext);
            var technoCommModelInterface = new TECHNO_COMM_ModelInterface(userContext);


            var loginID = commReadModelInterface.GetIDLoginByLogin(login);

            var customer = custReadModelInterface.GetCustomer(login, null);
            var IDAnagrafica = int.Parse(customer.CustomerCode);

            var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(IDAnagrafica);


            int cloudComputingId;


            using (var transation = new TransactionScope())
            {
                // ----------------------------------------------------------------------------
                // --------------------Cloud Computing-----------------------------------------
                // ----------------------------------------------------------------------------

                // FirstOrder
                var cloudComputingToInsert = new DTO.CloudComputing();
                cloudComputingToInsert.IDLogin = loginID;
                cloudComputingToInsert.ServiceState = CloudServiceState.InActivation;
                cloudComputingToInsert.ThresholdAlertSMS = tresholdCredit;
                cloudComputingToInsert.LanguageCode = languageCode;
                cloudComputingToInsert.SMSAlert = false;
                cloudComputingToInsert.CompanyID = cloudCompanyID;
                cloudComputingToInsert.ParentCompanyID = cloudParentCompanyID;

                //// set FriendCode data
                //if (friendCodeId.HasValue)
                //{
                //    cloudComputingToInsert.FriendCodeID = friendCodeId;
                //    cloudComputingToInsert.GeneratedFriendCoupon = false;
                //}

                cloudComputingToInsert.UserType = CloudComputingUserType.User;

                cloudComputingId = modelInterface.InsertCloudComputing(cloudComputingToInsert);




                //----------------------------------------------------------------------------
                //---------------Billing and Owner Data---------------------------------------
                //----------------------------------------------------------------------------
                //Insert Invoice data
                var billingDataId = 0;
                DTO.ServiceBillingData billingData = null;
                //if (Parameter.ResellerOwnerData != null)
                //{
                //    billingData = new DTO.ServiceBillingData
                //    {
                //        VatNumber = Parameter.ResellerOwnerData.VatNumber,
                //        Address = Parameter.ResellerOwnerData.Address,
                //        City = Parameter.ResellerOwnerData.City,
                //        Country = Parameter.ResellerOwnerData.Country,
                //        CustomerId = Parameter.CustomerID,
                //        Email = Parameter.ResellerOwnerData.Email,
                //        DocumentNumber = Parameter.ResellerOwnerData.DocumentNumber,
                //        FaxNumber = Parameter.ResellerOwnerData.FaxNumber,
                //        FiscalCode = Parameter.ResellerOwnerData.FiscalCode,
                //        Name = Parameter.ResellerOwnerData.Name,
                //        PhoneNumber = Parameter.ResellerOwnerData.Name,
                //        Province = Parameter.ResellerOwnerData.Province,
                //        Surname = Parameter.ResellerOwnerData.Surname,
                //        UserTypeIdIn = Parameter.ResellerOwnerData.UserTypeIdIn,
                //        ZipCode = Parameter.ResellerOwnerData.ZipCode
                //    };
                //}
                //else
                //{
                billingData = CloudHelper.ConvertAnagraphicDataToBillingData(anagraphicData);
                //}

                var retBillingData = technoCommModelInterface.InsertServiceBillingData(billingData);
                if (retBillingData.ReturnValue > 0)
                {
                    billingDataId = retBillingData.ReturnValue;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_BILLING_DATA_INSERT_FAILED.AddPar(retBillingData.DescErrore));
                }

                //Insert Owner data
                var ownerDataId = 0;
                DTO.ServiceOwnerData ownerData = null;
                //if (Parameter.ResellerOwnerData != null)
                //{
                //    ownerData = Parameter.ResellerOwnerData;
                //}
                //else
                //{
                ownerData = CloudHelper.ConvertAnagraphicDataToOwnerData(anagraphicData);
                //}
                var retOwnerData = technoCommModelInterface.InsertServiceOwnerData(ownerData);
                if (retOwnerData.ReturnValue > 0)
                {
                    ownerDataId = retOwnerData.ReturnValue;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_OWNER_DATA_INSERT_FAILED.AddPar(retOwnerData.DescErrore));
                }

                //Insert correlation
                var correlationServiceData = new DTO.CorrelationServiceData()
                {
                    ServiceBillingDataId = billingDataId,
                    ServiceOwnerDataId = ownerDataId,
                    ServiceTabId = cloudComputingId,
                    ServiceTabName = tableNameLink
                };
                var retCorrelationServiceData = technoCommModelInterface.InsertCorrelationServiceData(correlationServiceData);

                if (retCorrelationServiceData.ReturnValue <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CORRELATION_SERVICE_DATA_INSERT_FAILED.AddPar(retCorrelationServiceData.DescErrore));
                }


                //----------------------------------------------------------------------------
                //--------------------------Complete transaction------------------------------
                //----------------------------------------------------------------------------
                transation.Complete();
            }


            var createdUser = modelInterface.CreateCloudUser(login, tresholdCredit, languageCode, currency, cloudCompanyID.Value, profile);

            modelInterface.SaveUserContacts(createdUser.ID, CloudContactType.Email, anagraphicData.Anagrafica.Email, cloudCompanyID);
            modelInterface.SaveUserContacts(createdUser.ID, CloudContactType.MobileNumber, anagraphicData.Anagrafica.Telefono, cloudCompanyID);

            //IF companyID does not have a value it will not be changed in the database
            modelInterface.SetCloudServiceStatus(cloudComputingId, (int)CloudServiceState.Active, createdUser.ID, cloudCompanyID);


            var serviceManager = new Aruba.ServiceReferences.ServiceManager();

            using (var wsAdmin = serviceManager.GetWsAdminServiceByCompany(cloudCompanyID.Value))
            {
                var result = wsAdmin.UpdateOverdraftForUserId(createdUser.ID, overdraft);
                Assert.IsTrue(result.Success, result.ResultMessage);
            }
        }
    }
}
