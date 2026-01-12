using Aruba.Workflow.Connectivity.Metrics.Operations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using UnitTest.Common;
using ReadModel = Aruba.Business.ReadModel;

namespace UnitTestWorkflow.Sla
{
    [TestClass]
    public class UnitTest_MetricsCalculator
    {
        private const string OperationTemplate = "{{\"NewActivationAppointmentDay\": \"{0}\"}}";

        public UnitTest_MetricsCalculator()
        {
        }

        //[TestMethod]
        //public void GetFiberServiceMetricDates_ShouldReturnActivatedOnUtc_ForArubaActivationCompleteDate()
        //{
        //    var userContext = new UserContext();
        //    var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(userContext);

        //    int serviceId = 2211703;
        //    var fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
        //    var metricDates = deliveryReadModelInterface.GetFiberServiceMetricDates(serviceId);

        //    Assert.AreEqual(fiberService.ActivatedOnUtc, metricDates.ArubaActivationCompleteDate);
        //}

        //[TestMethod]
        //public void GetFiberServiceMetricDates_ShouldWorkOrderStartDateUtc_ForProviderActivationRequestDate()
        //{
        //    var userContext = new UserContext();
        //    var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(userContext);

        //    int serviceId = 2157946;
        //    var activationWorkOrder = deliveryReadModelInterface.GetFiberServiceWorkOrders(serviceId, DTO.Enums.FiberServiceWorkOrderType.Activation).WorkOrders.First();
        //    var metricDates = deliveryReadModelInterface.GetFiberServiceMetricDates(serviceId);

        //    Assert.AreEqual(activationWorkOrder.StartDateUtc, metricDates.ProviderActivationRequestDate);
        //}

        //[TestMethod]
        //public void GetFiberServiceMetricDates_ShouldWorkOrderCompletionDateUtc_ForProviderActivationCompleteDate()
        //{
        //    var userContext = new UserContext();
        //    var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(userContext);

        //    int serviceId = 2211703;
        //    var activationWorkOrder = deliveryReadModelInterface.GetFiberServiceWorkOrders(serviceId, DTO.Enums.FiberServiceWorkOrderType.Activation).WorkOrders.First();
        //    var metricDates = deliveryReadModelInterface.GetFiberServiceMetricDates(serviceId);

        //    Assert.AreEqual(activationWorkOrder.CompletionDateUtc, metricDates.ProviderActivationCompleteDate);
        //}

        #region CalculateProviderDelay

        [TestMethod]
        public void CalculateProviderDelay_ShouldReturnEmpty_WhenDcpNull()
        {
            var areaCode = "AB";
            var dcp = (DateTime?)null;
            var dcc = DateTime.Now;

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.IsTrue(result.IsEmpty);
        }

        [TestMethod]
        public void CalculateProviderDelay_ShouldReturnEmpty_WhenDccNull()
        {
            var areaCode = "AB";
            var dcp = DateTime.Now;
            var dcc = (DateTime?)null;

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.IsTrue(result.IsEmpty);
        }

        [TestMethod]
        public void CalculateProviderDelay_ShouldNotReturnEmpty_WhenDcpAndDcpNotNull()
        {
            var areaCode = "AB";
            var dcp = DateTime.Now.Date;
            var dcc = dcp;

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.IsFalse(result.IsEmpty);
        }

        [TestMethod]
        public void CalculateProviderDelay_ShouldThrowException_WhenAreaCodeIsInvalid()
        {
            var areaCode = "ZZ";
            var dcp = DateTime.Now.Date;
            var dcc = dcp;

            AssertEx.Throws<ArgumentException>(() =>
            {
                var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);
            });
        }

        [TestMethod]
        public void CalculateProviderDelay_ShouldReturnZeroDelay_WhenAreaAb_AndTotalWorkDayIsZero()
        {
            var areaCode = "AB";
            var dcp = new DateTime(2023, 1, 9);
            var dcc = new DateTime(2023, 1, 9);

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.AreEqual(0, result.TotalWorkingDays);
            Assert.AreEqual(0, result.DelayDays);
        }

        [TestMethod]
        public void CalculateProviderDelay_ShouldReturnZeroDelay_WhenAreaAb_AndTotalWorkDayIsLessThanSla()
        {
            var areaCode = "AB";
            var dcc = new DateTime(2023, 1, 9);
            var dcp = new DateTime(2023, 1, 11);

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.AreEqual(2, result.TotalWorkingDays);
            Assert.AreEqual(0, result.DelayDays);
        }

