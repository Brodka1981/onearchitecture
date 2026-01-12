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
    internal class OPMyDatacenterBoxStorageEnableSnapshotTask : OperationBase<DTO.MyDatacenterBoxStorageEnableSnapshotTaskParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageEnableSnapshotTaskParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterBoxStorageEnableSnapshotTask(DTO.MyDatacenterBoxStorageEnableSnapshotTaskParameter parameter) : base(parameter)
        {
        }


        public override void Reverse()
        {

        }

        public override void Run()
        {
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            bool enableSnapshotTask = false;

            try
            {
                enableSnapshotTask = technoServModelInterface.EnableBoxStorageSnapshotTask(Parameter);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_ENABLESNAPSHOTTASK_FAILED, ex);
            }

            Result = enableSnapshotTask;
        }
    }
}
