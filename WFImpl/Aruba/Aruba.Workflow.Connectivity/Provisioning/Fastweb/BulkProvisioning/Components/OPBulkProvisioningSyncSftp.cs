using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.IO;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning
{
    public class OPBulkProvisioningSyncSftp : OperationBase<DTO.FWBulkProvisioningSyncSftpParameters, ReadModel.FWBulkProvisioningSyncSftpResults, NullWorkflowOperationValidator<DTO.FWBulkProvisioningSyncSftpParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly ServiceOperationHelper serviceOperationHelper;

        private DateTime processingDateUtc;

        public OPBulkProvisioningSyncSftp(DTO.FWBulkProvisioningSyncSftpParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
        }

        public override void Run()
        {
            processingDateUtc = DateTime.UtcNow;

            Result = new ReadModel.FWBulkProvisioningSyncSftpResults();
            Result.UploadDetails = new List<ReadModel.FWBulkProvisioningSyncSftpUploadDetail>();
            Result.DownloadDetails = new List<ReadModel.FWBulkProvisioningSyncSftpDownloadDetail>();

            try
            {
                UploadFiles();
            }
            catch (Exception ex)
            {
                Result.UploadException = ex.ToString();
            }

            try
            {
                DownloadFiles();
            }
            catch (Exception ex)
            {
                Result.DownloadException = ex.ToString();
            }
        }

        #region Upload

        private void UploadFiles()
        {
            var filesToUpload = deliveryReadModelInterface.GetFiberServiceFastwebBulkRequestFilesToUpload();

            using (var client = new FastwebSftpHelper())
            {
                foreach (var fileToUpload in filesToUpload)
                {
                    Result.UploadPicked++;
                    UploadFile(fileToUpload, client);
                }
            }
        }

        private void UploadFile(ReadModel.FiberServiceFastwebBulkRequestFilesToUpload fileToUpload, FastwebSftpHelper sftpHelper)
        {
            var currentDetail = new ReadModel.FWBulkProvisioningSyncSftpUploadDetail
            {
                FileId = fileToUpload.FileId,
                FileName = fileToUpload.FileName,
            };
            Result.UploadDetails.Add(currentDetail);

            deliveryModelInterface.BeginTransaction();

            try
            {
                SetFileOrdersUploaded(fileToUpload, true);
                sftpHelper.UploadFile(fileToUpload.FileName);

                deliveryModelInterface.CommitTransaction();
                Result.UploadProcessed++;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                deliveryModelInterface.BeginTransaction();
                SetFileOrdersUploaded(fileToUpload, false, ex.ToString());
                deliveryModelInterface.CommitTransaction();

                currentDetail.ExceptionContent = ex.ToString();
                Result.UploadError++;
            }
        }

        private void SetFileOrdersUploaded(ReadModel.FiberServiceFastwebBulkRequestFilesToUpload fileToUpload, bool result, string error = null)
        {
            var fileOrders = deliveryReadModelInterface.GetFiberServiceFastwebBulkProvisioning(fiberServiceFastwebBulkRequestFileId: fileToUpload.FileId);

            foreach (var order in fileOrders)
            {
                var workOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(order.WorkOrderId);

                var workOrderStatus = result
                    ? DTO.Enums.FiberServiceWorkOrderStatus.FastwebBulkProvisioningOrderUploaded
                    : DTO.Enums.FiberServiceWorkOrderStatus.FastwebBulkProvisioningFailed;

                var eventType = result
                    ? DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningOrderUploadCompleted
                    : DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningOrderUploadFailed;

                var message = result
                    ? JsonSerializer.ObjectToString(order)
                    : $"Error uploading file {fileToUpload.FileName}{Environment.NewLine}{error}";
                Shared.CreateOperation(serviceOperationHelper, ParentWorkflow, workOrder.WorkOrderId,
                    eventType, result, message, processingDateUtc);

                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrder.WorkOrderId, workOrderStatus, processingDateUtc);

                if (!result)
                {
                    SendOperatorNotification(DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningOrderUploadFailed,
                        order.ServiceId, order.OLORequestId,
                        fileToUpload.FileName, message);
                }
            }

            if (result)
            {
                deliveryModelInterface.SetFiberServiceFastwebBulkRequestFileUploaded(fileToUpload.FileId);
            }
        }

        #endregion

        #region Download

        private void DownloadFiles()
        {
            using (var client = new FastwebSftpHelper())
            {
                var filesToDownload = client.ListFilesToDownload();

                foreach (var fileToDownload in filesToDownload)
                {
                    Result.DownloadPicked++;
                    DownloadFile(fileToDownload, client);
                }
            }
        }

        private void DownloadFile(string fileToDownload, FastwebSftpHelper sftpHelper)
        {
            var currentDetail = new ReadModel.FWBulkProvisioningSyncSftpDownloadDetail
            {
                RemoteFileName = fileToDownload,
            };
            Result.DownloadDetails.Add(currentDetail);

            deliveryModelInterface.BeginTransaction();

            try
            {
                var responseFileId = CreateResponseFile(fileToDownload);
                if (responseFileId.HasValue)
                {
                    sftpHelper.DownloadFile(fileToDownload);
                }

                currentDetail.MoveToDoneSucceeded = sftpHelper.MoveFileToDone(fileToDownload);
                if (!currentDetail.MoveToDoneSucceeded)
                {
                    var localFilePath = Path.Combine(Shared.OrdersImportPath, fileToDownload);
                    File.Delete(localFilePath);

                    throw new Exception($"An error occurred while moving file '{fileToDownload}' to Done directory.");
                }

                deliveryModelInterface.CommitTransaction();
                Result.DownloadProcessed++;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                SendOperatorNotification(DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningDownloadFailed,
                    0, string.Empty,
                    fileToDownload, ex.ToString());
                currentDetail.ExceptionContent = ex.ToString();
                Result.DownloadError++;
            }
        }

        private int? CreateResponseFile(string fileToDownload)
        {
            var fileName = Path.GetFileNameWithoutExtension(fileToDownload);
            var fileExtension = Path.GetExtension(fileToDownload);
            if (!fileExtension.Equals(".csv", StringComparison.CurrentCultureIgnoreCase))
            {
                throw new Exception($"Invalid remote file extensions: '{fileToDownload}'. Expected '.csv'.");
            }

            var fileNameSections = fileName.Split('_');
            if (fileNameSections.Length != 3)
            {
                throw new Exception($"Invalid remote file name: '{fileToDownload}'.");
            }

            var fileNamePrefix = fileNameSections[0];
            var fileTypeRaw = fileNameSections[1];
            var fileTimestampRaw = fileNameSections[2];

            var fileType = GetResponseFileTypeByName(fileTypeRaw);
            if (fileType == DTO.Enums.FiberServiceFastwebBulkFileTypes.Ignore)
            {
                return null;
            }

            var fileId = deliveryModelInterface.CreateFiberServiceFastwebBulkResponseFile(fileType, fileToDownload, fileNamePrefix);
            return fileId;
        }

        private static DTO.Enums.FiberServiceFastwebBulkFileTypes GetResponseFileTypeByName(string fileTypeRaw)
        {
            switch (fileTypeRaw.ToLower())
            {
                case "ordererrors":
                    return DTO.Enums.FiberServiceFastwebBulkFileTypes.OrderError;

                case "ordersenderror":
                    return DTO.Enums.FiberServiceFastwebBulkFileTypes.OrderSendError;

                case "ordersendsuccess":
                    return DTO.Enums.FiberServiceFastwebBulkFileTypes.OrderSendSuccess;

                case "ordererror":
                    return DTO.Enums.FiberServiceFastwebBulkFileTypes.Ignore;

                default:
                    throw new Exception($"Unrecognized file type: '{fileTypeRaw}'");
            }
        }

        #endregion

        private void SendOperatorNotification(DTO.Enums.FiberServiceEventType eventType, int serviceId, string oloRequestId, string fileName = null, string error = null)
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberBulkProvisioningEventToOperator", new DTO.FiberServiceBulkProvisioningEventOperatorNotification
            {
                ServiceId = serviceId,
                OLORequestId = oloRequestId,
                EventType = eventType,
                EventDate = processingDateUtc,
                FileName = fileName,
                Error = error
            });
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}