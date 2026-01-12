using Aruba.Workflow.WebApi.Common;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Dummy
{
    public class DummyController : ApiControllerBase
    {
        public ApiResponse<IEnumerable<ReadModel.DummyInfo>> Get()
        {

            var response = new ApiResponse<IEnumerable<ReadModel.DummyInfo>>();
            response.Body = new ReadModel.DummyInfo[] 
                { 
                    new ReadModel.DummyInfo() { DummyID = 1, Name = "aruba1" },
                    new ReadModel.DummyInfo() { DummyID = 2, Name = "aruba2" },
                    new ReadModel.DummyInfo() { DummyID = 3, Name = "aruba3" },
                    new ReadModel.DummyInfo() { DummyID = 4, Name = "aruba4" },
                    new ReadModel.DummyInfo() { DummyID = 5, Name = "aruba5" }
                };
            response.Success = true;            
            
            return response;
        }

        public ApiResponse<ReadModel.DummyInfo> Get(int id)
        {
            var response = new ApiResponse<ReadModel.DummyInfo>();
            response.Body = Get().Body.Where(x => x.DummyID == id).FirstOrDefault();
            response.Success = true;
            return response;
        }

        public ApiResponse<ReadModel.DummyInfo> Post(DTO.Dummy value)
        {
            return ExecuteWorkflow<DTO.Dummy, ReadModel.DummyInfo>(value, new PostDummyValidator(this));
        }

        public ApiResponse<ReadModel.DummyInfo> Put(DTO.Dummy value)
        {
            return ExecuteWorkflow<DTO.Dummy, ReadModel.DummyInfo>(value, new PutDummyValidator(this));
        }

        public ApiResponse<ReadModel.DummyInfo> Delete(DTO.Dummy value)
        {
            return ExecuteWorkflow<DTO.Dummy, ReadModel.DummyInfo>(value, new DeleteDummyValidator(this));
        }


        public ApiResponse<ReadModel.DummyInfo> PostCustom(DTO.Dummy value)
        {
            return ExecuteWorkflow<DTO.Dummy, ReadModel.DummyInfo>(value);

            //return ExecuteWorkflow<DTO.CustomerNote, ReadModel.DummyInfo>(new DTO.CustomerNote() { Text = "error test" });
            //return ExecuteWorkflowEx<DTO.Dummy, ReadModel.DummyInfo>(value, "test not exist", "test not exist", false);
        }

        public ApiResponse<ReadModel.DummyInfo> PostVolatile(DTO.Dummy value)
        {
            var apiRequest = Helper.GetApiRequest();
            return ExecuteWorkflowEx<DTO.Dummy, ReadModel.DummyInfo>(value, null, null, apiRequest.IsAsync, null, null, null, true);
        }


    }
}
