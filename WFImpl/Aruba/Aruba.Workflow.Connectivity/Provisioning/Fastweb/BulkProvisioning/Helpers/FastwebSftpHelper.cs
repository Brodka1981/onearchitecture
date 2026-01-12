using Aruba.Interfaces.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;

namespace Aruba.Workflow.Connectivity.FastwebBulkProvisioning.Helpers
{
    internal class FastwebSftpHelper : IDisposable
    {
        private readonly SFTPClient sftpClient;

        public FastwebSftpHelper()
        {
            var hostname = ConfigurationManager.AppSettings["FastwebBulk.Sftp.Hostname"];
            var port = ConfigurationManager.AppSettings["FastwebBulk.Sftp.Port"].ToInt(22);
            var username = ConfigurationManager.AppSettings["FastwebBulk.Sftp.Username"];
            var password = ConfigurationManager.AppSettings["FastwebBulk.Sftp.Password"];

            sftpClient = new SFTPClient(hostname, port, username, password);
        }

        public void UploadFile(string fileName)
        {
            var fullPath = Path.Combine(Shared.OrdersExportPath, fileName);
            sftpClient.UploadFile(fullPath, Shared.SftpUploadPath);
        }

        public List<string> ListFilesToDownload()
        {
            return sftpClient.GetFileList(Shared.SftpDownloadPath)
                .Where(x => x.EndsWith(".csv", StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

        public void DownloadFile(string fileName)
        {
            var remoteFullPath = Path.Combine(Shared.SftpDownloadPath, fileName);
            sftpClient.DownloadFile(remoteFullPath, Shared.OrdersImportPath);
        }

        /// <summary>
        /// Return false if move does not succeed
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public bool MoveFileToDone(string fileName)
        {
            var remoteFullPath = Path.Combine(Shared.SftpDownloadPath, fileName);
            var doneFullPath = Path.Combine(Shared.SftpDownloadDonePath, fileName);

            try
            {
                sftpClient.MoveFile(remoteFullPath, doneFullPath);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            sftpClient.Dispose();
        }
    }
}