        [TestMethod]
        public void CalculateProviderDelay_ShouldReturnZeroDelayDay_WhenAreaAb_AndTotalWorkingDayIsExactlySla()
        {
            var areaCode = "AB";
            var dcc = new DateTime(2023, 1, 9);
            var dcp = new DateTime(2023, 1, 12);

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.AreEqual(3, result.TotalWorkingDays);
            Assert.AreEqual(0, result.DelayDays);
        }

        [TestMethod]
        public void CalculateProviderDelay_ShouldReturnOneDelayDay_WhenAreaAb_AndTotalWorkingDayIsOneDayOverSla()
        {
            var areaCode = "AB";
            var dcc = new DateTime(2023, 1, 9);
            var dcp = new DateTime(2023, 1, 13);

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.AreEqual(4, result.TotalWorkingDays);
            Assert.AreEqual(1, result.DelayDays);
        }

        [TestMethod]
        public void CalculateProviderDelay_ShouldConsiderWorkingDays_WhenAreaAb_AndPeriodIsBetweenWeekend()
        {
            var areaCode = "AB";
            var dcc = new DateTime(2023, 1, 13);
            var dcp = new DateTime(2023, 1, 20);

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.AreEqual(5, result.TotalWorkingDays);
            Assert.AreEqual(2, result.DelayDays);
        }

        [TestMethod]
        public void CalculateProviderDelay_ShouldConsiderWorkingDays_WhenAreaAb_AndPeriodIsBetweenFestivity()
        {
            var areaCode = "AB";
            var dcc = new DateTime(2023, 1, 2);
            var dcp = new DateTime(2023, 1, 13);

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.AreEqual(8, result.TotalWorkingDays);
            Assert.AreEqual(5, result.DelayDays);
        }

        [TestMethod]
        public void CalculateProviderDelay_ShouldReturnZeroDelay_WhenAreaCd_AndTotalWorkDayIsLessThanSla()
        {
            var areaCode = "CD";
            var dcc = new DateTime(2023, 1, 9);
            var dcp = new DateTime(2023, 1, 20);

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.AreEqual(9, result.TotalWorkingDays);
            Assert.AreEqual(0, result.DelayDays);
        }

        [TestMethod]
        public void CalculateProviderDelay_ShouldReturnZeroDelayDay_WhenAreaCd_AndTotalWorkingDayIsExactlySla()
        {
            var areaCode = "CD";
            var dcc = new DateTime(2023, 1, 9);
            var dcp = new DateTime(2023, 2, 14);

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.AreEqual(26, result.TotalWorkingDays);
            Assert.AreEqual(0, result.DelayDays);
        }

        [TestMethod]
        public void CalculateProviderDelay_ShouldReturnOneDelayDay_WhenAreaCd_AndTotalWorkingDayIsOneDayOverSla()
        {
            var areaCode = "CD";
            var dcc = new DateTime(2023, 1, 9);
            var dcp = new DateTime(2023, 2, 15);

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.AreEqual(27, result.TotalWorkingDays);
            Assert.AreEqual(1, result.DelayDays);
        }

        [TestMethod]
        public void CalculateProviderDelay_ActivatedFasterThanAgreed()
        {
            var areaCode = "AB";
            var dcc = new DateTime(2025, 2, 28);
            var dcp = new DateTime(2025, 2, 24);

            var result = MetricsCalculator.CalculateProviderDelay(areaCode, dcp, dcc);

            Assert.AreEqual(-4, result.TotalWorkingDays);
            Assert.AreEqual(0, result.DelayDays);
        }

        #endregion

        #region CalculateArubaDelay

        [TestMethod]
        public void CalculateArubaDelay_ShouldReturnEmpty_WhenDdaNull()
        {
            var dda = (DateTime?)null;
            var dca = DateTime.Now;

            var result = MetricsCalculator.CalculateArubaDelay(dca, dda);

            Assert.IsTrue(result.IsEmpty);
        }

        [TestMethod]
        public void CalculateArubaDelay_ShouldReturnEmpty_WhenDcaNull()
        {
            var dda = DateTime.Now;
            var dca = (DateTime?)null;

            var result = MetricsCalculator.CalculateArubaDelay(dca, dda);

            Assert.IsTrue(result.IsEmpty);
        }

