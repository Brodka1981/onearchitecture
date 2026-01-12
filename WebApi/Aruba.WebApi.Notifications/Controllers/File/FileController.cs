using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Notifications.Controllers.Common;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.WebApi.Notifications.Controllers.File
{
    public class FileController : NotificationsControllerBase
    {
        /// <summary>
        /// This method allows the upload of a temporary attachment.
        /// The request must be sent as multipart/form-data and must contain exactly one file.
        /// </summary>
        /// <returns>Returns the guid of the uploaded file.</returns>
        [HttpPost]
        public ApiResponse<Guid> UploadTempAttachment()
        {
            return ExecuteAndCatch(() =>
            {
                if (!Request.Content.IsMimeMultipartContent())
                    throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

                TempAttachmentMultipartFormDataStreamProvider provider = null;
                try
                {
                    provider = new TempAttachmentMultipartFormDataStreamProvider();

                    // ReadAsMultipartAsync causes deadlock on some framework versions..
                    // see http://stackoverflow.com/questions/15201255/request-content-readasmultipartasync-never-returns             
                    Task.Factory
                        .StartNew(() => Request.Content.ReadAsMultipartAsync(provider).Result,
                        CancellationToken.None,
                        TaskCreationOptions.LongRunning, // guarantees separate thread
                        TaskScheduler.Default)
                    .Wait();

                    if (provider.FileSize > AttachmentsHelper.MaxFileSize)
                        throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_EXCEEDED_FILE_SIZE);
                    
                    var model = new NOTIFICATIONV2_ModelInterface(UserContext);
                    model.UploadTempAttachment(
                        provider.ComputedGuid,
                        provider.RelativeFilePath,
                        provider.SentFileName,
                        (int)provider.FileSize,
                        UserContext.UserName);


                    return new ApiResponse<Guid>
                    {
                        Success = true,
                        Body = provider.ComputedGuid
                    };
                }
                catch
                {
                    TryDeletePostedFiles(provider);
                    throw;
                }
            });
        }

        [NonAction]
        private static void TryDeletePostedFiles(MultipartFormDataStreamProvider provider)
        {
            try
            {
                provider.FileData
                    .Select(fd => fd.LocalFileName)
                    .ToList()
                    .ForEach(System.IO.File.Delete);
            }
            catch
            { }
        }
    }
}