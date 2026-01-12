using Aruba.Interfaces.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fastweb.BulkProvisioning.Models;
using System;
using System.Configuration;
using System.IO;
using System.Xml.Linq;

namespace Aruba.Workflow.Connectivity.Provisioning.Fastweb.BulkProvisioning
{
    internal class FastwebSftpHelper
    {
        private readonly SFTPClient sftpClient;
        private readonly SessionData sessionData;

        private FastwebSftpHelper()
        {
            sessionData = new SessionData()
            {
                HostName = ConfigurationManager.AppSettings["FastwebBulk.HostName"],
                PortNumber = Convert.ToInt32(ConfigurationManager.AppSettings["FastwebBulk.PortNumber"]),
                UserName = ConfigurationManager.AppSettings["FastwebBulk.UserName"],
                Password = ConfigurationManager.AppSettings["FastwebBulk.Password"],
            };

            sftpClient = new SFTPClient(sessionData);
        }

        public static FastwebSftpHelper New { get => new FastwebSftpHelper(); }

        public bool UploadOrder(string fullPath)
        {
            if (Path.GetExtension(fullPath) != ".xlsx")
            {
                throw new Exception("Only .xlsx file are allowed!");
            }

            return sftpClient.UploadFile(fullPath, remotePathToUpload);
        }

        public FastwebSftpDownloadsInfo DownloadFilesFromFolder(bool delete = false)
        {
            var results = new FastwebSftpDownloadsInfo();

            var fileList = sftpClient.GetFileList(remotePathToDownload);

            foreach (var file in fileList)
            {
                var result = new FastwebSftpDownloadInfo
                {
                    Name = Path.GetFileName(file)
                };

                var fullPath = Path.Combine(remotePathToDownload, result.Name);
                
                result.IsDownloadedOk = sftpClient.DownloadFile(fullPath, localPathToDownload);
                
                if (delete)
                {
                    result.IsRemovedOk = sftpClient.RemoveFile(file);
                }

                results.RemoteFiles.Add(result);
            }

            return results;
        }
    }
}
