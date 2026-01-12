using System;
using System.Linq;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.DTO.ExternalServices.Request.Exentrica;
using Aruba.Business.DTO.ExternalServices.Response.Excentrica;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.Workflow.ESecurity.Spid;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order;
using Aruba.Business.ReadModel.COMM;

/*** appunti 
select * from Services where ServiceID = 2157923 or ParentServiceID = 2157923
select * from Services where ServiceID = 2211591 or ParentServiceID = 2211591
select * from Services where ServiceID = 2158202 or ParentServiceID = 2158202
select * from Services where ServiceID = 2158184 or ParentServiceID = 2158184
***/

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFDeleteSpidServicecs
    /// </summary>
    [TestClass]
    public class UnitTest_WFDeleteSpidServicecs : UnitTest_Workflow_Base
    {
        public UnitTest_WFDeleteSpidServicecs()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        #region Additional test attributes
        //
        // You can use the following additional attributes as you write your tests:
        //
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Use TestInitialize to run code before running each test 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void WFTestDeleteSpidService()
        {
            //Prepare request
            DeleteSpidServiceRequest req = new DeleteSpidServiceRequest() { ServiceID = 2213575 };

            var messageBReq = GetMessageBrokerRequest(req);
            var workflow = new WFDeleteSpidService(messageBReq);

            //Run workflow
            workflow.Run();

            //Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not successfull: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WF_OPDeleteSpidService()
        {            
            ISpidBusinessLayer bl = new FakeSpidbusinessLayer();

            ISpidProvisioningProvider provider = new FakeExentricaSpidProvider();

            var resultop = new OPDeleteSpidService(bl, provider, new DeleteSpidServiceRequest() { ServiceID = 2213545 });

            //Run workflow
            resultop.Run();

            //Test result
            Assert.IsTrue(resultop.IsSuccess);
            Assert.IsNotNull(resultop.Result);
            Assert.AreEqual(2158185, resultop.Result.ServiceID);
        }

        [TestMethod]
        public void WF_OPDeleteDeliverySpidService_OK()
        {
            ISpidBusinessLayer bl = new FakeSpidbusinessLayer();

            var resultop = new OPDeleteDeliverySpidService(bl, new DeleteSpidServiceRequest() { ServiceID = 2158185 });

            //Run workflow
            resultop.Run();

            //Test result
            Assert.IsTrue(resultop.IsSuccess);
            Assert.IsNotNull(resultop.Result);
            Assert.IsTrue(resultop.Result.DeleteDeliveryService.Any());

            var t = resultop.Result.DeleteDeliveryService.First();
            Assert.AreEqual(2158185, t.ServiceID);
            Assert.AreEqual(true, t.Success);

        }

        [TestMethod]
        public void WF_OPDeleteDeliverySpidService_SERVICE_NOT_FOUND()
        {
            ISpidBusinessLayer bl = new FakeSpidbusinessLayer();

            var resultop = new OPDeleteDeliverySpidService(bl, new DeleteSpidServiceRequest() { ServiceID = 2158185 });

            //Run workflow
            resultop.Run();

            //Test result
            Assert.IsFalse(resultop.IsSuccess);
        }
    }

    public class FakeSpidbusinessLayer : ISpidBusinessLayer
    {
        public void BeginDeliveryModelTran()
        {
            throw new NotImplementedException();
        }

        public void BeginPaymentModelTran()
        {
            throw new NotImplementedException();
        }

        public void BeginTechnoModelTran()
        {
            throw new NotImplementedException();
        }

        public bool ChangeIdentificationType(int serviceId, string newIdentificationTypeCode, out int errorCode, out string errorMessage)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.ReadModel.SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> CheckRenewService(Aruba.Business.ReadModel.SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item, Aruba.Business.ReadModel.RenewLockingCondition condition)
        {
            throw new NotImplementedException();
        }

        public void CheckSpidImportData(PostImportSpidServiceRequest ImportRequest)
        {
            throw new NotImplementedException();
        }

        public void CommitDeliveryModelTran()
        {
            throw new NotImplementedException();
        }

        public void CommitPaymentModelTran()
        {
            throw new NotImplementedException();
        }

        public void CommitTechnoModelTran()
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.ReadModel.Enums.SubjectLegalType ConvertToSubjectLegalType(int type)
        {
            throw new NotImplementedException();
        }

        public List<UpdateSpidServiceDataRequest> CreateRequestToUpdate(UpdateSpidDataRequest request)
        {
            throw new NotImplementedException();
        }

        public bool DeleteSpidServices(int SpidServiceID, out int errorCode, out string errorMessage)
        {
            throw new NotImplementedException();
        }

        public bool ExistOrderNotPayed(IEnumerable<int> orderIdList)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Aruba.Business.ReadModel.ConventionData> GetConventionData(string ConventionCode, DateTime? ValidInDate)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ConventionPayerType> GetConventionPayerTypes(int conventionPayerTypeID)
        {
            throw new NotImplementedException();
        }

        public SpidStatesForPAT GetCredentialPATState(AidpCredentialStates state)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.ReadModel.DeliveryServiceOrder GetDeliveryServiceOrder(int orderId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<OrderToPay> GetEsecurityOrdersToPay(int technorailArticle, DateTime fromDate)
        {
            throw new NotImplementedException();
        }

        public string GetExentricaDeVisuTypeActivationLinkParameter(AidpRecognitionType identification)
        {
            throw new NotImplementedException();
        }

        public string GetIdentificationLabel(AidpRecognitionType identification)
        {
            throw new NotImplementedException();
        }

        public AidpRecognitionType GetIdentificationType(int idIdentification)
        {
            throw new NotImplementedException();
        }

        public AidpRecognitionType GetIdentificationType(string identification)
        {
            throw new NotImplementedException();
        }

        public SpidStatesForPAT GetIdentityPATState(AidpIdentityStates state)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.ReadModel.DeliveryServiceOrder GetOrdersByMultiOrderId(string idMultiOrder)
        {
            throw new NotImplementedException();
        }

        public List<Aruba.Business.ReadModel.SpidShipmentOrderDetails> GetRequestedSpidShipment(SpidShipmentFilterPIRequest input)
        {
            throw new NotImplementedException();
        }

        public string GetSpidAdminPanelLink(string buildTokenLink, string adminPanelLink)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Aruba.Business.ReadModel.GetSpidServiceResult> GetSpidChildServices(int parentServiceID, bool includeDeleted = false)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.ReadModel.GetSpidCustomerDataByIdentityIdResult GetSpidCustomerDataByIdentityId(string identityID)
        {
            throw new NotImplementedException();
        }

        public SpidDevisuType GetSpidDevisuType(int idIdentification)
        {
            throw new NotImplementedException();
        }

        public SpidDevisuType GetSpidIdentificationTypeFromParentServiceID(int serviceID)
        {
            throw new NotImplementedException();
        }

        public string GetSpidIdentityIdFromServiceId(int serviceId)
        {
            throw new NotImplementedException();
        }

        public List<GetSpidInfoByFiscalCodeResult> GetSpidInfoByFiscalCode(string fiscalCode)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Aruba.Business.ReadModel.GetSpidL3ServiceResult> GetSpidL3ServiceDetails(int idCustomer)
        {
            throw new NotImplementedException();
        }

        public List<Aruba.Business.ReadModel.SPIDOrderNotDelivered> GetSpidOrderNotDelivered()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Aruba.Business.ReadModel.GetSpidOtpServiceResult> GetSpidOtpServiceDetails(int idCustomer)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.ReadModel.RenewLockingCondition GetSpidRenewLockingConditions(int serviceId, int? articleSpid, Spid spid)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.ReadModel.GetSpidServiceDetailResult GetSpidServiceDetail(int serviceId)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.ReadModel.GetSpidIdentityServiceResult GetSpidServiceDetails(int idCustomer)
        {
            throw new NotImplementedException();
        }

        public List<Aruba.Business.ReadModel.SpidServiceData> GetSpidServiceFromCustomerId(int? idCustomer)
        {
            throw new NotImplementedException();
        }

        public List<Aruba.Business.ReadModel.GetSpidServiceDetailResult> GetSpidServicesByCustomer(int customerId)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.ReadModel.Enums.SubjectLegalType GetSubjectLegalTypeID(SubjectLegalTypeRequest request)
        {
            throw new NotImplementedException();
        }

        public List<int> GetUnpaidOrderForServiceIDs(List<int> services)
        {
            throw new NotImplementedException();
        }

        public void RollBackDeliveryModelTran()
        {
            throw new NotImplementedException();
        }

        public void RollBackPaymentModelTran()
        {
            throw new NotImplementedException();
        }

        public void RollBackTechnoModelTran()
        {
            throw new NotImplementedException();
        }

        public int SetArubaPayment(ArubaPayment input)
        {
            throw new NotImplementedException();
        }

        public void SetOrdersBilled(IEnumerable<int> ordersToSetPaymentID, int paymentID)
        {
            throw new NotImplementedException();
        }

        public ServiceStatus ToArubaDeliveryCredentialStateID(ServiceStatus actualState, SpidCredentialType credentialType, AidpCredentialStates newState)
        {
            throw new NotImplementedException();
        }

        public ServiceStatus ToArubaDeliveryIdentityStateID(AidpIdentityStates state)
        {
            throw new NotImplementedException();
        }

        public ServiceStatus ToServiceState(int state)
        {
            throw new NotImplementedException();
        }

        public void UpdateSpidService(Aruba.Business.ReadModel.UpdateSpidService spidService)
        {
            throw new NotImplementedException();
        }
    }

    public class FakeExentricaSpidProvider : ISpidProvisioningProvider
    {
        public AddIdentityCredentialResponse AddIdentityCredential(AddIdentityCredentialRequest request)
        {
            throw new NotImplementedException();
        }

        public AddOtpDeviceResponse AddOtpDevice(AddOtpDeviceRequest request)
        {
            throw new NotImplementedException();
        }

        public AllocateAidpDeVisuResponse AllocateAidpDeVisu(AllocateAidpDeVisuRequest request)
        {
            throw new NotImplementedException();
        }

        public AllocateAidpIdentityResponse AllocateAidpIdentity(AllocateAidpIdentityRequest request)
        {
            throw new NotImplementedException();
        }

        public DeleteSpidServiceResponse DeleteIdentity(string IdSpid)
        {
            return new DeleteSpidServiceResponse(false, "-1", "test");
        }

        public Spid GetEntireSpidService(string aidp, SpidDevisuType type)
        {
            throw new NotImplementedException();
        }

        public SpidDvoDetails GetDevisuDetails(string spidID, SpidDevisuType type)
        {
            throw new NotImplementedException();
        }

        public SpidIdentityDetails GetIdentity(string aidp)
        {
            throw new NotImplementedException();
        }

        public SpidIdentityStatus GetIdentityStatus(string aidp)
        {
            throw new NotImplementedException();
        }

        public List<SpidCredentialBase> GetSPID1Credentials(string aidp)
        {
            throw new NotImplementedException();
        }

        public List<SpidOTPDetails> GetSPID2Credentials(string aidp)
        {
            throw new NotImplementedException();
        }

        public List<SpidL3Details> GetSPID3Credentials(string aidp)
        {
            throw new NotImplementedException();
        }

        public SetIdentityCredentialStatusResponse SetIdentityCredentialStatus(SetIdentityCredentialStatusRequest request)
        {
            throw new NotImplementedException();
        }

        public string TurnVowelAndApostropheToAccentedVowel(string municipality)
        {
            throw new NotImplementedException();
        }

        public RenewIdentityCredentialResponse UpdateIdentityCredential(RenewIdentityCredentialRequest toUpdate)
        {
            throw new NotImplementedException();
        }

        public bool RemoveIdentityDevisuType(string aidp, int idDevisu)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
