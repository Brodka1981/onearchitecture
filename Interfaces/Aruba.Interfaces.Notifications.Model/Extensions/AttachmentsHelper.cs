using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using System.IO;

namespace Aruba.Interfaces.Notifications.Model.Extensions
{
    public static class AttachmentsHelper
    {
        /// <summary>
        /// Stored Attachments root folder
        /// </summary>
        public static string AttachableFilesPath { get { return ConfigurationManager.AppSettings["AttachableFilesPath"]; } }
        /// <summary>
        /// Temp Attachments root folder
        /// </summary>
        public static string TemporaryFilesPath { get { return ConfigurationManager.AppSettings["TemporaryFilesPath"]; } }
        /// <summary>
        /// Temporary file validity in minutes after upload (default 30)
        /// </summary>
        public static int TempFilesExpireMinutes { get { return ConfigurationManager.AppSettings["TempFilesExpireMinutes"].ToInt(30); } }
        /// <summary>
        /// Maximun file size in bytes (default 10MB)
        /// </summary>
        public static int MaxFileSize { get { return ConfigurationManager.AppSettings["MaxFileSize"].ToInt(10485760); } }
        /// <summary>
        /// Maximun mail size in bytes (default 10MB)
        /// </summary>
        public static int MaxMailSize { get { return ConfigurationManager.AppSettings["MaxMailSize"].ToInt(10485760); } }

        public static List<string> GetTemporaryAttachments()
        {
            if (string.IsNullOrEmpty(TemporaryFilesPath))
                return null;

            return Directory
                .GetFiles(TemporaryFilesPath, "*.*", SearchOption.AllDirectories)
                .Select(f => GetRelativePath(TemporaryFilesPath, f))
                .ToList();
        }

        public static string GetRelativePath(string rootPath, string fullPath)
        {
            return fullPath.Remove(0, rootPath.Length).Trim('/', '\\');
        }

        public static List<RM.AttachableFile> GetAttachableFiles(string path = null)
        {
            var root = AttachableFilesPath;
            var absolutePath = GetAbsolutePath(root, path);

            if (!System.IO.Directory.Exists(absolutePath))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_PATH_NOT_EXISTS);

            var result = new List<RM.AttachableFile>();
            result.AddRange(System.IO.Directory.GetDirectories(absolutePath).Select(d => new RM.AttachableFile { Name = d.Substring(root.Length + 1), IsFolder = true }));
            result.AddRange(System.IO.Directory.GetFiles(absolutePath).Select(d => new RM.AttachableFile { Name = d.Substring(root.Length + 1), IsFolder = false }));

            return result;
        }

        public static void ValidateAttachment(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_ATTACHMENT_PATH);

            var absolutePath = GetStoredAbsolutePath(filePath);

            if (!System.IO.File.Exists(absolutePath))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_ATTACHMENT_NOT_EXISTS);
        }

        public static string GetStoredAbsolutePath(string path)
        {
            return GetAbsolutePath(AttachableFilesPath, path);
        }

        public static string GetTempAbsolutePath(string path)
        {
            return GetAbsolutePath(TemporaryFilesPath, path);
        }

        private static string GetAbsolutePath(string root, string path)
        {
            if (path == null)
                path = string.Empty;

            if (path.StartsWith("\\"))
                path = path.Substring(1);

            return System.IO.Path.Combine(root, path);
        }
    }
}
