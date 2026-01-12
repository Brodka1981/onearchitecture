using System.Net.Mime;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFPayment;
using Aruba;
using System.IO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.ImportPaymentProvider;
using UnitTest.Common.EF.ArubaCommSys;
using DTO = Aruba.Business.DTO;

namespace UnitTestInterface
{
    [TestClass]
    public class UnitTest_Interface_ImportPaymentProvider : UnitTest_Interface_Base
    {
        #region "BancaSella"

        [TestMethod]
        public void TestInterface_ImportPaymentProvider_BancaSella_OK()
        {
            string filename = "UnitTestInterface.TestFiles.bancasella_full_test_ok.txt";
            byte[] content = GetResourceContentFile(filename);

            DecodedPaymentFile result = GetTestFile(filename, content, DTO.Enums.PaymentFileType.BancaSella);

            if (result.PaymentInfo.Count(x => x.PaymentOrders.Count > 0) != 1)
            {
                Assert.Fail("Match order error");
            }

            if (
                result.PaymentInfo.Count != 10 ||
                result.PaymentStatistics.Count != 3 ||
                result.PaymentStatistics[0].TotalAmount != 6.15M && result.PaymentStatistics[0].CurrencyCode != "EUR" ||
                result.PaymentStatistics[1].TotalAmount != 0.03M && result.PaymentStatistics[1].CurrencyCode != "USD" ||
                result.PaymentStatistics[2].TotalAmount != 0.02M && result.PaymentStatistics[2].CurrencyCode != "CHF"
                )
            {

            }
            //// Test result
            Assert.IsTrue(result.Success, "Provider ReadFile success");
        }

        [TestMethod]
        public void TestInterface_ImportPaymentProvider_BancaSella_Amount_Err()
        {
            string filename = "UnitTestInterface.TestFiles.bancasella_amount_test_err.txt";
            byte[] content = GetResourceContentFile(filename);

            DecodedPaymentFile result = default(DecodedPaymentFile);

            try
            {
                result = GetTestFile(filename, content, DTO.Enums.PaymentFileType.BancaSella);
            }
            catch { }

            //// Test result
            Assert.IsNull(result, "Provider ReadFile failed successful");
        }

        [TestMethod]
        public void TestInterface_ImportPaymentProvider_BancaSella_Date_Err()
        {
            string filename = "UnitTestInterface.TestFiles.bancasella_date_test_err.txt";
            byte[] content = GetResourceContentFile(filename);

            DecodedPaymentFile result = default(DecodedPaymentFile);

            try
            {
                result = GetTestFile(filename, content, DTO.Enums.PaymentFileType.BancaSella);
            }
            catch { }

            //// Test result
            Assert.IsNull(result, "Provider ReadFile failed successful");
        }

        #endregion

        #region "PayPal"

        [TestMethod]
        public void TestInterface_ImportPaymentProvider_PayPal_OK()
        {
            string filename = "UnitTestInterface.TestFiles.paypal_full_test_ok.txt";
            byte[] content = GetResourceContentFile(filename);

            DecodedPaymentFile result = GetTestFile(filename, content, DTO.Enums.PaymentFileType.PayPal);

            if (
                result.PaymentInfo.Count(x => x.PaymentOrders.Count > 0) != 1 ||
                result.PaymentInfo.Count != 10 ||
                result.PaymentStatistics.Count != 3 ||
                result.PaymentStatistics[0].TotalAmount != 1253.77M && result.PaymentStatistics[0].CurrencyCode != "EUR" ||
                result.PaymentStatistics[1].TotalAmount != 26.98M && result.PaymentStatistics[1].CurrencyCode != "USD" ||
                result.PaymentStatistics[2].TotalAmount != 123.01M && result.PaymentStatistics[2].CurrencyCode != "CHF"
                )
            {
                Assert.Fail("A result error occour");
            }
            //// Test result
            Assert.IsTrue(result.Success, "Provider ReadFile success");
        }

