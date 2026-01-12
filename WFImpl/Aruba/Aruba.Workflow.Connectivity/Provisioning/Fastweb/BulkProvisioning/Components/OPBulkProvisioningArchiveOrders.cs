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
    public class OPBulkProvisioningArchiveOrders : OperationBase<DTO.FWBulkProvisioningArchiveOrdersParameters, ReadModel.FWBulkProvisioningArchiveOrdersResult, NullWorkflowOperationValidator<DTO.FWBulkProvisioningArchiveOrdersParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly ServiceOperationHelper serviceOperationHelper;

        private DateTime processingDateUtc;

        public OPBulkProvisioningArchiveOrders(DTO.FWBulkProvisioningArchiveOrdersParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
        }

        public override void Run()
        {
            processingDateUtc = DateTime.UtcNow;

            Result = new ReadModel.FWBulkProvisioningArchiveOrdersResult();
            Result.ArchiveDetails = new List<ReadModel.FWBulkProvisioningArchiveOrdersDetail>();
            Result.DeleteDetails = new List<ReadModel.FWBulkProvisioningArchiveOrdersDetail>();

            try
            {
                ArchiveFiles();
            }
            catch (Exception ex)
            {
                Result.ArchiveException = ex.ToString();
            }

            try
            {
                CleanArchive();
            }
            catch (Exception ex)
            {
                Result.DeleteException = ex.ToString();
            }
        }

        #region Archive

        private void ArchiveFiles()
        {
            var filesToArchive = deliveryReadModelInterface.GetFiberServiceFastwebBulkFilesToArchive();

            foreach (var fileToArchive in filesToArchive)
            {
                Result.ArchivePicked++;
                ArchiveFile(fileToArchive);
            }
        }

        private void ArchiveFile(ReadModel.FiberServiceFastwebBulkFilesToArchive fileToArchive)
        {
            var currentDetail = new ReadModel.FWBulkProvisioningArchiveOrdersDetail
            {
                FileId = fileToArchive.FileId,
                FileName = fileToArchive.FileName,
                FileKind = fileToArchive.FileKind
            };
            Result.ArchiveDetails.Add(currentDetail);

            deliveryModelInterface.BeginTransaction();

            try
            {
                SetFileOrdersArchived(fileToArchive);

                var sourcePath = fileToArchive.FileKind == ReadModel.Enums.FiberServiceFastwebBulkFileKinds.Request
                    ? Shared.OrdersExportPath
                    : Shared.OrdersImportPath;

                MoveFile(sourcePath, fileToArchive.FileName, Shared.OrdersArchivePath);

                deliveryModelInterface.CommitTransaction();

                currentDetail.IsSuccess = true;
                Result.ArchiveProcessed++;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                SetFileOrdersArchivationError(fileToArchive, ex.ToString());

                currentDetail.ExceptionContent = ex.ToString();
                Result.ArchiveError++;
            }
        }

        private void SetFileOrdersArchived(ReadModel.FiberServiceFastwebBulkFilesToArchive fileToArchive)
        {
            var fileOrders = fileToArchive.FileKind == ReadModel.Enums.FiberServiceFastwebBulkFileKinds.Request
                ? deliveryReadModelInterface.GetFiberServiceFastwebBulkProvisioning(fiberServiceFastwebBulkRequestFileId: fileToArchive.FileId)
                : deliveryReadModelInterface.GetFiberServiceFastwebBulkProvisioning(fiberServiceFastwebBulkResponseFileId: fileToArchive.FileId);

            foreach (var order in fileOrders)
            {
                var workOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(order.WorkOrderId);

                if (fileToArchive.FileKind == ReadModel.Enums.FiberServiceFastwebBulkFileKinds.Response)
                {
                    //deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrder.WorkOrderId,
                    //    DTO.Enums.FiberServiceWorkOrderStatus.FastwebBulkProvisioningOrderArchived, processingDateUtc);

                    deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrder.WorkOrderId,
                        DTO.Enums.FiberServiceWorkOrderStatus.FastwebBulkProvisioningCompleted, processingDateUtc);

                    deliveryModelInterface.SetFiberServiceWorkOrderFinalized(workOrder.WorkOrderId, true);
                }

                Shared.CreateOperation(serviceOperationHelper, ParentWorkflow, workOrder.WorkOrderId,
                     DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningOrderArchiveCompleted,
                     true, $"{fileToArchive.FileKind}: {fileToArchive.FileName}", processingDateUtc);
            }

            if (fileToArchive.FileKind == ReadModel.Enums.FiberServiceFastwebBulkFileKinds.Request)
            {
                deliveryModelInterface.SetFiberServiceFastwebBulkRequestFileArchived(fileToArchive.FileId);
            }
            else
            {
                deliveryModelInterface.SetFiberServiceFastwebBulkResponseFileArchived(fileToArchive.FileId);
            }
        }

        private void SetFileOrdersArchivationError(ReadModel.FiberServiceFastwebBulkFilesToArchive fileToArchive, string exceptionError)
        {
            try
            {
                var fileOrders = fileToArchive.FileKind == ReadModel.Enums.FiberServiceFastwebBulkFileKinds.Request
                    ? deliveryReadModelInterface.GetFiberServiceFastwebBulkProvisioning(fiberServiceFastwebBulkRequestFileId: fileToArchive.FileId)
                    : deliveryReadModelInterface.GetFiberServiceFastwebBulkProvisioning(fiberServiceFastwebBulkResponseFileId: fileToArchive.FileId);

                foreach (var order in fileOrders)
                {
                    var workOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(order.WorkOrderId);

                    Shared.CreateOperation(serviceOperationHelper, ParentWorkflow, workOrder.WorkOrderId,
                         DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningOrderArchiveFailed,
                         false, $"Errore durante l'archiviazione.{Environment.NewLine}{exceptionError}", processingDateUtc);
                }
            }
            catch
            {
                ;
            }
        }

        #endregion

        #region Cleanup

        private void CleanArchive()
        {
            var filesToDelete = deliveryReadModelInterface.GetFiberServiceFastwebBulkFilesToDelete(Shared.ArchiviationLifetimeDays);

            foreach (var fileToDelete in filesToDelete)
            {
                Result.DeletePicked++;
                DeleteFile(fileToDelete);
            }
        }

        private void DeleteFile(ReadModel.FiberServiceFastwebBulkFilesToDelete fileToDelete)
        {
            var currentDetail = new ReadModel.FWBulkProvisioningArchiveOrdersDetail
            {
                FileId = fileToDelete.FileId,
                FileName = fileToDelete.FileName,
                FileKind = fileToDelete.FileKind
            };
            Result.DeleteDetails.Add(currentDetail);

            deliveryModelInterface.BeginTransaction();

            try
            {
                if (fileToDelete.FileKind == ReadModel.Enums.FiberServiceFastwebBulkFileKinds.Request)
                {
                    deliveryModelInterface.SetFiberServiceFastwebBulkRequestFileDeleted(fileToDelete.FileId);
                }
                else
                {
                    deliveryModelInterface.SetFiberServiceFastwebBulkResponseFileDeleted(fileToDelete.FileId);
                }

                var archiveFilePath = Path.Combine(Shared.OrdersArchivePath, fileToDelete.FileName);
                File.Delete(archiveFilePath);

                deliveryModelInterface.CommitTransaction();

                currentDetail.IsSuccess = true;
                Result.DeleteProcessed++;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                currentDetail.ExceptionContent = ex.ToString();
                Result.DeleteError++;
            }
        }

        #endregion

        private void MoveFile(string sourcePath, string fileName, string destinationPath)
        {
            var sourceFilePath = Path.Combine(sourcePath, fileName);
            var destinationFilePath = Path.Combine(destinationPath, fileName);

            File.Move(sourceFilePath, destinationFilePath);
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}