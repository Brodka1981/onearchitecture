using Aruba.Interfaces.Helpers;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPSyncSFTPFiles : OperationBase<DTO.WFSyncSFTPFiles_Request, ReadModel.WFSyncSFTPFiles_Response, NullWorkflowOperationValidator<DTO.WFSyncSFTPFiles_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPSyncSFTPFiles(DTO.WFSyncSFTPFiles_Request parameter)
            : base(parameter)
        {
        }

        public override void Run()
        {
            var filesInSFtp = new List<string>();
            var filesJustPresent = new List<string>();

            //Take configurations
            var sftpIpAddress = ConfigurationManager.AppSettings.Get(string.Format("{0}_SFTPIpAddress", Parameter.ConfigurationsPrefix));
            var sftpUsername = ConfigurationManager.AppSettings.Get(string.Format("{0}_SFTPUsername", Parameter.ConfigurationsPrefix));
            var sftpBasePath = ConfigurationManager.AppSettings.Get(string.Format("{0}_SFTPBasePath", Parameter.ConfigurationsPrefix));
            var filesToSyncPatternRegex = ConfigurationManager.AppSettings.Get(string.Format("{0}_FileNamePatternRegex", Parameter.ConfigurationsPrefix));
            var patternRegex = new Regex(filesToSyncPatternRegex);
            var localTempPath = ConfigurationManager.AppSettings.Get(string.Format("{0}_LocalTempPath", Parameter.ConfigurationsPrefix));
            var localPathsToCheck = ConfigurationManager.AppSettings.Get(string.Format("{0}_LocalPathsToCheck", Parameter.ConfigurationsPrefix)).ToListString(',');
            var localDestinationPath = ConfigurationManager.AppSettings.Get(string.Format("{0}_LocalDestinationPath", Parameter.ConfigurationsPrefix));
            var takeOnlyNewerFiles = ConfigurationManager.AppSettings.Get(string.Format("{0}_TakeOnlyNewerFiles", Parameter.ConfigurationsPrefix)).ToBool();
            var privateKeyPath = ConfigurationManager.AppSettings.Get(string.Format("{0}_PrivateKeyPath", Parameter.ConfigurationsPrefix));
            var privateKeyPassphrase = ConfigurationManager.AppSettings.Get(string.Format("{0}_PrivateKeyPassphrase", Parameter.ConfigurationsPrefix));
            var isPassphraseEncryptedString = ConfigurationManager.AppSettings.Get(string.Format("{0}_IsPassphraseEncrypted", Parameter.ConfigurationsPrefix));
            var isPassphraseEncrypted = false;
            bool.TryParse(isPassphraseEncryptedString, out isPassphraseEncrypted);

            //Create local path temp
            localTempPath = Path.Combine(localTempPath, Guid.NewGuid().ToString());
            Directory.CreateDirectory(localTempPath);

            var result = new ReadModel.WFSyncSFTPFiles_Response();
            result.SyncronizedFiles = new List<string>();

            //Open sftp client 
            var sftpClient = new SFTPClient(sftpIpAddress, sftpUsername, privateKeyPath, privateKeyPassphrase, isPassphraseEncrypted);

            //Get files from Sftp
            try
            {
                var allFilesInSFtp = sftpClient.GetFileList(sftpBasePath);
                filesInSFtp = allFilesInSFtp
                    .Where(f => patternRegex.IsMatch(f))
                    .OrderByDescending(f => f)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesIntranetOperator.ERR_SFTP_SYNC_REMOTE_GETFILES.AddPar(ex.ToString()));
            }

            //Get files just present            
            try
            {
                var allFilesJustPresent = new List<string>();
                foreach (var localPathToCheck in localPathsToCheck)
                {
                    if (Directory.Exists(localPathToCheck))
                    {
                        var files = Directory.GetFiles(localPathToCheck);

                        if (files != null)
                        {
                            allFilesJustPresent.AddRange(files.Select(f => Path.GetFileName(f)));
                        }
                    }
                }

                filesJustPresent = allFilesJustPresent
                    .Where(f => patternRegex.IsMatch(f))
                    .OrderByDescending(f => f)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesIntranetOperator.ERR_SFTP_SYNC_LOCAL_GETFILES.AddPar(ex.ToString()));
            }


            //Take only newer Files
            try
            {
                if (takeOnlyNewerFiles && filesJustPresent.Any())
                {
                    var newerLocalFile = filesJustPresent.FirstOrDefault();
                    var newerLocalFilePositionInFtp = filesInSFtp.FindIndex(f => f.Contains(newerLocalFile));
                    if (newerLocalFilePositionInFtp >= 0)
                    {
                        filesInSFtp = filesInSFtp.Take(newerLocalFilePositionInFtp).ToList();
                    }
                    else
                    {
                        filesInSFtp.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesIntranetOperator.ERR_SFTP_SYNC_GET_NEWER.AddPar(ex.ToString()));
            }

            //Search and download files not just present
            foreach (var fileInSFtp in filesInSFtp)
            {
                if (!filesJustPresent.Any(f => fileInSFtp.Contains(f)))
                {
                    try
                    {
                        sftpClient.DownloadFile(Path.Combine(sftpBasePath, fileInSFtp), localTempPath);
                        MoveFile(Path.Combine(localTempPath, fileInSFtp), localDestinationPath, true);
                        result.SyncronizedFiles.Add(fileInSFtp);
                    }
                    catch (Exception ex)
                    {
                        throw new WorkflowOperationException(MessageCodesIntranetOperator.ERR_SFTP_SYNC_DOWNLOAD_AND_MOVE_FILE.AddPar(ex.ToString()));
                    }

                }
            }

            //Remove temp directory
            Directory.Delete(localTempPath, true);

            Result = result;
        }

        public override void Reverse()
        {
        }

        private void MoveFile(string sourcePath, string destination, bool decompressIfNecessary)
        {
            if (decompressIfNecessary)
            {
                CompressorUtil.DecompressFile(sourcePath, destination);
            }
            else
            {
                File.Move(sourcePath, destination);
            }
        }

    }
}