        [TestMethod]
        public void TestInterface_ImportPaymentProvider_PayPal_Amount_Err()
        {
            string filename = "UnitTestInterface.TestFiles.paypal_amount_test_err.txt";
            byte[] content = GetResourceContentFile(filename);

            DecodedPaymentFile result = default(DecodedPaymentFile);

            try
            {
                result = GetTestFile(filename, content, DTO.Enums.PaymentFileType.PayPal);
            }
            catch { }

            //// Test result
            Assert.IsNull(result, "Provider ReadFile failed successful");
        }

        [TestMethod]
        public void TestInterface_ImportPaymentProvider_PayPal_Date_Err()
        {
            string filename = "UnitTestInterface.TestFiles.paypal_date_test_err.txt";
            byte[] content = GetResourceContentFile(filename);

            DecodedPaymentFile result = default(DecodedPaymentFile);

            try
            {
                result = GetTestFile(filename, content, DTO.Enums.PaymentFileType.PayPal);
            }
            catch { }

            //// Test result
            Assert.IsNull(result, "Provider ReadFile failed successful");
        }

        #endregion

        #region "Utils"

        private byte[] GetResourceContentFile(string resourceName)
        {
            string[] resources = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceNames();

            Stream stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
            using (MemoryStream ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                return ms.ToArray();
            }
        }

        private DecodedPaymentFile GetTestFile(string filename, byte[] content,
            DTO.Enums.PaymentFileType paymentFileType)
        {
            DecodedPaymentFile result;

            ArubaCommSys_DbContext ArubaCommSys_DbContext = new ArubaCommSys_DbContext();
            COMM_ReadModelInterface COMM_ReadModelInterface =
                new COMM_ReadModelInterface(ModelInterfaceBase.GetUserContext(DefaultCompanyCodeWebSol,
                    DefaultLoginWebSol));

            PaymentFileType PaymentFileType =
                COMM_ReadModelInterface.GetPaymentFileTypes((int) paymentFileType).FirstOrDefault();

            IImportPaymentProvider provider =
                ImportPaymentProviderFactory.Create_ImportPaymentProvider((int) PaymentFileType.PaymentFileTypeID);

            var PaymentFile = new UnitTest.Common.EF.ArubaCommSys.COMM_PaymentFile()
            {
                PaymentFileID = UnitTest_InterfaceUtils.Instance.Get_CommSys_PaymentFile_NotExists(),
                CompanyID = (int) COMM_ReadModelInterface.CompanyID,
                PaymentFileTypeID = (int) paymentFileType,
                Filename = filename,
                Size = content.Length,
                PaymentFileStatusID = 1, //Inserted
                TotalAmount = null,
                CreatedOnUtc = DateTime.UtcNow,
                CreatedBy = "UnitTest_PaymentFile_CreatedBy",
            };
            ArubaCommSys_DbContext.COMM_PaymentFile.Add(PaymentFile);
            ArubaCommSys_DbContext.SaveChanges();

            result = provider.ReadFile(PaymentFile.PaymentFileID, content);

            foreach (var paymentInfo in result.PaymentInfo)
            {
                if (paymentInfo.Amount <= 0 ||
                    (String.IsNullOrEmpty(paymentInfo.AuthorizationCode) &&
                     String.IsNullOrEmpty(paymentInfo.TransactionID)) ||
                    String.IsNullOrEmpty(paymentInfo.BankTransactionCode) ||
                    String.IsNullOrEmpty(paymentInfo.CompanyCode) ||
                    paymentInfo.CreditDate == DateTime.MinValue || String.IsNullOrEmpty(paymentInfo.CurrencyCode) ||
                    /*String.IsNullOrEmpty(paymentInfo.CustomerCode) ||*/ paymentInfo.PaymentDate == DateTime.MinValue ||
                    String.IsNullOrEmpty(paymentInfo.PaymentTypeCode) ||
                    String.IsNullOrEmpty(paymentInfo.PaymentTypeSubCode)
                    )
                {
                    Assert.Fail("Empty mandatory field");
                }

                foreach (var po in paymentInfo.PaymentOrders)
                {
                    if (po.ActiveRebate != 0 || po.Amount <= 0 || po.OrderCode == "" || po.PassiveRebate != 0)
                    {
                        Assert.Fail("Empty mandatory field");
                    }
                }
            }

            return result;
        }

        #endregion

    }
}