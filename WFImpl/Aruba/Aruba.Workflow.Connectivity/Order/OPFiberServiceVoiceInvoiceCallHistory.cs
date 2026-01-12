using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using Aruba.Interfaces.Connectivity.MessageNet;
using Aruba.Interfaces.Connectivity.MessageNet.CallHistory;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Order
{
    public class OPFiberServiceVoiceInvoiceCallHistory : OperationBase<DTO.FiberServiceVoiceInvoiceCallHistoryParameters,
                                                        ReadModel.FiberServiceVoiceInvoiceCallHistoryResult,
                                                        NullWorkflowOperationValidator<DTO.FiberServiceVoiceInvoiceCallHistoryParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPFiberServiceVoiceInvoiceCallHistory(DTO.FiberServiceVoiceInvoiceCallHistoryParameters parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private IMessageNetServiceProvider messageNetServiceProvider;

        private ReadModel.FiberServiceVoiceInvoiceCallHistoryResultDetail currentResultDetail;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            messageNetServiceProvider = MessageNetServiceProviderFactory.GetProvider();

            Result = new ReadModel.FiberServiceVoiceInvoiceCallHistoryResult();
            Result.Details = new List<ReadModel.FiberServiceVoiceInvoiceCallHistoryResultDetail>();

            var orderIds = technoCommReadModelInterface.GetItemsFoniaDaLavorare().Select(x => x.Value);
            foreach (var orderId in orderIds)
            {
                technoCommModelInterface.BeginTransaction();

                currentResultDetail = new ReadModel.FiberServiceVoiceInvoiceCallHistoryResultDetail();
                Result.Details.Add(currentResultDetail);
                Result.Picked++;

                var codiciMigrazioneConnettivita = technoCommReadModelInterface.GetCodiciMigrazioneConnettivita(orderId);
                int currentElaborationCount = (codiciMigrazioneConnettivita.NumeroTentativiElaborazioni ?? 0) + 1;

                try
                {
                    ElaborateOrder(codiciMigrazioneConnettivita);

                    technoCommModelInterface.UpdateElaborataFromRegistroChiamate(orderId, true, currentElaborationCount);

                    Result.Processed++;
                    currentResultDetail.IsProcessed = true;
                }
                catch (Exception ex)
                {
                    Result.Failed++;
                    currentResultDetail.ProcessingError = ex.ToString();

                    technoCommModelInterface.UpdateElaborataFromRegistroChiamate(orderId, false, currentElaborationCount);
                }

                technoCommModelInterface.CommitTransaction();
            }
        }

        private void ElaborateOrder(ReadModel.CodiciMigrazioneConnettivita codiciMigrazioneConnettivita)
        {
            currentResultDetail.OrderId = codiciMigrazioneConnettivita.IdOrdine;

            var serviceId = technoCommReadModelInterface.GetServiceIdByOrderId(codiciMigrazioneConnettivita.IdOrdine);
            if (!serviceId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            currentResultDetail.ServiceId = serviceId.Value;

            var fiberService = deliveryReadModelInterface.GetFiberService(serviceId.Value);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            var fiberServiceVoice = deliveryReadModelInterface.GetFiberServiceVoice(serviceId.Value);
            if (fiberServiceVoice == null)
            {
                return; // Ignore
            }

            if (fiberServiceVoice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.Active)
            {
                return; // Ignore
            }

            if (string.IsNullOrEmpty(fiberServiceVoice.MessageNetUri))
            {
                return; // Ignore
            }

            ApiResult<MNUserInfoResult> messageNetUserInfo;
            ApiResult<MNNumberInfoResult> messageNetNumberInfo;

            try
            {
                messageNetUserInfo = messageNetServiceProvider.GetUserInfo(fiberServiceVoice.MessageNetUserId);
                if (messageNetUserInfo == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_MESSAGENET_APIERROR);
                }

                var uriInfo = messageNetUserInfo.ResponseContent.Uris.First();
                messageNetNumberInfo = messageNetServiceProvider.GetNumberInfo(uriInfo.Cli);
                if (messageNetNumberInfo == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_MESSAGENET_APIERROR);
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEVOICE_MESSAGENETERROR, ex);
            }

            var referenceMonth = DateTime.Now.AddMonths(-1);
            List<MNCallHistoryReportInfo> reports;

            try
            {
                reports = GetCallHistoryReport(fiberServiceVoice.MessageNetUserId, referenceMonth);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEVOICE_MESSAGENETERROR, ex);
            }

            var aggregatedReports = AggregateReports(reports);

            technoCommModelInterface.InsertRegistroChiamate(codiciMigrazioneConnettivita.IdOrdine, messageNetNumberInfo.ResponseContent.MigrationCode,
                referenceMonth.ToString("MM/yyyy"), aggregatedReports.CallCount,
                aggregatedReports.TotalDuration.ToString(), aggregatedReports.AverageDuration.ToString(), true);
        }

        private List<MNCallHistoryReportInfo> GetCallHistoryReport(string userId, DateTime referenceMonth)
        {
            var reports = messageNetServiceProvider.GetCallHistoryReports(userId);
            if (reports?.ResponseContent.Reports == null || !reports.ResponseContent.Reports.Any())
            {
                return new List<MNCallHistoryReportInfo>();
            }

            var referenceMonthReports = reports.ResponseContent.Reports.Where(rpt => referenceMonth >= rpt.StartDate && referenceMonth < rpt.EndDate).ToList();
            return referenceMonthReports;
        }

        private CallHistoryAggregatedResult AggregateReports(List<MNCallHistoryReportInfo> reports)
        {
            var result = new CallHistoryAggregatedResult();

            foreach (var report in reports)
            {
                var callHistory = messageNetServiceProvider.GetCallHistoryReport(report.ReportId, report.UserId);
                if (callHistory?.CsvRows == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEVOICE_INVALID_REPORT_DATA.AddPar(report.ReportId));
                }

                var parser = new CallHistoryParser(callHistory.CsvRows);
                var rows = parser.BuildRows();

                result.CallCount += rows.Count;
                result.TotalDuration += rows.Aggregate(TimeSpan.Zero, (acc, row) => acc + row.Duration);
            }

            if (result.CallCount > 0)
                result.AverageDuration = TimeSpan.FromSeconds(result.TotalDuration.TotalSeconds / result.CallCount);
            else
                result.AverageDuration = TimeSpan.Zero;

            return result;
        }

        public override void Reverse()
        {
        }

        private class CallHistoryAggregatedResult
        {
            public int CallCount { get; set; } = 0;
            public TimeSpan TotalDuration { get; set; } = TimeSpan.Zero;
            public TimeSpan AverageDuration { get; set; } = TimeSpan.Zero;
        }
    }
}
