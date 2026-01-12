using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.MessageBrokerSystem.Entities;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.WebApi.Notifications.Controllers.File
{
    public sealed class TempAttachmentMultipartFormDataStreamProvider : MultipartFormDataStreamProvider
    {
        bool isFileAlreadyProcessed;
        long? _fileSize;

        public Guid ComputedGuid { get; private set; }

        public string SentFileName { get; private set; }

        public string SavedFileName { get; private set; }

        public string RelativeFilePath
        {
            get
            {
                return AttachmentsHelper.GetRelativePath(RootPath, LocalFilePath);
            }
        }

        public string LocalFilePath
        {
            get
            {
                return Path.Combine(RootPath, SavedFileName);
            }
        }

        public long FileSize
        {
            get
            {
                if (_fileSize == null)
                {
                    var fi = new FileInfo(LocalFilePath);
                    _fileSize = fi.Length;
                }
                return _fileSize.Value;
            }
        }

        public string FileMimeType { get; private set; }        

        public TempAttachmentMultipartFormDataStreamProvider()
            : base(AttachmentsHelper.TemporaryFilesPath)
        {
            isFileAlreadyProcessed = false;
            _fileSize = null;
        }

        public override string GetLocalFileName(HttpContentHeaders headers)
        {
            if (isFileAlreadyProcessed) //more than one file sent
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_NR_OF_FILES_SENT);

            isFileAlreadyProcessed = true;
            SentFileName = headers.ContentDisposition.FileName.Trim('"');
            if (headers.ContentType != null)
            {
                FileMimeType = headers.ContentType.MediaType;
                ValidateMime();
            }
            
            do
            {
                ComputedGuid = Guid.NewGuid();
                SavedFileName = ComputedGuid.ToString() + Path.GetExtension(SentFileName);
            } while (System.IO.File.Exists(LocalFilePath));

            return SavedFileName;
        }

        private void ValidateMime()
        {
            var fileExtensionMime = MimeMapping.GetMimeMapping(SentFileName);
            if (!string.IsNullOrEmpty(fileExtensionMime) && FileMimeType != fileExtensionMime)
            {
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_FILE_MIME_MISMATCH);
            }
        }
    }
}