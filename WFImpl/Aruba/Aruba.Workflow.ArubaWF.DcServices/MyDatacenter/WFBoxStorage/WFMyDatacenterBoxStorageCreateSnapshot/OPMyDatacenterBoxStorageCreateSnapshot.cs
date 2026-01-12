using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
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
    public class OPMyDatacenterBoxStorageCreateSnapshot : OperationBase<DTO.MyDatacenterBoxStorageCreateSnapshotParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageCreateSnapshotParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterBoxStorageCreateSnapshot(DTO.MyDatacenterBoxStorageCreateSnapshotParameter parameter) : base(parameter)
        {
        }


        public override void Reverse()
        {

        }

        public override void Run()
        {
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            bool createSnapshotResult = false;
            try
            {
                createSnapshotResult = technoServModelInterface.CreateBoxStorageSnapshot(Parameter);
            }
            catch (Exception ex)
            {
                if (ex.InnerException is BoxStorageInternalException)
                {
                    BoxStorageInternalException bsie = ex.InnerException as BoxStorageInternalException;
                    var newEx = new Exception($"Internal Box Storage error - code: {bsie.ErrorCode} - message: {bsie.Message}");

                    if (bsie.ErrorCode.ToString() == "VALIDATION_ERROR" && bsie.Message.Contains("out of space"))
                    {

                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_CREATESNAPSHOT_OUTOFSPACE, newEx);
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_CREATESNAPSHOT_FAILED, newEx);
                    }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_CREATESNAPSHOT_FAILED, ex);
                }
            }

            Result = createSnapshotResult;
        }
    }
}
