using Aruba.Business.DTO;
using Aruba.Workflow.WebApi.Controllers.Payment;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Payment : UnitTest_WebApi_Base<PaymentController>
    {
        [TestMethod]
        public void GET_PAYMENT_TYPES_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPaymentTypes");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetPaymentTypes(DefaultCompanyCodeWebSol, null);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Length > 0);
        }


        [TestMethod]
        public void GET_Devices_TYPES_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPaymentTypes");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetDevicesForAutomaticPayments();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            //Assert.IsTrue(apiResponse.Body.Length > 0);
        }

        [TestMethod]
        public void PostPayment()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostPayment");


            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Prepare data
            var payment = new DTO.Payment(); //MockupFactory.getGetFakeWebSolOrderPassValidation();

            payment.Amount = 25.45M;
            payment.CompanyCode = DefaultCompanyCodeWebSol;
            //payment.CurrencyID = 1;
            payment.CurrencyCode = "EUR";
            payment.AuthorizationCode = "A004";
            payment.BankTransactionCode = "B_004";
            //payment.Description = "test";
            //payment.PayerEmail = "yy@abdc.com";
            //payment.PayerName = "yy";
            payment.PaymentDate = DateTime.Now;
            //payment.PaymentReason = "test";
            payment.PaymentTypeCode = "WireTransfer";
            payment.PostalSlipCheck = "";
            payment.PostalSlipRef = "";
            payment.PostOffice = "2345";
            //payment.ShopCode = "test";
            payment.TransactionID = "test";
            payment.VCC = "test";
            //payment.PaymentStatusID = 1;
            payment.CreditDate = DateTime.Now;

            List<PaymentOrder> oList = new List<PaymentOrder>();

            PaymentOrder po = new PaymentOrder();

            po.OrderCode = "01/2014/00001";
            po.Amount = 25.45M;
            po.ActiveRebate = 0;
            po.PassiveRebate = 0;


            //PaymentOrder po1 = new PaymentOrder();

            //po1.OrderID = 2;
            //po1.Amount = 1232;
            //po1.ActiveRebate = 0;
            //po1.PassiveRebate = 0;

            oList.Add(po);
            //oList.Add(po1);

            payment.PaymentOrders = oList;

            // Call WebAPi
            var apiResponse = Controller.PostPayment(payment);

            Assert.IsTrue(apiResponse.Success, "Web api error PostOrder(): {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_PAYMENTS_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPayments");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi

            //System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            //sw.Start();

            //var apiResponse = Controller.GetPayments(null,null,null,1,null,null);
            var apiResponse = Controller.GetPayments(null, null, null, "CreditCard", "", null, null, null, null, "EUR");

            //sw.Stop();
            //Console.WriteLine("Milli" + sw.ElapsedMilliseconds);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }


        [TestMethod]
        public void GET_PAYMENT_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPaymentDetails");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi

            //System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            //sw.Start();

            var apiResponse = Controller.GetPaymentDetails(1);

            //sw.Stop();
            //Console.WriteLine("Milli" + sw.ElapsedMilliseconds);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_PAYMENT_CONDITIONS_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPaymentConditions");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetPaymentConditions(DefaultCompanyCodeWebSol, null);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Length > 0);
        }
        [TestMethod]
        public void POST_PAYMENT_FILE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostPaymentFile");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Prepare data --- ***use local path to upload file for test
            var paymentFile = new DTO.PaymentFile();
            paymentFile.Contents = File.ReadAllBytes(@"C:\Temp\TEST_pay_file_upload\test.wir");
            paymentFile.Filename = "test.wir";
            paymentFile.PaymentFileTypeID = (int)Aruba.Business.DTO.Enums.PaymentFileType.BancaSella;
            paymentFile.CompanyCode = DefaultCompanyCodeWebSol;


            //Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi

            var apiResponse = Controller.PostPaymentFile(paymentFile);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);



        }

        [TestMethod]
        public void GET_PAYMENT_FILE_TYPES_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPaymentFileTypes");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetPaymentFileTypes();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }

        [TestMethod]
        public void GET_PAYMENTFILES_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPaymentFiles");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetPaymentFiles(1, 1, new DateTime(2014, 10, 21), 1, 10);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);

        }


        [TestMethod]
        public void PUT_AUTOMATICRENEWAL_ENABLE_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutAutomaticRenewal");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            var autoRenewal = new AutomaticRenewal
            {
                Company = 1,
                DeviceId = 1569630,
                DeviceType = DTO.Enums.DeviceType.CreditCard,
                Enable = true,
                ProductFamily = DTO.Enums.ProductFamily.Other,
                ServiceId = 258,
                ServiceType = DTO.Enums.ServiceType.Office365,
                UserLogin = "7420304@aruba.it",
                UserType = DTO.Enums.UserType.Login
            };

            // Call WebAPi
            var apiResponse = Controller.PutAutomaticRenewal(autoRenewal);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body);
        }

        [TestMethod]
        public void PUT_AUTOMATICRENEWAL_DISABLED_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutAutomaticRenewal");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            var autoRenewal = new AutomaticRenewal
            {
                Company = 1,
                DeviceId = 72,
                DeviceType = DTO.Enums.DeviceType.CreditCard,
                Enable = false,
                ProductFamily = DTO.Enums.ProductFamily.Other,
                ServiceId = 3718,
                ServiceType = DTO.Enums.ServiceType.Office365,
                UserLogin = "4707644@aruba.it",
                UserType = DTO.Enums.UserType.Login
            };

            // Call WebAPi
            var apiResponse = Controller.PutAutomaticRenewal(autoRenewal);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body);
        }

        [TestMethod]
        public void PutReplaceDevicePaymentOK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutReplaceDevicePayment");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            //var apiRequest = GetDefaultApiRequest();

            var model = new ReplaceDevicePayment
            {
                SourceDeviceId = 1569630,
                SourceDeviceType = DTO.Enums.DeviceType.CreditCard,
                DestinationDeviceId = 1569631,
                DestinationDeviceType = DTO.Enums.DeviceType.CreditCard,
            };

            // Call WebAPi
            var apiResponse = Controller.PutReplaceDevicePayment(model);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body);
        }

        [TestMethod]
        public void GET_DEVICESFORAUTOMATICPAYMNETS_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDevicesForAutomaticPayments");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetDevicesForAutomaticPayments();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GET_PAYMENTTYPES_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPaymentTypes");
            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "10852111@aruba.it";
            authData.Password = "Ciao1234@@";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetPaymentTypesByServiceType(7);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetPaymentTypeRedirectUrl_Ingenico_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "CreateHostedCheckout");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            authData.Password = "123aruba";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.CreateHostedCheckout(
                paymentTypeCode: "Ingenico",
                callbackUrl: "https://www.google.it/",
                orderCode: "53790824",
                register: false,
                variant: "",
                language: "IT",
                customInfo: null,
                paymentProductRestrictLst: "1"
                );

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetPaymentTypeRedirectUrl_PayPal_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "CreateHostedCheckout");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Password = "213j7EOnX2";
            authData.Login = "7421211@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.CreateHostedCheckout(
                paymentTypeCode: "PayPal",
                callbackUrl: "https://www.google.it/",
                orderCode: "53790824",
                register: false,
                variant: "",
                language: "IT",
                customInfo: "test|test-2|test-3");

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetPaymentTypeRedirectUrl_CreditCard_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "CreateHostedCheckout");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "24884@aruba.it";
            authData.Password = "test1234";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.CreateHostedCheckout(
                paymentTypeCode: "PAYPAL",
                callbackUrl: "http://localhost:42489/area/payment/PaymentCallback/ProcessSuccess?userToken=2a6a81e3-020b-4e31-bbe2-837ad423162e&lang=it&appName=CustomerArea&provider=PAYPAL&order=&payWithSelectedDevice=False&replaceCardKey=bdd8b367-4edc-4bb2-85ba-5a50c744af3f",
                orderCode: "",
                register: true,
                variant: "",
                language: "it",
                customInfo: "CbaAddCard=yes",
                paymentProductRestrictLst: "",
                cancelUrl: "http://localhost:42489/area/payment/PaymentCallback/ProcessCanceled?userToken=2a6a81e3-020b-4e31-bbe2-837ad423162e&lang=it&appName=CustomerArea&provider=PAYPAL&order=&payWithSelectedDevice=False&replaceCardKey=bdd8b367-4edc-4bb2-85ba-5a50c744af3f",
                use3DSecure: false);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetAddDeviceRedirectUrl_CreditCard_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "CreateHostedCheckout");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "24884@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.CreateHostedCheckout(
                paymentTypeCode: "CREDITCARD",
                callbackUrl: "https://www.google.it/",
                orderCode: null,
                register: true,
                variant: null,
                language: "IT",
                customInfo: "FromCBA|JoinCardService=27");

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetAddDeviceRedirectUrl_Paypal_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "CreateHostedCheckout");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "24884@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.CreateHostedCheckout(
                paymentTypeCode: "PAYPAL",
                callbackUrl: "https://www.google.it/",
                orderCode: null,
                register: true,
                variant: null,
                language: "IT",
                customInfo: "FromCBA|JoinCardService=27");

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetAddDeviceRedirectUrl_Ingenico_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "CreateHostedCheckout");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "24884@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.CreateHostedCheckout(
                paymentTypeCode: "INGENICO",
                callbackUrl: "https://www.google.it/",
                orderCode: null,
                register: true,
                variant: null,
                language: "IT",
                customInfo: "FromCBA|JoinCardService=27");

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetHostedCheckout_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetHostedCheckout");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var apiResponseTest = Controller.CreateHostedCheckout(
                paymentTypeCode: "Ingenico",
                callbackUrl: "https://www.google.it/",
                orderCode: "53790824",
                register: false,
                variant: "",
                language: "IT",
                customInfo: "");

            var transactionInfo = Controller.GetTransactionInfo(apiResponseTest.Body.TransactionId.Value.ToString());
            var transactionItemId = transactionInfo.Body.TransactionInfo.TransactionInfo_Items.ElementAt(0).ID;

            // Call WebAPi
            var apiResponse = Controller.GetHostedCheckout(transactionItemId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetHostedCheckoutByID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetHostedCheckout");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            authData.Password = "123aruba";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetHostedCheckout(new Guid("d70981ef-6d6a-4df0-97d7-7ac52caf253b"));

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void ConfirmHostedCheckout_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "ConfirmHostedCheckout");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new Aruba.Business.ReadModel.COMM.ConfirmHostedCheckoutRequest()
            {
                PaymentTypeCode = "PayPal",
                CorrelationID = new Guid("9a906e72-85a0-442e-ad12-f44d0a9dbc63"),
                PayerID = "1",
                Token = "1234",
                TransactionItemID = new Guid("9a906e72-85a0-442e-ad12-f44d0a9dbc63")
            };
            // Call WebAPi
            var apiResponse = Controller.ConfirmHostedCheckout(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void DeleteCreditCard_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "DeleteCreditCard");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int creditCard = -1;
            var apiResponse = Controller.DeleteCreditCard(creditCard);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetCreditCards_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCreditCards");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            // authData.Login = "admin-cart@aruba.it";
            authData.Login = "10770335@aruba.it";
            authData.Password = "Test12345!";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetCreditCards();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetDevicesForAutomaticPayments_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDevicesForAutomaticPayments");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            //authData.Login = "admin-cart@aruba.it";
            authData.Login = "24884@aruba.it";
            authData.Password = "123aruba";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetDevicesForAutomaticPayments();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetPaymentDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPaymentDetails");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int paymentId = -1;
            var apiResponse = Controller.GetPaymentDetails(paymentId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetPaymentFiles_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPaymentFiles");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetPaymentFiles(
                paymentFileStatusID: null,
                paymentFileTypeID: null,
                uploadedSinceUtc: null,
                currentPage: null,
                pageSize: null);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetPaymentFileTypes_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPaymentFileTypes");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetPaymentFileTypes();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetPayments_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPayments");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetPayments();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetPaymentTypes_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPaymentTypes");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetPaymentTypes("ARUBA");

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetTransactionInfo_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetTransactionInfo");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var paymentTransactionId = "";
            var apiResponse = Controller.GetTransactionInfo(paymentTransactionId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PutAutomaticRenewal_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Put, "PutAutomaticRenewal");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var automaticRenewal = new AutomaticRenewal();
            var apiResponse = Controller.PutAutomaticRenewal(automaticRenewal);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostPaymentFile_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostPaymentFile");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var paymentFile = new Aruba.Business.DTO.PaymentFile();
            var apiResponse = Controller.PostPaymentFile(paymentFile);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostPayment_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostPayment");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var paymentFile = new Aruba.Business.DTO.Payment();
            var apiResponse = Controller.PostPayment(paymentFile);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void PostCreditCardPayment_KO()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCreditCardPayment");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "admin-cart@aruba.it";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var ccPayment = new CreditCardPayment();
            var apiResponse = Controller.PostCreditCardPayment(ccPayment);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetCustomerDevices_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetCustomerDevices");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "10770335@aruba.it";
            authData.Password = "Test12345!";
            authData.Login = "PRSLSD-25460";
            authData.Password = "Aruba1234$";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var x = UserAuthSsoToken.FromSsoToken(respAuth.Body.SsoToken);
            // Call WebAPi
            var apiResponse = Controller.GetCustomerDevices(true);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetCustomerDevices_ForResellerCustomer_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetCustomerDevices");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "PRSLSD-25460";
            authData.Provider = "CLOUD_RSCST";

            //la password è una guid va recuperata dall'access token keycloack all'interno del campo "legacy_token" e corrispondente al valore del sotto campo "Token" di questo
            //scade ogni 15-20 min
            authData.Password = "df712665-f030-45dc-963c-05e3f97b0351"; 

            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var x = UserAuthSsoToken.FromSsoToken(respAuth.Body.SsoToken);
            // Call WebAPi
            var apiResponse = Controller.GetCustomerDevices(true);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetCustomerDevices_ForCloudUser_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetCustomerDevices");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "PRSLSD-25457";
            authData.Provider = "CLOUD";

            //la password è una guid va recuperata dall'access token keycloack all'interno del campo "legacy_token" e corrispondente al valore del sotto campo "Token" di questo
            //scade ogni 15-20 min
            authData.Password = "b74ef8cd-419a-429b-8ee4-db29f5c08a5e";

            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var x = UserAuthSsoToken.FromSsoToken(respAuth.Body.SsoToken);
            // Call WebAPi
            var apiResponse = Controller.GetCustomerDevices(true);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        // Test per le chiamate verso CBA che restituiscono info dei device.
        [TestMethod]
        public void CustomerDeviceInfo_OK()
        {
            Aruba.ServiceReferences.CBASEC_ServiceReference.GetDeviceInfo_Response deviceInfo = null;

            var cba = Aruba.ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();
            var request = new Aruba.ServiceReferences.CBASEC_ServiceReference.GetDevices_Request
            {
                Company_ID = 1,
                Correlation_ID = Guid.NewGuid(),
                UserType_ID = 0,
                User_IPAddress = "127.0.0.1",
                User_Login = "10769335@aruba.it",
            };

            Aruba.ServiceReferences.CBASEC_ServiceReference.GetDevices_Response devices = cba.GetDevices(request);
            var payMethod = devices.Cards.FirstOrDefault();

            //var payMethod = devices.PayPalAgreements.FirstOrDefault();

            if (payMethod != null)
            {
                var request2 = new Aruba.ServiceReferences.CBASEC_ServiceReference.GetDeviceInfo_Request()
                {
                    Company_ID = 1,
                    Correlation_ID = Guid.NewGuid(),
                    User_IPAddress = "127.0.0.1",
                    Device = payMethod.Device,
                    Device_ID = payMethod.ID,
                    ExtensionData = null,
                    Provider = payMethod.Provider,
                };

                deviceInfo = cba.GetDeviceInfo(request2);
            }

            Assert.IsNotNull(deviceInfo);
        }

        [TestMethod]
        public void GetAllowedPaymentTypes_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetAllowedPaymentTypes");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "10778800@aruba.it";
            authData.Password = "Ciao1234@@";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            string countryCode = "CU";
            Aruba.Business.ReadModel.Enums.PaymentCurrency currency = Aruba.Business.ReadModel.Enums.PaymentCurrency.EURO;
            Aruba.Business.ReadModel.Enums.PaymentProvider paymentProvider = Aruba.Business.ReadModel.Enums.PaymentProvider.INGENICO;
            bool tokenize = false;

            // Call WebAPi
            var apiResponse = Controller.GetAllowedPaymentTypes(countryCode, currency, paymentProvider, tokenize);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetFraudRisk_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetFraudRiskAssessmentWithCache");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "9222671@aruba.it";
            authData.Password = "123aruba";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            GetFraudRiskAssessmentRequest request = new GetFraudRiskAssessmentRequest
            {
                OrderId = "87057653",
                ProductTypeId = DTO.ExternalServices.RiskAssessmentProductType.Cloud,
                OrderType = DTO.ExternalServices.RiskAssessmentOrderType.ONLINE
            };

            // Call WebAPi
            var apiResponse = Controller.GetFraudRiskAssessmentWithCache(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetCustomerDeviceServices_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetCustomerDeviceServices");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "9221364@aruba.it";
            authData.Password = "294K1OmhC6";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetCustomerDeviceServices(606879, Aruba.Business.ReadModel.Enums.DeviceType.PayPal);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetServiceAutomaticPaymentsAuthAmount_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetServiceAutomaticPaymentsAuthAmount");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "10766166@aruba.it";
            authData.Password = "123aruba";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 2210922;

            // Call WebAPi
            var apiResponse = Controller.GetServiceAutomaticPaymentsAuthAmount(serviceId, DTO.Enums.ServiceType.Office365);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetDeviceAutomaticPaymentsAuthAmount_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDeviceAutomaticPaymentsAuthAmount");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "10764102@aruba.it";
            authData.Password = "123aruba";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int deviceId = 1907357;

            // Call WebAPi
            var apiResponse = Controller.GetDeviceAutomaticPaymentsAuthAmount(deviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetSddDeviceInfo_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSddDeviceInfo");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "10768108@aruba.it";
            authData.Password = "123456Aruba!";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new SddDeviceInfoRequest()
            {
                DeviceId = 398,
                IsCustomerRequest = true
            };

            // Call WebAPi
            var apiResponse = Controller.GetSddDeviceInfo(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetLoginAutomaticPaymentsAuthAmount_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetLoginAutomaticPaymentsAuthAmount");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "10771029@aruba.it";
            authData.Password = "wv70]ya:9mY$";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetLoginAutomaticPaymentsAuthAmount();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetPSD2Alerts_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetPSD2Alerts");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "10770600@aruba.it";
            authData.Password = "123456Aruba!";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            GetPSD2AlertsRequest request = new GetPSD2AlertsRequest
            {
                AlertTypes = "0"
            };
            // Call WebAPi
            var apiResponse = Controller.GetPSD2Alerts(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void SddPaymentPermission_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "SddPaymentPermission");

            // Authenticate login & get token
            var authData = DefaultUserAuthData;
            authData.Login = "10768108@aruba.it";
            authData.Password = "123456Aruba!";
            var respAuth = Authenticate(authData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            SddPaymentPermissionRequest request = new SddPaymentPermissionRequest
            {
                Login = "10848743@aruba.it",
                IncludeForceFiscalDataServiceList = true
            };
            // Call WebAPi
            var apiResponse = Controller.SddPaymentPermission(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}