using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using System.Globalization;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Helpers
{
    internal static class Shared
    {
        public static CultureInfo CsvParserCulture { get; } = CultureInfo.GetCultureInfo("it-IT");

        public static string SftpUploadPath { get; } = ConfigurationManager.AppSettings["FastwebBulk.Sftp.UploadPath"];
        public static string SftpDownloadPath { get; } = ConfigurationManager.AppSettings["FastwebBulk.Sftp.DownloadPath"];
        public static string SftpDownloadDonePath { get; } = ConfigurationManager.AppSettings["FastwebBulk.Sftp.DownloadDonePath"];

        public static string OrdersExportPath { get; } = ConfigurationManager.AppSettings["FastwebBulk.Local.ExportPath"];
        public static string OrdersImportPath { get; } = ConfigurationManager.AppSettings["FastwebBulk.Local.ImportPath"];
        public static string OrdersArchivePath { get; } = ConfigurationManager.AppSettings["FastwebBulk.Local.ArchivePath"];
        public static int ArchiviationLifetimeDays { get; } = ConfigurationManager.AppSettings["FastwebBulk.Local.ArchiviationDaysLifetime"].ToInt(365);

        public static long GetUnixTimestamp(DateTime dateTime)
        {
            return (long)(dateTime - new DateTime(1970, 1, 1)).TotalSeconds;
        }

        public static void CreateOperation(ServiceOperationHelper serviceOperationHelper, IWorkflowBase parentWorkflow, int workOrderId, DTO.Enums.FiberServiceEventType eventType,
            bool isSuccess, string responsePayload, DateTime processingDate)
        {
            var operation = CreateOperation(parentWorkflow, isSuccess, responsePayload, processingDate);
            serviceOperationHelper.AddOrMergeOperation(workOrderId, eventType, operation, null);
        }

        public static DTO.FiberServiceOperation CreateOperation(IWorkflowBase parentWorkflow, bool isSuccess, string responsePayload, DateTime processingDate)
        {
            return new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDate,
                RequestNotificationId = Guid.NewGuid().ToString(),
                RequestNotificationDateUtc = processingDate,

                RequestSuccess = true,

                ResponseSuccess = isSuccess,
                ResponseReasonCode = string.Empty,
                ResponsePayload = responsePayload,
                
                ProcessingSessionId = parentWorkflow.Message.SessionID,
                ProcessingMessageId = parentWorkflow.Message.MessageId,
                ProcessingManualExecution = false,
                ProcessingAttempt = 1,
                ProcessingSuccess = true
            };
        }

    }
}
