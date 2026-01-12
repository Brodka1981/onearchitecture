using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Http;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using CommonConfig = Aruba.Workflow.WebApi.Common;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.WebApi.Controllers.FormContacts
{
    public class FormContactsController : ApiControllerBase
    {        
        public ApiResponse<PostFormContactResponse> PostFormContact([FromBody] DTO.PostFormContactRequest value)
        {
            return ExecuteWorkflowEx<DTO.PostFormContactRequest, PostFormContactResponse>(value, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFFormContact.WFAddFormContact",false);
        }        
    }
}
