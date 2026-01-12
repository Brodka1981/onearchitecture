using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Customer
{
    public class DocFlyNoticeController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse<ReadModel.DocFlyNoticeProcessingResult> PostStatusUpdate(DTO.DocFlyStatusUpdateRequest request)
        {
            return ExecuteWorkflow<DTO.DocFlyStatusUpdateRequest, ReadModel.DocFlyNoticeProcessingResult>(request);            
        }
    }
}