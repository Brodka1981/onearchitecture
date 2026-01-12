using Aruba.Config;
using Aruba.Config.Entities;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Controllers
{

    public class CreateCustomerDocumentFileValidator : ApiControllerValidatorBase<DTO.CreateCustomerDocumentFileRequest>
    {
        private int fileLength = 3000000;
        private int voiceFileLength = 10000000;

        public CreateCustomerDocumentFileValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.CreateCustomerDocumentFileRequest request)
        {

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_GENERIC_INVALID_REQUEST);
            }

            if (string.IsNullOrEmpty(request.SourceFileName) || request.SourceFileName.Length > 50)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_FILE_NAME_TOO_LONG);
            }

            if (!Regex.Match(request.SourceFileName, "^.+(?i)(.jpeg|.jpg|.bmp|.png|.pdf)$").Success)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_FILE_NAME_INVALID);
            }

            request.SourceFileName = request.SourceFileName.RemoveIllegalChars();

            if (request.SecureContent == null || request.SecureContent.SecureData.Length < 1)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_FILE_CONTENT_INVALID);
            }

            if (Regex.Match(request.SourceFileName, "^.+(?i)(.jpeg|.jpg|.bmp|.png)$").Success)
                CheckImageContentCorrect(request);

        }

        private void CheckImageContentCorrect(DTO.CreateCustomerDocumentFileRequest request)
        {
            try
            {
                using (Stream stream = new MemoryStream(request.SecureContent.GetClearValue()))
                {
                    var referenceFileLength = request.CustomerDocumentFileType == DTO.Enums.CustomerDocumentFileType.Voice
                        ? voiceFileLength
                        : fileLength;

                    if (stream.Length > referenceFileLength)
                        throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_FILE_SIZE_INVALID);

                    using (Bitmap bitmap = new Bitmap(stream))
                    {

                        System.Drawing.Imaging.ImageFormat imageFormat = null;
                        switch (Path.GetExtension(request.SourceFileName).ToLower())
                        {
                            case ".jpg":
                            case ".jpeg":
                                imageFormat = System.Drawing.Imaging.ImageFormat.Jpeg;
                                break;
                            case ".bmp":
                                imageFormat = System.Drawing.Imaging.ImageFormat.Bmp;
                                break;
                            case ".png":
                                imageFormat = System.Drawing.Imaging.ImageFormat.Png;
                                break;
                        }

                        if (imageFormat == null || !bitmap.RawFormat.Equals(imageFormat))
                        {
                            throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_FILE_CONTENT_INVALID);
                        }
                    }
                }

            }
            catch (WorkflowOperationException ex)
            {
                throw ex;
            }
            catch (Exception)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DOCUMENT_FILE_CONTENT_INVALID);
            }
        }
    }
}