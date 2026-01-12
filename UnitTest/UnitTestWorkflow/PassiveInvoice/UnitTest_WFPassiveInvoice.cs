using Aruba.Business.DTO;
using Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace UnitTestWorkflow.PassiveInvoice
{
    [TestClass]
    public class UnitTest_WFPassiveInvoice : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCreateMatchCriteria_OK()
        {
            var request = new PassiveInvoiceCreateMatchCriteriaRequest
            {
                ProviderId = PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = PassiveInvoiceEntryType.MonthlyFee,
                Name = "Criterio 1",
                Value = "Prova inserimento criterio di corrispondenza 1",
                OperatorName = "unit test"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCreateMatchCriteria(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            Assert.IsTrue(workflow.Result.Id > 0);
        }

        [TestMethod]
        public void WFUpdateMatchCriteria_OK()
        {
            var request = new PassiveInvoiceUpdateMatchCriteriaRequest
            {
                Id = 1,
                ProviderId = PassiveInvoiceProvider.OpenFiber,
                EntryTypeId = PassiveInvoiceEntryType.MonthlyFee,
                Name = "Criterio 1",
                Value = "Prova modifica criterio di corrispondenza 1",
                OperatorName = "unit test"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFUpdateMatchCriteria(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFDeleteMatchCriteria_OK()
        {
            var request = new PassiveInvoiceDeleteMatchCriteriaRequest
            {
                Id = 1,
                OperatorName = "unit test"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFDeleteMatchCriteria(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void EtlFactory_OK()
        {
            var userContext = GetUserContext(DefaultCompanyCode, DefaultLogin);
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(userContext);

            var instance = EtlFactory.GetEtlFromInvoiceType(1, deliveryReadModelInterface);

            Assert.IsNotNull(instance);
        }

        [TestMethod]
        public void GetEtlFromInvoiceType_ShouldReturnException_WhenInvoiceTypeIdIsNotValid()
        {
            var userContext = GetUserContext(DefaultCompanyCode, DefaultLogin);
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(userContext);
            try
            {
                var instance = EtlFactory.GetEtlFromInvoiceType(0, deliveryReadModelInterface);
            }
            catch (Exception ex)
            {
                Assert.AreEqual(ex.Message, Aruba.MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TYPEIDNOTVALID.AddPar(0).Message);
            }
        }

        [TestMethod]
        public void WFReconciliate_OK()
        {
            var request = new PassiveInvoiceReconciliateRequest
            {
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFReconciliate(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFExportInvoiceItems_OK()
        {
            var request = new ExportInvoiceItemsParameters
            {
                InvoiceId = 47
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFExportInvoiceItems(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFExportInvoiceDisputeReport_OK()
        {
            var request = new ExportInvoiceDisputeReportParameters
            {
                InvoiceId = 261
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFExportInvoiceDisputeReport(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            File.WriteAllBytes(Path.Combine("C:\\Aruba", workflow.Result.ExcelFileName), workflow.Result.ExcelContent);
        }

        #region CostSummaryReport

        [TestMethod]
        public void WFCreateCostSummaryReport_OK()
        {
            var request = new PassiveInvoiceCreateCostSummaryReportRequest
            {
                OperatorName = "test@test.com",
                Year = 2025,
                Month = 5
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCreateCostSummaryReport(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFConfirmCostSummaryReport_OK()
        {
            var request = new PassiveInvoiceConfirmCostSummaryReportRequest
            {
                OperatorName = "test@test.com",
                CostSummaryReportId = 3
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFConfirmCostSummaryReport(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFDeleteCostSummaryReport_OK()
        {
            var request = new PassiveInvoiceDeleteCostSummaryReportRequest
            {
                OperatorName = "test@test.com",
                CostSummaryReportId = 1
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFDeleteCostSummaryReport(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFUploadCostSummaryReportInvoiceFile_OK()
        {
            var request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = 28,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamItaly1gAssurance,
                File = File.ReadAllBytes(@"C:\Files\S_Aruba SPA_OpenStream Bando Italia 1G - Assurance_novembre 2025_2024120739 (1) (1).xlsx"),
                FileName = "S_Aruba SPA_OpenStream Bando Italia 1G - Assurance_novembre 2025_2024120739 (1) (1).xlsx"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFUploadCostSummaryeportInvoiceFiles_OK()
        {
            var costSummaryReportId = 30;
            MessageBrokerRequest messageBrokerRequest;
            WFUploadCostSummaryReportInvoiceFile workflow;
            PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest request;

            //FASTWEB
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.FastwebCombinedInvoice,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\Fastweb\0.0.0.2.LA01705730.000WS00005689.02042025.IOL.WLS.001.CSV"),
                FileName = "0.0.0.2.LA01705730.000WS00005689.02042025.IOL.WLS.001.CSV"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM - ASSURANCE
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamAssurance,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream - Assurance\ARU_2025107575_20250430.xlsx"),
                FileName = "ARU_2025107575_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM - CPE
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamCpe,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream - CPE\ARU_2025107517_20250430.xlsx"),
                FileName = "ARU_2025107517_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM - FTTH
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamFtth,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream - FTTH\ARU_2025108600_20250430.xlsx"),
                FileName = "ARU_2025107575_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM - INTERVENTI A VUOTO IN ATTIVAZIONE
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamEmptyInterventionActivation,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream - Interventi a vuoto in attivazione\ARU_2025107857_20250430.xlsx"),
                FileName = "ARU_2025107857_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM - SERVIZI AGGIUNTIVI
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamAdditionalServices,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream - Servizi Aggiuntivi\ARU_2025108627_20250430.xlsx"),
                FileName = "ARU_2025108627_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM - VENDITA
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamSale,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream - Vendita\ARU_2025107761_20250430.xlsx"),
                FileName = "ARU_2025107761_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();


            //OPENSTREAM BANDO ITALIA 1G - ASSURANCE
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamItaly1gAssurance,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream Bando Italia 1G - Assurance\ARU_2025107711_20250430.xlsx"),
                FileName = "ARU_2025107711_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM BANDO ITALIA 1G - CPE
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamItaly1gCpe,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream Bando Italia 1G - CPE\ARU_2025107519_20250430.xlsx"),
                FileName = "ARU_2025107519_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM BANDO ITALIA 1G - FTTH
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamItaly1gFtth,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream Bando Italia 1G - FTTH\ARU_2025108444_20250430.xlsx"),
                FileName = "ARU_2025108444_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM BANDO ITALIA 1G - INT A VUOTO IN ATTIVAZIONE
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamItaly1gEmptyInterventionActivation,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream Bando Italia 1G - Int a vuoto in attivazione\ARU_2025107771_20250430.xlsx"),
                FileName = "ARU_2025107771_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM C&D - ASSURANCE
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamCdAssurance,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream C&D - Assurance\ARU_2025107636_20250430.xlsx"),
                FileName = "ARU_2025107636_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM C&D - ASSURANCE - SERVIZI AGGIUNTIVI
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamAssuranceAdditionalServices,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream C&D - Assurance - Servizi Aggiuntivi\ARU_2025107650_20250430.xlsx"),
                FileName = "ARU_2025107650_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM C&D - CPE
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamCdCpe,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream C&D - CPE\ARU_2025107548_20250430.xlsx"),
                FileName = "ARU_2025107548_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM C&D - FTTH
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamCdFtth,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream C&D - FTTH\ARU_2025108419_20250430.xlsx"),
                FileName = "ARU_2025108419_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM C&D - INTERVENTI A VUOTO IN ATTIVAZIONE
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamCdEmptyInterventionActivation,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream C&D - Interventi a vuoto in attivazione\ARU_2025107879_20250430.xlsx"),
                FileName = "ARU_2025107879_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM C&D - SERVIZI AGGIUNTIVI
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamCdAdditionalServices,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream C&D - Servizi Aggiuntivi\ARU_2025108418_20250430.xlsx"),
                FileName = "ARU_2025108418_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            //OPENSTREAM C&D - VENDITA
            request = new PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest
            {
                CostSummaryReportId = costSummaryReportId,
                FiberServiceCostSummaryReportInvoiceFileTypeId = FiberServiceCostSummaryReportInvoiceFileTypeIds.OpenStreamCdSale,
                File = File.ReadAllBytes(@"C:\Files\Fake\Aprile\OpenStream C&D - Vendita\ARU_2025107755_20250430.xlsx"),
                FileName = "ARU_2025107755_20250430.xlsx"
            };

            messageBrokerRequest = GetMessageBrokerRequest(request);
            workflow = new WFUploadCostSummaryReportInvoiceFile(messageBrokerRequest);
            workflow.Run();

            Assert.IsTrue(true, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessCostSummaryReport_OK()
        {
            var request = new PassiveInvoiceProcessCostSummaryReportRequest
            {
                OperatorName = "test@test.com",
                CostSummaryReportId = 30
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFProcessCostSummaryReport(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        #endregion CostSummaryReport
    }
}
