using Aruba.Workflow.Connectivity.Metrics.Operations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnitTest.Common;
using ReadModel = Aruba.Business.ReadModel;

namespace UnitTestWorkflow.Sla
{
    [TestClass]
    public class UnitTest_ProviderPerformanceMetricsCalculator
    {
        [TestMethod]
        public void PerformanceMetrics_ShouldNotBeCalculated_WhenNotCompatibleProvider()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.Fastweb);

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations: new List<MetricOperation>());

            Assert.IsFalse(calculator.IsCompatibleProvider);
            Assert.IsNull(calculator.PerformanceMetrics);
        }

        [TestMethod]
        public void PerformanceMetrics_ShouldNotBeCalculated_WhenNoOperations()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber);

            AssertEx.ThrowsAny<Exception>(() =>
            {
                var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations: null);
            });
        }

        [TestMethod]
        public void ActivationDurationDays_ShouldBeCorrectlyCalculated_WhenLineActivated()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber);
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate.AddDays(11), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(10, calculator.PerformanceMetrics?.ActivationDurationDays);
        }

        [TestMethod]
        public void PerformCalculations_ShouldThrowException_WhenLineActivatedOperationPayloadFormatIsInvalid()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber);

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(DateTime.Now, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(DateTime.Now, ReadModel.Enums.FiberServiceEventType.LineActivated, null, "Invalid JSON payload"),
            };

            AssertEx.ThrowsAny<Exception>(() =>
            {
                var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);
            });
        }

        [TestMethod]
        public void PerformCalculations_ShouldThrowException_WhenDacConfirmedOperationPayloadFormatIsInvalid()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber);
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(requestDate.AddDays(5))),
                GetMockedOperation(requestDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", "Invalid JSON payload"),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            AssertEx.ThrowsAny<Exception>(() =>
            {
                var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);
            });
        }

        [TestMethod]
        public void GetProviderPerformance_ShouldReturnProperValue_WhenMultipleDacChangesFromCustomerAndProvider()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber);
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.ActivationAccepted),
                GetMockedOperation(requestDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(requestDate.AddDays(8))),
                GetMockedOperation(requestDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R04", GetDacConfirmedPayload(requestDate.AddDays(12))),
                GetMockedOperation(requestDate.AddDays(11), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R04", GetDacConfirmedPayload(requestDate.AddDays(18))),
                GetMockedOperation(requestDate.AddDays(14), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R01", GetDacConfirmedPayload(requestDate.AddDays(21))),
                GetMockedOperation(requestDate.AddDays(18), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R04", GetDacConfirmedPayload(requestDate.AddDays(33))),
                GetMockedOperation(requestDate.AddDays(43), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(41)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(38, calculator.PerformanceMetrics?.ProviderPerformance);
        }

        [TestMethod]
        public void ProviderSuspensionDays_ShouldBeCorrectlyCalculated()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber);
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(4, calculator.PerformanceMetrics?.ProviderSuspensionDays);
        }

        [TestMethod]
        public void ProviderSuspensionDays_ShouldBeCorrectlyCalculated_WhenSeveralSuspensionsFromProviderInARow()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber);
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(9, calculator.PerformanceMetrics?.ProviderSuspensionDays);
        }

        [TestMethod]
        public void OloSuspensionDays_ShouldBeCorrectlyCalculated()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber);
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D02"),
                GetMockedOperation(requestDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.ActivationResumeRequestSent),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(4, calculator.PerformanceMetrics?.OloSuspensionDays);
        }

        [TestMethod]
        public void OloSuspensionDays_ShouldBeCorrectlyCalculated_WhenSeveralSuspensionsFromCustomerInARow()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber);
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D02"),
                GetMockedOperation(requestDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D02"),
                GetMockedOperation(requestDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumeRequestSent),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(9, calculator.PerformanceMetrics?.OloSuspensionDays);
        }

        [TestMethod]
        public void ProviderSuspensionDays_ShouldBeCorrectlyCalculated_WhenSuspensionSourceChanged()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber);
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D02"),
                GetMockedOperation(requestDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(3, calculator.PerformanceMetrics?.ProviderSuspensionDays);
        }

        [TestMethod]
        public void OloSuspensionDays_ShouldBeCorrectlyCalculated_WhenSuspensionSourceChanged()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber);
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D02"),
                GetMockedOperation(requestDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D02"),
                GetMockedOperation(requestDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(3, calculator.PerformanceMetrics?.OloSuspensionDays);
        }

        [TestMethod]
        public void ProviderSuspensionDays_ShouldBeCorrectlyCalculated_WhenActivationResumedEventReceived()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.ProviderSuspensionDays);
        }

        [TestMethod]
        public void ProviderSuspensionDays_ShouldBeCorrectlyCalculated_WhenActivationAcceptedEventReceived()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.ActivationAccepted),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.ProviderSuspensionDays);
        }

        [TestMethod]
        public void ProviderSuspensionDays_ShouldBeCorrectlyCalculated_WhenActivationAcquiredEventReceived()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.ActivationAcquired),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.ProviderSuspensionDays);
        }

        [TestMethod]
        public void OloSuspensionDays_ShouldBeCorrectlyCalculated_WhenActivationResumeRequestSentReasonCodeStartsWithB()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "B06"),
                GetMockedOperation(requestDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.ActivationResumeRequestSent),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(expected: 2, actual: calculator.PerformanceMetrics?.OloSuspensionDays);
        }

        [TestMethod]
        public void OloSuspensionDays_ShouldBeCorrectlyCalculated_WhenActivationResumeRequestSentReasonCodeStartsWithD()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D02"),
                GetMockedOperation(requestDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.ActivationResumeRequestSent),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.OloSuspensionDays);
        }

        [TestMethod]
        public void ProviderSuspensionDays_ShouldIgnoreDuplicatedActivationResumedEvent()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(requestDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.ProviderSuspensionDays);
        }

        [TestMethod]
        public void ProviderSuspensionDays_ShouldIgnoreDuplicatedActivationAcquiredEvent()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.ActivationAcquired),
                GetMockedOperation(requestDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationAcquired),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.ProviderSuspensionDays);
        }

        [TestMethod]
        public void ProviderSuspensionDays_ShouldIgnoreDuplicatedActivationAcceptedEvent()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.ActivationAccepted),
                GetMockedOperation(requestDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationAccepted),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.ProviderSuspensionDays);
        }

        [TestMethod]
        public void OloSuspensionDays_ShouldIgnoreDuplicatedActivationResumeRequestSent()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D02"),
                GetMockedOperation(requestDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.ActivationResumeRequestSent),
                GetMockedOperation(requestDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationResumeRequestSent),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.OloSuspensionDays);
        }

        [TestMethod]
        public void OloSuspensionDays_ShouldBeCorrectlyCalculated_WhenSuspensionAndResumeAreOnTheSameDay()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate.AddMinutes(5), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D02"),
                GetMockedOperation(requestDate.AddMinutes(10), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(expected: 0, actual: calculator.PerformanceMetrics?.OloSuspensionDays);
        }

        [TestMethod]
        public void ProviderSuspensionDays_ShouldBeCorrectlyCalculated_WhenSuspensionAndResumeAreOnTheSameDay()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate.AddMinutes(5), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddMinutes(10), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(expected: 0, actual: calculator.PerformanceMetrics?.ProviderSuspensionDays);
        }

        [TestMethod]
        public void SuspensionDays_ShouldBeCorrectlyCalculated_WhenSuspensionSourceChangedAndResume()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "B06"),
                GetMockedOperation(requestDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C10"),
                GetMockedOperation(requestDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(requestDate.AddDays(20), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(20)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(expected: 5, actual: calculator.PerformanceMetrics?.OloSuspensionDays);
            Assert.AreEqual(expected: 10, actual: calculator.PerformanceMetrics?.ProviderSuspensionDays);
        }

        [TestMethod]
        public void PerformanceMetrics_ShouldThrowException_WhenSuspendedRequestReasonCodeIsUnhandled()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "X99"),
                GetMockedOperation(requestDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            AssertEx.ThrowsAny<InvalidOperationException>(() =>
            {
                var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);
            });
        }

        [TestMethod]
        public void ProviderActivationCompleteDate_ShouldBeSet_WhenActivationTypeIsNewActivation()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, ReadModel.Enums.FiberServiceActivationType.NewActivation);

            var requestDate = DateTime.Now;
            var completionDate = requestDate.AddDays(1);

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(completionDate, ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(completionDate, isMigration: false))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(calculator.PerformanceMetrics?.ProviderActivationCompleteDate, completionDate.Date);
        }

        [TestMethod]
        public void ProviderActivationCompleteDate_ShouldBeSet_WhenActivationTypeIsMigration()
        {
            var fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, ReadModel.Enums.FiberServiceActivationType.Migration);

            var requestDate = DateTime.Now;
            var completionDate = requestDate.AddDays(1);

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(completionDate, ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(completionDate, isMigration: true))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(calculator.PerformanceMetrics?.ProviderActivationCompleteDate, completionDate.Date);
        }

        [TestMethod]
        public void ProviderActivationCompleteDate_ShouldIgnoreDuplicatedOperations()
        {
            var fiberService = GetMockedFiberService();

            var requestDate = DateTime.Now;
            var completionDate = requestDate.AddDays(1);

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(completionDate, ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(completionDate, isMigration: false)),
                GetMockedOperation(completionDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(completionDate.AddDays(1), isMigration: false)),
                GetMockedOperation(completionDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(completionDate.AddDays(2), isMigration: false))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(calculator.PerformanceMetrics?.ProviderActivationCompleteDate, completionDate.Date);
        }

        [TestMethod]
        public void ProviderActivationCompleteDate_ShouldBeNotSet_WhenLineActivationOperationNotPresent()
        {
            var fiberService = GetMockedFiberService();

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(DateTime.Today, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent)
            };

            AssertEx.ThrowsAny<Exception>(() =>
            {
                var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);
            });
        }

        [TestMethod]
        public void ProviderActivationRequestDate_ShouldBeSet_WhenActivationRequestOperationIsPresent()
        {
            var fiberService = GetMockedFiberService();

            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(calculator.PerformanceMetrics?.ProviderActivationRequestDate, requestDate.Date);
        }

        [TestMethod]
        public void ProviderActivationRequestDate_ShouldIgnoreDuplicatedOperations()
        {
            var fiberService = GetMockedFiberService();

            var requestDate = DateTime.Now;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate.AddDays(2), ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(calculator.PerformanceMetrics?.ProviderActivationRequestDate, requestDate.Date);
        }

        [TestMethod]
        public void ProviderActivationRequestDate_ShouldBeNotSet_WhenActivationRequestOperationNotPresent()
        {
            var fiberService = GetMockedFiberService();
            var requestDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(requestDate, ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(requestDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(requestDate.AddDays(10)))
            };

            AssertEx.ThrowsAny<Exception>(() =>
            {
                var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);
            });
        }

        [TestMethod]
        public void PeformanceMetrics_ShouldBeCorrectlyCalculated()
        {
            var metrics = new CalculatedPerformanceMetrics
            {
                ActivationDurationDays = 8,
                ProviderSuspensionDays = 4,
                OloSuspensionDays = 2,
                OloDacDelayDays = 1
            };

            Assert.AreEqual(metrics.ProviderPerformance, 5);
            Assert.AreEqual(metrics.NetPerformance, 1);
        }

        [TestMethod]
        public void PeformanceMetrics_ProviderPerformance_ShouldBeCorrectlyCalculated_WhenProviderSuspension()
        {
            var metrics = new CalculatedPerformanceMetrics
            {
                ActivationDurationDays = 14,
                ProviderSuspensionDays = 4,
                OloSuspensionDays = 0,
                OloDacDelayDays = 0
            };

            Assert.AreEqual(metrics.ProviderPerformance, 14);
        }

        [TestMethod]
        public void PeformanceMetrics_ProviderPerformance_ShouldBeCorrectlyCalculated_WhenOloSuspension()
        {
            var metrics = new CalculatedPerformanceMetrics
            {
                ActivationDurationDays = 14,
                ProviderSuspensionDays = 4,
                OloSuspensionDays = 3,
                OloDacDelayDays = 0
            };

            Assert.AreEqual(metrics.ProviderPerformance, 11);
        }

        [TestMethod]
        public void PeformanceMetrics_ProviderPerformance_ShouldBeCorrectlyCalculated_WhenOloDacDelay()
        {
            var metrics = new CalculatedPerformanceMetrics
            {
                ActivationDurationDays = 14,
                ProviderSuspensionDays = 4,
                OloSuspensionDays = 0,
                OloDacDelayDays = 5
            };

            Assert.AreEqual(metrics.ProviderPerformance, 9);
        }

        [TestMethod]
        public void PeformanceMetrics_NetPerformance_ShouldBeCorrectlyCalculated_WhenProviderSuspension()
        {
            var metrics = new CalculatedPerformanceMetrics
            {
                ActivationDurationDays = 14,
                ProviderSuspensionDays = 4,
                OloSuspensionDays = 0,
                OloDacDelayDays = 0
            };

            Assert.AreEqual(metrics.NetPerformance, 10);
        }

        [TestMethod]
        public void PeformanceMetrics_NetPerformance_ShouldBeCorrectlyCalculated_WhenOloSuspension()
        {
            var metrics = new CalculatedPerformanceMetrics
            {
                ActivationDurationDays = 14,
                ProviderSuspensionDays = 0,
                OloSuspensionDays = 3,
                OloDacDelayDays = 0
            };

            Assert.AreEqual(metrics.NetPerformance, 11);
        }

        [TestMethod]
        public void PeformanceMetrics_NetPerformance_ShouldBeCorrectlyCalculated_WhenOloDacDelay()
        {
            var metrics = new CalculatedPerformanceMetrics
            {
                ActivationDurationDays = 14,
                ProviderSuspensionDays = 0,
                OloSuspensionDays = 0,
                OloDacDelayDays = 5
            };

            Assert.AreEqual(metrics.NetPerformance, 9);
        }


        [TestMethod]
        public void OloDacDelay_1()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(7, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_2()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R00", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(7, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_3()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(7, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_4()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(8))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(7, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_5()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(4, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_6()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(6), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(4, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_7()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(6), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(8))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(8)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_8()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R00", GetDacConfirmedPayload(startDate.AddDays(14))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(9))),
                GetMockedOperation(startDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(9)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(3, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_9()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(5))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R00", GetDacConfirmedPayload(startDate.AddDays(8))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(8)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_10()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(14))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(5))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(5)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_11()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R00", GetDacConfirmedPayload(startDate.AddDays(14))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(5))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(5)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_12()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(8))),
                GetMockedOperation(startDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }


        [TestMethod]
        public void OloDacDelay_13()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(5)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_14()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(8)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_15()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(5))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(9))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_16()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(8))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(7, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_17()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_18()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_19()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(4), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(11))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_20()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_21()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_22()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R00", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_23()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_24()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_25()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(8))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_26()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(6))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(3, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_27()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(8))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_28()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_29()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(20), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(20)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_30()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(8))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_31()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_32()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(20), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(20)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_33()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(14), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(20))),
                GetMockedOperation(startDate.AddDays(20), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(20)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_34()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(14), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(20))),
                GetMockedOperation(startDate.AddDays(20), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(20)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_35()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(16), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(20))),
                GetMockedOperation(startDate.AddDays(20), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(20)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_36()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_37()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(6), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(8))),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_38()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(7))),
                GetMockedOperation(startDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_39()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(7))),
                GetMockedOperation(startDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(11), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(6, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_40()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(9))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_41()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(9))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(11), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(6, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_42()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(7))),
                GetMockedOperation(startDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_43()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(7))),
                GetMockedOperation(startDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(11), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(6, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_44()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(9))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_45()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(9))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(11), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(6, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_46()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01", GetDacConfirmedPayload(startDate.AddDays(5))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_47()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "C01", GetDacConfirmedPayload(startDate.AddDays(5))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_48()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01", GetDacConfirmedPayload(startDate.AddDays(5))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_49()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(3, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_50()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01", GetDacConfirmedPayload(startDate.AddDays(5))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(9))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_51()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(8), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(9))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(2, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_52()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(9))),
                GetMockedOperation(startDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(6, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_53()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationResumed),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(9))),
                GetMockedOperation(startDate.AddDays(9), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(15))),
                GetMockedOperation(startDate.AddDays(15), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(15)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(10, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_54()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationResumed, null, GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_55()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01"),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationResumed, null, GetDacConfirmedPayload(startDate.AddDays(5))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_56()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationResumed, null, GetDacConfirmedPayload(startDate.AddDays(5))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_57()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationResumed, null, GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_58()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationResumed, null, GetDacConfirmedPayload(startDate.AddDays(7))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_59()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01", GetDacConfirmedPayload(startDate.AddDays(12))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationResumed, null, GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_60()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D01", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(5), ReadModel.Enums.FiberServiceEventType.ActivationResumed, null, GetDacConfirmedPayload(startDate.AddDays(12))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(10)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(5, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_61()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(4))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R00", GetDacConfirmedPayload(startDate.AddDays(14))),
                GetMockedOperation(startDate.AddDays(14), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(14)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(6, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_62()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(4))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R00", GetDacConfirmedPayload(startDate.AddDays(10))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(14))),
                GetMockedOperation(startDate.AddDays(14), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(14)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(4, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_63()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(4))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(16))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R00", GetDacConfirmedPayload(startDate.AddDays(12))),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(12)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(8, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_64()
        {
            var fiberService = GetMockedFiberService();

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(4))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R00", GetDacConfirmedPayload(startDate.AddDays(16))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.DacConfirmed, "R02", GetDacConfirmedPayload(startDate.AddDays(12))),
                GetMockedOperation(startDate.AddDays(12), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(12)))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(0, calculator.PerformanceMetrics?.OloDacDelayDays);
        }

        [TestMethod]
        public void OloDacDelay_65()
        {
            var fiberService = GetMockedFiberService(activationType: ReadModel.Enums.FiberServiceActivationType.Migration);

            var startDate = DateTime.Today;

            var metricOperations = new List<MetricOperation>
            {
                GetMockedOperation(startDate, ReadModel.Enums.FiberServiceEventType.ActivationRequestSent),
                GetMockedOperation(startDate.AddDays(1), ReadModel.Enums.FiberServiceEventType.ActivationAccepted, null, GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(3), ReadModel.Enums.FiberServiceEventType.ActivationSuspended, "D02", GetDacConfirmedPayload(startDate.AddDays(3))),
                GetMockedOperation(startDate.AddDays(7), ReadModel.Enums.FiberServiceEventType.ActivationResumeRequestSent, null, GetDacConfirmedPayload(startDate.AddDays(10), isRequest: true)),
                GetMockedOperation(startDate.AddDays(10), ReadModel.Enums.FiberServiceEventType.LineActivated, null, GetLineActivatedPayload(startDate.AddDays(12), isMigration: true))
            };

            var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, metricOperations);

            Assert.AreEqual(3, calculator.PerformanceMetrics?.OloDacDelayDays);
        }


        private static ReadModel.FiberService GetMockedFiberService(ReadModel.Enums.FiberServiceProvider provider = ReadModel.Enums.FiberServiceProvider.OpenFiber, ReadModel.Enums.FiberServiceActivationType activationType = ReadModel.Enums.FiberServiceActivationType.NewActivation)
        {
            return new ReadModel.FiberService
            {
                Provider = provider,
                ActivationType = activationType
            };
        }

        private static MetricOperation GetMockedOperation(DateTime requestDateUtc, ReadModel.Enums.FiberServiceEventType fiberServiceEventType, string requestReasonCode = null, string requestPayload = null)
        {
            var operation = new ReadModel.FiberServiceOperation
            {
                EventType = fiberServiceEventType,
                RequestDateUtc = requestDateUtc,
                RequestReasonCode = requestReasonCode
            };

            if (requestPayload == null && IsStatusUpdate(operation))
            {
                requestPayload = GetDacConfirmedPayload(null);
            }

            Func<ReadModel.FiberServiceOperationPayloads> payloadGetter = () => new ReadModel.FiberServiceOperationPayloads
            {
                RequestContent = requestPayload
            };

            return new MetricOperation(operation, payloadGetter);
        }

        private static string GetDacConfirmedPayload(DateTime? newAppointmentDate, bool isRequest = false)
        {
            var payload = new JObject
            {
                { isRequest ? "DATA_PREVISTA_ATTIVAZIONE" : "NewActivationAppointmentDay", newAppointmentDate }
            };

            return JsonConvert.SerializeObject(payload);
        }

        private static string GetLineActivatedPayload(DateTime completionDate, bool isMigration = false)
        {
            var payload = new JObject
            {
                { isMigration ? "CompletionDay" : "CompletionDate", completionDate }
            };

            return JsonConvert.SerializeObject(payload);
        }

        private static bool IsStatusUpdate(ReadModel.FiberServiceOperation operation)
        {
            return operation.EventType == ReadModel.Enums.FiberServiceEventType.ActivationAcquired
                || operation.EventType == ReadModel.Enums.FiberServiceEventType.ActivationAccepted
                || operation.EventType == ReadModel.Enums.FiberServiceEventType.ActivationSuspended
                || operation.EventType == ReadModel.Enums.FiberServiceEventType.ActivationResumed;
        }


        //[TestMethod]
        public void BulkProcessing()
        {
            string input = @"C:\Aruba\result.json";

            OperationData[] allOperations;
            using (StreamReader file = File.OpenText(input))
            using (var jsonReader = new JsonTextReader(file))
            {
                var serializer = new JsonSerializer();
                allOperations = serializer.Deserialize<OperationData[]>(jsonReader);
            }

            OperationData[][] workOrderOperations = allOperations
                .Where(operation => operation.ResponseSuccess && operation.CompletionDateUtc.HasValue)
                .GroupBy(operation => operation.FiberServiceWorkOrderId)
                .Select(groupedOperations => groupedOperations.ToArray())
                .ToArray();

            int processed = 0;
            foreach (OperationData[] operations in workOrderOperations)
            {
                ReadModel.Enums.FiberServiceActivationType activationType = operations[0].IsMigration ? ReadModel.Enums.FiberServiceActivationType.Migration : ReadModel.Enums.FiberServiceActivationType.NewActivation;
                ReadModel.FiberService fiberService = GetMockedFiberService(ReadModel.Enums.FiberServiceProvider.OpenFiber, activationType);

                try
                {
                    var calculator = ProviderPerformanceMetricsCalculator.PerformCalculations(fiberService, operations.Select(operation => operation.ToMetricOperation()));
                    CalculatedPerformanceMetrics metrics = calculator.PerformanceMetrics;

                    if (calculator.IsCompatibleProvider)
                    {
                        if (metrics.OloSuspensionDays < 0 || metrics.ProviderSuspensionDays < 0 || metrics.OloDacDelayDays < 0 || metrics.ProviderPerformance < 0 || metrics.NetPerformance < 0 || metrics.ActivationDurationDays < 0)
                        {
                            Assert.Fail();
                        }
                    }
                }
                catch (Exception e)
                {
                    Assert.Fail(e.ToString());
                }

                ++processed;
            }
        }

        class OperationData
        {
            public int ServiceId { get; set; }
            public bool IsMigration { get; set; }
            public int ActivationWorkOrderId { get; set; }
            public string OrderCodeOLO { get; set; }
            public int FiberServiceWorkOrderId { get; set; }
            public DateTime? CompletionDateUtc { get; set; }
            public int FiberServiceWorkOrderStatusId { get; set; }
            public string EventType { get; set; }
            public DateTime? NewDac { get; set; }
            public int FiberServiceOperationId { get; set; }
            public DateTime RequestDateUtc { get; set; }
            public string RequestReasonCode { get; set; }
            public string RequestReasonMessage { get; set; }
            public string RequestContent { get; set; }
            public bool ResponseSuccess { get; set; }

            public MetricOperation ToMetricOperation()
            {
                var operation = new ReadModel.FiberServiceOperation
                {
                    EventType = (ReadModel.Enums.FiberServiceEventType)Enum.Parse(typeof(ReadModel.Enums.FiberServiceEventType), EventType),
                    RequestDateUtc = RequestDateUtc,
                    RequestReasonCode = RequestReasonCode,
                    OperationId = FiberServiceOperationId
                };

                Func<ReadModel.FiberServiceOperationPayloads> payloadGetter = () => new ReadModel.FiberServiceOperationPayloads
                {
                    RequestContent = RequestContent
                };

                return new MetricOperation(operation, payloadGetter);
            }
        }
    }
}
