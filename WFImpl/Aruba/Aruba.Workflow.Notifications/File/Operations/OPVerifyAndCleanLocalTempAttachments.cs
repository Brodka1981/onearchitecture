using System;
using System.Linq;
using System.IO;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Utils;
using Aruba.Interfaces.Notifications.Model.Extensions;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.File.Operations
{
    public class OPVerifyAndCleanLocalTempAttachments : OperationBase<DTO.WFCleanTempAttachmentsInternal, 
        RM.WFCleanTempAttachmentsResult, NullWorkflowOperationValidator<DTO.WFCleanTempAttachmentsInternal>>
    {
        public OPVerifyAndCleanLocalTempAttachments(DTO.WFCleanTempAttachmentsInternal parameter) : base(parameter)
        {
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            Result = new RM.WFCleanTempAttachmentsResult();

            var tempFilesPath = AttachmentsHelper.TemporaryFilesPath;
            var localFilesNames = AttachmentsHelper.GetTemporaryAttachments();

            if (!localFilesNames.Any())
                return;

            var modelInterface = new NOTIFICATIONV2_ModelInterface(UserContext);

            foreach (var localFilesNamesBatch in localFilesNames.Batch(Parameter.Limit))
            {
                var existanceResults = modelInterface.ExistsTempAttachments(localFilesNamesBatch.ToList());
                var filesToDelete = existanceResults
                    .Where(res => res.Value)
                    .Select(res => res.Key)
                    .ToList();
                foreach (var fileRelativePath in filesToDelete)
                {
                    try
                    {
                        var fullAttachmentPath = Path.Combine(tempFilesPath, fileRelativePath);
                        System.IO.File.Delete(fullAttachmentPath);
                        Result.DeletedFiles.Add(fileRelativePath);
                    }
                    catch (Exception ex)
                    {
                        Result.SkippedFiles.Add(fileRelativePath, ex);
                    }
                }
            }
        }
    }
}
