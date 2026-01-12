using Aruba;
using Aruba.Interfaces.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Configuration;
using System.IO;
using System.Linq;

namespace UnitTestWorkflow.FWBulkProvisioning
{
    [TestClass]
    public class SFTPClientTests
    {
        private const string basePath = "C:\\Progetti\\Aruba\\FWBulk\\Test";
        private readonly SFTPClient sftpClient;

        public SFTPClientTests()
        {
            var hostname = ConfigurationManager.AppSettings["FastwebBulk.Sftp.Hostname"];
            var port = ConfigurationManager.AppSettings["FastwebBulk.Sftp.Port"].ToInt(22);
            var username = ConfigurationManager.AppSettings["FastwebBulk.Sftp.Username"];
            var password = ConfigurationManager.AppSettings["FastwebBulk.Sftp.Password"];

            sftpClient = new SFTPClient(hostname, port, username, password);
        }

        [TestMethod]
        public void UploadFileTest()
        {
            var fullPath = Path.Combine(basePath, "Test.xlsx");
            sftpClient.UploadFile(fullPath, "/share/tmp");
        }

        [TestMethod]
        public void DownloadFileTest()
        {
            sftpClient.DownloadFile("/share/tmp/Test.xlsx", basePath);
        }

        [TestMethod]
        public void ListFilesTest()
        {
            var files = sftpClient.GetFileList("/share/tmp");
            Assert.IsTrue(files.Any());
        }

        [TestMethod]
        public void MoveFileTest()
        {
            sftpClient.MoveFile("/share/tmp/Test.xlsx", "/share/tmp/Test_moved.xlsx");
        }

        [TestMethod]
        public void DeleteFileTest()
        {
            sftpClient.DeleteFile("/share/tmp/Test_moved.xlsx");
        }
    }
}
