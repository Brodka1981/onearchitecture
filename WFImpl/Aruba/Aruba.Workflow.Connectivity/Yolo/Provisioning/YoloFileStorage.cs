using Aruba.MessageBrokerSystem.Entities;
using Renci.SshNet;
using Renci.SshNet.Sftp;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Yolo
{
    public class YoloFileStorage
    {
        public static readonly YoloFileStorage CyberSecurity = new YoloFileStorage("CyberSecurity");
        public static readonly YoloFileStorage HomeAssistance = new YoloFileStorage("HomeAssistance");

        private readonly string configServiceKey;

        private string RequestFilenameTemplate => GetConfigEntry("RequestFilenameTemplate");
        private string ResultFilenamePattern => GetConfigEntry("ResultFilenamePattern") ?? ".*";
        private string RequestServiceNumberTemplate => GetConfigEntry("ServiceNumberTemplate") ?? ($"Aru{configServiceKey}");

        public string GetRequestFilePath(string filename, bool isProcessed) => $"{(isProcessed ? ProcessedRequestFilesPath : RequestFilesPath)}/{filename}";
        public string GetResultFilePath(string filename, bool isProcessed) => $"{(isProcessed ? ProcessedResultFilesPath : ResultFilesPath)}/{filename}";

        public string RequestFilesPath => GetConfigEntry("RequestFilesPath");
        public string ResultFilesPath => GetConfigEntry("ResultFilesPath");

        public string ProcessedRequestFilesPath => GetConfigEntry("ProcessedRequestFilesPath");
        public string ProcessedResultFilesPath => GetConfigEntry("ProcessedResultFilesPath");

        private YoloFileStorage(string configServiceKey)
        {
            this.configServiceKey = configServiceKey;
        }

        public bool IsValidResultFilename(string filename) => Regex.IsMatch(filename, ResultFilenamePattern, RegexOptions.IgnoreCase);
        public string CreateRequestFilename(string batchId) => string.Format(RequestFilenameTemplate, batchId);
        public string CreateServiceNumber(string serviceNumber) => string.Format(RequestServiceNumberTemplate, serviceNumber);

        public static YoloFileStorage For(ReadModel.Enums.FiberServiceAdditionalServiceType serviceType)
        {
            switch (serviceType)
            {
                case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus:
                    return CyberSecurity;

                case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance:
                    return HomeAssistance;
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_MAPPINGNOTDEFINED.AddPar($"{nameof(YoloFileStorage)}.{nameof(For)}", serviceType.ToString()));
        }

        public static SftpClient OpenConnection()
        {
            string host = ConfigurationManager.AppSettings.Get("Fiber.Yolo.Provisioning.Sftp.Host").Trim();
            int port = ConfigurationManager.AppSettings.Get("Fiber.Yolo.Provisioning.Sftp.Port").ToInt(22);
            string username = ConfigurationManager.AppSettings.Get("Fiber.Yolo.Provisioning.Sftp.Username").Trim();
            string password = ConfigurationManager.AppSettings.Get("Fiber.Yolo.Provisioning.Sftp.Password").Trim();

            var connectionInfo = new ConnectionInfo(host, port, username, authenticationMethods: new[] { new PasswordAuthenticationMethod(username, password) });
            var client = new SftpClient(connectionInfo);
            client.Connect();

            return client;
        }

        private string GetConfigEntry(string entryKey) => ConfigurationManager.AppSettings.Get($"Fiber.Yolo.Provisioning.{configServiceKey}.{entryKey}");
    }

    public static class YoloFileStorageOperations
    {
        public static void UploadRequestFile(this SftpClient client, YoloRequestFile file)
        {
            if (client.Exists(file.ProcessedFilePath)) return;

            using (MemoryStream contentStream = file.AsStream())
            {
                client.UploadFile(input: contentStream, path: file.FilePath);
            }
        }

        public static List<YoloResultFile> GetUnprocessedResultFiles(this SftpClient client, YoloFileStorage storage)
        {
            List<SftpFile> files = client.ListDirectory(storage.ResultFilesPath)
                .Where(item => storage.IsValidResultFilename(item.Name))
                .ToList();

            if (files.Count == 0) return new List<YoloResultFile>();

            var resultFiles = new List<YoloResultFile>();
            foreach (SftpFile file in files)
            {
                using (SftpFileStream ftpFileStream = client.Open(file.FullName, FileMode.Open, FileAccess.Read))
                using (var streamReader = new StreamReader(ftpFileStream))
                {
                    resultFiles.Add(new YoloResultFile(storage, file.Name, content: streamReader.ReadToEnd()));
                }
            }

            return resultFiles;
        }

        public static void ArchiveProcessedResultFiles(this SftpClient client, List<YoloResultFile> files)
        {
            if (files.Count == 0) return;

            client.EnsurePathExists(YoloFileStorage.CyberSecurity.ProcessedResultFilesPath);
            client.EnsurePathExists(YoloFileStorage.HomeAssistance.ProcessedResultFilesPath);

            foreach (YoloResultFile file in files)
            {
                if (client.Exists(file.ProcessedFilePath))
                {
                    client.Delete(file.FilePath);
                }
                else
                {
                    client.RenameFile(file.FilePath, file.ProcessedFilePath);
                }
            }
        }

        public static int GetPendingRequestFilesCount(this SftpClient client, YoloFileStorage storage) => client.ListDirectory(storage.RequestFilesPath).Where(element => !element.IsDirectory).Count();

        private static void EnsurePathExists(this SftpClient client, string path)
        {
            if (client.Exists(path)) return;

            client.CreateDirectory(path);
        }
    }
}
