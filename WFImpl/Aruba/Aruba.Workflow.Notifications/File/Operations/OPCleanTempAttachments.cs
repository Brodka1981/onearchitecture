using System;
using Aruba.Interfaces.Notifications.Model;
using System.Collections.Generic;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using System.Linq;
using System.IO;
using Aruba.Interfaces.Notifications.Model.Extensions;

namespace Aruba.Workflow.Notifications.File.Operations
{
    public class OPCleanTempAttachments : OperationBase<DTO.WFCleanTempAttachmentsInternal,
        RM.WFCleanTempAttachmentsResult, NullWorkflowOperationValidator<DTO.WFCleanTempAttachmentsInternal>>
    {
        public OPCleanTempAttachments(DTO.WFCleanTempAttachmentsInternal parameter) : base(parameter)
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

            var modelInterface = new NOTIFICATIONV2_ModelInterface(UserContext);

            var tempFilesPath = AttachmentsHelper.TemporaryFilesPath;

            List<RM.TempAttachment> attachmentsToClean;
            while ((attachmentsToClean =
                modelInterface.CleanTempAttachments(Parameter.Limit, AttachmentsHelper.TempFilesExpireMinutes)).Any())
            {
                foreach (var attachment in attachmentsToClean)
                {
                    try
                    {
                        var fullAttachmentPath = Path.Combine(tempFilesPath, attachment.FilePath);
                        System.IO.File.Delete(fullAttachmentPath);
                        Result.DeletedFiles.Add(attachment.FilePath);
                    }
                    catch (Exception ex)
                    {
                        Result.SkippedFiles.Add(attachment.FilePath, ex);
                    }
                }
            }
        }
    }
}
