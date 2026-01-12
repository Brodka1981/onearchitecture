using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPMyDatacenterBoxStorageEnableService : OperationBase<DTO.MyDatacenterBoxStorageEnableServiceParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageEnableServiceParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterBoxStorageEnableService(DTO.MyDatacenterBoxStorageEnableServiceParameter parameter) : base(parameter)
        {
        }


        public override void Reverse()
        {

        }

        public override void Run()
        {
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            bool enableServiceResult = false;

            try
            {
                enableServiceResult = technoServModelInterface.EnableBoxStorageService(Parameter);
            }
            catch(Exception ex)
            {
                if(ex.InnerException is BoxStorageInternalException)
                {
                    BoxStorageInternalException bsie = ex.InnerException as BoxStorageInternalException;
                    var newEx = new Exception($"Internal Box Storage error - code: {bsie.ErrorCode} - message: {bsie.Message}");
                    if(bsie.ErrorCode.ToString() == "TASK_IN_PROGRESS"
                       || bsie.ErrorCode.ToString() == "TASK_ALREADY_RUNNING")
                    {
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_ENABLESERVICE_INPROGRESS, newEx);
                    }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_ENABLESERVICE_FAILED, ex);
                }
                
            }

            Result = enableServiceResult;
        }
    }
}
