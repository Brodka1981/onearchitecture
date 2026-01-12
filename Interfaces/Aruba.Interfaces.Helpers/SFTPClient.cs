using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.IO;

namespace Aruba.Interfaces.Helpers
{
    public class SFTPClient : IDisposable
    {
        private readonly SftpClient _client;

        public SFTPClient(string ipAddress, string username, string password)
        {
            _client = new SftpClient(ipAddress, username, password);
        }

        public SFTPClient(string hostname, int port, string username, string password)
        {
            _client = new SftpClient(hostname, port, username, password);
        }

        public SFTPClient(string hostname, string username, string privateKeyPath, string passphrase, bool isPassphraseEncrypted = true)
        {
            if (!string.IsNullOrEmpty(passphrase) && isPassphraseEncrypted)
            {
                passphrase = passphrase.Decrypt();
            }

            try
            {
                var privateKey = string.IsNullOrEmpty(passphrase) ? new PrivateKeyFile(privateKeyPath) : new PrivateKeyFile(privateKeyPath, passphrase);
                _client = new SftpClient(hostname, username, privateKey);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void UploadFile(string filePath, string destinationPath)
        {
            TryConnect();

            var fileName = Path.GetFileName(filePath);
            var destinationFullPath = ConvertToUnixPathStyle(Path.Combine(destinationPath, fileName));

            using (var fileStream = File.OpenRead(filePath))
            {
                _client.UploadFile(fileStream, destinationFullPath);
            }

            TryDisconnect();
        }

        public void DownloadFile(string remoteFilePath, string destinationPath)
        {
            TryConnect();

            var destinationFilePath = Path.Combine(destinationPath, Path.GetFileName(remoteFilePath));
            remoteFilePath = ConvertToUnixPathStyle(remoteFilePath);

            try
            {
                using (var fileStream = File.OpenWrite(destinationFilePath))
                {
                    _client.DownloadFile(remoteFilePath, fileStream);
                }
            }
            catch
            {
                try
                {
                    if (File.Exists(destinationFilePath))
                    {
                        File.Delete(destinationFilePath);
                    }
                }
                catch
                {
                    // Ignore, we did all best to avoid having stale/malformed file
                }

                throw;
            }

            TryDisconnect();
        }

        public void DeleteFile(string remoteFilePath)
        {
            TryConnect();

            var remoteFilePathUnix = ConvertToUnixPathStyle(remoteFilePath);
            _client.Delete(remoteFilePathUnix);

            TryDisconnect();
        }

        public void MoveFile(string oldFilePath, string newFilePath)
        {
            TryConnect();

            var oldFilePathUnix = ConvertToUnixPathStyle(oldFilePath);
            var newFilePathUnix = ConvertToUnixPathStyle(newFilePath);

            _client.RenameFile(oldFilePathUnix, newFilePathUnix);

            TryDisconnect();
        }

        public List<string> GetFileList(string folderPath, bool returnAll = false)
        {
            TryConnect();

            var fileNames = new List<string>();
            var remoteFiles = _client.ListDirectory(folderPath);

            foreach (var remoteFile in remoteFiles)
            {
                if (remoteFile.IsRegularFile || returnAll)
                {
                    fileNames.Add(remoteFile.Name);
                }
            }

            TryDisconnect();

            return fileNames;
        }

        private void TryConnect()
        {
            TryDisconnect(); // Try to recover connection if broken
            _client.Connect();
        }

        private void TryDisconnect()
        {
            if (_client.IsConnected)
            {
                _client.Disconnect();
            }
        }

        private string ConvertToUnixPathStyle(string path)
        {
            return path.Replace("\\", "/");
        }

        public void Dispose()
        {
            _client.Dispose();
        }
    }
}


