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

    public class ChangeDataNoAuthValidator 
    {        

        public void ValidateAttachment(string fileName, byte[] content)
        {
            try
            {
                string extFound = string.Empty;
                string ext = Path.GetExtension(fileName).ToLower().Replace(".","");
                string data_as_hex = BitConverter.ToString(content);
                bool isValid = false;

                if(ext == "jpeg" || ext == "jpg")
                {
                    string magicCheck = data_as_hex.Substring(0, 11);
                    if(magicCheck == "FF-D8-FF-DB" ||
                       magicCheck == "FF-D8-FF-E0" ||
                       magicCheck == "FF-D8-FF-EE" ||
                       magicCheck == "FF-D8-FF-E1")
                    {
                        isValid = true;
                    }
                }
                else if(ext == "png")
                {
                    string magicCheck = data_as_hex.Substring(0, 23);
                    if (magicCheck == "89-50-4E-47-0D-0A-1A-0A")
                    {
                        isValid = true;
                    }
                }
                else if (ext == "pdf")
                {
                    string magicCheck = data_as_hex.Substring(0, 14);
                    if (magicCheck == "25-50-44-46-2D")
                    {
                        isValid = true;
                    }
                }
                               
                if (!isValid)
                {
                    throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.VLD_ATTACHMENT_FILE_CONTENT_INVALID);
                }
            }
            catch (WorkflowOperationException ex)
            {
                throw ex;
            }
            catch (Exception)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.VLD_ATTACHMENT_FILE_CONTENT_INVALID);
            }
            
                     
        }
             
    }
}