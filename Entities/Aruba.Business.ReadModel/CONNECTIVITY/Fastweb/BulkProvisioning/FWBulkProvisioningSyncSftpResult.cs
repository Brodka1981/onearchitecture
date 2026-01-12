using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FWBulkProvisioningSyncSftpResults
    {
        public int UploadPicked { get; set; }
        public int UploadProcessed { get; set; }
        public int UploadError { get; set; }
        public string UploadException { get; set; }
        public List<FWBulkProvisioningSyncSftpUploadDetail> UploadDetails { get; set; }

        public int DownloadPicked { get; set; }
        public int DownloadProcessed { get; set; }
        public int DownloadError { get; set; }
        public string DownloadException { get; set; }
        public List<FWBulkProvisioningSyncSftpDownloadDetail> DownloadDetails { get; set; }
    }

    public class FWBulkProvisioningSyncSftpUploadDetail
    {
        public int FileId { get; set; }
        public string FileName { get; set; }
        public string ExceptionContent { get; set; }
    }

    public class FWBulkProvisioningSyncSftpDownloadDetail
    {
        public string RemoteFileName { get; set; }
        public bool MoveToDoneSucceeded { get; set; }
        public string ExceptionContent { get; set; }
    }
}