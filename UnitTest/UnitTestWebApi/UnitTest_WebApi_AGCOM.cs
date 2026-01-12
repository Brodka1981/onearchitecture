using Aruba.WebApi.Connectivity.Controllers.AGCOM;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_AGCOM : UnitTest_WebApi_Base<AGCOMController>
    {
        [TestMethod]
        public void Test_GetNotificationsInfoByYear_OK()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.GetNotificationsInfoByYear));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetNotificationsInfoByYear();

            Assert.IsTrue(apiResponse.Success);
        }

        #region TestValidator_SendNotificationsSendingError

        [TestMethod]
        public void Test_SendNotificationsSendingError_WhenRequestIsNotValid()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.SendNotificationsSendingError));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.SendNotificationsSendingError(null);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATIONSSENDINGERROR_INVALIDREQUEST.Code);
            Assert.AreEqual(apiResponse.ResultMessage, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATIONSSENDINGERROR_INVALIDREQUEST.Message);
        }

        [TestMethod]
        public void Test_SendNotificationsSendingError_WhenRequestIsNotValidInvalidId()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.SendNotificationsSendingError));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.SendNotificationsSendingError(new DTO.FiberServiceComplianceSendNotificationsErrorRequest { Id = 0 });

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_IDNOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_IDNOTVALID.Message);

            // Call WebAPi
            var apiResponse2 = Controller.SendNotificationsSendingError(new DTO.FiberServiceComplianceSendNotificationsErrorRequest { Id = -1 });

            Assert.IsFalse(apiResponse2.Success);
            Assert.AreEqual(apiResponse2.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_IDNOTVALID.Code);
            Assert.AreEqual(apiResponse2.ResultMessage, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_IDNOTVALID.Message);
        }

        [TestMethod]
        public void Test_SendNotificationsSendingError_WhenRequestIsNotValidIdNotFound()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.SendNotificationsSendingError));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.SendNotificationsSendingError(new DTO.FiberServiceComplianceSendNotificationsErrorRequest { Id = 999999999 });

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_COMPLIANCECOMMUNICATION_NOTFOUND.Code);
        }

        /// <summary>
        /// Testa IdStatus 6
        /// </summary>
        [TestMethod]
        public void Test_SendNotificationsSendingError_WhenRequestIsNotValidInvalidStatus()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.SendNotificationsSendingError));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.SendNotificationsSendingError(new DTO.FiberServiceComplianceSendNotificationsErrorRequest { Id = 3 });

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_STATUS_MISMATCH.Code);
        }

        /// <summary>
        /// Testa anno corrente (a db il recod deve risultare con stato corretto ->6 e anno non corretto NON anno attuale)
        /// </summary>
        [TestMethod]
        public void Test_SendNotificationsSendingError_WhenRequestIsNotValidInvalidYear()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.SendNotificationsSendingError));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.SendNotificationsSendingError(new DTO.FiberServiceComplianceSendNotificationsErrorRequest { Id = 5 });

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_COMPLIANCECOMMUNICATION_INVALIDYEAR.Code);
        }

        #endregion TestValidator_SendNotificationsSendingError

        #region TestValidator_SendNotificationsProcessingError

        [TestMethod]
        public void Test_SendNotificationsProcessingError_WhenRequestIsNotValid()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.SendNotificationsProcessingError));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.SendNotificationsProcessingError(null);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATIONSPROCESSINGERRORVALIDATOR_INVALIDREQUEST.Code);
            Assert.AreEqual(apiResponse.ResultMessage, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATIONSPROCESSINGERRORVALIDATOR_INVALIDREQUEST.Message);
        }

        [TestMethod]
        public void Test_SendNotificationsProcessingError_WhenRequestIsNotValidInvalidId()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.SendNotificationsProcessingError));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.SendNotificationsProcessingError(new DTO.FiberServiceComplianceSendNotificationsErrorRequest{ Id = 0});
            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_IDNOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_IDNOTVALID.Message);

            Assert.IsFalse(apiResponse.Success);

            // Call WebAPi
            var apiResponse2 = Controller.SendNotificationsProcessingError(new DTO.FiberServiceComplianceSendNotificationsErrorRequest { Id = -1 });

            Assert.IsFalse(apiResponse2.Success);
            Assert.AreEqual(apiResponse2.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_IDNOTVALID.Code);
            Assert.AreEqual(apiResponse2.ResultMessage, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_IDNOTVALID.Message);
        }

        [TestMethod]
        public void Test_SendNotificationsProcessingError_WhenRequestIsNotValidIdNotFound()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.SendNotificationsProcessingError));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.SendNotificationsProcessingError(new DTO.FiberServiceComplianceSendNotificationsErrorRequest { Id = 999999999 });

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_COMPLIANCECOMMUNICATION_NOTFOUND.Code);            
        }

        /// <summary>
        /// Testa IdStatus 4 
        /// </summary>
        [TestMethod]
        public void Test_SendNotificationsProcessingError_WhenRequestIsNotValidInvalidStatus()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.SendNotificationsProcessingError));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.SendNotificationsProcessingError(new DTO.FiberServiceComplianceSendNotificationsErrorRequest { Id = 3 });

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_STATUS_MISMATCH.Code);            
        }

        /// <summary>
        /// Testa anno corrente (a db il recod deve risultare con stato corretto -> 4 e anno non corretto NON anno attuale)
        /// </summary>
        [TestMethod]
        public void Test_SendNotificationsProcessingError_WhenRequestIsNotValidInvalidYear()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.SendNotificationsProcessingError));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.SendNotificationsProcessingError(new DTO.FiberServiceComplianceSendNotificationsErrorRequest { Id = 4 });

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_COMPLIANCECOMMUNICATION_INVALIDYEAR.Code);            
        }
        #endregion TestValidator_SendNotificationsProcessingError


        #region ExportComplianceCommunications
        [TestMethod]
        public void ExportComplianceCommunications_WhenRequestIsNotValid()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.ExportComplianceCommunications));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.ExportComplianceCommunications(null);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATIONSPROCESSINGERRORVALIDATOR_INVALIDREQUEST.Code);
            Assert.AreEqual(apiResponse.ResultMessage, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATIONSPROCESSINGERRORVALIDATOR_INVALIDREQUEST.Message);
        }

        [TestMethod]
        public void ExportComplianceCommunications_WhenIdIsNotValid()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.ExportComplianceCommunications));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new DTO.FiberServiceComplianceExportCommunicationsParameters
            {
                Id = 0
            };

            // Call WebAPi
            var apiResponse = Controller.ExportComplianceCommunications(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_IDNOTVALID.Code);
            Assert.AreEqual(apiResponse.ResultMessage, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_IDNOTVALID.Message);
        }

        [TestMethod]
        public void ExportComplianceCommunications_WhenComplianceCommunicationNotFound()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.ExportComplianceCommunications));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new DTO.FiberServiceComplianceExportCommunicationsParameters
            {
                Id = 1
            };

            // Call WebAPi
            var apiResponse = Controller.ExportComplianceCommunications(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_COMPLIANCECOMMUNICATION_NOTFOUND.Code);
        }

        [TestMethod]
        public void ExportComplianceCommunications_WhenComplianceCommunicationStatusMismatch()
        {
            ConfigureController(HttpMethod.Get, nameof(Controller.ExportComplianceCommunications));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new DTO.FiberServiceComplianceExportCommunicationsParameters
            {
                Id = 2
            };

            // Call WebAPi
            var apiResponse = Controller.ExportComplianceCommunications(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_STATUS_MISMATCH_WITH_MORE_STATUS.Code);
        }
        #endregion

        #region SendNotifications
        [TestMethod]
        public void SendNotifications_WhenRequestIsNotValid()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.SendNotifications));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.SendNotifications(null);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATIONSPROCESSINGERRORVALIDATOR_INVALIDREQUEST.Code);
            Assert.AreEqual(apiResponse.ResultMessage, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATIONSPROCESSINGERRORVALIDATOR_INVALIDREQUEST.Message);
        }        

        [TestMethod]
        public void SendNotifications_WhenYearAlreadyExist()
        {
            ConfigureController(HttpMethod.Post, nameof(Controller.SendNotifications));

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new DTO.FiberServiceComplianceSendNotificationsRequest
            {
                Year = 2023,
                CommunicationType = DTO.Enums.FiberServiceComplianceCommunicationTypes.EconomicAgreementCommunication
            };

            // Call WebAPi
            var apiResponse = Controller.SendNotifications(request);

            Assert.IsFalse(apiResponse.Success);
            Assert.AreEqual(apiResponse.ResultCode, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATION_YEAR_ALREADYEXIST.Code);
            Assert.AreEqual(apiResponse.ResultMessage, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATION_YEAR_ALREADYEXIST.Message);
        }
        #endregion
    }
}