        [TestMethod]
        public void CalculateArubaDelay_ShouldNotReturnEmpty_WhenDcpAndDcpNotNull()
        {
            var dda = DateTime.Now;
            var dca = dda;

            var result = MetricsCalculator.CalculateArubaDelay(dca, dda);

            Assert.IsFalse(result.IsEmpty);
        }

        [TestMethod]
        public void CalculateArubaDelay_ShouldReturnZeroDelay_WhenTotalDayIsZero()
        {
            var dda = new DateTime(2023, 1, 9);
            var dca = new DateTime(2023, 1, 9);

            var result = MetricsCalculator.CalculateArubaDelay(dca, dda);

            Assert.AreEqual(0, result.TotalWorkingDays);
            Assert.AreEqual(0, result.DelayDays);
        }

        [TestMethod]
        public void CalculateArubaDelay_ShouldReturnZeroDelay_AndTotalDayIsLessThanSla()
        {
            var dda = new DateTime(2023, 1, 9);
            var dca = new DateTime(2023, 1, 11);

            var result = MetricsCalculator.CalculateArubaDelay(dca, dda);

            Assert.AreEqual(2, result.TotalWorkingDays);
            Assert.AreEqual(0, result.DelayDays);
        }

        [TestMethod]
        public void CalculateArubaDelay_ShouldReturnAllDays_WhenPeriodIsBetweenWeekend()
        {
            var dda = new DateTime(2023, 1, 9);
            var dca = new DateTime(2023, 1, 20);

            var result = MetricsCalculator.CalculateArubaDelay(dca, dda);

            Assert.AreEqual(11, result.TotalWorkingDays);
            Assert.AreEqual(0, result.DelayDays);
        }

        [TestMethod]
        public void CalculateArubaDelay_ShouldReturnAllDays_WhenPeriodIsBetweenFestivity()
        {
            var dda = new DateTime(2023, 1, 2);
            var dca = new DateTime(2023, 1, 20);

            var result = MetricsCalculator.CalculateArubaDelay(dca, dda);

            Assert.AreEqual(18, result.TotalWorkingDays);
            Assert.AreEqual(0, result.DelayDays);
        }

        [TestMethod]
        public void CalculateArubaDelay_ShouldReturnOneDelayDay_WhenTotalDayIsOneDayOverSla()
        {
            var dda = new DateTime(2023, 1, 2);
            var dca = new DateTime(2023, 4, 3);

            var result = MetricsCalculator.CalculateArubaDelay(dca, dda);

            Assert.AreEqual(91, result.TotalWorkingDays);
            Assert.AreEqual(1, result.DelayDays);
        }

        [TestMethod]
        public void CalculateArubaDelay_ActivatedFasterThanRequested_Anomaly()
        {
            var dda = new DateTime(2023, 4, 3);
            var dca = new DateTime(2023, 1, 2);

            var result = MetricsCalculator.CalculateArubaDelay(dca, dda);

            Assert.AreEqual(-91, result.TotalWorkingDays);
            Assert.AreEqual(0, result.DelayDays);
        }

        #endregion

        #region CalculateAgreedActivationCompleteDate

