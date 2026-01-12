using Aruba.Workflow.Connectivity.Common;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Metrics.Operations
{
    public class CalculatedPerformanceMetrics
    {
        public int ActivationDurationDays { get; set; }
        public int ProviderSuspensionDays { get; set; }
        public int OloSuspensionDays { get; set; }
        public int OloDacDelayDays { get; set; }

        public int ProviderPerformance => ActivationDurationDays - OloSuspensionDays - OloDacDelayDays;
        public int NetPerformance => ProviderPerformance - ProviderSuspensionDays;

        public DateTime ProviderActivationRequestDate { get; set; }
        public DateTime ProviderActivationCompleteDate { get; set; }
    }

    public class ProviderPerformanceMetricsCalculator
    {
        private readonly ReadModel.FiberService fiberService;
        private readonly List<MetricOperation> metricOperations;

        private DacChangeList dacChanges;

        private DateTime processedDate;
        private DacChange activeDacChange;
        private MetricOperation activeSuspensionOperation;

        public bool IsCompatibleProvider => fiberService.Provider == ReadModel.Enums.FiberServiceProvider.OpenFiber;
        public CalculatedPerformanceMetrics PerformanceMetrics { get; private set; }

        private ProviderPerformanceMetricsCalculator(ReadModel.FiberService fiberService, IEnumerable<MetricOperation> metricOperations)
        {
            this.fiberService = fiberService;
            this.metricOperations = metricOperations?.OrderBy(op => op.Operation.RequestDateUtc).ThenBy(op => op.Operation.OperationId).ToList() ?? new List<MetricOperation>();
        }

        public static ProviderPerformanceMetricsCalculator PerformCalculations(ReadModel.FiberService fiberService, IEnumerable<MetricOperation> metricOperations)
        {
            var calculator = new ProviderPerformanceMetricsCalculator(fiberService, metricOperations);
            calculator.PerformCalculations();

            return calculator;
        }

        private void PerformCalculations()
        {
            if (!IsCompatibleProvider) return;

            PerformanceMetrics = GetInitialMetrics();

            if (PerformanceMetrics.ActivationDurationDays <= 0) return;

            dacChanges = GetDacChanges(initialChangeStartDate: PerformanceMetrics.ProviderActivationRequestDate);

            for (int processedActivationDay = 0; processedActivationDay <= PerformanceMetrics.ActivationDurationDays; ++processedActivationDay)
            {
                processedDate = PerformanceMetrics.ProviderActivationRequestDate.AddDays(processedActivationDay);
                activeDacChange = dacChanges.MoveActiveTo(processedDate);

                UpdateMetrics(PerformanceMetrics);
                
                var processedDateOperations = metricOperations.Where(op => op.Operation.RequestDateUtc.ToLocalTime().Date == processedDate);
                foreach (MetricOperation operation in processedDateOperations)
                {
                    UpdateSuspensionState(operation);
                }
            }
        }

        private CalculatedPerformanceMetrics GetInitialMetrics()
        {
            MetricOperation activationRequestOperation = metricOperations.FirstOrDefault(op => op.Operation.EventType == ReadModel.Enums.FiberServiceEventType.ActivationRequestSent);
            Assert("Completed activation process must contain the activation request event", activationRequestOperation != null);

            MetricOperation activationCompleteOperation = metricOperations.FirstOrDefault(op => op.Operation.EventType == ReadModel.Enums.FiberServiceEventType.LineActivated);
            Assert("Completed activation process must contain the line activation event", activationCompleteOperation != null);

            string completionDateFieldName = fiberService.ActivationType.IsMigration() ? "CompletionDay" : "CompletionDate";
            var activationDate = GetValueFromRequestPayload<DateTime?>(activationCompleteOperation, completionDateFieldName);
            Assert("Line activation callback must contain completion date", activationDate.HasValue);

            var metrics = new CalculatedPerformanceMetrics
            {
                ProviderActivationRequestDate = activationRequestOperation.Operation.RequestDateUtc.ToLocalTime().Date,
                ProviderActivationCompleteDate = activationDate.Value.Date
            };

            metrics.ActivationDurationDays = GetDaysBetweenDates(metrics.ProviderActivationRequestDate, metrics.ProviderActivationCompleteDate);

            return metrics;
        }

        private DacChangeList GetDacChanges(DateTime initialChangeStartDate)
        {
            var list = new DacChangeList(initialChangeStartDate);

            List<DacOperation> dacOperations = metricOperations
                .Select(op => GetDacOperation(op))
                .Where(op => op != null)
                .ToList();

            list.Fill(dacOperations);

            return list;
        }

        private void UpdateMetrics(CalculatedPerformanceMetrics metrics)
        {
            if (activeSuspensionOperation == null && activeDacChange?.Source == OperationReasonSource.Olo)
            {
                ++metrics.OloDacDelayDays;
                return;
            }

            if (activeSuspensionOperation != null && GetSuspensionSource(activeSuspensionOperation.Operation) == OperationReasonSource.Olo)
            {
                ++metrics.OloSuspensionDays;
                return;
            }

            if (activeSuspensionOperation != null && GetSuspensionSource(activeSuspensionOperation.Operation) == OperationReasonSource.Provider)
            {
                ++metrics.ProviderSuspensionDays;
                return;
            }
        }

        private void UpdateSuspensionState(MetricOperation operation)
        {
            switch (operation.Operation.EventType)
            {
                case ReadModel.Enums.FiberServiceEventType.ActivationSuspended:
                    break;

                case ReadModel.Enums.FiberServiceEventType.ActivationResumed:
                case ReadModel.Enums.FiberServiceEventType.ActivationAccepted:
                case ReadModel.Enums.FiberServiceEventType.ActivationAcquired:
                case ReadModel.Enums.FiberServiceEventType.ActivationResumeRequestSent:
                    activeSuspensionOperation = null;
                    return;

                default:
                    return;
            }

            if (activeSuspensionOperation == null || GetSuspensionSource(activeSuspensionOperation.Operation) != GetSuspensionSource(operation.Operation))
            {
                activeSuspensionOperation = operation;
            }

            if (GetDacOperation(operation).Dac == null)
            {
                dacChanges.ConsiderOnlyStartingAfter(processedDate);
            }
        }

        private DacOperation GetDacOperation(MetricOperation metricOperation)
        {
            switch (metricOperation.Operation.EventType)
            {
                case ReadModel.Enums.FiberServiceEventType.ActivationSuspended:
                case ReadModel.Enums.FiberServiceEventType.ActivationResumed:
                case ReadModel.Enums.FiberServiceEventType.DacConfirmed:
                    break;

                case ReadModel.Enums.FiberServiceEventType.ActivationAccepted:
                case ReadModel.Enums.FiberServiceEventType.ActivationResumeRequestSent:
                    if (!fiberService.ActivationType.IsMigration()) return null;
                    break;

                default:
                    return null;
            }

            string dacFieldName = metricOperation.Operation.EventType == ReadModel.Enums.FiberServiceEventType.ActivationResumeRequestSent
                ? "DATA_PREVISTA_ATTIVAZIONE"
                : "NewActivationAppointmentDay";

            var dacOperation = new DacOperation
            {
                OperationDate = metricOperation.Operation.RequestDateUtc.ToLocalTime().Date,
                Dac = GetValueFromRequestPayload<DateTime?>(metricOperation, dacFieldName)?.Date,
                Source = GetDacOperationSource(metricOperation.Operation),
                IsSuspension = metricOperation.Operation.EventType == ReadModel.Enums.FiberServiceEventType.ActivationSuspended
            };

            return dacOperation.Dac.HasValue || dacOperation.IsSuspension
                ? dacOperation
                : null;
        }

        private OperationReasonSource GetDacOperationSource(ReadModel.FiberServiceOperation operation)
        {
            switch (operation.EventType)
            {
                case ReadModel.Enums.FiberServiceEventType.ActivationSuspended:
                    return GetSuspensionSource(operation);

                case ReadModel.Enums.FiberServiceEventType.DacConfirmed:
                    return GetDacChangeSource(operation);

                case ReadModel.Enums.FiberServiceEventType.ActivationResumed:
                    MetricOperation relatedSuspension = metricOperations
                        .Where(op => op.Operation.EventType == ReadModel.Enums.FiberServiceEventType.ActivationSuspended && (op.Operation.RequestDateUtc < operation.RequestDateUtc || op.Operation.RequestDateUtc == operation.RequestDateUtc && op.Operation.OperationId < operation.OperationId))
                        .OrderByDescending(op => op.Operation.RequestDateUtc)
                        .FirstOrDefault();

                    Assert("ActivationResumed operation must be preceeded by the ActivationSuspended operation", relatedSuspension != null);
                    return GetSuspensionSource(relatedSuspension.Operation);

                case ReadModel.Enums.FiberServiceEventType.ActivationAccepted:
                    return OperationReasonSource.Provider;

                case ReadModel.Enums.FiberServiceEventType.ActivationResumeRequestSent:
                    return OperationReasonSource.Olo;
            }

            throw new InvalidOperationException($"Getting reason source from '{operation.EventType}' operation is not supported");
        }

        private static int GetDaysBetweenDates(DateTime startDate, DateTime endDate)
        {
            return endDate.Date.Subtract(startDate.Date).Days;
        }

        private static OperationReasonSource GetSuspensionSource(ReadModel.FiberServiceOperation operation)
        {
            if (operation == null || operation.EventType != ReadModel.Enums.FiberServiceEventType.ActivationSuspended) throw new ArgumentException("Invalid input operation", nameof(operation));

            switch (operation.RequestReasonCode?.Trim().ToUpperInvariant()[0])
            {
                case 'C':
                    return OperationReasonSource.Provider;

                case 'D':
                case 'B':
                    return OperationReasonSource.Olo;
            }

            throw new InvalidOperationException($"Unknown suspension reason code '{operation.RequestReasonCode}'");
        }

        private static OperationReasonSource GetDacChangeSource(ReadModel.FiberServiceOperation operation)
        {
            if (operation == null || operation.EventType != ReadModel.Enums.FiberServiceEventType.DacConfirmed) throw new ArgumentException("Invalid input operation", nameof(operation));

            string reasonCode = operation.RequestReasonCode?.ToUpperInvariant();
            switch (reasonCode)
            {
                case "R00":
                case "R04":
                    return OperationReasonSource.Provider;

                case "D00":
                    return OperationReasonSource.Olo;
            }

            if (reasonCode?.StartsWith("R") == true)
            {
                return OperationReasonSource.Olo;
            }

            throw new InvalidOperationException($"Unknown DAC confirm reason code '{operation.RequestReasonCode}'");
        }

        private static T GetValueFromRequestPayload<T>(MetricOperation operation, string fieldName)
        {
            try
            {
                var parsedObject = JObject.Parse(operation.Payloads.Value.RequestContent);

                return parsedObject[fieldName].ToObject<T>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while getting value '{fieldName}' from payload of OperationId: {operation.Operation.OperationId}.", ex);
            }
        }

        private static void Assert(string description, bool condition)
        {
            if (!condition) throw new Exception($"Assertion failed: {description}");
        }

        private enum OperationReasonSource
        {
            Olo,
            Provider
        }

        private class DacOperation
        {
            public DateTime OperationDate { get; set; }
            public DateTime? Dac { get; set; }
            public OperationReasonSource Source { get; set; }
            public bool IsSuspension { get; set; }
        }

        private class DacChange
        {
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public OperationReasonSource Source { get; set; }
            public bool IsInitial { get; set; }
        }

        private class DacChangeList
        {
            private readonly List<DacChange> changes = new List<DacChange>();
            private DateTime nextChangeStartDate;

            private DacChange LastChange => changes.LastOrDefault();
            public DacChange ActiveChange { get; private set; }

            public DacChangeList(DateTime initialChangeStartDate)
            {
                nextChangeStartDate = initialChangeStartDate;
            }

            public void Fill(IEnumerable<DacOperation> dacOperations)
            {
                foreach (DacOperation operation in dacOperations)
                {
                    AddDacOperation(operation);
                }

                if (changes.Count > 0)
                {
                    ActiveChange = changes[0];
                    ActiveChange.IsInitial = true;
                }
            }

            public DacChange MoveActiveTo(DateTime date)
            {
                ActiveChange = changes.SingleOrDefault(change => !change.IsInitial && change.StartDate < date && change.EndDate >= date);

                if (ActiveChange?.EndDate == date)
                {
                    changes.Remove(ActiveChange);
                }

                return ActiveChange;
            }

            public void ConsiderOnlyStartingAfter(DateTime date) => changes.RemoveAll(change => change.StartDate <= date);

            private void AddDacOperation(DacOperation dacOperation)
            {
                if (!dacOperation.Dac.HasValue)
                {
                    if (dacOperation.IsSuspension && LastChange != null)
                    {
                        if (LastChange.EndDate < dacOperation.OperationDate)
                        {
                            AddNewDac(LastChange.EndDate, dacOperation.Source);
                            nextChangeStartDate = MaxDateTime(LastChange.EndDate, dacOperation.OperationDate);
                        }
                        else
                        {
                            LastChange.EndDate = dacOperation.OperationDate;
                            nextChangeStartDate = dacOperation.OperationDate;
                        }
                    }

                    return;
                }

                AddNewDac(dacOperation.Dac.Value, dacOperation.Source);

                if (dacOperation.IsSuspension)
                {
                    nextChangeStartDate = MaxDateTime(dacOperation.Dac.Value, dacOperation.OperationDate);
                }
                else if (LastChange != null)
                {
                    nextChangeStartDate = LastChange.EndDate;
                }
            }

            private void AddNewDac(DateTime date, OperationReasonSource source)
            {
                if (LastChange != null && date < LastChange.EndDate)
                {
                    ShrinkTo(date);
                }

                if (LastChange == null || date > LastChange.EndDate)
                {
                    changes.Add(new DacChange
                    {
                        EndDate = date,
                        StartDate = nextChangeStartDate,
                        Source = source
                    });
                }
            }

            private void ShrinkTo(DateTime date)
            {
                changes.RemoveAll(change => change.StartDate >= date);

                if (LastChange != null)
                {
                    LastChange.EndDate = date;
                    Assert("DAC change period dates must remain valid after the shrink operation", LastChange.EndDate >= LastChange.StartDate);
                }
            }

            private static DateTime MaxDateTime(DateTime date1, DateTime date2) => date1 > date2 ? date1 : date2;
        }
    }
}
