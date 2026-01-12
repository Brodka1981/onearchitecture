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
    public class OPMyDatacenterBoxStorageDeleteSnapshotTask : OperationBase<DTO.MyDatacenterBoxStorageDeleteSnapshotTaskParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageDeleteSnapshotTaskParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterBoxStorageDeleteSnapshotTask(DTO.MyDatacenterBoxStorageDeleteSnapshotTaskParameter parameter) : base(parameter)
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
                createSnapshotResult = technoServModelInterface.DeleteBoxStorageSnapshotTask(Parameter);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_DELETESNAPSHOTTASK_FAILED, ex);

            }

            Result = createSnapshotResult;
        }
    }
}