        private ReadModel.FiberService CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider provider, string areaCode, DateTime dac)
        {
            return new ReadModel.FiberService
            {
                Provider = provider,
                AreaCode = areaCode,
                ActivationAppointmentDate = dac
            };
        }

        private MetricOperation CreateMockedOperation(DateTime requestDateUtc, string requestReasonCode, string requestPayload)
        {
            var operation = new ReadModel.FiberServiceOperation
            {
                RequestDateUtc = requestDateUtc,
                RequestReasonCode = requestReasonCode
            };

            Func<ReadModel.FiberServiceOperationPayloads> payloadGetter = () => new ReadModel.FiberServiceOperationPayloads
            {
                RequestContent = requestPayload
            };

            return new MetricOperation(operation, payloadGetter);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnNull_WhenOpenFiber_AndNoOperations()
        {
            var activationAppointmentDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", activationAppointmentDate);
            var operations = new List<MetricOperation>();

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(activationAppointmentDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDac_WhenOpenFiber_AndNoSuitableOperations()
        {
            var activationAppointmentDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", activationAppointmentDate);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "INVALID", string.Format(OperationTemplate, DateTime.Now.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(activationAppointmentDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnError_WhenOpenFiber_AndOperationNotValid()
        {
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", DateTime.Now);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R01", "Invalid Json string")
            };

            AssertEx.ThrowsAny<Exception>(() =>
            {
                var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);
            });
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnOperationNewActivationAppointmentDay_WhenOpenFiber_AndOnlyOneOperation()
        {
            var newActivationDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", DateTime.Now);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R01", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(newActivationDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnLatestOperationNewActivationAppointmentDay_WhenOpenFiber_AndTwoOperations()
        {
            var newActivationDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", DateTime.Now);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R01", string.Format(OperationTemplate, newActivationDate.ToString("O"))),
                CreateMockedOperation(DateTime.Now.AddHours(-1), "R01", string.Format(OperationTemplate, DateTime.MinValue.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(newActivationDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnLatestOperationNewActivationAppointmentDay_WhenOpenFiber_AndTwoOperationsNotOrdered()
        {
            var newActivationDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", DateTime.Now);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now.AddHours(-1), "R01", string.Format(OperationTemplate, DateTime.MinValue.ToString("O"))),
                CreateMockedOperation(DateTime.Now, "R01", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(newActivationDate, result);
        }

        #region Operations

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDate_WhenOpenFiberAb_AndOperationR01()
        {
            var newActivationDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", DateTime.Now);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R01", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(newActivationDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDate_WhenOpenFiberAb_AndOperationR02()
        {
            var newActivationDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", DateTime.Now);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R02", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(newActivationDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDate_WhenOpenFiberAb_AndOperationR03()
        {
            var newActivationDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", DateTime.Now);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R03", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(newActivationDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDate_WhenOpenFiberAb_AndOperationD00()
        {
            var newActivationDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", DateTime.Now);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "D00", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(newActivationDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDate_WhenOpenFiberAb_AndOperationR11()
        {
            var newActivationDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", DateTime.Now);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R11", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(newActivationDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDate_WhenOpenFiberAb_AndOperationR13()
        {
            var newActivationDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", DateTime.Now);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R13", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(newActivationDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDac_WhenOpenFiberAb_AndOperationR04()
        {
            var activationAppointmentDate = new DateTime(2023, 1, 1);
            var newActivationDate = new DateTime(2023, 5, 5);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", activationAppointmentDate);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R04", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(activationAppointmentDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDate_WhenOpenFiberCd_AndOperationR04()
        {
            var newActivationDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "CD", DateTime.Now);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R04", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(newActivationDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDac_WhenOperationC08()
        {
            var activationAppointmentDate = new DateTime(2023, 1, 1);
            var newActivationDate = new DateTime(2023, 5, 5);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", activationAppointmentDate);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "C08", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(activationAppointmentDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDac_WhenOperationD13()
        {
            var activationAppointmentDate = new DateTime(2023, 1, 1);
            var newActivationDate = new DateTime(2023, 5, 5);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", activationAppointmentDate);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "D13", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(activationAppointmentDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDac_WhenOperationR00()
        {
            var activationAppointmentDate = new DateTime(2023, 1, 1);
            var newActivationDate = new DateTime(2023, 5, 5);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", activationAppointmentDate);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R00", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(activationAppointmentDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDac_WhenOperationR10()
        {
            var activationAppointmentDate = new DateTime(2023, 1, 1);
            var newActivationDate = new DateTime(2023, 5, 5);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", activationAppointmentDate);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R10", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(activationAppointmentDate, result);
        }

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDac_WhenOperationR12()
        {
            var activationAppointmentDate = new DateTime(2023, 1, 1);
            var newActivationDate = new DateTime(2023, 5, 5);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, "AB", activationAppointmentDate);
            var operations = new List<MetricOperation>
            {
                CreateMockedOperation(DateTime.Now, "R12", string.Format(OperationTemplate, newActivationDate.ToString("O")))
            };

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, operations);

            Assert.AreEqual(activationAppointmentDate, result);
        }

        #endregion

        [TestMethod]
        public void CalculateAgreedActivationCompleteDate_ShouldReturnDac_WhenFastweb()
        {
            var activationAppointmentDate = new DateTime(2023, 1, 1);
            var fiberService = CreateMockedFiberService(ReadModel.Enums.FiberServiceProvider.Fastweb, "XXX", activationAppointmentDate);

            var result = MetricsCalculator.CalculateAgreedActivationCompleteDate(fiberService, null);

            Assert.AreEqual(activationAppointmentDate, result);
        }

        #endregion
    }
}
