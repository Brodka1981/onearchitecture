using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Text.RegularExpressions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract
{
    public class AttachmentHelper
    {
        private readonly TECHNO_COMM_ModelInterface modelInterface;
        private readonly TECHNO_COMM_ReadModelInterface readModelInterface;

        private readonly string storagePath;
        private readonly string tempStoragePath;

        public AttachmentHelper(TECHNO_COMM_ReadModelInterface readModelInterface, TECHNO_COMM_ModelInterface modelInterface)
        {
            this.modelInterface = modelInterface;
            this.readModelInterface = readModelInterface;

            storagePath = ConfigurationManager.AppSettings["ContractAttachmentsStoragePath"];
            tempStoragePath = ConfigurationManager.AppSettings["ContractAttachmentsTempStoragePath"];
        }

        public void Save(int contractId, string contractCode, DTO.CommercialContractAttachmentInfo attachment)
        {
            string storageFilename = attachment.InternalFilename;
            if (string.IsNullOrWhiteSpace(storageFilename))
            {
                storageFilename = CalculateStorageFilename(contractCode, attachment.Filename);
            }

            if (attachment.InternalId != null)
            {
                SaveStorageFile(attachment.InternalId.Value, storageFilename);
            }

            DateTime? uploadDateUtc = attachment.UploadDate.HasValue ? (DateTime?)attachment.UploadDate.Value.ToUniversalTime() : null;

            modelInterface.InsertCommercialContractAttachment(contractId, attachment.Filename, storageFilename, uploadDateUtc);
        }

        public void Copy(int oldContractId, int newContractId, string newContractCode, DateTime? forcedUploadDate = null)
        {
            List<ReadModel.CommercialContractAttachmentInfo> attachments = readModelInterface.GetCommercialContractAttachments(oldContractId);

            foreach (ReadModel.CommercialContractAttachmentInfo attachment in attachments)
            {
                DTO.CommercialContractAttachmentInfo clonedAttachment = CloneAttachment(attachment);
                if (clonedAttachment != null)
                {
                    if (forcedUploadDate.HasValue)
                    {
                        clonedAttachment.UploadDate = forcedUploadDate;
                    }

                    Save(newContractId, newContractCode, clonedAttachment);
                }
            }
        }

        private DTO.CommercialContractAttachmentInfo CloneAttachment(ReadModel.CommercialContractAttachmentInfo attachment)
        {
            DTO.CommercialContractAttachmentInfo clonedAttachment = null;

            byte[] content = GetStorageFile(attachment.InternalFilename);
            if (content != null)
            {
                Guid tempFileId = SaveTemporaryFile(content);

                clonedAttachment = new DTO.CommercialContractAttachmentInfo()
                {
                    AttachmentId = -1,
                    InternalId = tempFileId,
                    Filename = attachment.Filename,
                    InternalFilename = null,
                    UploadDate = attachment.UploadDate.HasValue ? (DateTime?)DateTime.SpecifyKind(attachment.UploadDate.Value, DateTimeKind.Utc) : null
                };
            }

            return clonedAttachment;
        }

        private static string CalculateStorageFilename(string contractCode, string filename)
        {
            string contractDesc = Regex.Replace(contractCode, "[^0-9a-zA-Z_-]", "_");
            string extension = Path.GetExtension(filename);
            string entropy = Guid.NewGuid().ToString();
            string name = filename;

            if (name.Length > 50)
            {
                name = name.Substring(0, 50);
            }
            name = Path.GetFileNameWithoutExtension(name);

            return string.Format("{0}_{1}_{2}{3}", contractDesc, name, entropy, extension);
        }

        private byte[] GetStorageFile(string storageFilename)
        {
            byte[] content = null;

            string filePath = Path.Combine(storagePath, storageFilename);
            if (File.Exists(filePath))
            {
                content = File.ReadAllBytes(filePath);
            }

            return content;
        }

        private void SaveStorageFile(Guid tempFileId, string storageFilename)
        {
            if (!Directory.Exists(storagePath))
            {
                Directory.CreateDirectory(storagePath);
            }

            File.Copy(Path.Combine(tempStoragePath, tempFileId.ToString()), Path.Combine(storagePath, storageFilename));
        }

        private Guid SaveTemporaryFile(byte[] content)
        {
            if (!Directory.Exists(tempStoragePath))
            {
                Directory.CreateDirectory(tempStoragePath);
            }

            var tempFileId = Guid.NewGuid();
            File.WriteAllBytes(Path.Combine(tempStoragePath, tempFileId.ToString()), content);

            return tempFileId;
        }
    }
}